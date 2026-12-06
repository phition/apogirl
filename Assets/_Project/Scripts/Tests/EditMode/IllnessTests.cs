using System.Linq;
using ApoGirl.Core.Balance;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Events;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Systems.Content;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 병 (Docs/PROPOSAL_ILLNESS.md P1, 추천안 I1~I7): 확률 식(계절·피로·날씨·청결·면역·합 상한), 하루 전 조짐과 쉬면 피하기,
    /// 진행(낫기·심해지기·심함에서 내려오기), 체력 바닥, 약값과 고치기(밤 휴식은 부상 먼저), 스트레스 가속·판정·식사·피로.
    /// </summary>
    public sealed class IllnessTests
    {
        private const string FoodPoison = "FOOD_POISON";
        private const string Flu = "FLU";
        private const string Ache = "ACHE";

        private static GameState Fresh(BalanceConfig balance, int week = 20)
        {
            var state = NewGameFactory.Create(balance, 7);
            state.Calendar.Week = week;
            state.Calendar.Day = 1;
            state.Base.Weather = WeatherType.Clear;
            state.Player.Vitals.Cleanliness = balance.VitalMax;
            state.Player.Vitals.Fatigue = 0;
            state.Player.SleepDebt = 0;
            state.Player.LastSlotWasExpedition = false;
            state.FoodDiet = DietLevel.Care;
            return state;
        }

        private static IllnessDef Def(BalanceConfig balance, string id) => IllnessRules.Find(balance, id);

        // ── 확률 ──

        [Test]
        public void FoodPoison_Summer_DirtTriplesAtZeroCleanliness()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 20);
            var clean = IllnessRules.Chance(state, balance, Def(balance, FoodPoison));
            Assert.AreEqual(Def(balance, FoodPoison).Seasons[0].Base, clean, 1e-5f, "여름 기본값, 청결 100이면 그대로");

            state.Player.Vitals.Cleanliness = 0;
            var dirty = IllnessRules.Chance(state, balance, Def(balance, FoodPoison));
            Assert.AreEqual(clean * 3f, dirty, 1e-5f, "청결 무게 2: 청결 0이면 ×3");

            state.Base.Weather = WeatherType.Heat;
            Assert.AreEqual(clean * 6f, IllnessRules.Chance(state, balance, Def(balance, FoodPoison)), 1e-5f, "폭염 ×2");
        }

        [Test]
        public void Flu_IsZeroInSummer_AndDoublesInColdWinter()
        {
            var balance = new BalanceConfig();
            Assert.AreEqual(0f, IllnessRules.Chance(Fresh(balance, 20), balance, Def(balance, Flu)), "여름에는 독감이 없다");

            var winter = Fresh(balance, 48);
            var clear = IllnessRules.Chance(winter, balance, Def(balance, Flu));
            Assert.AreEqual(0.01f, clear, 1e-5f);
            winter.Base.Weather = WeatherType.Cold;
            Assert.AreEqual(0.02f, IllnessRules.Chance(winter, balance, Def(balance, Flu)), 1e-5f, "한파 ×2");
            winter.Base.LastNoHeat = true;
            Assert.AreEqual(0.03f, IllnessRules.Chance(winter, balance, Def(balance, Flu)), 1e-5f, "난방이 모자랐던 주 ×1.5");
        }

        [Test]
        public void Ache_OnlyWithHighFatigue_AndRestHalves()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance);
            state.Player.Vitals.Fatigue = 59;
            Assert.AreEqual(0f, IllnessRules.Chance(state, balance, Def(balance, Ache)), "피로 60 미만이면 몸살 없음");

            state.Player.Vitals.Fatigue = 100;
            var tired = IllnessRules.Chance(state, balance, Def(balance, Ache));
            Assert.AreEqual(0.15f, tired, 1e-5f, "피로 100: 0.03 + 40 × 0.003");

            state.Player.Illness.RestedLastNight = true;
            Assert.AreEqual(tired * 0.5f, IllnessRules.Chance(state, balance, Def(balance, Ache)), 1e-5f, "지난밤에 쉬었으면 반");
        }

        [Test]
        public void Immunity_BlocksSameIllness()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            state.Player.Illness.ImmuneUntil[Flu] = 50;
            Assert.AreEqual(0f, IllnessRules.Chance(state, balance, Def(balance, Flu)));
            state.Calendar.Week = 51;
            Assert.Greater(IllnessRules.Chance(state, balance, Def(balance, Flu)), 0f, "면역이 끝나면 다시");
        }

        [Test]
        public void DailyTotal_IsCappedProportionally()
        {
            var balance = new BalanceConfig { IllnessDailyMax = 0.1f };
            var state = Fresh(balance, 20);
            state.Player.Vitals.Cleanliness = 0;
            state.Player.Vitals.Fatigue = 100;
            state.Base.Weather = WeatherType.Heat;
            var chances = IllnessRules.Chances(state, balance);
            Assert.AreEqual(0.1f, chances.Sum(p => p.Value), 1e-5f);
            Assert.IsTrue(chances.Any(p => p.Key.Id == FoodPoison) && chances.Any(p => p.Key.Id == Ache));
        }

        [Test]
        public void Difficulty_ScalesChance()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 20);
            var standard = IllnessRules.Chance(state, balance, Def(balance, FoodPoison));
            state.Difficulty = "STORY";
            Assert.AreEqual(standard * 0.6f, IllnessRules.Chance(state, balance, Def(balance, FoodPoison)), 1e-5f);
        }

        // ── 조짐·발병 ──

        [Test]
        public void Omen_ThenOnsetNextMorning()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 20);
            var first = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.0));
            Assert.AreEqual(FoodPoison, first.Omen, "굴림 0이면 첫 병의 조짐");
            Assert.IsFalse(IllnessRules.IsIll(state), "조짐만, 아직 앓지 않는다");

            var delta = new StateDelta();
            var second = IllnessRules.Morning(state, balance, delta, new FixedRandom(0.9));
            Assert.AreEqual(FoodPoison, second.Onset);
            Assert.IsTrue(IllnessRules.IsIll(state));
            Assert.AreEqual(IllnessStage.Mild, state.Player.Illness.Stage);
            Assert.IsTrue(state.Flags.Contains(balance.IllFlag));
            Assert.Contains(balance.IllFlag, delta.FlagsSet);
            Assert.AreEqual(1, state.Records.IllCount);
        }

        [Test]
        public void Omen_RestedNight_CanAvoid()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 20);
            state.Player.Illness.Pending = FoodPoison;
            state.Player.Illness.RestedLastNight = true;
            var report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.1));
            Assert.AreEqual(FoodPoison, report.Avoided);
            Assert.IsFalse(IllnessRules.IsIll(state));
            Assert.AreEqual("", state.Player.Illness.Pending);
        }

        [Test]
        public void HighRoll_NoOmen()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 20);
            var report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            Assert.IsTrue(report.IsEmpty);
        }

        [Test]
        public void SeparateRandom_IsDeterministic()
        {
            var balance = new BalanceConfig();
            var a = Fresh(balance, 20);
            var b = Fresh(balance, 20);
            a.Player.Vitals.Cleanliness = b.Player.Vitals.Cleanliness = 0;
            for (var day = 1; day <= 7; day++)
            {
                a.Calendar.Day = b.Calendar.Day = day;
                var ra = IllnessRules.Morning(a, balance, new StateDelta());
                var rb = IllnessRules.Morning(b, balance, new StateDelta());
                Assert.AreEqual(ra.Omen + ra.Onset, rb.Omen + rb.Onset, "같은 판·같은 날이면 같다");
            }
        }

        // ── 진행 ──

        [Test]
        public void Mild_RecoversAfterDays_WithImmunity()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            var days = Def(balance, Flu).Days;
            IllnessMorning report = null;
            for (var i = 0; i < days; i++)
            {
                report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            }

            Assert.AreEqual(Flu, report.Recovered);
            Assert.IsFalse(IllnessRules.IsIll(state));
            Assert.IsFalse(state.Flags.Contains(balance.IllFlag));
            Assert.AreEqual(48 + Def(balance, Flu).ImmuneWeeks, state.Player.Illness.ImmuneUntil[Flu]);
            Assert.AreEqual(days, state.Records.IllDays);
        }

        [Test]
        public void RestedNight_ShortensMild()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance);
            IllnessRules.Start(state, balance, Ache, new StateDelta());
            state.Player.Illness.RestedLastNight = true;
            var report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            Assert.AreEqual(Ache, report.Recovered, "몸살 2일: 쉬면 하루에 1 + 2");
        }

        [Test]
        public void Strained_DoublesWorsenChance()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            // 독감 심해짐 0.2 (청결 100): 0.3은 그냥은 넘지 못하지만 무리한 날(×2 = 0.4)은 넘는다
            IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.3));
            Assert.AreEqual(IllnessStage.Mild, state.Player.Illness.Stage);

            state.Player.Illness.Strained = true;
            var before = state.Player.Illness.DaysLeft;
            var report = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.3));
            Assert.IsTrue(report.Worsened);
            Assert.AreEqual(IllnessStage.Severe, state.Player.Illness.Stage);
            Assert.AreEqual(before - 1 + Def(balance, Flu).SevereExtraDays, state.Player.Illness.DaysLeft);
            Assert.IsFalse(state.Player.Illness.Strained, "무리 표시는 아침마다 지운다");
        }

        [Test]
        public void Severe_LosesHp_ButNeverBelowFloor_ThenEases()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta(), severe: true);
            state.Player.Vitals.Hp = balance.IllnessHpFloor + 1;

            var first = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            Assert.AreEqual(1, first.HpLost, "바닥까지만");
            Assert.AreEqual(balance.IllnessHpFloor, state.Player.Vitals.Hp);
            Assert.AreEqual(IllnessStage.Severe, state.Player.Illness.Stage);

            var second = IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            Assert.AreEqual(0, second.HpLost, "병으로는 바닥 밑으로 내려가지 않는다");
            Assert.IsTrue(second.Eased, "심함으로 이틀 지내면 가벼움으로");
            Assert.AreEqual(IllnessStage.Mild, state.Player.Illness.Stage);
        }

        [Test]
        public void FoodPoison_DrainsHydrationEachMorning()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance);
            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            state.Player.Vitals.Hydration = 0;
            IllnessRules.Morning(state, balance, new StateDelta(), new FixedRandom(0.99));
            Assert.AreEqual(Def(balance, FoodPoison).DailyHydration, state.Player.Vitals.Hydration);
        }

        [Test]
        public void OnlyOneIllnessAtATime()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance);
            Assert.IsTrue(IllnessRules.Start(state, balance, FoodPoison, new StateDelta()));
            Assert.IsFalse(IllnessRules.Start(state, balance, Ache, new StateDelta()));
            Assert.AreEqual(FoodPoison, state.Player.Illness.Id);
        }

        // ── 고치기 ──

        [Test]
        public void MedicineCost_ByIllnessAndStage()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            Assert.AreEqual(2, IllnessRules.MedicineCost(state, balance));
            state.Player.Illness.Stage = IllnessStage.Severe;
            Assert.AreEqual(3, IllnessRules.MedicineCost(state, balance));
            Assert.AreEqual(2, IllnessRules.MedicineCost(state, balance, discount: 1));
        }

        [Test]
        public void Treat_WithoutEnoughMedicine_StaysIll()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            state.Base.Resources[ResourceType.Medicine] = 1;
            var delta = new StateDelta();
            Assert.IsFalse(IllnessRules.TreatWithMedicine(state, balance, delta));
            Assert.AreEqual(1, delta.IllnessMedicineShort);
            Assert.IsTrue(IllnessRules.IsIll(state));
            Assert.AreEqual(1, state.Base.GetResource(ResourceType.Medicine));
        }

        [Test]
        public void Treat_Cures_AndRecordsMedicine()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            state.Base.Resources[ResourceType.Medicine] = 5;
            var delta = new StateDelta();
            Assert.IsTrue(IllnessRules.TreatWithMedicine(state, balance, delta));
            Assert.IsFalse(IllnessRules.IsIll(state));
            Assert.AreEqual(3, state.Base.GetResource(ResourceType.Medicine));
            Assert.AreEqual(Flu, delta.IllnessTreated);
            Assert.AreEqual(2, state.Records.MedicineOnIllness);
            Assert.Contains(balance.IllFlag, delta.FlagsCleared);
        }

        [Test]
        public void MildAche_NeedsNoMedicine()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance);
            IllnessRules.Start(state, balance, Ache, new StateDelta());
            state.Base.Resources[ResourceType.Medicine] = 0;
            Assert.IsTrue(IllnessRules.TreatWithMedicine(state, balance, new StateDelta()), "몸살 가벼움은 쉬기만 해도 낫는다");
            Assert.IsFalse(IllnessRules.IsIll(state));
        }

        [Test]
        public void TreatAction_GreatSuccessDiscount_NeedsMedicineLevel()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            state.Base.Resources[ResourceType.Medicine] = 5;
            EffectApplier.Apply(state, new GameEffect { TreatIllness = IllnessRules.TreatCureCheap }, balance, new StateDelta());
            Assert.AreEqual(3, state.Base.GetResource(ResourceType.Medicine), "숙련이 낮으면 덜 쓰지 않는다");

            IllnessRules.Clear(state, balance, new StateDelta(), immune: false);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            state.Player.GetProficiency(ProficiencyType.Medicine).Level = balance.IllTreatDiscountLevel;
            EffectApplier.Apply(state, new GameEffect { TreatIllness = IllnessRules.TreatCureCheap }, balance, new StateDelta());
            Assert.AreEqual(2, state.Base.GetResource(ResourceType.Medicine), "의학 숙련 3이면 약 1 덜");
            Assert.IsFalse(IllnessRules.IsIll(state));
        }

        [Test]
        public void TreatAction_Ease_LowersSevereToMild()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta(), severe: true);
            state.Base.Resources[ResourceType.Medicine] = 5;
            EffectApplier.Apply(state, new GameEffect { TreatIllness = IllnessRules.TreatEase }, balance, new StateDelta());
            Assert.AreEqual(2, state.Base.GetResource(ResourceType.Medicine), "약은 심함 값대로 쓴다");
            Assert.IsTrue(IllnessRules.IsIll(state));
            Assert.AreEqual(IllnessStage.Mild, state.Player.Illness.Stage);
        }

        [Test]
        public void NightRest_TreatsInjuryFirst_ThenIllness()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var rest = db.GetAction(TestContent.RestNight);

            var state = Fresh(balance);
            state.Flags.Add(balance.InjuredFlag);
            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            state.Base.Resources[ResourceType.Medicine] = 1;
            ActionResolver.Resolve(state, rest, db, new FixedRandom(0.5), new StateDelta());
            Assert.IsFalse(InjuryRules.IsInjured(state, balance), "약 하나는 부상에");
            Assert.IsTrue(IllnessRules.IsIll(state));

            state.Flags.Add(balance.InjuredFlag);
            state.Base.Resources[ResourceType.Medicine] = 2;
            ActionResolver.Resolve(state, rest, db, new FixedRandom(0.5), new StateDelta());
            Assert.IsFalse(InjuryRules.IsInjured(state, balance));
            Assert.IsFalse(IllnessRules.IsIll(state), "남은 약으로 병까지");
            Assert.AreEqual(0, state.Base.GetResource(ResourceType.Medicine));
        }

        // ── 앓는 동안 ──

        [Test]
        public void StressBonus_StacksWithInjury()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            state.Heating = HeatingLevel.Warm;   // 겨울 난방 보정은 빼고 병·부상만 본다 (HeatingTests)
            state.Base.SetResource(ResourceType.Fuel, balance.HeatingWarmFuel);
            Assert.AreEqual(0f, StressRules.Bonus(state, balance), 1e-5f);

            IllnessRules.Start(state, balance, Flu, new StateDelta());
            Assert.AreEqual(balance.IllStressBonusMild, StressRules.Bonus(state, balance), 1e-5f);

            state.Player.Illness.Stage = IllnessStage.Severe;
            state.Flags.Add(balance.InjuredFlag);
            Assert.AreEqual(balance.StressInjuredBonus + balance.IllStressBonusSevere + balance.IllOverlapStressBonus,
                StressRules.Bonus(state, balance), 1e-5f, "부상 + 심함 + 겹침");
        }

        [Test]
        public void SevereIllness_ReducesRestRelief_AndAddsNightStress()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var rest = db.GetAction(TestContent.RestNight);
            var state = Fresh(balance, 48);
            var normal = StressRules.RestRelief(state, balance, rest);
            IllnessRules.Start(state, balance, Flu, new StateDelta(), severe: true);
            Assert.AreEqual((int)System.Math.Round(normal * balance.IllSevereRestReliefRatio, System.MidpointRounding.AwayFromZero),
                StressRules.RestRelief(state, balance, rest));

            state.Player.Vitals.Stress = 10;
            IllnessRules.Evening(state, balance, new StateDelta());
            Assert.AreEqual(10 + balance.IllSevereNightStress, state.Player.Vitals.Stress);
        }

        [Test]
        public void CheckChance_DropsWhileIll()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            var check = new CheckDef { BaseRate = 0.6f };
            var healthy = CheckResolver.ComputeChance(state, check, balance);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            Assert.AreEqual(healthy - Def(balance, Flu).CheckPenaltyMild, CheckResolver.ComputeChance(state, check, balance), 1e-5f);
        }

        [Test]
        public void FoodPoison_HalvesPlayerMeal()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance);
            state.Base.Resources[ResourceType.Food] = 50;
            state.Base.Resources[ResourceType.Water] = 50;
            state.Player.Vitals.Satiety = 0;
            UpkeepRules.ApplyMorning(state, balance, new StateDelta(), null);
            var full = state.Player.Vitals.Satiety;

            state.Player.Vitals.Satiety = 0;
            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            UpkeepRules.ApplyMorning(state, balance, new StateDelta(), null);
            Assert.AreEqual((int)System.Math.Round(full * 0.5, System.MidpointRounding.AwayFromZero), state.Player.Vitals.Satiety);
        }

        [Test]
        public void Ache_AddsFatigue_AndHalvesRestRecovery()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Fresh(balance);
            state.Base.Resources[ResourceType.Medicine] = 0;
            IllnessRules.Start(state, balance, Ache, new StateDelta(), severe: true);   // 심함: 밤 휴식으로 바로 낫지 않는다 (약 1 필요)

            var study = db.GetAction(TestContent.Humanities);
            ActionResolver.Resolve(state, study, db, new FixedRandom(0.5), new StateDelta());
            Assert.AreEqual(study.FatigueCost + Def(balance, Ache).ExtraFatigue, state.Player.Vitals.Fatigue);

            state.Player.Vitals.Fatigue = 50;
            ActionResolver.Resolve(state, db.GetAction(TestContent.RestNight), db, new FixedRandom(0.5), new StateDelta());
            Assert.AreEqual(42, state.Player.Vitals.Fatigue, "휴식 피로 −15 × 0.5 → 반올림 −8");
        }

        // ── 한 주 ──

        [Test]
        public void WeekRunner_ReportsIllnessEachMorning_AndRecordsRest()
        {
            var db = TestContent.CreateDatabase();
            var state = TestContent.NewGame(db, 77);
            state.Calendar.Week = 20;
            state.Player.Vitals.Cleanliness = 0;
            var runner = new WeekRunner(state, db, new SeededRandom(state.Rng), new StubExpeditionRunner());
            runner.PrepareWeek();
            var mornings = 0;
            while (state.Status == GameStatus.Playing && !runner.IsWeekComplete)
            {
                var outcome = runner.ExecuteNextSlot();
                if (outcome.Phase == DayPhase.Day)
                {
                    Assert.IsNotNull(outcome.Illness);
                    mornings++;
                }
                else
                {
                    Assert.IsNull(outcome.Illness);
                }
            }

            runner.FinishWeek();
            Assert.AreEqual(CalendarState.DaysPerWeek, mornings);
            Assert.IsTrue(state.Player.Illness.RestedLastNight, "빈 계획의 밤은 휴식");
        }

        // ── P2 화면 ──

        [Test]
        public void Risk_ThreeLevels_FromWeeklyChance()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 20);   // 여름 맑음, 청결 100: 식중독 하루 0.007 → 한 주 약 5%
            var low = IllnessRules.Risk(state, balance);
            Assert.AreEqual(IllnessRiskLevel.Low, low.Level);
            Assert.AreEqual("", low.IllnessId, "괜찮으면 병 이름을 대지 않는다");

            state.Player.Vitals.Cleanliness = 0;   // ×3 → 한 주 약 14%
            var caution = IllnessRules.Risk(state, balance);
            Assert.AreEqual(IllnessRiskLevel.Caution, caution.Level);
            Assert.AreEqual(FoodPoison, caution.IllnessId);

            state.Base.Weather = WeatherType.Heat;   // ×2 더 → 한 주 약 26%
            Assert.AreEqual(IllnessRiskLevel.Danger, IllnessRules.Risk(state, balance).Level);
        }

        [Test]
        public void Risk_ReportsIllnessOrOmen_InsteadOfLevel()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            var ill = IllnessRules.Risk(state, balance);
            Assert.IsTrue(ill.Ill);
            Assert.AreEqual(Flu, ill.IllnessId);

            IllnessRules.Clear(state, balance, new StateDelta(), immune: false);
            state.Player.Illness.Pending = Ache;
            var omen = IllnessRules.Risk(state, balance);
            Assert.IsTrue(omen.Omen);
            Assert.AreEqual(Ache, omen.IllnessId);
        }

        [Test]
        public void Alerts_ShowIllnessStageAndOmen()
        {
            var db = TestContent.CreateDatabase();
            var state = Fresh(db.Balance, 48);
            CollectionAssert.IsEmpty(BaseForecast.Alerts(state, db, null, null, null).Where(a => a.StartsWith("ill")));

            state.Player.Illness.Pending = Flu;
            Assert.Contains("ill_omen", BaseForecast.Alerts(state, db, null, null, null));

            IllnessRules.Start(state, db.Balance, Flu, new StateDelta());
            Assert.Contains("ill_FLU", BaseForecast.Alerts(state, db, null, null, null));
            state.Player.Illness.Stage = IllnessStage.Severe;
            Assert.Contains("ill_severe_FLU", BaseForecast.Alerts(state, db, null, null, null));
        }

        [Test]
        public void ChoicePreview_ShowsCure_OrKeptWhenMedicineShort()
        {
            var balance = new BalanceConfig();
            var state = Fresh(balance, 48);
            IllnessRules.Start(state, balance, Flu, new StateDelta());
            var effect = new GameEffect { TreatIllness = IllnessRules.TreatCure };

            state.Base.SetResource(ResourceType.Medicine, 0);
            var kept = ChoicePreview.Effect(state, effect, balance).Single(e => e.Kind == PreviewKind.Illness);
            Assert.IsTrue(kept.Already, "약이 모자라 그대로");
            Assert.AreEqual(Flu, kept.Key);

            state.Base.SetResource(ResourceType.Medicine, 5);
            var cured = ChoicePreview.Effect(state, effect, balance).Single(e => e.Kind == PreviewKind.Illness);
            Assert.IsFalse(cured.Already);
            Assert.AreEqual(Flu, cured.Key);
            Assert.AreEqual("", cured.Value, "나음");
        }

        [Test]
        public void BalanceOverrides_RoundTripIllnessTable()
        {
            var live = new BalanceConfig();
            var flu = Def(live, Flu);
            flu.DirtWeight = 1.7f;
            flu.Seasons[2].Base = 0.02f;
            var overrides = BalanceOverridesJson.Collect(live);
            Assert.AreEqual(2, overrides.Illnesses[Flu].Count);

            var fresh = new BalanceConfig();
            var warnings = BalanceOverridesJson.Apply(fresh, BalanceOverridesJson.Parse(BalanceOverridesJson.Write(overrides)));
            CollectionAssert.IsEmpty(warnings);
            Assert.AreEqual(1.7f, Def(fresh, Flu).DirtWeight, 1e-6f);
            Assert.AreEqual(0.02f, Def(fresh, Flu).Seasons[2].Base, 1e-6f);

            BalanceOverridesJson.ResetEditable(live);
            Assert.AreEqual(0, BalanceOverridesJson.Collect(live).Count, "되돌리면 덮어쓸 것이 없다");
            Assert.AreEqual(1, BalanceOverridesJson.Apply(new BalanceConfig(), BalanceOverridesJson.Parse("{ \"Illnesses\": { \"NO_SUCH\": { \"Days\": 1 } } }")).Count);
        }

        [Test]
        public void BalanceLab_IllnessCells_EditTheTable()
        {
            var db = TestContent.CreateDatabase();
            var model = BalanceLabModel.For(db);
            var cell = model.IllnessCell(Ache, "FatigueFrom");
            Assert.IsNotNull(cell);
            Assert.IsTrue(cell.TrySet("55", out _));
            Assert.AreEqual(55, Def(db.Balance, Ache).FatigueFrom);
            Assert.IsNull(model.IllnessCell(Ache, "Seasons.0.Base"), "몸살에는 철 구간이 없다");
            Assert.IsNotNull(model.IllnessCell(Flu, "Seasons.2.Base"));
            model.RevertAll();
            Assert.AreEqual(60, Def(db.Balance, Ache).FatigueFrom);
        }
    }
}
