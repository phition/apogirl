using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Planning
{
    /// <summary>칸 하나가 쓰는 자원과, 앞 칸들이 쓰고 난 뒤 모자라는 것 (없으면 ShortAmount 0).</summary>
    public sealed class SlotSupply
    {
        public readonly List<ResourceAmount> Costs = new List<ResourceAmount>();
        public ResourceType ShortResource;
        public int ShortAmount;

        /// <summary>제작에 드는 물건이 모자라면 그 물건 (자원이면 "").</summary>
        public string ShortItemId = "";

        /// <summary>앞 칸에 탐험이 있어 거기서 구해 올 수도 있다 (탐험에서 얻을 양은 세지 않는다).</summary>
        public bool MayFind;

        /// <summary>정수: 쓸 빗물과 얻을 물(기대값).</summary>
        public int RawUsed;
        public int WaterMade;

        public bool IsShort => ShortAmount > 0;
    }

    /// <summary>계획까지 센 이번 주 식량·물과 칸마다 드는 자원.</summary>
    public sealed class PlanSupply
    {
        public SupplyForecast Food;
        public SupplyForecast Water;
        public readonly SlotSupply[] Slots = new SlotSupply[WeekPlan.SlotCount];
    }

    /// <summary>
    /// 계획 보드의 자원 예상 (Docs/PLAN_BOARD_REVIEW.md P0·P1): 앞 칸부터 차례로 재료를 빼고, 계획에 넣은 정수로 생길 물을 더해
    /// 식량·물이 바닥나는 날을 다시 센다. 끼니·정수기·텃밭은 거점 상황판(BaseForecast)과 같은 셈이다.
    /// 탐험에서 얻을 것과 요리 수업이 쓰는 재료(성공해야 1~2)는 세지 않는다. 상태도 난수도 바꾸지 않는다.
    /// </summary>
    public static class PlanSupplyForecast
    {
        /// <param name="actionIds">미리 볼 계획 (null이면 지금 계획).</param>
        public static PlanSupply Project(GameState state, IDefinitionDatabase db, IList<string> actionIds = null)
        {
            var balance = db.Balance;
            var ids = actionIds ?? PlanEditing.Snapshot(state);
            var flow = WeekForecast.Project(state, db, ids);
            var result = new PlanSupply();
            for (var i = 0; i < result.Slots.Length; i++)
            {
                result.Slots[i] = new SlotSupply();
            }

            var other = new Dictionary<ResourceType, int>();
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                other[resource] = state.Base.GetResource(resource);
            }

            // 겨울 난방 연료는 주의 첫 칸에 먼저 나간다 (HeatingRules.ApplyWeekStart)
            if (state.Base.HeatedWeek != state.Calendar.Week)
            {
                other[ResourceType.Fuel] -= HeatingRules.Fuel(HeatingRules.Current(state, balance) ?? HeatingLevel.None, balance);
            }

            var items = new Dictionary<string, int>();
            var expeditionBefore = false;
            void RunSlot(int index, SupplyStock stock)
            {
                var id = index < ids.Count ? ids[index] : "";
                if (string.IsNullOrEmpty(id) || !db.TryGetAction(id, out var action))
                {
                    return;
                }

                var slot = result.Slots[index];
                slot.MayFind = expeditionBefore;
                if (action.IsExpedition)
                {
                    expeditionBefore = true;
                    return;
                }

                if (CraftRules.IsContinue(action, balance))
                {
                    return;
                }

                foreach (var cost in action.ResourceCosts)
                {
                    var amount = SpecialRules.Cost(state, balance, cost);
                    if (amount <= 0)
                    {
                        continue;
                    }

                    slot.Costs.Add(new ResourceAmount(cost.Resource, amount));
                    var missing = amount - Have(cost.Resource, stock, other);
                    if (missing > 0 && !slot.IsShort)
                    {
                        slot.ShortResource = cost.Resource;
                        slot.ShortAmount = missing;
                    }
                }

                if (action.IsCraft)
                {
                    foreach (var cost in action.Craft.ItemCosts)
                    {
                        var missing = Math.Max(1, cost.Count) - Items(state, items, cost.ItemId);
                        if (missing > 0 && !slot.IsShort)
                        {
                            slot.ShortItemId = cost.ItemId;
                            slot.ShortAmount = missing;
                        }
                    }
                }

                var purify = action.OnSuccess?.PurifyWater ?? 0;
                if (purify > 0 && stock.Raw <= 0 && !slot.IsShort)
                {
                    slot.ShortResource = ResourceType.RawWater;
                    slot.ShortAmount = 1;
                }

                if (slot.IsShort)
                {
                    return;   // 못 하는 칸은 재료를 쓰지 않는다 (ActionResolver)
                }

                foreach (var cost in slot.Costs)
                {
                    Spend(cost.Resource, cost.Amount, stock, other);
                }

                if (action.IsCraft)
                {
                    foreach (var cost in action.Craft.ItemCosts)
                    {
                        items[cost.ItemId] = Items(state, items, cost.ItemId) - Math.Max(1, cost.Count);
                    }

                    if (!string.IsNullOrEmpty(action.Craft.Product))
                    {
                        items[action.Craft.Product] = Items(state, items, action.Craft.Product) + Math.Max(1, action.Craft.Count);
                    }
                }

                if (purify > 0)
                {
                    var boil = PurifyRules.IsPurify(action, balance) && state.Flags.Contains(PurifyRules.FlagBoilStation)
                                                                    && other[ResourceType.Fuel] >= balance.BoilStationFuel;
                    if (boil)
                    {
                        other[ResourceType.Fuel] -= balance.BoilStationFuel;
                    }

                    var chance = flow.Slots[index].Chance >= 0f ? flow.Slots[index].Chance : 1f;
                    PurifyRules.Expect(state, balance, action, stock.Raw, boil, chance, flow.Slots[index].GreatChance, out slot.RawUsed, out slot.WaterMade);
                    stock.Raw -= slot.RawUsed;
                    stock.Water += slot.WaterMade;
                }
            }

            var supplies = BaseForecast.Supplies(state, db, (day, stock) =>
            {
                RunSlot(CalendarRules.SlotIndex(day, DayPhase.Day), stock);
                RunSlot(CalendarRules.SlotIndex(day, DayPhase.Night), stock);
            });
            result.Food = supplies.Food;
            result.Water = supplies.Water;
            result.Water.Planned = result.Slots.Sum(s => s.WaterMade);
            return result;
        }

        private static int Have(ResourceType resource, SupplyStock stock, Dictionary<ResourceType, int> other)
        {
            switch (resource)
            {
                case ResourceType.Food: return stock.Food;
                case ResourceType.Water: return stock.Water;
                case ResourceType.RawWater: return stock.Raw;
                default: return Math.Max(0, other[resource]);
            }
        }

        private static void Spend(ResourceType resource, int amount, SupplyStock stock, Dictionary<ResourceType, int> other)
        {
            switch (resource)
            {
                case ResourceType.Food: stock.Food -= amount; break;
                case ResourceType.Water: stock.Water -= amount; break;
                case ResourceType.RawWater: stock.Raw -= amount; break;
                default: other[resource] -= amount; break;
            }
        }

        private static int Items(GameState state, Dictionary<string, int> items, string itemId) =>
            items.TryGetValue(itemId, out var count) ? count : LoadoutRules.CountInStorage(state, itemId);
    }

    /// <summary>계획 보드 머리의 "살필 것" 하나.</summary>
    public sealed class PlanAlert
    {
        /// <summary>BaseForecast.Alerts의 키, 또는 "low_hp".</summary>
        public string Id = "";

        /// <summary>사람이 있는 알림(ill_npc)의 NPC ID.</summary>
        public string NpcId = "";

        /// <summary>바닥나는 날 (food_short·water_short, 1~7).</summary>
        public int Day;

        /// <summary>당장 이번 주 계획에 넣어야 할 만큼 급하다 (빨갛게).</summary>
        public bool Urgent => PlanAlerts.Rank(Id) <= 2;
    }

    /// <summary>이번 주 계획을 짤 때 살필 것: 거점 상황판 알림 + 낮은 체력 (Docs/PLAN_BOARD_REVIEW.md P1).</summary>
    public static class PlanAlerts
    {
        public const string LowHp = "low_hp";

        public static bool IsWeak(GameState state, BalanceConfig balance) => state.Player.Vitals.Hp < balance.PlanLowHp;

        /// <param name="raid">null이면 습격은 알리지 않는다 (안전 칸이 아직 안 보일 때).</param>
        /// <param name="showPower">전력 칸이 보이는가 (아니면 발전기 고장을 알리지 않는다).</param>
        public static List<PlanAlert> Collect(GameState state, IDefinitionDatabase db, RaidForecast raid, SupplyForecast food, SupplyForecast water, bool showPower)
        {
            var list = new List<PlanAlert>();
            if (IsWeak(state, db.Balance))
            {
                list.Add(new PlanAlert { Id = LowHp });
            }

            foreach (var key in BaseForecast.Alerts(state, db, raid, food, water))
            {
                if (key == "generator" && !showPower)
                {
                    continue;
                }

                var dot = key.IndexOf('.');
                list.Add(new PlanAlert
                {
                    Id = dot < 0 ? key : key.Substring(0, dot),
                    NpcId = dot < 0 ? "" : key.Substring(dot + 1),
                    Day = key == "food_short" ? food.ShortDay : key == "water_short" ? water.ShortDay : 0,
                });
            }

            return list.Select((alert, index) => (alert, index))
                .OrderBy(x => Rank(x.alert.Id))
                .ThenBy(x => x.alert.Day)
                .ThenBy(x => x.index)
                .Select(x => x.alert)
                .ToList();
        }

        /// <summary>급한 차례: 몸 → 바닥나는 것 → 심한 병 → 다침·병 → 습격 → 고장.</summary>
        public static int Rank(string id)
        {
            switch (id)
            {
                case LowHp: return 0;
                case "food_short":
                case "water_short": return 1;
                case "injured": return 3;
                case "raid_high": return 5;
                case "breached": return 6;
                case "generator": return 7;
                case "purifier": return 8;
            }

            if (id.StartsWith("ill_severe", StringComparison.Ordinal) || id == "ill_npc_severe")
            {
                return 2;
            }

            return id.StartsWith("ill", StringComparison.Ordinal) ? 4 : 9;
        }
    }
}
