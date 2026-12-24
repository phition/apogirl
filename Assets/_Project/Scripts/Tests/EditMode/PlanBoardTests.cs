using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using ApoGirl.Systems.Content;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>계획 보드 개선 (Docs/PLAN_BOARD_REVIEW.md): 앞 칸부터 빼는 재료 검사, 계획의 정수까지 센 식량·물, 살필 것, "지금" 탭.</summary>
    public sealed class PlanBoardTests
    {
        private const string Barricade = "ACT_SURV_BARRICADE";   // 자재 2
        private const string DayRun = "ACT_EXP_DAY_SCHOOL";

        private InMemoryDefinitionDatabase _db;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            var content = ContentJson.LoadFolder(ContentPipelineTests.ProjectPath(ContentJson.ContentFolder));
            _db = new InMemoryDefinitionDatabase(
                new BalanceConfig(), content.Actions, content.ExpeditionModels, content.Items, content.LootTables,
                null, content.Enemies, content.Events, content.Npcs,
                new DefinitionExtras { Traits = content.Traits, Facilities = content.Facilities, Lines = content.Lines, Roles = content.Roles, Advice = content.Advice });
            _state = TestContent.NewGame(_db);
            _state.Calendar.Week = 8;
            _state.Flags.Add("LOC_SCHOOL_DAY");
        }

        private void Plan(int slot, string id) => _state.Plan.Slots[slot].ActionId = id;

        private PlanWarning[] Shortages() => PlanValidator.Validate(_state, _db).Where(w => w.Type == PlanWarningType.NotEnoughResources).ToArray();

        [Test]
        public void Materials_AreSpentSlotBySlot_AndTheFirstShortSlotIsWarned()
        {
            _state.Base.SetResource(ResourceType.Materials, 3);
            Plan(0, Barricade);
            Assert.IsEmpty(Shortages(), "하나는 할 수 있다");

            Plan(4, Barricade);
            var short1 = Shortages().Single();
            Assert.AreEqual(4, short1.SlotIndex);
            Assert.AreEqual(ResourceType.Materials, short1.Supply.ShortResource);
            Assert.AreEqual(1, short1.Supply.ShortAmount);
            Assert.IsFalse(short1.Supply.MayFind);
            Assert.AreEqual(3, _state.Base.GetResource(ResourceType.Materials), "읽기만 한다");
        }

        [Test]
        public void ShortageAfterARun_SaysItMayBeFound()
        {
            _state.Base.SetResource(ResourceType.Materials, 0);
            Plan(0, DayRun);
            Plan(4, Barricade);
            Assert.IsTrue(Shortages().Single().Supply.MayFind);
        }

        [Test]
        public void Purify_WithoutRainwater_IsWarned()
        {
            _state.Base.SetResource(ResourceType.RawWater, 0);
            Plan(2, _db.Balance.PurifyActionId);
            Assert.AreEqual(ResourceType.RawWater, Shortages().Single().Supply.ShortResource);
        }

        [Test]
        public void EmptyPlan_ForecastsLikeTheBaseBoard()
        {
            var supply = PlanSupplyForecast.Project(_state, _db);
            var food = BaseForecast.Food(_state, _db);
            var water = BaseForecast.Water(_state, _db);
            Assert.AreEqual((food.ShortDay, food.End, food.Use), (supply.Food.ShortDay, supply.Food.End, supply.Food.Use));
            Assert.AreEqual((water.ShortDay, water.End, water.RawEnd), (supply.Water.ShortDay, supply.Water.End, supply.Water.RawEnd));
            Assert.AreEqual(0, supply.Water.Planned);
        }

        [Test]
        public void PlannedPurify_PushesBackTheDayWaterRunsOut()
        {
            var perDay = UpkeepRules.DailyWaterNeed(_state, _db.Balance);
            _state.Base.SetResource(ResourceType.Water, perDay * 3);
            _state.Base.SetResource(ResourceType.RawWater, 12);
            Assert.AreEqual(4, PlanSupplyForecast.Project(_state, _db).Water.ShortDay);

            Plan(0, _db.Balance.PurifyActionId);
            var after = PlanSupplyForecast.Project(_state, _db);
            Assert.Greater(after.Water.Planned, 0);
            Assert.AreEqual(12, after.Slots[0].RawUsed);
            var expected = 4 + after.Water.Planned / perDay;
            Assert.AreEqual(expected > 7 ? 0 : expected, after.Water.ShortDay);

            // 바닥난 다음에 정수하면 그날은 그대로 모자라다
            Plan(0, "");
            Plan(CalendarRules.SlotIndex(5, DayPhase.Day), _db.Balance.PurifyActionId);
            Assert.AreEqual(4, PlanSupplyForecast.Project(_state, _db).Water.ShortDay);
        }

        [Test]
        public void ManyExpeditions_AndDayPlusNight_AreToldApart()
        {
            Plan(0, DayRun);
            Plan(4, DayRun);
            Plan(8, DayRun);
            Assert.IsTrue(PlanValidator.Validate(_state, _db).Single(w => w.Type == PlanWarningType.HighIntensityWeek).ManyExpeditions);

            Plan(4, "");
            Plan(8, "");
            Plan(5, "ACT_EXP_NIGHT_SCHOOL");
            Assert.IsFalse(PlanValidator.Validate(_state, _db).Single(w => w.Type == PlanWarningType.HighIntensityWeek).ManyExpeditions);
        }

        [Test]
        public void Alerts_PutTheBodyAndSuppliesFirst()
        {
            _state.Player.Vitals.Hp = _db.Balance.PlanLowHp - 1;
            _state.Base.SetResource(ResourceType.Food, 0);
            _state.Base.SetResource(ResourceType.Water, 0);
            _state.Base.PowerRestored = true;
            _state.Flags.Add(PowerRules.FlagBroken);
            var supply = PlanSupplyForecast.Project(_state, _db);
            var ids = PlanAlerts.Collect(_state, _db, null, supply.Food, supply.Water, true).Select(a => a.Id).ToList();
            Assert.AreEqual(new[] { PlanAlerts.LowHp, "food_short", "water_short", "generator" }, ids.Take(4).ToArray());
            Assert.IsFalse(PlanAlerts.Collect(_state, _db, null, supply.Food, supply.Water, false).Any(a => a.Id == "generator"), "전력 칸이 안 보이면 알리지 않는다");
        }

        [Test]
        public void NowTab_OffersOpenActions_WithoutRepeats()
        {
            _state.Player.Vitals.Hp = _db.Balance.PlanLowHp - 1;
            _state.Base.SetResource(ResourceType.Food, 0);
            _state.LastWeekPlan = new WeekPlan();
            _state.LastWeekPlan.Slots[0].ActionId = "ACT_EDU_HUMANITIES";
            _state.LastWeekPlan.Slots[1].ActionId = _db.Balance.NightRestActionId;
            _state.LastWeekPlan.Slots[2].ActionId = "ACT_EDU_HUMANITIES";
            _state.LastWeekPlan.Slots[4].ActionId = "ACT_STORAGE_WAIT";

            var supply = PlanSupplyForecast.Project(_state, _db);
            var now = PlanNow.Collect(_state, _db, null, supply.Food, supply.Water);
            Assert.AreEqual(_db.Balance.DayRestActionId, now.Suggested[0], "몸이 약하면 쉬는 것부터");
            Assert.IsTrue(now.Suggested.Contains(DayRun), "식량이 모자라면 구할 수 있는 곳: " + string.Join(",", now.Suggested));
            Assert.AreEqual(new[] { "ACT_EDU_HUMANITIES" }, now.Recent.ToArray(), "겹치는 것·잠긴 것은 뺀다");
            foreach (var id in now.Suggested)
            {
                Assert.IsTrue(PlanEditing.IsUnlocked(_state, _db, _db.GetAction(id)), id);
            }
        }
    }
}
