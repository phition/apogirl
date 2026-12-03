using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Simulation.Bots
{
    /// <summary>
    /// 봇의 병 다루기 (질병 P5, Docs/PROPOSAL_ILLNESS.md 8절): 전략의 TreatIllness에 따라
    /// 주 계획 때 ① 약 아끼기(밤 휴식이 주인공 병에 약을 쓰는가) ② 치료 행동 칸 ③ 배분 화면의 약(앓는 동료·선생님)을 정한다.
    /// 사람이 계획 보드·배분 화면에서 주마다 한 번 정하는 것과 같은 때에만 바꾼다 (주 중에는 손대지 않는다).
    /// </summary>
    public static class BotIllness
    {
        public const string Always = "Always";
        public const string SevereOnly = "SevereOnly";
        public const string Never = "Never";

        public static readonly string[] Modes = { Always, SevereOnly, Never };

        public static string ModeOf(BotStrategyDef strategy) =>
            string.IsNullOrEmpty(strategy?.TreatIllness) ? Always : strategy.TreatIllness;

        /// <summary>이 병을 약으로 고치는가 (전략 기준).</summary>
        private static bool Treats(string mode, bool ill, bool severe) =>
            ill && (mode == Always || (mode == SevereOnly && severe));

        /// <summary>계획을 다 짠 뒤: 주인공이 앓고 있으면 1일 낮(부상 치료가 있으면 3일 낮)에 치료 행동을 둔다.</summary>
        public static void Plan(GameState state, IDefinitionDatabase db, BotConfigDef config, BotStrategyDef strategy, IRandomService random)
        {
            var mode = ModeOf(strategy);
            var actionId = db.Balance.TreatIllnessActionId;
            if (!Treats(mode, IllnessRules.IsIll(state), IllnessRules.IsSevere(state)) || string.IsNullOrEmpty(actionId))
            {
                return;
            }

            var slots = state.Plan.Slots;
            if (slots.Any(s => s.ActionId == actionId))
            {
                return;
            }

            foreach (var key in new[] { "D1", "D3" })
            {
                var index = BotPlanner.SlotIndex(key);
                // 부상 치료(CommonRules가 1일 낮에 둔다) 같은 다른 치료 칸은 비우지 않는다
                if (index < 0 || index >= slots.Count || slots[index].Locked || slots[index].CraftLocked
                    || (slots[index].ActionId ?? "").StartsWith("ACT_TREAT_", StringComparison.Ordinal))
                {
                    continue;
                }

                if (db.TryGetAction(slots[index].ActionId ?? "", out var current) && current.IsCraft)
                {
                    continue;   // 제작 착수 칸은 뒤 칸이 묶여 있어 비우지 않는다
                }

                var id = BotPlanner.Resolve(state, db, config, actionId, index, random);
                if (id != null)
                {
                    slots[index].ActionId = id;
                }

                return;
            }
        }

        /// <summary>배분 화면 (주 시작): 약 아끼기를 정하고, 앓는 사람에게 병값만큼 약을 준다 (심한 사람, 오래 앓은 사람부터). 준 약 개수.</summary>
        public static int Care(GameState state, IDefinitionDatabase db, BotStrategyDef strategy)
        {
            var mode = ModeOf(strategy);
            var balance = db.Balance;
            state.SaveMedicine = !Treats(mode, true, IllnessRules.IsSevere(state));
            if (mode == Never)
            {
                return 0;
            }

            var given = 0;
            var sick = CompanionIllnessRules.People(state, balance)
                .Where(id => Treats(mode, CompanionIllnessRules.IsIll(state, id), CompanionIllnessRules.IsSevere(state, id)))
                .OrderByDescending(id => CompanionIllnessRules.IsSevere(state, id))
                .ThenByDescending(id => CompanionIllnessRules.Of(state, id)?.DaysIll ?? 0)
                .ThenBy(id => id, StringComparer.Ordinal)
                .ToList();
            foreach (var id in sick)
            {
                var before = state.Base.GetResource(ResourceType.Medicine);
                if (GiveRules.Give(state, balance, id, GiveKind.Medicine, GiveRules.MedicineForIllness, new StateDelta(), out _))
                {
                    given += before - state.Base.GetResource(ResourceType.Medicine);
                }
            }

            return given;
        }

        /// <summary>아침 칸의 병 결과를 센다 (WeekRunner.SlotResolved).</summary>
        public static void Track(BotIllnessStats stats, SlotOutcome outcome, GameState state, BalanceConfig balance)
        {
            if (outcome == null)
            {
                return;
            }

            var me = outcome.Illness;
            if (me != null)
            {
                if (!string.IsNullOrEmpty(me.Onset))
                {
                    stats.Add(stats.PlayerOnsets, me.Onset);
                }

                if (!string.IsNullOrEmpty(me.Avoided))
                {
                    stats.OmensAvoided++;
                }

                if (me.Worsened)
                {
                    stats.Add(stats.PlayerWorsened, IllnessRules.IsIll(state) ? state.Player.Illness.Id : me.Ongoing);
                }

                // 오늘 앓은 날: 오늘 걸렸거나 앓는 중이었고 아직 낫지 않았다
                var today = !string.IsNullOrEmpty(me.Onset) ? me.Onset : string.IsNullOrEmpty(me.Recovered) ? me.Ongoing : "";
                if (!string.IsNullOrEmpty(today))
                {
                    stats.Add(stats.PlayerDays, today);
                    if (IllnessRules.IsSevere(state))
                    {
                        stats.SevereDays++;
                    }

                    if (InjuryRules.IsInjured(state, balance))
                    {
                        stats.OverlapDays++;
                    }
                }
            }

            foreach (var person in outcome.PeopleIllness)
            {
                var report = person.Report;
                if (!string.IsNullOrEmpty(report.Onset))
                {
                    stats.Add(stats.CompanionOnsets, report.Onset);
                }

                var today = !string.IsNullOrEmpty(report.Onset) ? report.Onset : string.IsNullOrEmpty(report.Recovered) ? report.Ongoing : "";
                if (!string.IsNullOrEmpty(today))
                {
                    stats.Add(stats.CompanionDays, today);
                }
            }
        }
    }

    /// <summary>한 판의 병 기록 (봇 보고서 "질병" 절).</summary>
    public sealed class BotIllnessStats
    {
        /// <summary>병 ID → 주인공이 걸린 횟수·앓은 날·심해진 횟수.</summary>
        public readonly Dictionary<string, int> PlayerOnsets = new Dictionary<string, int>();
        public readonly Dictionary<string, int> PlayerDays = new Dictionary<string, int>();
        public readonly Dictionary<string, int> PlayerWorsened = new Dictionary<string, int>();

        /// <summary>병 ID → 동료·선생님이 걸린 횟수(사람마다)·앓은 날(사람 × 날).</summary>
        public readonly Dictionary<string, int> CompanionOnsets = new Dictionary<string, int>();
        public readonly Dictionary<string, int> CompanionDays = new Dictionary<string, int>();

        /// <summary>주인공이 심하게 앓은 날, 부상과 겹친 날, 조짐을 쉬어서 피한 횟수.</summary>
        public int SevereDays;
        public int OverlapDays;
        public int OmensAvoided;

        /// <summary>병에 쓴 약 (1년의 기록 MedicineOnIllness — 밤 휴식·치료 행동·배분 모두), 그중 봇이 배분 화면에서 동료에게 준 약.</summary>
        public int Medicine;
        public int MedicineGiven;

        public void Add(Dictionary<string, int> map, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return;
            }

            map.TryGetValue(id, out var n);
            map[id] = n + 1;
        }

        public static int Get(Dictionary<string, int> map, string id) => map.TryGetValue(id, out var n) ? n : 0;
    }
}
