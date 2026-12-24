using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation.Bots;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Planning
{
    /// <summary>
    /// 카드 목록 맨 앞 "지금" 탭 (Docs/PLAN_BOARD_REVIEW.md P2): 살필 것에 도움이 되는 행동과 지난주에 한 행동.
    /// 지금 할 수 있는 것(열린 것)만, 난수 없이 고른다.
    /// </summary>
    public sealed class PlanNow
    {
        /// <summary>살필 것에 도움이 되는 행동 (급한 것부터, 최대 PlanNowMax).</summary>
        public readonly List<string> Suggested = new List<string>();

        /// <summary>지난주 계획에 있던 행동 (넣은 차례대로, 위와 겹치지 않게, 최대 PlanNowMax).</summary>
        public readonly List<string> Recent = new List<string>();

        public bool IsEmpty => Suggested.Count == 0 && Recent.Count == 0;

        /// <param name="raid">null이면 습격 관련 조언은 뺀다 (안전 칸이 아직 안 보일 때).</param>
        public static PlanNow Collect(GameState state, IDefinitionDatabase db, RaidForecast raid, SupplyForecast food, SupplyForecast water)
        {
            var balance = db.Balance;
            var result = new PlanNow();
            var weak = PlanAlerts.IsWeak(state, balance);
            if (weak)
            {
                Add(state, db, result.Suggested, balance.DayRestActionId, balance.PlanNowMax);
                Add(state, db, result.Suggested, balance.NightRestActionId, balance.PlanNowMax);
            }

            // 모자란 식량·물은 구하러 가는 것이 먼저다 (몸이 약하면 거점에서 할 수 있는 일부터)
            var runs = new List<string>();
            if (food != null && food.ShortDay > 0)
            {
                runs.AddRange(RunsFor(state, db, ResourceType.Food));
            }

            if (water != null && water.ShortDay > 0)
            {
                runs.AddRange(RunsFor(state, db, ResourceType.Water));
            }

            var advice = BaseAdvice.Pick(state, db, raid, food, water, int.MaxValue).Select(a => a.ActionId);
            foreach (var id in weak ? advice.Concat(runs) : runs.Concat(advice))
            {
                Add(state, db, result.Suggested, id, balance.PlanNowMax);
            }

            if (state.LastWeekPlan != null)
            {
                foreach (var slot in state.LastWeekPlan.Slots)
                {
                    if (!Has(db, result.Suggested, slot.ActionId))
                    {
                        Add(state, db, result.Recent, slot.ActionId, balance.PlanNowMax);
                    }
                }
            }

            return result;
        }

        /// <summary>그 자원이 많이 나오는 지역 탐험 (열려 있고 아직 뒤질 것이 남은 곳, 최대 PlanNowRuns).</summary>
        private static IEnumerable<string> RunsFor(GameState state, IDefinitionDatabase db, ResourceType resource)
        {
            return db.Actions
                .Where(a => a.IsExpedition && !string.IsNullOrEmpty(a.LocationId) && PlanEditing.IsUnlocked(state, db, a) && !BotPlanner.Exhausted(state, db, a))
                .Select(a => (Action: a, Amount: Yield(db, a, resource)))
                .Where(x => x.Amount > 0)
                .OrderByDescending(x => x.Amount)
                .ThenBy(x => x.Action.Id, StringComparer.Ordinal)
                .GroupBy(x => x.Action.LocationId)
                .Take(db.Balance.PlanNowRuns)
                .Select(g => g.OrderBy(x => x.Action.ExpeditionTime == ExpeditionTime.Day ? 0 : 1).First().Action.Id)
                .ToList();
        }

        private static int Yield(IDefinitionDatabase db, ActionDef action, ResourceType resource)
        {
            if (!db.TryGetExpeditionModel(action.LocationId, out var model))
            {
                return 0;
            }

            var side = action.ExpeditionTime == ExpeditionTime.Night ? model.Night : model.Day;
            return side.Resources.Where(r => r.Resource == resource).Sum(r => r.Min + r.Max);
        }

        private static void Add(GameState state, IDefinitionDatabase db, List<string> list, string id, int max)
        {
            if (list.Count >= max || string.IsNullOrEmpty(id) || Has(db, list, id) || !db.TryGetAction(id, out var action)
                || CraftRules.IsContinue(action, db.Balance) || !PlanEditing.IsUnlocked(state, db, action))
            {
                return;
            }

            list.Add(id);
        }

        /// <summary>이미 있는가. 지역 탐험은 낮·밤이 카드 한 장이라 지역으로 견준다.</summary>
        private static bool Has(IDefinitionDatabase db, List<string> list, string id)
        {
            if (string.IsNullOrEmpty(id) || list.Contains(id))
            {
                return true;
            }

            return db.TryGetAction(id, out var action) && action.IsExpedition && !string.IsNullOrEmpty(action.LocationId)
                   && list.Any(other => db.TryGetAction(other, out var o) && o.IsExpedition && o.LocationId == action.LocationId);
        }
    }
}
