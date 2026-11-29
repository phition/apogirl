using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 탐험 실력 (예전 이름 전투력, 사용자 결정 2026-11-29): 근력·민첩·체력·호신술에서 나오고,
    /// 자동 탐험(헤드리스·봇)에서 쓰러질 확률을 줄이고 자원 수확을 늘린다. 거점 습격 방어에는 들지 않는다.
    /// </summary>
    public sealed class ExplorationSkillTests
    {
        private static InMemoryDefinitionDatabase Db(System.Action<BalanceConfig> tweak = null)
        {
            var balance = new BalanceConfig();
            tweak?.Invoke(balance);
            return new InMemoryDefinitionDatabase(balance, TestContent.CreateActions(), new[] { TestContent.CreateModel() },
                TestContent.CreateItems(), new[] { TestContent.CreateLootTable() }, new[] { TestContent.CreateLocation() });
        }

        private static ExpeditionResult Run(IDefinitionDatabase db, GameState state, string actionId, int seed) =>
            new HeadlessExpeditionRunner(db).Run(ExpeditionRequestFactory.Create(state, db.GetAction(actionId), seed, false, db));

        private static string Describe(ExpeditionResult r) =>
            r.Status + "|" + string.Join(",", r.ResourceLoot.Select(l => l.Resource + ":" + l.Amount)) + "|" + r.StressDelta + "|" + r.HpDelta;

        /// <summary>근력만 키운 주인공 (민첩은 그대로 — 민첩은 모델의 쓰러짐 감소에 따로 들기 때문에 실력만 떼어 본다).</summary>
        private static GameState Strong(InMemoryDefinitionDatabase db, int strength, int selfDefense)
        {
            var state = TestContent.NewGame(db, 7);
            state.Player.SetStat(StatType.Strength, strength);
            state.Player.GetProficiency(ProficiencyType.SelfDefense).Level = selfDefense;
            return state;
        }

        [Test]
        public void SkillComesFromTheRequest_AndStartsAtTheBaseline()
        {
            var db = Db();
            var balance = db.Balance;
            var fresh = TestContent.NewGame(db, 7);
            foreach (var stat in new[] { StatType.Strength, StatType.Agility, StatType.Stamina })
            {
                fresh.Player.SetStat(stat, balance.BaseStatValue);
            }

            var request = ExpeditionRequestFactory.Create(fresh, db.GetAction(TestContent.DayExpedition), 1, false, db);
            Assert.AreEqual(DerivedStats.ExplorationSkill(fresh, balance), HeadlessExpeditionRunner.Skill(request, balance), "요청에 담긴 능력치·숙련으로 같은 값을 셈한다");
            Assert.AreEqual(balance.HeadlessSkillBase, HeadlessExpeditionRunner.Skill(request, balance), "능력치가 모두 기본값이면 기준 실력 — 보정이 없다");
            Assert.AreEqual(0f, HeadlessExpeditionRunner.SkillDownShift(balance.HeadlessSkillBase, balance), 1e-6f);
            Assert.AreEqual(1f, HeadlessExpeditionRunner.SkillYield(balance.HeadlessSkillBase, balance), 1e-6f);

            var strong = ExpeditionRequestFactory.Create(Strong(db, 60, 3), db.GetAction(TestContent.DayExpedition), 1, false, db);
            Assert.Greater(HeadlessExpeditionRunner.Skill(strong, balance), balance.HeadlessSkillBase + 30, "근력 60·호신술 3이면 훨씬 높다");
        }

        [Test]
        public void SkillShiftsAndYield_FollowTheBalanceValues_WithinBounds()
        {
            var balance = new BalanceConfig { HeadlessSkillBase = 10, HeadlessSkillDownPerPoint = 0.001f, HeadlessSkillYieldPerPoint = 0.01f, HeadlessSkillYieldMin = 0.8f, HeadlessSkillYieldMax = 1.5f };
            Assert.AreEqual(0.03f, HeadlessExpeditionRunner.SkillDownShift(40, balance), 1e-6f, "기준보다 30 높으면 쓰러짐 −3%p");
            Assert.AreEqual(-0.005f, HeadlessExpeditionRunner.SkillDownShift(5, balance), 1e-6f, "기준보다 낮으면 더 잘 쓰러진다");
            Assert.AreEqual(1.3f, HeadlessExpeditionRunner.SkillYield(40, balance), 1e-6f);
            Assert.AreEqual(1.5f, HeadlessExpeditionRunner.SkillYield(200, balance), 1e-6f, "수확 배율 상한");
            Assert.AreEqual(0.95f, HeadlessExpeditionRunner.SkillYield(5, balance), 1e-6f);
            Assert.AreEqual(0.8f, HeadlessExpeditionRunner.SkillYield(-100, balance), 1e-6f, "수확 배율 하한");
        }

        [Test]
        public void HigherSkill_FallsLess_AndBringsMore_InHeadlessRuns()
        {
            var db = Db(b =>
            {
                b.HeadlessSkillDownPerPoint = 0.004f;
                b.HeadlessSkillYieldPerPoint = 0.01f;
            });
            var weak = Strong(db, db.Balance.BaseStatValue, 0);
            var strong = Strong(db, 70, 3);

            int weakDowns = 0, strongDowns = 0, weakLoot = 0, strongLoot = 0;
            for (var seed = 1; seed <= 500; seed++)
            {
                var a = Run(db, weak, TestContent.NightExpedition, seed);
                var b = Run(db, strong, TestContent.NightExpedition, seed);
                Assert.IsFalse(b.Status == ExtractStatus.Down && a.Status != ExtractStatus.Down, "실력이 높아서 새로 쓰러지는 판은 없다 (seed " + seed + ")");
                weakDowns += a.Status == ExtractStatus.Down ? 1 : 0;
                strongDowns += b.Status == ExtractStatus.Down ? 1 : 0;

                var dayWeak = Run(db, weak, TestContent.DayExpedition, seed);
                var dayStrong = Run(db, strong, TestContent.DayExpedition, seed);
                if (dayWeak.Status == ExtractStatus.Extracted && dayStrong.Status == ExtractStatus.Extracted)
                {
                    var w = dayWeak.ResourceLoot.Sum(r => r.Amount);
                    var s = dayStrong.ResourceLoot.Sum(r => r.Amount);
                    Assert.GreaterOrEqual(s, w, "실력이 높으면 같은 판에서 덜 가져오지 않는다 (seed " + seed + ")");
                    weakLoot += w;
                    strongLoot += s;
                }
            }

            Assert.Less(strongDowns, weakDowns, "탐험 실력이 밤 쓰러짐을 줄인다");
            Assert.Greater(strongLoot, weakLoot, "탐험 실력이 수확을 늘린다");
        }

        [Test]
        public void ZeroCoefficients_LeaveHeadlessRunsUntouched()
        {
            var db = Db(b =>
            {
                b.HeadlessSkillDownPerPoint = 0f;
                b.HeadlessSkillYieldPerPoint = 0f;
            });
            var weak = Strong(db, db.Balance.BaseStatValue, 0);
            var strong = Strong(db, 70, 3);
            for (var seed = 1; seed <= 150; seed++)
            {
                foreach (var action in new[] { TestContent.DayExpedition, TestContent.NightExpedition })
                {
                    Assert.AreEqual(Describe(Run(db, weak, action, seed)), Describe(Run(db, strong, action, seed)), "계수가 0이면 실력이 달라도 결과가 같다 (굴림 순서가 그대로)");
                }
            }
        }
    }
}
