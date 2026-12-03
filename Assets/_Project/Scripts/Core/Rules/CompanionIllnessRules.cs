using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Random;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Rules
{
    /// <summary>
    /// 동료·윤 선생님의 병 (Docs/PROPOSAL_ILLNESS.md 6절, P3). 주인공과 같은 병 표·진행(IllnessRules.Advance)을 쓰고, 다른 것은 —
    /// 조짐 없이 그 아침부터 앓는다 · 체력 피해가 없고 하루 스트레스(IllCompanionDailyStress)로 · 몸살은 동료 탐험에서 돌아온 다음 아침만 ·
    /// 고치는 길은 배분 화면의 의약품(GiveRules). 고양이는 앓지 않는다 (13장).
    /// 옮음(6.2): 병 표의 SpreadPerPerson × 거점에서 그 병을 앓는 사람 수(외출·격리 제외)가 모두의 그 병 확률에 더해진다.
    /// 간호 역할(MEDIC)이 차 있으면 옮음 반·앓기 시작한 첫 아침 기간 −1 (주인공도). 간호하는 사람이 앓거나 쉬면 없다.
    /// 격리(결정 I6, NpcState.Isolated): 옮음에서 빠지고 역할·함께한 시간·외출이 없다. 쉬는 것으로 쳐서 몸살은 빨리 낫는다.
    /// </summary>
    public static class CompanionIllnessRules
    {
        /// <summary>옮음을 셀 때 주인공을 가리키는 ID.</summary>
        public const string PlayerId = "PLAYER";

        private const int SeedSalt = 0x5E7A11;
        private const int PurposeRoll = 1;
        private const int PurposeWorsen = 3;

        // ── 상태 ──

        /// <summary>앓을 수 있는 사람: 배분 받는 사람(윤 선생님 + 합류 동료)에서 고양이를 뺀다.</summary>
        public static List<string> People(GameState state, BalanceConfig balance) =>
            GiveRules.Recipients(state, balance).Where(id => !CatRules.IsCat(id)).ToList();

        /// <summary>그 사람의 병 상태 (없으면 만든다). 고양이·없는 사람은 null.</summary>
        public static IllnessState Of(GameState state, string id)
        {
            if (CatRules.IsCat(id))
            {
                return null;
            }

            var body = GiveRules.Body(state, id);
            if (body == null)
            {
                return null;
            }

            return body.Illness ?? (body.Illness = new IllnessState());
        }

        /// <summary>만들지 않고 읽기만.</summary>
        private static IllnessState Peek(GameState state, string id)
        {
            if (state == null || string.IsNullOrEmpty(id) || CatRules.IsCat(id))
            {
                return null;
            }

            if (id == GiveRules.TeacherId)
            {
                return state.Teacher?.Body?.Illness;
            }

            return state.Npcs.TryGetValue(id, out var npc) ? npc.Body?.Illness : null;
        }

        public static bool IsIll(GameState state, string id) => !string.IsNullOrEmpty(Peek(state, id)?.Id);

        public static bool IsIll(NpcState npc) => !string.IsNullOrEmpty(npc?.Body?.Illness?.Id);

        public static bool IsSevere(GameState state, string id)
        {
            var illness = Peek(state, id);
            return !string.IsNullOrEmpty(illness?.Id) && illness.Stage == IllnessStage.Severe;
        }

        /// <summary>앓는 병의 정의 (없으면 null).</summary>
        public static IllnessDef Current(GameState state, BalanceConfig balance, string id) => IllnessRules.Find(balance, Peek(state, id)?.Id);

        /// <summary>앓는 날 (오늘 걸렸으면 1).</summary>
        public static int DaysIll(GameState state, string id) => IsIll(state, id) ? Peek(state, id).DaysIll + 1 : 0;

        /// <summary>앓는 동료·선생님 (화면·거점 알림 차례: 선생님 먼저, 그다음 ID 순).</summary>
        public static List<string> Sick(GameState state, BalanceConfig balance) => People(state, balance).Where(id => IsIll(state, id)).ToList();

        // ── 간호·옮음 ──

        /// <summary>간호 역할이 지금 듣는가: 정원 안의 MEDIC 동료가 다치지도 앓지도 않고 따로 쉬지도 않는다.</summary>
        public static bool NurseActive(GameState state, BalanceConfig balance)
        {
            if (state?.Npcs == null || string.IsNullOrEmpty(balance?.IllNurseRoleId))
            {
                return false;
            }

            foreach (var pair in state.Npcs)
            {
                var npc = pair.Value;
                if (npc.Status != NpcStatus.Joined || npc.Role != balance.IllNurseRoleId || npc.InjuredWeeks > 0 || npc.Isolated || IsIll(npc))
                {
                    continue;
                }

                if (RoleRules.IsActive(state, pair.Key, balance))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>거점에서 이 병을 앓는 사람 수 (주인공·선생님·동료, 외출·격리·exceptId 제외).</summary>
        public static int SpreadCount(GameState state, string illnessId, string exceptId)
        {
            if (state == null || string.IsNullOrEmpty(illnessId))
            {
                return 0;
            }

            var count = 0;
            if (exceptId != PlayerId && state.Player?.Illness?.Id == illnessId)
            {
                count++;
            }

            if (exceptId != GiveRules.TeacherId && state.Teacher != null && state.Teacher.Alive && state.Teacher.Body?.Illness?.Id == illnessId)
            {
                count++;
            }

            foreach (var pair in state.Npcs)
            {
                var npc = pair.Value;
                if (pair.Key != exceptId && npc.Status == NpcStatus.Joined && !npc.Away && !npc.Isolated && npc.Body?.Illness?.Id == illnessId)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>옮음으로 이 병 하루 확률에 더할 값 (selfId는 세지 않는다).</summary>
        public static float Spread(GameState state, BalanceConfig balance, IllnessDef def, string selfId)
        {
            if (def == null || def.SpreadPerPerson <= 0f || balance == null)
            {
                return 0f;
            }

            var count = SpreadCount(state, def.Id, selfId);
            if (count == 0)
            {
                return 0f;
            }

            return def.SpreadPerPerson * count * (NurseActive(state, balance) ? balance.IllNurseSpreadMultiplier : 1f);
        }

        // ── 걸리는 확률 ──

        /// <summary>
        /// 이 사람이 오늘 이 병에 걸릴 확률 (합 상한 전): 철 기본값 × 거점 배율 × 쉼 × 난이도 (병 상한) + 옮음.
        /// 피로로 오는 병(몸살)은 외출에서 돌아온 다음 아침(Strained)만, 스트레스가 높으면 배로.
        /// </summary>
        public static float Chance(GameState state, BalanceConfig balance, IllnessDef def, string id)
        {
            var illness = Of(state, id);
            if (def == null || illness == null || balance == null)
            {
                return 0f;
            }

            if (illness.ImmuneUntil != null && illness.ImmuneUntil.TryGetValue(def.Id, out var until) && state.Calendar.Week <= until)
            {
                return 0f;
            }

            var spread = Spread(state, balance, def, id);
            float chance;
            if (def.FatigueFrom > 0)
            {
                if (!illness.Strained)
                {
                    return spread;
                }

                var stress = GiveRules.Body(state, id)?.Stress ?? 0;
                chance = balance.IllCompanionAcheBase * (stress >= balance.IllCompanionAcheStressAt ? balance.IllCompanionAcheStressMultiplier : 1f);
            }
            else
            {
                chance = IllnessRules.SeasonBase(def, state.Calendar.Week);
            }

            if (chance <= 0f)
            {
                return spread;
            }

            chance *= IllnessRules.SharedMultiplier(state, balance, def);
            if (illness.RestedLastNight) chance *= def.RestedMultiplier;
            chance *= DifficultyRules.Get(state, balance).Illness;
            return Math.Max(0f, Math.Min(def.MaxChance, chance)) + spread;
        }

        /// <summary>병마다 오늘 확률 (합 상한 뒤).</summary>
        public static List<KeyValuePair<IllnessDef, float>> Chances(GameState state, BalanceConfig balance, string id) =>
            IllnessRules.CappedChances(balance, def => Chance(state, balance, def, id));

        // ── 아침 ──

        /// <summary>
        /// 아침 식사 뒤 (WeekRunner, 주인공 다음): 앓는 사람은 하루 진행, 아닌 사람은 굴린다. 굴림은 모두 고른 뒤 한꺼번에 시작해
        /// 차례가 옮음에 끼어들지 않게 한다. 아무 일 없는 사람은 결과에서 빠진다.
        /// </summary>
        public static List<PersonIllnessMorning> Morning(GameState state, IDefinitionDatabase db, StateDelta delta)
        {
            var balance = db?.Balance;
            var result = new List<PersonIllnessMorning>();
            if (state == null || balance == null)
            {
                return result;
            }

            var reports = new Dictionary<string, IllnessMorning>();
            var nursed = NurseActive(state, balance);
            var picks = new List<KeyValuePair<string, IllnessDef>>();
            var people = People(state, balance);
            foreach (var id in people)
            {
                var illness = Of(state, id);
                if (illness == null)
                {
                    continue;
                }

                var report = reports[id] = new IllnessMorning();
                illness.RestedLastNight = state.Npcs.TryGetValue(id, out var npc) && npc.Isolated;   // 따로 쉬는 동료는 쉬는 것으로 친다
                if (!string.IsNullOrEmpty(illness.Id))
                {
                    var def = IllnessRules.Find(balance, illness.Id);
                    if (def == null || IllnessRules.Advance(state, balance, illness, def, nursed, report, Seeded(state, id, PurposeWorsen)))
                    {
                        Clear(state, balance, id, immune: def != null);
                    }
                }
                else
                {
                    var picked = IllnessRules.Pick(Chances(state, balance, id), Seeded(state, id, PurposeRoll));
                    if (picked != null)
                    {
                        picks.Add(new KeyValuePair<string, IllnessDef>(id, picked));
                    }
                }
            }

            foreach (var pick in picks)
            {
                IllnessRules.StartOn(Of(state, pick.Key), pick.Value, severe: false);
                reports[pick.Key].Onset = pick.Value.Id;
            }

            foreach (var id in people)
            {
                var illness = Of(state, id);
                if (illness != null)
                {
                    illness.Strained = false;
                }

                if (reports.TryGetValue(id, out var report) && !report.IsEmpty)
                {
                    result.Add(new PersonIllnessMorning { Id = id, Report = report });
                }
            }

            return result;
        }

        /// <summary>병을 시작한다 (디버그·이벤트). 이미 앓으면 그대로.</summary>
        public static bool Start(GameState state, BalanceConfig balance, string id, string illnessId, bool severe = false)
        {
            var illness = Of(state, id);
            var def = IllnessRules.Find(balance, illnessId);
            if (illness == null || def == null || !string.IsNullOrEmpty(illness.Id))
            {
                return false;
            }

            IllnessRules.StartOn(illness, def, severe);
            return true;
        }

        /// <summary>병이 낫는다 (immune이면 면역 주). 따로 쉬던 동료는 돌아온다.</summary>
        public static void Clear(GameState state, BalanceConfig balance, string id, bool immune)
        {
            var illness = Of(state, id);
            if (illness == null)
            {
                return;
            }

            IllnessRules.ClearOn(state, balance, illness, immune);
            if (state.Npcs.TryGetValue(id ?? "", out var npc))
            {
                npc.Isolated = false;
            }
        }

        // ── 앓는 동안 ──

        /// <summary>밤이 시작되기 전 더할 스트레스 (GiveRules.ApplyEvening): 앓지 않으면 0.</summary>
        public static int DailyStress(GameState state, BalanceConfig balance, string id) =>
            !IsIll(state, id) ? 0 : IsSevere(state, id) ? balance.IllCompanionSevereDailyStress : balance.IllCompanionDailyStress;

        /// <summary>외출을 쉬는가 (앓거나 따로 쉬는 동료).</summary>
        public static bool KeepsIn(NpcState npc) => npc != null && (npc.Isolated || IsIll(npc));

        /// <summary>동료 탐험에서 돌아왔다: 다음 아침 몸살 굴림 (OutingRules.Return).</summary>
        public static void OnOutingReturn(GameState state, string id)
        {
            var illness = Of(state, id);
            if (illness != null)
            {
                illness.Strained = true;
            }
        }

        /// <summary>따로 쉬게 하기 (인물 서랍 토글). 앓는 동료만 켤 수 있고, 끄기는 언제나. 바뀌었으면 true.</summary>
        public static bool SetIsolated(GameState state, string id, bool isolated)
        {
            if (!state.Npcs.TryGetValue(id ?? "", out var npc) || CatRules.IsCat(id) || npc.Isolated == isolated)
            {
                return false;
            }

            if (isolated && !IsIll(npc))
            {
                return false;
            }

            npc.Isolated = isolated;
            return true;
        }

        // ── 고치기 (배분 화면) ──

        /// <summary>이 사람의 병을 고치는 약값 (박 선생님 특기 반영, 배분은 최소 1 — 몸살 가벼움도 약 하나면 바로 낫는다). 앓지 않으면 0.</summary>
        public static int MedicineCost(GameState state, BalanceConfig balance, string id) =>
            IsIll(state, id) ? Math.Max(1, IllnessRules.CostFor(state, balance, Peek(state, id))) : 0;

        /// <summary>약으로 병을 고친다 (모자라면 false, 부분 치료 없음).</summary>
        public static bool Treat(GameState state, BalanceConfig balance, string id, StateDelta delta)
        {
            var cost = MedicineCost(state, balance, id);
            if (cost <= 0 || state.Base.GetResource(ResourceType.Medicine) < cost)
            {
                return false;
            }

            EffectApplier.ChangeResource(state, ResourceType.Medicine, -cost, delta);
            state.Records.MedicineOnIllness += cost;
            Clear(state, balance, id, immune: true);
            return true;
        }

        // ── 윤 선생님 (6.3절) ──

        /// <summary>선생님이 앓는 동안 지도 보정에서 더 치는 병세 단계.</summary>
        public static int MentorStageBonus(GameState state, BalanceConfig balance) =>
            IsIll(state, GiveRules.TeacherId) ? Math.Max(0, balance.IllTeacherMentorStages) : 0;

        /// <summary>재감염된 선생님이 앓는 병이 병세에 더하는 주간 값 (독감 +2).</summary>
        public static int TeacherInfectionBonus(GameState state, BalanceConfig balance) =>
            Current(state, balance, GiveRules.TeacherId)?.TeacherInfectionWeekly ?? 0;

        // ── 주 결산 ──

        /// <summary>오래 앓는데 그 주에 약을 못 받은 사람 (창고에 약이 있을 때): 호감이 준다 (기획 C.5와 같은 꼴).</summary>
        public static void ApplyWeekly(GameState state, IDefinitionDatabase db, StateDelta delta)
        {
            var balance = db.Balance;
            if (balance.IllUntreatedAffinity <= 0 || state.Base.GetResource(ResourceType.Medicine) <= 0)
            {
                return;
            }

            foreach (var id in People(state, balance))
            {
                if (Untreated(state, balance, id))
                {
                    BondDecayRules.Drop(state, id, -balance.IllUntreatedAffinity, balance, delta);
                }
            }
        }

        /// <summary>IllUntreatedDays보다 오래 앓는데 이번 주에 의약품을 받지 않았다.</summary>
        public static bool Untreated(GameState state, BalanceConfig balance, string id) =>
            IsIll(state, id) && Peek(state, id).DaysIll > balance.IllUntreatedDays
                             && !(GiveRules.Log(state, id).TryGetValue("kind:" + GiveKind.Medicine, out var week) && week == state.Calendar.Week);

        // ── 난수 ──

        /// <summary>(판 시드, 주, 요일, 사람, 쓰임)마다 따로 뽑는 난수.</summary>
        private static SeededRandom Seeded(GameState state, string id, int purpose)
        {
            unchecked
            {
                var hash = (int)2166136261;
                foreach (var c in id ?? "")
                {
                    hash = (hash ^ c) * 16777619;
                }

                var seed = (state.Rng?.Seed ?? 0) ^ SeedSalt ^ (state.Calendar.Week * 7919) ^ (state.Calendar.Day * 15485863) ^ (purpose * 104729) ^ hash;
                return new SeededRandom(SeededRandom.CreateState(seed));
            }
        }
    }

    /// <summary>한 사람의 아침 병 소식 (SlotOutcome.PeopleIllness).</summary>
    public sealed class PersonIllnessMorning
    {
        public string Id = "";
        public IllnessMorning Report = new IllnessMorning();
    }
}
