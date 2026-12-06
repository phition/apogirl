using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>겨울 난방 (사용자 결정 2026-12-06): 주의 첫 칸에 연료, 모자라면 단계 내림·난방 없음, 따뜻하면 겨울 식량 배율 없음, 춥게·쌀쌀하게 스트레스 보정.</summary>
    public sealed class HeatingTests
    {
        private static GameState Winter(InMemoryDefinitionDatabase db, int fuel, HeatingLevel heating, int week = 45)
        {
            var state = TestContent.NewGame(db, 31);
            state.Calendar.Week = week;
            state.Base.Defense = 80;
            state.Base.Threat = 0;
            state.Base.Weather = WeatherType.Clear;
            state.Base.Resources[ResourceType.Fuel] = fuel;
            state.Heating = heating;
            return state;
        }

        [Test]
        public void Affordable_StepsDownToWhatFuelAllows()
        {
            var balance = new BalanceConfig();
            Assert.AreEqual(HeatingLevel.Warm, HeatingRules.Affordable(HeatingLevel.Warm, balance.HeatingWarmFuel, balance));
            Assert.AreEqual(HeatingLevel.Chilly, HeatingRules.Affordable(HeatingLevel.Warm, balance.HeatingChillyFuel, balance));
            Assert.AreEqual(HeatingLevel.Cold, HeatingRules.Affordable(HeatingLevel.Chilly, balance.HeatingColdFuel, balance));
            Assert.AreEqual(HeatingLevel.None, HeatingRules.Affordable(HeatingLevel.Cold, balance.HeatingColdFuel - 1, balance));
            Assert.AreEqual(HeatingLevel.Cold, HeatingRules.Affordable(HeatingLevel.Cold, 99, balance), "고른 것보다 올리지 않는다");
        }

        [Test]
        public void FirstSlot_BurnsChosenFuel_OncePerWeek_OnlyInWinter()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Winter(db, 10, HeatingLevel.Chilly);
            var runner = new WeekRunner(state, db, new SeededRandom(state.Rng), new StubExpeditionRunner());
            runner.PrepareWeek();
            var first = runner.ExecuteNextSlot();
            Assert.AreEqual(HeatingLevel.Chilly, first.Heating);
            Assert.AreEqual(10 - balance.HeatingChillyFuel, state.Base.GetResource(ResourceType.Fuel));
            Assert.AreEqual(HeatingLevel.Chilly, state.Base.Heated);

            var second = runner.ExecuteNextSlot();
            Assert.IsNull(second.Heating, "두 번째 칸은 때지 않는다");
            Assert.AreEqual(10 - balance.HeatingChillyFuel, state.Base.GetResource(ResourceType.Fuel));

            var autumn = Winter(db, 10, HeatingLevel.Warm, week: 30);
            var autumnRunner = new WeekRunner(autumn, db, new SeededRandom(autumn.Rng), new StubExpeditionRunner());
            autumnRunner.PrepareWeek();
            Assert.IsNull(autumnRunner.ExecuteNextSlot().Heating, "겨울이 아니면 난방 없음");
            Assert.AreEqual(10, autumn.Base.GetResource(ResourceType.Fuel));
        }

        [Test]
        public void ShortFuel_StepsDown_AndNoFuelMeansColdStressAndFluWeek()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Winter(db, balance.HeatingChillyFuel, HeatingLevel.Warm);
            Assert.AreEqual(HeatingLevel.Chilly, HeatingRules.ApplyWeekStart(state, balance, new StateDelta()));
            Assert.AreEqual(0, state.Base.GetResource(ResourceType.Fuel));
            Assert.IsFalse(state.Base.LastNoHeat);

            var cold = Winter(db, balance.HeatingColdFuel - 1, HeatingLevel.Cold);
            cold.Player.Vitals.Stress = 20;
            Assert.AreEqual(HeatingLevel.None, HeatingRules.ApplyWeekStart(cold, balance, new StateDelta()));
            Assert.AreEqual(balance.HeatingColdFuel - 1, cold.Base.GetResource(ResourceType.Fuel), "못 때면 연료는 그대로");
            Assert.AreEqual(20 + balance.NoHeatStress, cold.Player.Vitals.Stress);
            Assert.IsTrue(cold.Base.LastNoHeat, "그 주 독감 배율");
            Assert.AreEqual(balance.HeatingColdStress, HeatingRules.StressBonus(cold, balance), 1e-5f, "난방 없음은 춥게와 같은 보정");

            cold.Calendar.Week++;
            cold.Base.Resources[ResourceType.Fuel] = 10;
            HeatingRules.ApplyWeekStart(cold, balance, new StateDelta());
            Assert.IsFalse(cold.Base.LastNoHeat, "다음 주 때면 풀린다");
        }

        [Test]
        public void Warm_DropsWinterFoodMultiplier()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            Assert.Greater(balance.WinterFoodMultiplier, 1f);
            var chilly = Winter(db, 20, HeatingLevel.Chilly);
            var warm = Winter(db, 20, HeatingLevel.Warm);
            var perWeek = UpkeepRules.DietUnits(warm.FoodDiet, balance) * UpkeepRules.Headcount(warm, balance) * CalendarState.DaysPerWeek;
            Assert.AreEqual(perWeek, UpkeepRules.WeeklyNeed(warm, balance, ResourceType.Food, warm.FoodDiet), "따뜻하면 겨울 배율 없음");
            Assert.Greater(UpkeepRules.WeeklyNeed(chilly, balance, ResourceType.Food, chilly.FoodDiet), perWeek);

            // 실제 아침 식사도 같다
            warm.Calendar.Day = 1;
            HeatingRules.ApplyWeekStart(warm, balance, new StateDelta());
            var days = Enumerable.Range(1, CalendarState.DaysPerWeek).Sum(d =>
            {
                warm.Calendar.Day = d;
                return UpkeepRules.DailyFoodNeed(warm, balance);
            });
            Assert.AreEqual(perWeek, days);

            // 연료가 모자라 쌀쌀하게 땐 주는 겨울 배율이 붙는다
            var downgraded = Winter(db, balance.HeatingChillyFuel, HeatingLevel.Warm);
            HeatingRules.ApplyWeekStart(downgraded, balance, new StateDelta());
            Assert.Greater(UpkeepRules.WeeklyNeed(downgraded, balance, ResourceType.Food, downgraded.FoodDiet), perWeek);
        }

        [Test]
        public void ColdAndChilly_AddStressBonus_OnlyInWinter()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var warm = Winter(db, 20, HeatingLevel.Warm);
            var chilly = Winter(db, 20, HeatingLevel.Chilly);
            var cold = Winter(db, 20, HeatingLevel.Cold);
            Assert.AreEqual(0f, HeatingRules.StressBonus(warm, balance));
            Assert.AreEqual(balance.HeatingChillyStress, HeatingRules.StressBonus(chilly, balance), 1e-5f);
            Assert.AreEqual(balance.HeatingColdStress, HeatingRules.StressBonus(cold, balance), 1e-5f);
            Assert.AreEqual(StressRules.Bonus(warm, balance) + balance.HeatingColdStress, StressRules.Bonus(cold, balance), 1e-5f, "행동·탐험 스트레스 보정에 더한다");
            Assert.Greater(StressRules.Hit(cold, balance, 20), StressRules.Hit(warm, balance, 20));

            var autumn = Winter(db, 20, HeatingLevel.Cold, week: 35);
            Assert.AreEqual(0f, HeatingRules.StressBonus(autumn, balance), "겨울이 아니면 보정 없음");
        }

        [Test]
        public void Suggest_KeepsEnoughFuelForTheRestOfWinter()
        {
            var balance = new BalanceConfig();
            var db = TestContent.CreateDatabase();
            var state = Winter(db, 0, HeatingLevel.Chilly, week: 50);   // 남은 겨울 3주
            state.Base.Resources[ResourceType.Fuel] = balance.HeatingWarmFuel * 3;
            Assert.AreEqual(HeatingLevel.Warm, HeatingRules.Suggest(state, balance));
            state.Base.Resources[ResourceType.Fuel] = balance.HeatingWarmFuel * 3 - 1;
            Assert.AreEqual(HeatingLevel.Chilly, HeatingRules.Suggest(state, balance));
            state.Base.Resources[ResourceType.Fuel] = 0;
            Assert.AreEqual(HeatingLevel.Cold, HeatingRules.Suggest(state, balance));
        }

        [Test]
        public void SaveV22_KeepsHeating()
        {
            var db = TestContent.CreateDatabase();
            var state = Winter(db, 10, HeatingLevel.Warm);
            HeatingRules.ApplyWeekStart(state, db.Balance, new StateDelta());
            var serializer = new ApoGirl.Systems.Save.GameStateSerializer();
            var loaded = serializer.Deserialize(serializer.Serialize(state));
            Assert.AreEqual(HeatingLevel.Warm, loaded.Heating);
            Assert.AreEqual(HeatingLevel.Warm, loaded.Base.Heated);
            Assert.AreEqual(45, loaded.Base.HeatedWeek);
            Assert.AreEqual(HeatingLevel.Chilly, new GameState().Heating, "새 판·옛 세이브는 쌀쌀하게");
        }
    }
}
