using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Exploration.Model;
using ApoGirl.Systems.Save;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 질병 P4 (Docs/PROPOSAL_ILLNESS.md 5.3·7절): 세 장면 손질(처음 걸린 날 깃발·소금 절인 주·독감 장면의 효과),
    /// 민간요법(이불·난로, 끓인 소금물, 죽), 탐험(스태미너·증상 간격·요청), 헤드리스 보정, 세이브 v21.
    /// </summary>
    public sealed class IllnessScenesTests
    {
        private const string Flu = "FLU";
        private const string Ache = "ACHE";
        private const string FoodPoison = "FOOD_POISON";
        private const string A = "NPC_DOHYEON";
        private const string B = "NPC_BYSTANDER";
        private const string C = "NPC_NURSE";

        private static GameState Make(BalanceConfig balance, int week = 20)
        {
            var state = NewGameFactory.Create(balance, 5);
            state.Calendar.Week = week;
            state.Calendar.Day = 1;
            state.Difficulty = "";
            state.Base.Weather = WeatherType.Clear;
            state.Player.Vitals.Cleanliness = balance.VitalMax;
            state.Player.Vitals.Fatigue = 0;
            state.Events.Records[balance.OpeningEventId] = new EventRecord { Count = 1, LastWeek = 1 };
            return state;
        }

        private static IllnessDef Def(BalanceConfig balance, string id) => IllnessRules.Find(balance, id);

        [Test]
        public void SaltedWeek_DoublesFoodPoison_AndClearsAtWeekEnd()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 20);
            var poison = Def(balance, FoodPoison);
            var before = IllnessRules.Chance(state, balance, poison);
            Assert.Greater(before, 0f);

            state.Flags.Add(balance.IllSaltedFlag);
            Assert.AreEqual(before * poison.SaltedMultiplier, IllnessRules.Chance(state, balance, poison), 1e-6f);
            Assert.AreEqual(1f, Def(balance, Ache).SaltedMultiplier, "다른 병은 그대로");

            IllnessRules.OnWeekEnd(state, balance, new StateDelta());
            Assert.IsFalse(state.Flags.Contains(balance.IllSaltedFlag));
        }

        [Test]
        public void SaltedOnset_IsReportedThatMorning()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 20);
            state.Flags.Add(balance.IllSaltedFlag);
            state.Player.Illness.Pending = FoodPoison;
            var report = IllnessRules.Morning(state, balance, new StateDelta());
            Assert.AreEqual(FoodPoison, report.Onset);
            Assert.IsTrue(report.Salted);
        }

        [Test]
        public void FirstOnset_SetsSceneFlagOnce_PerIllness_AndRecoveryClearsIt()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 45);
            var flag = Def(balance, Flu).FirstOnsetFlag;
            Assert.AreEqual("ILL_FIRST_COLD", flag);

            Assert.IsTrue(IllnessRules.Start(state, balance, Flu, new StateDelta()));
            Assert.IsTrue(state.Flags.Contains(flag), "처음 걸린 날 장면 깃발");
            IllnessRules.Clear(state, balance, new StateDelta(), immune: false);
            Assert.IsFalse(state.Flags.Contains(flag), "장면을 보기 전에 나으면 장면은 없다");

            IllnessRules.Start(state, balance, Flu, new StateDelta());
            Assert.IsFalse(state.Flags.Contains(flag), "두 번째 독감은 장면 없이");
            IllnessRules.Clear(state, balance, new StateDelta(), immune: false);

            IllnessRules.Start(state, balance, Ache, new StateDelta());
            Assert.IsTrue(state.Flags.Contains(flag), "몸살은 따로 처음");
            IllnessRules.Clear(state, balance, new StateDelta(), immune: false);

            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            Assert.IsFalse(state.Flags.Contains(flag), "식중독은 이 장면이 아니다");
        }

        [Test]
        public void StoryFlu_SevereForPlayer_AndTwoCompanionsByAffinity_NotTeacherOrCat()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 34);
            state.Npcs[A] = new NpcState { Status = NpcStatus.Joined, Affinity = 50 };
            state.Npcs[B] = new NpcState { Status = NpcStatus.Joined, Affinity = 20 };
            state.Npcs[C] = new NpcState { Status = NpcStatus.Joined, Affinity = 70 };
            state.Npcs["NPC_CAT"] = new NpcState { Status = NpcStatus.Joined, Affinity = 99 };
            IllnessRules.Start(state, balance, Ache, new StateDelta());
            state.Player.Illness.ImmuneUntil[Flu] = 60;

            var delta = new StateDelta();
            EffectApplier.Apply(state, new GameEffect { StartIllness = Flu, StartIllnessSevere = true, IllnessCompanions = 2 }, balance, delta);

            Assert.AreEqual(Flu, state.Player.Illness.Id, "앓던 몸살을 내려놓고 독감 — 면역도 보지 않는다");
            Assert.IsTrue(IllnessRules.IsSevere(state));
            Assert.IsFalse(state.Flags.Contains("ILL_FIRST_COLD"), "장면이 이미 병을 다룬다");
            Assert.IsTrue(CompanionIllnessRules.IsSevere(state, C), "호감 높은 차례");
            Assert.IsTrue(CompanionIllnessRules.IsSevere(state, A));
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, B), "둘까지만");
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, GiveRules.TeacherId), "선생님은 넣지 않는다");
            Assert.IsNull(CompanionIllnessRules.Of(state, "NPC_CAT"));
        }

        [Test]
        public void ShareMedicine_PlayerFirst_ThenLongestIll_SkipsWhenShort()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 34);
            state.Npcs[A] = new NpcState { Status = NpcStatus.Joined };
            state.Npcs[B] = new NpcState { Status = NpcStatus.Joined };
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            CompanionIllnessRules.Start(state, balance, A, Flu);
            CompanionIllnessRules.Start(state, balance, B, Flu);
            CompanionIllnessRules.Of(state, B).DaysIll = 3;   // B가 먼저 앓았다

            var player = IllnessRules.MedicineCost(state, balance);
            var companion = CompanionIllnessRules.MedicineCost(state, balance, B);
            state.Base.SetResource(ResourceType.Medicine, player + companion);

            EffectApplier.Apply(state, new GameEffect { TreatIllnessAll = true }, balance, new StateDelta());
            Assert.IsFalse(IllnessRules.IsIll(state), "주인공부터");
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, B), "그다음 먼저 앓은 사람");
            Assert.IsTrue(CompanionIllnessRules.IsIll(state, A), "약이 모자라면 건너뛴다");
            Assert.AreEqual(0, state.Base.GetResource(ResourceType.Medicine));
        }

        [Test]
        public void Quarantine_IsolatesSick_NurseShortensEveryone()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 34);
            state.Npcs[A] = new NpcState { Status = NpcStatus.Joined };
            state.Npcs[B] = new NpcState { Status = NpcStatus.Joined };
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            CompanionIllnessRules.Start(state, balance, A, Flu);
            CompanionIllnessRules.Start(state, balance, GiveRules.TeacherId, Flu, severe: true);

            EffectApplier.Apply(state, new GameEffect { IsolateIll = true }, balance, new StateDelta());
            Assert.IsTrue(state.Npcs[A].Isolated);
            Assert.IsFalse(state.Npcs[B].Isolated, "앓지 않는 사람은 그대로");

            var left = state.Player.Illness.DaysLeft;
            var companionLeft = CompanionIllnessRules.Of(state, A).DaysLeft;
            EffectApplier.Apply(state, new GameEffect { IllnessDaysShorten = 2 }, balance, new StateDelta());
            Assert.AreEqual(System.Math.Max(1, left - 2), state.Player.Illness.DaysLeft);
            Assert.AreEqual(System.Math.Max(1, companionLeft - 2), CompanionIllnessRules.Of(state, A).DaysLeft);
            Assert.AreEqual(2, CompanionIllnessRules.Of(state, GiveRules.TeacherId).SevereDays, "심함은 내려오는 날을 당긴다");
        }

        [Test]
        public void Warmth_BurnsFuelOncePerWeek_AndHalvesWorsening()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 45);
            state.Base.SetResource(ResourceType.Fuel, 3);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            state.Player.Illness.DaysLeft = 10;

            var report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            CollectionAssert.Contains(report.Remedies, IllnessRules.RemedyWarm);
            Assert.AreEqual(2, state.Base.GetResource(ResourceType.Fuel));
            Assert.AreEqual(45, state.Player.Illness.WarmWeek);

            report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            CollectionAssert.DoesNotContain(report.Remedies, IllnessRules.RemedyWarm, "한 주에 한 번");
            Assert.AreEqual(2, state.Base.GetResource(ResourceType.Fuel));

            // 심해짐 확률 반: 독감 0.2 × 0.5 = 0.1 — 0.15를 굴리면 심해지지 않는다
            var worsen = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.15));
            Assert.IsFalse(worsen.Worsened);
            state.Player.Illness.WarmWeek = 0;
            state.Base.SetResource(ResourceType.Fuel, 0);
            worsen = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.15));
            Assert.IsTrue(worsen.Worsened, "땐 주가 아니면 그대로");
        }

        [Test]
        public void SaltWater_NeedsBoilStation_OncePerIllness()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 20);
            state.Base.SetResource(ResourceType.Water, 5);
            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            state.Player.Illness.DaysLeft = 5;

            var report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            CollectionAssert.DoesNotContain(report.Remedies, IllnessRules.RemedySaltWater, "끓임 정수대가 없으면 없다");
            Assert.AreEqual(4, state.Player.Illness.DaysLeft);

            state.Flags.Add(balance.IllSaltWaterFlag);
            var hydration = state.Player.Vitals.Hydration;
            report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            CollectionAssert.Contains(report.Remedies, IllnessRules.RemedySaltWater);
            Assert.AreEqual(4, state.Base.GetResource(ResourceType.Water));
            Assert.AreEqual(2, state.Player.Illness.DaysLeft, "하루 더 빨리 (4 → 3 → 진행 2)");
            Assert.AreEqual(hydration + balance.IllSaltWaterHydration + Def(balance, FoodPoison).DailyHydration, state.Player.Vitals.Hydration);

            report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            CollectionAssert.DoesNotContain(report.Remedies, IllnessRules.RemedySaltWater, "이번 병에 한 번");
        }

        [Test]
        public void Porridge_WhenIllAndCooking1_ShortensIllness()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 45);
            state.Base.SetResource(ResourceType.Food, 10);
            state.Base.SetResource(ResourceType.Water, 10);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            state.Player.Illness.DaysLeft = 5;

            Assert.IsFalse(IllnessRules.WantsPorridge(state, balance), "요리 숙련 0");
            state.Player.Proficiency[ProficiencyType.Cooking] = new ProficiencyState { Level = balance.IllPorridgeCookingLevel };
            Assert.IsTrue(IllnessRules.WantsPorridge(state, balance));

            var delta = new StateDelta();
            var dish = CookingRules.Cook(state, balance, 1, delta);
            Assert.AreEqual(balance.IllPorridgeDishId, dish.Id, "대성공이어도 죽");
            Assert.AreEqual(4, state.Player.Illness.DaysLeft);
            CollectionAssert.Contains(delta.IllnessRemedies, IllnessRules.RemedyPorridge);

            IllnessRules.Clear(state, balance, new StateDelta(), immune: false);
            IllnessRules.Start(state, balance, Ache, new StateDelta());
            Assert.IsFalse(IllnessRules.WantsPorridge(state, balance), "몸살에는 죽이 듣지 않는다");
        }

        [Test]
        public void Exploration_StaminaAndSymptomIntervals()
        {
            var balance = new BalanceConfig();
            var flu = Def(balance, Flu);
            Assert.AreEqual(1f - flu.StaminaPenaltyMild, ExplorationRules.IllnessStaminaFactor(flu, false), 1e-6f);
            Assert.AreEqual(1f - flu.StaminaPenaltySevere, ExplorationRules.IllnessStaminaFactor(flu, true), 1e-6f);
            Assert.AreEqual(1f, ExplorationRules.IllnessStaminaFactor(null, true));

            Assert.AreEqual(0f, ExplorationRules.SymptomInterval(0f, false, 0.5, balance), "증상 없음");
            Assert.AreEqual(flu.CoughInterval, ExplorationRules.SymptomInterval(flu.CoughInterval, false, 0.5, balance), 1e-4f);
            Assert.AreEqual(flu.CoughInterval * balance.IllSevereSymptomIntervalFactor,
                ExplorationRules.SymptomInterval(flu.CoughInterval, true, 0.5, balance), 1e-4f, "심하면 잦다");
            Assert.Greater(flu.CoughNoise, 0f);
            Assert.Greater(Def(balance, FoodPoison).CrampInterval, 0f);
            Assert.Less(Def(balance, Ache).StaminaRegenFactor, 1f);
        }

        [Test]
        public void ExpeditionRequest_CarriesIllness_HeadlessFallsMoreAndCarriesLess()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Make(balance, 45);
            IllnessRules.Start(state, balance, Flu, new StateDelta(), severe: true);
            var action = new ActionDef { Id = "ACT_TEST_EXP", LocationId = TestContent.Location, ExpeditionTime = ExpeditionTime.Day };
            var request = ExpeditionRequestFactory.Create(state, action, 7, false, db);
            Assert.AreEqual(Flu, request.IllnessId);
            Assert.IsTrue(request.IllnessSevere);

            int downs(bool ill, bool severe)
            {
                var count = 0;
                for (var seed = 1; seed <= 300; seed++)
                {
                    var result = new HeadlessExpeditionRunner(db).Run(new ExpeditionRequest
                    {
                        LocationId = TestContent.Location, Week = 3, Seed = seed, TimeOfDay = ExpeditionTime.Day, Hp = 100,
                        IllnessId = ill ? Flu : "", IllnessSevere = severe,
                    });
                    if (result.Status == ExtractStatus.Down) count++;
                }

                return count;
            }

            var well = downs(false, false);
            var severeDowns = downs(true, true);
            Assert.GreaterOrEqual(severeDowns, well, "같은 시드에서 앓으면 덜 쓰러지지 않는다");
            Assert.Greater(severeDowns, well, "300번이면 차이가 난다");
        }

        [Test]
        public void SaveV21_KeepsRemedies()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 45);
            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            state.Player.Illness.Remedies.Add(IllnessRules.RemedySaltWater);
            state.Player.Illness.WarmWeek = 45;

            Assert.GreaterOrEqual(GameState.CurrentSaveVersion, 21);
            var serializer = new GameStateSerializer();
            var loaded = serializer.Deserialize(serializer.Serialize(state));
            CollectionAssert.Contains(loaded.Player.Illness.Remedies, IllnessRules.RemedySaltWater);
            Assert.AreEqual(45, loaded.Player.Illness.WarmWeek);
        }
    }
}
