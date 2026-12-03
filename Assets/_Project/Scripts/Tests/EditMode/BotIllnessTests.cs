using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.Simulation.Bots;
using ApoGirl.Core.State;
using ApoGirl.Systems.Content;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>질병 P5: 봇의 약 쓰기(TreatIllness — 약 아끼기·치료 칸·배분 화면 약)와 보고서 "질병" 절.</summary>
    public sealed class BotIllnessTests
    {
        private const string A = "NPC_DOHYEON";
        private const string B = "NPC_BYSTANDER";

        private static BotConfigDef Config() => BotConfigJson.Load(ContentPipelineTests.ProjectPath(BotConfigJson.DefaultPath));

        private static GameState State(IDefinitionDatabase db, int medicine)
        {
            var state = NewGameFactory.Create(db.Balance, 5);
            state.Calendar.Week = 20;
            state.Difficulty = "";
            state.Flags.Add("LOC_SCHOOL_DAY");
            state.Player.Vitals.Cleanliness = 100;
            state.Base.Resources[ResourceType.Medicine] = medicine;
            state.Events.Records[db.Balance.OpeningEventId] = new EventRecord { Count = 1, LastWeek = 1 };
            state.Npcs[A] = new NpcState { Status = NpcStatus.Joined, Affinity = 30 };
            state.Npcs[B] = new NpcState { Status = NpcStatus.Joined, Affinity = 30 };
            return state;
        }

        private static BotStrategyDef Mixed(BotConfigDef config, string mode)
        {
            var strategy = config.Strategies.First(s => s.Id == "MIXED");
            strategy.TreatIllness = mode;
            return strategy;
        }

        [Test]
        public void ShippedConfig_IsValid_AndDefaultsToAlways()
        {
            var config = Config();
            CollectionAssert.IsEmpty(BotPlanner.Validate(config, M6Act4Tests.ShippedDb()));
            Assert.IsTrue(config.Strategies.All(s => BotIllness.ModeOf(s) == BotIllness.Always));

            config.Strategies[0].TreatIllness = "Sometimes";
            Assert.IsTrue(BotPlanner.Validate(config, M6Act4Tests.ShippedDb()).Any(e => e.Contains("TreatIllness")));
        }

        [Test]
        public void Always_TreatsInD1_GivesMedicine_SevereFirst()
        {
            var db = M6Act4Tests.ShippedDb();
            var balance = db.Balance;
            var config = Config();
            var strategy = Mixed(config, BotIllness.Always);
            var state = State(db, 10);
            IllnessRules.Start(state, balance, "FLU", new StateDelta());
            CompanionIllnessRules.Start(state, balance, A, "FLU");
            CompanionIllnessRules.Start(state, balance, B, "FOOD_POISON", severe: true);

            BotPlanner.Plan(state, db, config, strategy, new SeededRandom(SeededRandom.CreateState(1)));
            BotIllness.Plan(state, db, config, strategy, new SeededRandom(SeededRandom.CreateState(1)));
            Assert.AreEqual(balance.TreatIllnessActionId, state.Plan.Slots[BotPlanner.SlotIndex("D1")].ActionId);

            var given = BotIllness.Care(state, db, strategy);
            Assert.IsFalse(state.SaveMedicine, "밤 휴식이 주인공 병에 약을 쓴다");
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, A));
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, B));
            Assert.AreEqual(10 - state.Base.GetResource(ResourceType.Medicine), given);

            // 약이 한 사람 몫만 있으면 심한 사람부터
            var short1 = State(db, 0);
            CompanionIllnessRules.Start(short1, balance, A, "FLU");
            CompanionIllnessRules.Start(short1, balance, B, "FLU", severe: true);
            short1.Base.Resources[ResourceType.Medicine] = CompanionIllnessRules.MedicineCost(short1, balance, B);
            BotIllness.Care(short1, db, strategy);
            Assert.IsFalse(CompanionIllnessRules.IsIll(short1, B));
            Assert.IsTrue(CompanionIllnessRules.IsIll(short1, A));
        }

        [Test]
        public void SevereOnly_And_Never_SaveMedicine()
        {
            var db = M6Act4Tests.ShippedDb();
            var balance = db.Balance;
            var config = Config();

            var severeOnly = Mixed(config, BotIllness.SevereOnly);
            var state = State(db, 10);
            IllnessRules.Start(state, balance, "FLU", new StateDelta());
            CompanionIllnessRules.Start(state, balance, A, "FLU");
            CompanionIllnessRules.Start(state, balance, B, "FLU", severe: true);
            BotPlanner.Plan(state, db, config, severeOnly, new SeededRandom(SeededRandom.CreateState(1)));
            BotIllness.Plan(state, db, config, severeOnly, new SeededRandom(SeededRandom.CreateState(1)));
            Assert.IsFalse(state.Plan.Slots.Any(s => s.ActionId == balance.TreatIllnessActionId), "가벼우면 치료 칸을 두지 않는다");
            BotIllness.Care(state, db, severeOnly);
            Assert.IsTrue(state.SaveMedicine);
            Assert.IsTrue(CompanionIllnessRules.IsIll(state, A), "가벼운 동료는 그대로");
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, B), "심한 동료는 고친다");

            state.Player.Illness.Stage = IllnessStage.Severe;
            BotIllness.Care(state, db, severeOnly);
            Assert.IsFalse(state.SaveMedicine, "주인공이 심하면 약을 쓴다");

            var never = Mixed(Config(), BotIllness.Never);
            var other = State(db, 10);
            CompanionIllnessRules.Start(other, balance, A, "FLU", severe: true);
            Assert.AreEqual(0, BotIllness.Care(other, db, never));
            Assert.IsTrue(other.SaveMedicine);
            Assert.IsTrue(CompanionIllnessRules.IsIll(other, A));
            Assert.AreEqual(10, other.Base.GetResource(ResourceType.Medicine));
        }

        [Test]
        public void Track_CountsOnsetDaysOverlapAndCompanions()
        {
            var db = M6Act4Tests.ShippedDb();
            var balance = db.Balance;
            var state = State(db, 0);
            var stats = new BotIllnessStats();

            IllnessRules.Start(state, balance, "FLU", new StateDelta());
            state.Flags.Add(balance.InjuredFlag);
            var morning = new SlotOutcome { Illness = new IllnessMorning { Onset = "FLU" } };
            morning.PeopleIllness.Add(new PersonIllnessMorning { Id = A, Report = new IllnessMorning { Onset = "FOOD_POISON" } });
            BotIllness.Track(stats, morning, state, balance);

            var next = new SlotOutcome { Illness = new IllnessMorning { Ongoing = "FLU" } };
            next.PeopleIllness.Add(new PersonIllnessMorning { Id = A, Report = new IllnessMorning { Recovered = "FOOD_POISON" } });
            BotIllness.Track(stats, next, state, balance);
            BotIllness.Track(stats, new SlotOutcome(), state, balance);   // 밤 칸 (병 결과 없음)

            Assert.AreEqual(1, BotIllnessStats.Get(stats.PlayerOnsets, "FLU"));
            Assert.AreEqual(2, BotIllnessStats.Get(stats.PlayerDays, "FLU"));
            Assert.AreEqual(2, stats.OverlapDays);
            Assert.AreEqual(1, BotIllnessStats.Get(stats.CompanionOnsets, "FOOD_POISON"));
            Assert.AreEqual(1, BotIllnessStats.Get(stats.CompanionDays, "FOOD_POISON"), "나은 아침은 앓은 날로 세지 않는다");
        }

        [Test]
        public void ShortRun_ReportHasIllnessSection()
        {
            var db = M6Act4Tests.ShippedDb();
            var config = Config();
            config.MaxWeeks = 6;
            var run = BotSimulator.Run(db, config, config.Strategies.First(s => s.Id == "MIXED"), 1001);
            Assert.AreEqual(BotIllness.Always, run.TreatIllness);
            var summary = BotReport.Summary(new[] { run });
            StringAssert.Contains("## 질병 (질병 P5)", summary);
            StringAssert.Contains("ill_onsets", BotReport.RunsCsv(new[] { run }));
        }
    }
}
