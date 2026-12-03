using System;
using System.Collections.Generic;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Random;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Rules
{
    /// <summary>
    /// 병 (Docs/PROPOSAL_ILLNESS.md, 사용자 결정 2026-12-03 — 추천안 I1~I7, 9절 2·8번).
    /// 부상과 따로 돈다. 한 번에 하나만 앓고(I2), 부상과는 겹칠 수 있다. 병으로는 죽지 않는다(I3, 체력 바닥).
    /// 하루 한 번 아침 식사 뒤 <see cref="Morning"/>: 앓고 있으면 진행(낫기·심해지기), 어제 조짐이 보였으면 오늘 병이 되고,
    /// 아무것도 없으면 내일 걸릴 병을 굴린다(조짐 = 하루 전 예고, 그 밤에 쉬면 반쯤 피한다).
    /// 고치는 길(I1): 밤 휴식 때 약이 있으면 자동(부상 먼저), 치료 행동 ACT_TREAT_ILLNESS(의학 판정).
    /// 난수는 (판 시드·주·요일·쓰임)마다 따로 뽑아 다른 굴림의 순서를 흔들지 않는다.
    /// </summary>
    public static class IllnessRules
    {
        /// <summary>치료 효과 (GameEffect.TreatIllness): 낫게 한다 / 낫게 하고 약을 덜 쓴다(의학 숙련) / 약은 쓰고 한 단계만 내린다.</summary>
        public const string TreatCure = "Cure";
        public const string TreatCureCheap = "CureCheap";
        public const string TreatEase = "Ease";

        private const int SeedSalt = 0x111E55;
        private const int PurposeRoll = 1;
        private const int PurposeOmen = 2;
        private const int PurposeWorsen = 3;

        // ── 상태 ──

        public static IllnessState Of(GameState state) => state.Player.Illness ?? (state.Player.Illness = new IllnessState());

        public static bool IsIll(GameState state) => !string.IsNullOrEmpty(state?.Player?.Illness?.Id);

        public static bool IsSevere(GameState state) => IsIll(state) && state.Player.Illness.Stage == IllnessStage.Severe;

        public static IllnessDef Find(BalanceConfig balance, string id)
        {
            if (balance?.Illnesses == null || string.IsNullOrEmpty(id))
            {
                return null;
            }

            foreach (var def in balance.Illnesses)
            {
                if (def != null && def.Id == id)
                {
                    return def;
                }
            }

            return null;
        }

        /// <summary>지금 앓는 병의 정의 (없으면 null).</summary>
        public static IllnessDef Current(GameState state, BalanceConfig balance) => IsIll(state) ? Find(balance, state.Player.Illness.Id) : null;

        // ── 걸리는 확률 (3절) ──

        /// <summary>오늘 이 병에 걸릴(조짐이 보일) 확률 — 합 상한(IllnessDailyMax) 전. 면역이면 0.</summary>
        public static float Chance(GameState state, BalanceConfig balance, IllnessDef def)
        {
            if (def == null || state?.Player == null)
            {
                return 0f;
            }

            var illness = Of(state);
            var week = state.Calendar.Week;
            if (illness.ImmuneUntil != null && illness.ImmuneUntil.TryGetValue(def.Id, out var until) && week <= until)
            {
                return 0f;
            }

            // 옮음 (P3, 독감): 거점에서 앓는 사람 수만큼 더한다 — 철이 아니어도
            var spread = CompanionIllnessRules.Spread(state, balance, def, CompanionIllnessRules.PlayerId);
            var vitals = state.Player.Vitals;
            var chance = SeasonBase(def, week) + FatigueBase(def, vitals.Fatigue);
            if (chance <= 0f)
            {
                return spread;
            }

            chance *= SharedMultiplier(state, balance, def);
            if (def.HighFatigueAt > 0 && vitals.Fatigue >= def.HighFatigueAt) chance *= def.HighFatigueMultiplier;
            if (def.SleepDebtStage > 0 && state.Player.SleepDebt >= def.SleepDebtStage) chance *= def.SleepDebtMultiplier;
            if (illness.RestedLastNight) chance *= def.RestedMultiplier;
            if (state.Player.LastSlotWasExpedition) chance *= def.ExpeditionMultiplier;
            chance *= DifficultyRules.Get(state, balance).Illness;
            return Math.Max(0f, Math.Min(def.MaxChance, chance)) + spread;
        }

        /// <summary>거점 모두가 같이 받는 배율: 날씨·재해·더러움·상한 식량·난방·기기·요리 숙련·식단 (주인공과 동료가 같은 밥과 방을 쓴다).</summary>
        internal static float SharedMultiplier(GameState state, BalanceConfig balance, IllnessDef def)
        {
            var multiplier = WeatherMultiplier(def, state.Base.Weather);
            var disaster = DisasterRules.Active(state, balance);
            if (disaster != null)
            {
                foreach (var entry in def.Disasters ?? Array.Empty<IllnessDisasterDef>())
                {
                    if (entry != null && entry.DisasterId == disaster.Id)
                    {
                        multiplier *= entry.Multiplier;
                    }
                }
            }

            multiplier *= 1f + def.DirtWeight * InjuryRules.Dirt(state, balance);
            if (state.Base.LastSpoiled > 0) multiplier *= def.SpoiledMultiplier;
            if (state.Base.LastNoHeat) multiplier *= def.NoHeatMultiplier;
            if (!string.IsNullOrEmpty(def.ApplianceId) && PowerRules.IsPowered(state, balance, def.ApplianceId)) multiplier *= def.ApplianceMultiplier;
            if (def.ReducePerLevel > 0f)
            {
                multiplier *= Math.Max(0f, 1f - state.Player.ProficiencyLevel(def.ReduceProficiency) * def.ReducePerLevel);
            }

            if (state.FoodDiet == DietLevel.Well) multiplier *= def.WellDietMultiplier;
            if (!string.IsNullOrEmpty(balance.IllSaltedFlag) && state.Flags.Contains(balance.IllSaltedFlag)) multiplier *= def.SaltedMultiplier;   // 그 주 소금에 절인 식량 (P4)
            return multiplier;
        }

        /// <summary>병마다 오늘 확률 (합이 IllnessDailyMax를 넘으면 비율대로 줄인 값). 계획 예보·디버그도 이것을 읽는다.</summary>
        public static List<KeyValuePair<IllnessDef, float>> Chances(GameState state, BalanceConfig balance) =>
            CappedChances(balance, def => Chance(state, balance, def));

        /// <summary>병마다 확률을 구해 합 상한(IllnessDailyMax)으로 비율대로 줄인다 (주인공·동료 공용).</summary>
        internal static List<KeyValuePair<IllnessDef, float>> CappedChances(BalanceConfig balance, Func<IllnessDef, float> chanceOf)
        {
            var list = new List<KeyValuePair<IllnessDef, float>>();
            var total = 0f;
            foreach (var def in balance?.Illnesses ?? Array.Empty<IllnessDef>())
            {
                var chance = chanceOf(def);
                if (chance > 0f)
                {
                    list.Add(new KeyValuePair<IllnessDef, float>(def, chance));
                    total += chance;
                }
            }

            var max = Math.Max(0f, balance?.IllnessDailyMax ?? 1f);
            if (total > max && total > 0f)
            {
                var scale = max / total;
                for (var i = 0; i < list.Count; i++)
                {
                    list[i] = new KeyValuePair<IllnessDef, float>(list[i].Key, list[i].Value * scale);
                }
            }

            return list;
        }

        /// <summary>
        /// 계획 예보의 병 위험 (P2): 오늘 확률(합 상한 뒤)로 한 주 7일을 지낼 때 한 번이라도 걸릴 확률을 3단계로.
        /// 앓는 중이거나 조짐이 있으면 단계 대신 그것을 알린다. 읽기만 한다.
        /// </summary>
        public static IllnessRisk Risk(GameState state, BalanceConfig balance)
        {
            var risk = new IllnessRisk();
            if (state?.Player == null || balance == null)
            {
                return risk;
            }

            if (IsIll(state))
            {
                risk.IllnessId = state.Player.Illness.Id;
                risk.Ill = true;
                return risk;
            }

            if (!string.IsNullOrEmpty(state.Player.Illness?.Pending))
            {
                risk.IllnessId = state.Player.Illness.Pending;
                risk.Omen = true;
                return risk;
            }

            var chances = Chances(state, balance);
            var day = 0f;
            var top = 0f;
            foreach (var pair in chances)
            {
                day += pair.Value;
                if (pair.Value > top)
                {
                    top = pair.Value;
                    risk.IllnessId = pair.Key.Id;
                }
            }

            risk.Weekly = 1f - (float)Math.Pow(1.0 - Math.Min(1f, day), CalendarState.DaysPerWeek);
            risk.Level = risk.Weekly >= balance.IllRiskDangerWeekly ? IllnessRiskLevel.Danger
                : risk.Weekly >= balance.IllRiskCautionWeekly ? IllnessRiskLevel.Caution
                : IllnessRiskLevel.Low;
            if (risk.Level == IllnessRiskLevel.Low)
            {
                risk.IllnessId = "";
            }

            return risk;
        }

        /// <summary>더러움이 이 병 확률에 곱하는 배율 (1 + 청결 무게 × 더러움). 거점 상황판 조언용.</summary>
        public static float DirtMultiplier(GameState state, BalanceConfig balance, IllnessDef def) =>
            def == null ? 1f : 1f + def.DirtWeight * InjuryRules.Dirt(state, balance);

        public static float SeasonBase(IllnessDef def, int week)
        {
            foreach (var season in def.Seasons ?? Array.Empty<IllnessSeasonDef>())
            {
                if (season != null && week >= season.FromWeek && week <= season.ToWeek)
                {
                    return season.Base;
                }
            }

            return def.OffSeasonBase;
        }

        public static float FatigueBase(IllnessDef def, int fatigue)
        {
            if (def.FatigueFrom <= 0 || fatigue < def.FatigueFrom)
            {
                return 0f;
            }

            return def.FatigueBase + (fatigue - def.FatigueFrom) * def.FatiguePerPoint;
        }

        private static float WeatherMultiplier(IllnessDef def, WeatherType weather)
        {
            switch (weather)
            {
                case WeatherType.Rain: return def.RainMultiplier;
                case WeatherType.Heat: return def.HeatMultiplier;
                case WeatherType.Cold: return def.ColdMultiplier;
                default: return 1f;
            }
        }

        // ── 아침 (4.3절 진행, 9절 2번 조짐, 3절 굴림) ──

        /// <summary>
        /// 아침 식사 뒤 (WeekRunner, 낮 칸 시작). 한 아침에 한 가지만: 앓고 있으면 진행, 조짐이 있었으면 발병(쉬었으면 반쯤 피함),
        /// 아니면 내일의 병을 굴린다. random이 없으면 따로 뽑은 난수를 쓴다.
        /// </summary>
        public static IllnessMorning Morning(GameState state, BalanceConfig balance, StateDelta delta, IRandomService random = null)
        {
            var report = new IllnessMorning();
            if (state?.Player == null || balance == null)
            {
                return report;
            }

            var illness = Of(state);
            if (IsIll(state))
            {
                Progress(state, balance, delta, report, random ?? Seeded(state, PurposeWorsen));
            }
            else if (!string.IsNullOrEmpty(illness.Pending))
            {
                var pending = illness.Pending;
                illness.Pending = "";
                var avoid = illness.RestedLastNight && (random ?? Seeded(state, PurposeOmen)).NextDouble() < balance.IllOmenRestAvoidChance;
                if (avoid)
                {
                    report.Avoided = pending;
                }
                else if (Find(balance, pending) != null)
                {
                    Start(state, balance, pending, delta);
                    report.Onset = pending;
                    var def = Find(balance, pending);
                    report.Salted = def.SaltedMultiplier > 1f && !string.IsNullOrEmpty(balance.IllSaltedFlag) && state.Flags.Contains(balance.IllSaltedFlag);
                }
            }
            else
            {
                var picked = Roll(state, balance, random ?? Seeded(state, PurposeRoll));
                if (picked != null)
                {
                    illness.Pending = picked.Id;
                    report.Omen = picked.Id;
                }
            }

            illness.Strained = false;
            return report;
        }

        /// <summary>오늘의 굴림 하나로 병 하나를 고른다 (병마다 따로 굴리지 않아 앞 병이 유리하지 않다). 없으면 null.</summary>
        public static IllnessDef Roll(GameState state, BalanceConfig balance, IRandomService random) => Pick(Chances(state, balance), random);

        /// <summary>확률 표에서 굴림 하나로 고른다.</summary>
        internal static IllnessDef Pick(List<KeyValuePair<IllnessDef, float>> chances, IRandomService random)
        {
            if (chances.Count == 0)
            {
                return null;
            }

            var roll = random.NextDouble();
            var sum = 0.0;
            foreach (var pair in chances)
            {
                sum += pair.Value;
                if (roll < sum)
                {
                    return pair.Key;
                }
            }

            return null;
        }

        private static void Progress(GameState state, BalanceConfig balance, StateDelta delta, IllnessMorning report, IRandomService random)
        {
            var illness = state.Player.Illness;
            var def = Find(balance, illness.Id);
            if (def == null)
            {
                // 표에서 빠진 병 (옛 세이브·덮어쓰기): 조용히 낫는다
                Clear(state, balance, delta, immune: false);
                return;
            }

            state.Records.IllDays++;
            if (def.DailyHydration != 0)
            {
                EffectApplier.ChangeVital(state, VitalType.Hydration, def.DailyHydration, balance, delta);
            }

            if (illness.Stage == IllnessStage.Severe)
            {
                report.HpLost = Hurt(state, balance, def.SevereDailyHp, delta);
            }

            ApplyMorningRemedies(state, balance, illness, def, delta, report);
            if (Advance(state, balance, illness, def, CompanionIllnessRules.NurseActive(state, balance), report, random))
            {
                Clear(state, balance, delta, immune: true);
            }
        }

        /// <summary>
        /// 하루 진행 (주인공·동료 공용, 4.3절): 앓은 날 +1, 간호가 있으면 첫 아침에 기간을 더 줄이고, 심함은 IllSevereEaseDays 뒤 가벼움으로,
        /// 가벼움은 남은 날을 줄여 0이면 낫는다(true — 부른 쪽이 지운다), 아니면 심해짐을 굴린다.
        /// </summary>
        internal static bool Advance(GameState state, BalanceConfig balance, IllnessState illness, IllnessDef def, bool nursed, IllnessMorning report, IRandomService random)
        {
            illness.DaysIll++;
            report.Ongoing = def.Id;
            if (nursed && illness.DaysIll == 1 && balance.IllNurseDays > 0)
            {
                illness.DaysLeft -= balance.IllNurseDays;
            }

            if (illness.Stage == IllnessStage.Severe)
            {
                illness.SevereDays += illness.RestedLastNight ? 2 : 1;
                if (illness.SevereDays >= Math.Max(1, balance.IllSevereEaseDays))
                {
                    illness.Stage = IllnessStage.Mild;
                    illness.SevereDays = 0;
                    illness.DaysLeft = Math.Max(1, illness.DaysLeft);
                    report.Eased = true;
                }

                return false;
            }

            illness.DaysLeft -= 1 + (illness.RestedLastNight ? Math.Max(0, def.RestExtraDays) : 0);
            if (illness.DaysLeft <= 0)
            {
                report.Recovered = def.Id;
                return true;
            }

            var worsen = def.WorsenChance * (illness.Strained ? def.StrainedWorsenMultiplier : 1f)
                                          * (1f + def.DirtWeight * InjuryRules.Dirt(state, balance))
                                          * (illness.WarmWeek == state.Calendar.Week ? def.WarmWorsenMultiplier : 1f);   // 이불·난로 (P4)
            if (worsen > 0f && random.NextDouble() < worsen)
            {
                illness.Stage = IllnessStage.Severe;
                illness.SevereDays = 0;
                illness.DaysLeft += Math.Max(0, def.SevereExtraDays);
                report.Worsened = true;
            }

            return false;
        }

        /// <summary>
        /// 병을 시작한다 (가벼움, 아침 굴림·디버그·이벤트). 이미 앓으면 그대로 (한 번에 하나).
        /// 그 병에 처음 걸렸으면 FirstOnsetFlag를 켠다 (그날 밤 장면 — firstScene이 false면 기록만, 장면이 이미 병을 다룰 때).
        /// </summary>
        public static bool Start(GameState state, BalanceConfig balance, string id, StateDelta delta, bool severe = false, bool firstScene = true)
        {
            var def = Find(balance, id);
            if (def == null || IsIll(state))
            {
                return false;
            }

            StartOn(Of(state), def, severe);
            state.Records.IllCount++;
            SetFlag(state, balance.IllFlag, delta);
            if (state.Flags.Add(HadFlag(def.Id)) && firstScene)
            {
                SetFlag(state, def.FirstOnsetFlag, delta);
            }

            return true;
        }

        /// <summary>이 병에 한 번이라도 걸렸다는 깃발 (처음 걸린 날의 장면을 한 번만).</summary>
        public static string HadFlag(string illnessId) => "ILL_HAD_" + illnessId;

        private static void SetFlag(GameState state, string flag, StateDelta delta)
        {
            if (!string.IsNullOrEmpty(flag) && state.Flags.Add(flag))
            {
                delta?.FlagsSet.Add(flag);
            }
        }

        private static void ClearFlag(GameState state, string flag, StateDelta delta)
        {
            if (!string.IsNullOrEmpty(flag) && state.Flags.Remove(flag))
            {
                delta?.FlagsCleared.Add(flag);
            }
        }

        /// <summary>병 상태를 처음부터 (주인공·동료 공용).</summary>
        internal static void StartOn(IllnessState illness, IllnessDef def, bool severe)
        {
            illness.Id = def.Id;
            illness.Stage = severe ? IllnessStage.Severe : IllnessStage.Mild;
            illness.DaysLeft = Math.Max(1, def.Days) + (severe ? Math.Max(0, def.SevereExtraDays) : 0);
            illness.SevereDays = 0;
            illness.DaysIll = 0;
            illness.Pending = "";
            illness.Remedies?.Clear();
        }

        /// <summary>병이 낫는다 (immune이면 그 병의 면역 주를 적는다).</summary>
        public static void Clear(GameState state, BalanceConfig balance, StateDelta delta, bool immune)
        {
            var def = Current(state, balance);
            ClearOn(state, balance, Of(state), immune);
            ClearFlag(state, balance.IllFlag, delta);
            ClearFlag(state, def?.FirstOnsetFlag, delta);   // 장면을 보기 전에 나았으면 그 장면은 없다
        }

        /// <summary>병 상태를 비운다 (주인공·동료 공용).</summary>
        internal static void ClearOn(GameState state, BalanceConfig balance, IllnessState illness, bool immune)
        {
            var def = Find(balance, illness.Id);
            if (immune && def != null && def.ImmuneWeeks > 0)
            {
                illness.ImmuneUntil = illness.ImmuneUntil ?? new Dictionary<string, int>();
                illness.ImmuneUntil[def.Id] = state.Calendar.Week + def.ImmuneWeeks;
            }

            illness.Id = "";
            illness.Stage = IllnessStage.Mild;
            illness.DaysLeft = 0;
            illness.SevereDays = 0;
        }

        /// <summary>병의 체력 피해: IllnessHpFloor 밑으로는 깎지 않는다 (결정 I3). 실제로 잃은 양.</summary>
        public static int Hurt(GameState state, BalanceConfig balance, int amount, StateDelta delta)
        {
            var hp = state.Player.Vitals.Hp;
            var loss = Math.Min(Math.Max(0, amount), Math.Max(0, hp - balance.IllnessHpFloor));
            if (loss > 0)
            {
                EffectApplier.ChangeVital(state, VitalType.Hp, -loss, balance, delta);
            }

            return loss;
        }

        // ── 저녁·칸 끝 ──

        /// <summary>밤 칸 시작 (UpkeepRules.ApplyEvening 다음): 심함인 날 밤 스트레스.</summary>
        public static void Evening(GameState state, BalanceConfig balance, StateDelta delta)
        {
            if (IsSevere(state) && balance.IllSevereNightStress > 0)
            {
                EffectApplier.ChangeVital(state, VitalType.Stress, balance.IllSevereNightStress, balance, delta);
            }
        }

        /// <summary>칸이 끝날 때 (WeekRunner.FinishSlot): 무리했는가, 지난밤에 쉬었는가를 적는다.</summary>
        public static void OnSlotResolved(GameState state, BalanceConfig balance, ActionDef action, DayPhase phase)
        {
            if (state?.Player == null || action == null)
            {
                return;
            }

            var illness = Of(state);
            if (action.IsExpedition || action.IsCraft || action.Id == balance.CraftContinueActionId || action.FatigueCost >= balance.IllStrainFatigue)
            {
                illness.Strained = true;
            }

            if (phase == DayPhase.Night)
            {
                illness.RestedLastNight = action.IsRest;
            }
        }

        // ── 민간요법 (P4, 5.3절 — 약 없이 기간만 줄인다, 심함은 고치지 못한다) ──

        public const string RemedySaltWater = "SALT_WATER";
        public const string RemedyPorridge = "PORRIDGE";
        public const string RemedyWarm = "WARM";

        /// <summary>
        /// 앓는 아침 (진행 전): 이불·난로 — 그 주에 아직 안 땠으면 연료를 더 땐다(그 주 심해질 확률 배율),
        /// 끓인 소금물 — 끓임 정수대가 있으면 이번 병에 한 번 식수를 써서 하루 줄이고 수분을 채운다.
        /// </summary>
        private static void ApplyMorningRemedies(GameState state, BalanceConfig balance, IllnessState illness, IllnessDef def, StateDelta delta, IllnessMorning report)
        {
            var week = state.Calendar.Week;
            if (def.WarmWorsenMultiplier < 1f && illness.WarmWeek != week && balance.IllWarmFuel > 0
                && state.Base.GetResource(ResourceType.Fuel) >= balance.IllWarmFuel)
            {
                EffectApplier.ChangeResource(state, ResourceType.Fuel, -balance.IllWarmFuel, delta);
                illness.WarmWeek = week;
                report.Remedies.Add(RemedyWarm);
                delta?.IllnessRemedies.Add(RemedyWarm);
            }

            illness.Remedies = illness.Remedies ?? new List<string>();
            if (def.SaltWaterDays > 0 && !illness.Remedies.Contains(RemedySaltWater)
                && !string.IsNullOrEmpty(balance.IllSaltWaterFlag) && state.Flags.Contains(balance.IllSaltWaterFlag)
                && state.Base.GetResource(ResourceType.Water) >= balance.IllSaltWaterWater)
            {
                EffectApplier.ChangeResource(state, ResourceType.Water, -balance.IllSaltWaterWater, delta);
                EffectApplier.ChangeVital(state, VitalType.Hydration, balance.IllSaltWaterHydration, balance, delta);
                illness.Remedies.Add(RemedySaltWater);
                Shorten(illness, def.SaltWaterDays);
                report.Remedies.Add(RemedySaltWater);
                delta?.IllnessRemedies.Add(RemedySaltWater);
            }
        }

        /// <summary>앓는 동안의 요리 수업이 죽이 되는가 (요리 숙련 문턱, 그 병에 죽이 듣는다). CookingRules가 묻는다.</summary>
        public static bool WantsPorridge(GameState state, BalanceConfig balance)
        {
            var def = Current(state, balance);
            return def != null && def.PorridgeDays > 0 && state.Player.ProficiencyLevel(ProficiencyType.Cooking) >= balance.IllPorridgeCookingLevel;
        }

        /// <summary>죽을 먹었다: 남은 날을 줄인다 (CookingRules가 죽을 쑨 뒤).</summary>
        public static void AtePorridge(GameState state, BalanceConfig balance, StateDelta delta)
        {
            var def = Current(state, balance);
            if (def == null || def.PorridgeDays <= 0)
            {
                return;
            }

            Shorten(Of(state), def.PorridgeDays);
            delta?.IllnessRemedies.Add(RemedyPorridge);
        }

        /// <summary>
        /// 앓는 날을 줄인다 (주인공·동료 공용): 가벼움은 남은 날을 줄이되 하루는 남겨 다음 아침 진행에서 낫고,
        /// 심함은 가벼움으로 내려오는 날을 그만큼 당긴다.
        /// </summary>
        internal static void Shorten(IllnessState illness, int days)
        {
            if (illness == null || string.IsNullOrEmpty(illness.Id) || days <= 0)
            {
                return;
            }

            if (illness.Stage == IllnessStage.Severe)
            {
                illness.SevereDays += days;
            }
            else
            {
                illness.DaysLeft = Math.Max(1, illness.DaysLeft - days);
            }
        }

        /// <summary>주 끝 (WeekRunner.FinishWeek): 그 주 소금에 절인 식량 깃발을 지운다.</summary>
        public static void OnWeekEnd(GameState state, BalanceConfig balance, StateDelta delta)
        {
            ClearFlag(state, balance?.IllSaltedFlag, delta);
        }

        // ── 장면의 병 (P4, 7절 — EVT_A3_FLU) ──

        /// <summary>
        /// 장면이 병을 확정한다: 주인공은 다른 병을 내려놓고(면역 없이) 이 병에 — 면역도 보지 않는다. 처음 걸린 병이어도 따로 장면은 띄우지 않는다.
        /// 합류 동료 companions명(앓지 않는 사람, 호감 높은 차례·ID 차례)도 같이 앓는다. 선생님·고양이는 넣지 않는다.
        /// </summary>
        public static void StartStory(GameState state, BalanceConfig balance, string id, bool severe, int companions, StateDelta delta)
        {
            var def = Find(balance, id);
            if (def == null || state?.Player == null)
            {
                return;
            }

            if (IsIll(state))
            {
                Clear(state, balance, delta, immune: false);
            }

            Of(state).Pending = "";
            Start(state, balance, id, delta, severe, firstScene: false);
            if (companions <= 0)
            {
                return;
            }

            var picks = new List<KeyValuePair<string, int>>();
            foreach (var person in CompanionIllnessRules.People(state, balance))
            {
                if (person == GiveRules.TeacherId || !state.Npcs.TryGetValue(person, out var npc) || CompanionIllnessRules.IsIll(npc))
                {
                    continue;
                }

                picks.Add(new KeyValuePair<string, int>(person, npc.Affinity));
            }

            picks.Sort((a, b) => a.Value != b.Value ? b.Value.CompareTo(a.Value) : string.CompareOrdinal(a.Key, b.Key));
            for (var i = 0; i < picks.Count && i < companions; i++)
            {
                CompanionIllnessRules.Start(state, balance, picks[i].Key, id, severe);
            }
        }

        /// <summary>약을 나눠 먹는다: 주인공부터, 그다음 오래 앓은 동료·선생님부터 약이 닿는 데까지 (부분 치료 없음 — 모자라면 그 사람은 건너뛴다).</summary>
        public static void TreatAll(GameState state, BalanceConfig balance, StateDelta delta)
        {
            if (IsIll(state))
            {
                Treat(state, balance, TreatCure, delta);
            }

            var sick = CompanionIllnessRules.Sick(state, balance);
            sick.Sort((a, b) =>
            {
                var days = CompanionIllnessRules.DaysIll(state, b).CompareTo(CompanionIllnessRules.DaysIll(state, a));
                return days != 0 ? days : string.CompareOrdinal(a, b);
            });
            foreach (var id in sick)
            {
                CompanionIllnessRules.Treat(state, balance, id, delta);
            }
        }

        /// <summary>앓는 동료를 모두 따로 쉬게 한다 (격리).</summary>
        public static void IsolateAll(GameState state, BalanceConfig balance)
        {
            foreach (var id in CompanionIllnessRules.Sick(state, balance))
            {
                CompanionIllnessRules.SetIsolated(state, id, true);
            }
        }

        /// <summary>앓는 사람 모두의 날을 줄인다 (간호).</summary>
        public static void ShortenAll(GameState state, BalanceConfig balance, int days, StateDelta delta)
        {
            if (IsIll(state))
            {
                Shorten(Of(state), days);
            }

            foreach (var id in CompanionIllnessRules.Sick(state, balance))
            {
                Shorten(CompanionIllnessRules.Of(state, id), days);
            }
        }

        // ── 고치기 (5절) ──

        /// <summary>지금 병을 고치는 약값 (박 선생님 특기 반영, discount만큼 덜, 약값이 있으면 최소 1). 앓지 않으면 0.</summary>
        public static int MedicineCost(GameState state, BalanceConfig balance, int discount = 0)
        {
            return IsIll(state) ? CostFor(state, balance, state.Player.Illness, discount) : 0;
        }

        /// <summary>이 병 상태를 고치는 약값 (주인공·동료 공용). 앓지 않으면 0.</summary>
        internal static int CostFor(GameState state, BalanceConfig balance, IllnessState illness, int discount = 0)
        {
            var def = Find(balance, illness?.Id);
            if (def == null)
            {
                return 0;
            }

            var raw = illness.Stage == IllnessStage.Severe ? def.MedicineSevere : def.MedicineMild;
            if (raw <= 0)
            {
                return 0;
            }

            var cost = SpecialRules.Cost(state, balance, new ResourceAmount(ResourceType.Medicine, raw));
            return Math.Max(1, cost - Math.Max(0, discount));
        }

        /// <summary>
        /// 밤 휴식 (ActionResolver, 부상 치료 다음): 약이 있으면 써서 고친다. 약값이 0인 병(몸살 가벼움)은 쉬기만 해도 낫는다.
        /// 고쳤으면 true. 약이 모자라면 delta.IllnessMedicineShort에 모자란 수.
        /// </summary>
        public static bool TreatWithMedicine(GameState state, BalanceConfig balance, StateDelta delta) =>
            Treat(state, balance, TreatCure, delta);

        /// <summary>치료 효과 하나 (GameEffect.TreatIllness). 고쳤거나 내렸으면 true.</summary>
        public static bool Treat(GameState state, BalanceConfig balance, string mode, StateDelta delta)
        {
            var def = Current(state, balance);
            if (def == null || string.IsNullOrEmpty(mode))
            {
                return false;
            }

            var discount = mode == TreatCureCheap && state.Player.ProficiencyLevel(ProficiencyType.Medicine) >= balance.IllTreatDiscountLevel ? 1 : 0;
            var cost = MedicineCost(state, balance, discount);
            var have = state.Base.GetResource(ResourceType.Medicine);
            if (have < cost)
            {
                if (delta != null)
                {
                    delta.IllnessMedicineShort = cost - have;
                }

                return false;
            }

            if (cost > 0)
            {
                EffectApplier.ChangeResource(state, ResourceType.Medicine, -cost, delta);
                state.Records.MedicineOnIllness += cost;
            }

            var illness = state.Player.Illness;
            if (mode == TreatEase)
            {
                // 실패한 치료: 약은 쓰고 한 단계만 내린다 (심함 → 가벼움, 가벼움 → 하루 줄임)
                if (illness.Stage == IllnessStage.Severe)
                {
                    illness.Stage = IllnessStage.Mild;
                    illness.SevereDays = 0;
                    illness.DaysLeft = Math.Max(1, illness.DaysLeft);
                }
                else if (--illness.DaysLeft <= 0)
                {
                    Clear(state, balance, delta, immune: true);
                }

                if (delta != null) delta.IllnessTreated = def.Id;
                return true;
            }

            Clear(state, balance, delta, immune: true);
            if (delta != null) delta.IllnessTreated = def.Id;
            return true;
        }

        // ── 앓는 동안 (4절) ──

        /// <summary>행동 스트레스 보정 (StressRules.Bonus에 더한다): 가벼움·심함, 부상과 겹치면 더.</summary>
        public static float StressBonus(GameState state, BalanceConfig balance)
        {
            if (!IsIll(state) || balance == null)
            {
                return 0f;
            }

            var bonus = IsSevere(state) ? balance.IllStressBonusSevere : balance.IllStressBonusMild;
            if (InjuryRules.IsInjured(state, balance))
            {
                bonus += balance.IllOverlapStressBonus;
            }

            return bonus;
        }

        /// <summary>휴식이 내리는 스트레스 배율 (심함이면 IllSevereRestReliefRatio).</summary>
        public static float RestReliefFactor(GameState state, BalanceConfig balance) =>
            IsSevere(state) ? balance.IllSevereRestReliefRatio : 1f;

        /// <summary>판정 확률에서 빼는 값.</summary>
        public static float CheckPenalty(GameState state, BalanceConfig balance)
        {
            var def = Current(state, balance);
            return def == null ? 0f : IsSevere(state) ? def.CheckPenaltySevere : def.CheckPenaltyMild;
        }

        /// <summary>탐험 최대 스태미너 감소 비율 (P4에서 탐험에 넘긴다).</summary>
        public static float StaminaPenalty(GameState state, BalanceConfig balance)
        {
            var def = Current(state, balance);
            return def == null ? 0f : IsSevere(state) ? def.StaminaPenaltySevere : def.StaminaPenaltyMild;
        }

        /// <summary>아침 식사로 차는 포만·수분 배율 (주인공).</summary>
        public static float MealFactor(GameState state, BalanceConfig balance) => Current(state, balance)?.MealFactor ?? 1f;

        /// <summary>피로가 드는 행동에 더하는 피로.</summary>
        public static int ExtraFatigue(GameState state, BalanceConfig balance) => Current(state, balance)?.ExtraFatigue ?? 0;

        /// <summary>휴식의 피로 회복 배율.</summary>
        public static float FatigueRecoveryFactor(GameState state, BalanceConfig balance) => Current(state, balance)?.FatigueRecoveryFactor ?? 1f;

        // ── 난수 ──

        /// <summary>(판 시드, 주, 요일, 쓰임)마다 따로 뽑는 난수.</summary>
        private static SeededRandom Seeded(GameState state, int purpose)
        {
            unchecked
            {
                var seed = (state.Rng?.Seed ?? 0) ^ SeedSalt ^ (state.Calendar.Week * 7919) ^ (state.Calendar.Day * 15485863) ^ (purpose * 104729);
                return new SeededRandom(SeededRandom.CreateState(seed));
            }
        }
    }

    public enum IllnessRiskLevel
    {
        Low,
        Caution,
        Danger,
    }

    /// <summary>계획 예보의 병 위험 (IllnessRules.Risk).</summary>
    public sealed class IllnessRisk
    {
        public IllnessRiskLevel Level;

        /// <summary>가장 걸리기 쉬운 병 (Low면 ""), 앓는 중·조짐이면 그 병.</summary>
        public string IllnessId = "";

        /// <summary>한 주에 한 번이라도 걸릴 확률 (화면에 숫자로 쓰지 않는다).</summary>
        public float Weekly;

        /// <summary>지금 앓는 중이다.</summary>
        public bool Ill;

        /// <summary>조짐이 보였다 (다음 아침에 앓는다).</summary>
        public bool Omen;
    }

    /// <summary>한 아침의 병 소식 (결과 한 줄·결산, P2 화면). 비어 있으면 아무 일 없음.</summary>
    public sealed class IllnessMorning
    {
        /// <summary>오늘 조짐이 보인 병 (내일 걸린다).</summary>
        public string Omen = "";

        /// <summary>조짐이 있었지만 지난밤에 쉬어 피한 병.</summary>
        public string Avoided = "";

        /// <summary>오늘 걸린 병.</summary>
        public string Onset = "";

        /// <summary>앓는 중인 병 (진행한 아침).</summary>
        public string Ongoing = "";

        public bool Worsened;

        /// <summary>심함에서 가벼움으로 내려왔다.</summary>
        public bool Eased;

        /// <summary>저절로 나은 병.</summary>
        public string Recovered = "";

        /// <summary>심함으로 잃은 체력.</summary>
        public int HpLost;

        /// <summary>오늘 걸린 병이 그 주 소금에 절인 식량 탓일 수 있다 (EVT_WX_HEAT_SPOIL '소금에 절인다', P4).</summary>
        public bool Salted;

        /// <summary>오늘 아침 쓴 민간요법 (WARM·SALT_WATER, P4).</summary>
        public readonly List<string> Remedies = new List<string>();

        public bool IsEmpty => string.IsNullOrEmpty(Omen) && string.IsNullOrEmpty(Avoided) && string.IsNullOrEmpty(Onset)
                               && string.IsNullOrEmpty(Ongoing) && string.IsNullOrEmpty(Recovered);
    }
}
