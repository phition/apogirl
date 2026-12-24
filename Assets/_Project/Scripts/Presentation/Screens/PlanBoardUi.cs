using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using ApoGirl.Presentation.Text;
using ApoGirl.Systems.Session;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>계획 보드 문구 (Docs/PLAN_BOARD_REVIEW.md): 재료와 가진 양, 못 놓는 까닭, 바닥나는 날, 살필 것 꼬리표.</summary>
    internal static class PlanText
    {
        /// <summary>자원 이름만 (괄호 설명은 뺀다: 빗물(정수 필요) → 빗물).</summary>
        public static string Resource(ResourceType resource)
        {
            var name = UiText.Resource(resource);
            var paren = name.IndexOf('(');
            return paren > 0 ? name.Substring(0, paren) : name;
        }

        public static string Weekday(int day, BalanceConfig balance) => Loc.T("weekday." + CalendarRules.Weekday(day, balance));

        /// <summary>카드 둘째 줄 오른쪽: 모자란 것이 있으면 그것만, 없으면 드는 것 (하나뿐이면 가진 양도).</summary>
        public static string CardCost(ActionDef action, ActionPreview preview, GameSession session, out bool isShort)
        {
            var state = session.State;
            var costs = Costs(action, preview, state);
            var missing = costs.Where(c => c.Have < c.Need).Select(c => Loc.F("palette.short", c.Name, c.Need - c.Have)).ToList();
            isShort = missing.Count > 0;
            if (isShort)
            {
                return string.Join(" · ", missing);
            }

            if (action.IsCraft)
            {
                var block = CraftUi.Block(action, preview, session);
                if (block.Length > 0)
                {
                    isShort = true;
                    return block;
                }
            }

            return costs.Count == 1
                ? Loc.F("palette.have", costs[0].Name, costs[0].Need, costs[0].Have)
                : string.Join(" · ", costs.Select(c => c.Name + " " + c.Need));
        }

        /// <summary>설명 칸: 드는 것마다 가진 양까지 (없으면 "").</summary>
        public static string CostLine(ActionDef action, ActionPreview preview, GameState state)
        {
            var costs = Costs(action, preview, state);
            return costs.Count == 0 ? "" : Loc.F("plan.costs", string.Join(" · ", costs.Select(c => Loc.F("palette.have", c.Name, c.Need, c.Have))));
        }

        private static List<(string Name, int Need, int Have)> Costs(ActionDef action, ActionPreview preview, GameState state)
        {
            var list = preview.Costs.Where(c => c.Amount > 0).Select(c => (Resource(c.Resource), c.Amount, state.Base.GetResource(c.Resource))).ToList();
            if (action.IsCraft)
            {
                list.AddRange(action.Craft.ItemCosts.Select(c => (Loc.Item(c.ItemId), Math.Max(1, c.Count), LoadoutRules.CountInStorage(state, c.ItemId))));
            }

            return list;
        }

        /// <summary>앞 칸이 쓰고 난 뒤 모자라는 것 (모자라지 않으면 "").</summary>
        public static string Short(SlotSupply supply)
        {
            if (supply == null || !supply.IsShort)
            {
                return "";
            }

            var name = string.IsNullOrEmpty(supply.ShortItemId) ? Resource(supply.ShortResource) : Loc.Item(supply.ShortItemId);
            var text = Loc.F("palette.short", name, supply.ShortAmount);
            return supply.MayFind ? Loc.F("plan.short_maybe", text) : text;
        }

        /// <summary>탐험이 드는 피로 (낮·밤이 다르면 범위로). 모델이 없으면 "".</summary>
        public static string RunFatigue(GameSession session, string locationId, bool day, bool night)
        {
            if (string.IsNullOrEmpty(locationId) || !session.Definitions.TryGetExpeditionModel(locationId, out var model))
            {
                return "";
            }

            var a = day ? model.Day.Fatigue : model.Night.Fatigue;
            var b = night ? model.Night.Fatigue : model.Day.Fatigue;
            var low = Math.Min(a, b);
            var high = Math.Max(a, b);
            return Loc.F("palette.run_fatigue", low == high ? "+" + low : "+" + low + "~" + high);
        }

        /// <summary>지역에서 얻을 수 있는 물자 (많은 순). Sure = 가면 적어도 하나는 나온다.</summary>
        public static List<(ResourceType Resource, int Max, bool Sure)> Loot(ExpeditionModelDef model, bool day, bool night)
        {
            var ranges = new List<ResourceRange>();
            if (day) ranges.AddRange(model.Day.Resources);
            if (night) ranges.AddRange(model.Night.Resources);
            return ranges.Where(r => r.Max > 0)
                .GroupBy(r => r.Resource)
                .Select(g => (g.Key, g.Max(r => r.Max), g.Any(r => r.Min > 0)))
                .OrderByDescending(r => r.Item2)
                .ToList();
        }

        /// <summary>그 칸에 못 놓는 까닭 (놓을 수 있으면 ""). actionId가 null이면 그 시간대 탐험이 안 열린 지역 카드.</summary>
        public static string Refusal(GameSession session, PlanEditResult result, int slot, string actionId)
        {
            if (actionId == null)
            {
                return Loc.T(CalendarRules.PhaseOf(slot) == DayPhase.Night ? "plan.expedition_night_locked" : "plan.expedition_day_locked");
            }

            switch (result)
            {
                case PlanEditResult.Locked:
                    // 제작이 미리 잠근 칸이면 푸는 법을 알려 준다
                    var craftLocked = session.HasGame && slot < session.State.Plan.Slots.Count && session.State.Plan.Slots[slot].CraftLocked;
                    return Loc.T(craftLocked ? "plan.edit_craft_locked" : "plan.edit_locked");
                case PlanEditResult.CraftNoRoom:
                    return Loc.T("plan.edit_craft_no_room");
                case PlanEditResult.WrongSlot:
                    return Loc.T("plan.edit_wrong_slot");
                case PlanEditResult.WeeklyLimit:
                    return Loc.T("plan.edit_weekly_limit");
                case PlanEditResult.NotUnlocked:
                    return Loc.T("plan.edit_not_unlocked");
                default:
                    return "";
            }
        }

        /// <summary>놓으면 바닥나는 날이 어떻게 바뀌는지 (안 바뀌면 "").</summary>
        public static string ShortDayChange(string resourceKey, SupplyForecast before, SupplyForecast after, BalanceConfig balance)
        {
            if (before.ShortDay == after.ShortDay)
            {
                return "";
            }

            return Loc.F("plan.short_change", Loc.T(resourceKey), ShortDay(before, balance), ShortDay(after, balance));
        }

        private static string ShortDay(SupplyForecast supply, BalanceConfig balance) =>
            supply.ShortDay == 0 ? Loc.T("plan.short_none") : Loc.F("plan.short_day", Weekday(supply.ShortDay, balance));

        public static string Alert(PlanAlert alert, GameState state, BalanceConfig balance)
        {
            var key = "plan.alert." + alert.Id;
            if (alert.Id == PlanAlerts.LowHp)
            {
                return Loc.F(key, state.Player.Vitals.Hp);
            }

            if (!string.IsNullOrEmpty(alert.NpcId))
            {
                return Loc.F(key, Loc.T("npc." + alert.NpcId));
            }

            return alert.Day > 0 ? Loc.F(key, Weekday(alert.Day, balance)) : Loc.T(key);
        }

        /// <summary>꼬리표에 마우스를 올렸을 때 설명 칸에 쓰는 글.</summary>
        public static string AlertDetail(PlanAlert alert, PlanSupply supply, GameState state, BalanceConfig balance)
        {
            var lines = new List<string> { "<b>" + Alert(alert, state, balance) + "</b>" };
            switch (alert.Id)
            {
                case PlanAlerts.LowHp:
                    lines.Add(Loc.T("plan.alert.low_hp.tip"));
                    break;
                case "food_short":
                    lines.Add(Loc.F("plan.alert.supply.tip", Loc.T("res.Food"), supply.Food.Now, supply.Food.Use));
                    if (supply.Food.Garden > 0) lines.Add(Loc.F("plan.alert.garden.tip", supply.Food.Garden));
                    lines.Add(Loc.T("plan.alert.supply.note"));
                    break;
                case "water_short":
                    lines.Add(Loc.F("plan.alert.supply.tip", Loc.T("res.Water"), supply.Water.Now, supply.Water.Use));
                    if (supply.Water.Planned > 0) lines.Add(Loc.F("plan.alert.purify.tip", supply.Water.Planned));
                    lines.Add(Loc.T("plan.alert.supply.note"));
                    break;
                default:
                    lines.Add(string.IsNullOrEmpty(alert.NpcId)
                        ? Loc.T("base.alert." + alert.Id)
                        : Loc.F("base.alert." + alert.Id, Core.Text.KoreanJosa.Attach(Loc.T("npc." + alert.NpcId), "이/가")));
                    lines.Add(Loc.T("plan.alert.now_tip"));
                    break;
            }

            return string.Join("\n", lines);
        }
    }

    /// <summary>계획 보드 제목 옆 "살필 것" 꼬리표: 급한 것부터 몇 개, 나머지는 +n (누르면 다 펼친다).</summary>
    internal sealed class PlanAlertsView
    {
        private readonly GameSession _session;
        private readonly VisualElement _host;
        private bool _expanded;

        public PlanAlertsView(VisualElement root, GameSession session)
        {
            _session = session;
            _host = root.Q("board-alerts");
        }

        /// <summary>마우스를 올린 꼬리표의 설명 (나가면 null).</summary>
        public Action<string> Hovered { get; set; }

        /// <summary>꼬리표를 눌렀다 (식량·물이면 식단 화면, 그 밖에는 "지금" 탭).</summary>
        public Action<PlanAlert> Clicked { get; set; }

        public List<PlanAlert> Alerts { get; private set; } = new List<PlanAlert>();

        public PlanSupply Supply { get; private set; }

        /// <summary>안전 칸이 아직 안 보이면 습격 예상은 쓰지 않는다 (거점 상황판과 같게).</summary>
        public static RaidForecast VisibleRaid(GameSession session) =>
            Disclosure.Has(session.State, "UI_DEFENSE") ? BaseForecast.Raid(session.State, session.Definitions) : null;

        public void Refresh()
        {
            _host.Clear();
            Alerts = new List<PlanAlert>();
            Supply = null;
            if (!_session.IsPlanning || _session.IsConfinedWeek)
            {
                return;
            }

            var state = _session.State;
            var db = _session.Definitions;
            var power = BaseForecast.Power(state, db.Balance);
            Supply = _session.Supply();
            Alerts = PlanAlerts.Collect(state, db, VisibleRaid(_session), Supply.Food, Supply.Water, power.Restored || power.Capacity > 0);
            var shown = _expanded ? Alerts.Count : Math.Min(Alerts.Count, db.Balance.PlanAlertMax);
            foreach (var alert in Alerts.Take(shown))
            {
                var chip = new Button(() => Clicked?.Invoke(alert)) { text = PlanText.Alert(alert, state, db.Balance), name = "alert-" + alert.Id };
                chip.AddToClassList("board-alert");
                chip.EnableInClassList("urgent", alert.Urgent);
                chip.RegisterCallback<PointerEnterEvent>(_ => Hovered?.Invoke(PlanText.AlertDetail(alert, Supply, state, db.Balance)));
                chip.RegisterCallback<PointerLeaveEvent>(_ => Hovered?.Invoke(null));
                _host.Add(chip);
            }

            if (Alerts.Count > db.Balance.PlanAlertMax)
            {
                var more = new Button(() =>
                {
                    _expanded = !_expanded;
                    Refresh();
                }) { text = _expanded ? Loc.T("plan.alert.less") : Loc.F("plan.alert.more", Alerts.Count - shown), name = "alert-more" };
                more.AddToClassList("board-alert");
                more.AddToClassList("more");
                _host.Add(more);
            }
        }
    }
}
