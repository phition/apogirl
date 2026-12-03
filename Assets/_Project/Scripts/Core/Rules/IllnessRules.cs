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
                                          * (1f + def.DirtWeight * InjuryRules.Dirt(state, balance));
            if (worsen > 0f && random.NextDouble() < worsen)
            {
                illness.Stage = IllnessStage.Severe;
                illness.SevereDays = 0;
                illness.DaysLeft += Math.Max(0, def.SevereExtraDays);
                report.Worsened = true;
            }

            return false;
        }

        /// <summary>병을 시작한다 (가벼움, 아침 굴림·디버그·이벤트). 이미 앓으면 그대로 (한 번에 하나).</summary>
        public static bool Start(GameState state, BalanceConfig balance, string id, StateDelta delta, bool severe = false)
        {
            var def = Find(balance, id);
            if (def == null || IsIll(state))
            {
                return false;
            }

            StartOn(Of(state), def, severe);
            state.Records.IllCount++;
            if (!string.IsNullOrEmpty(balance.IllFlag) && state.Flags.Add(balance.IllFlag))
            {
                delta?.FlagsSet.Add(balance.IllFlag);
            }

            return true;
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
        }

        /// <summary>병이 낫는다 (immune이면 그 병의 면역 주를 적는다).</summary>
        public static void Clear(GameState state, BalanceConfig balance, StateDelta delta, bool immune)
        {
            ClearOn(state, balance, Of(state), immune);
            if (!string.IsNullOrEmpty(balance.IllFlag) && state.Flags.Remove(balance.IllFlag))
            {
                delta?.FlagsCleared.Add(balance.IllFlag);
            }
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

        public bool IsEmpty => string.IsNullOrEmpty(Omen) && string.IsNullOrEmpty(Avoided) && string.IsNullOrEmpty(Onset)
                               && string.IsNullOrEmpty(Ongoing) && string.IsNullOrEmpty(Recovered);
    }
}
