using System.Linq;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 하루 보고 도장 (사용자 결정 2026-12-09): 탐험은 다치지 않고 돌아왔을 때만 성공,
    /// 다쳐서 돌아오면 부상, 좀비에게 쓰러졌거나 생존자에게 붙잡혔으면 실패.
    /// </summary>
    public sealed class StampRulesTests
    {
        private static SlotOutcome Expedition(ExtractStatus status, HostileOutcome hostile = HostileOutcome.None, int wound = 0, bool bitten = false)
        {
            return new SlotOutcome
            {
                ActionId = TestContent.DayExpedition,
                Result = status == ExtractStatus.Down ? CheckResult.Failure : CheckResult.Success,
                Expedition = new ExpeditionResult
                {
                    Status = status,
                    Hostile = hostile,
                    Injuries = status == ExtractStatus.Down ? InjuryFlags.Fracture : InjuryFlags.None,
                },
                WoundInfection = wound,
                Bite = bitten ? new BiteResult() : null,
            };
        }

        [Test]
        public void Expedition_ReturnedUnhurt_IsSuccess()
        {
            Assert.AreEqual(StampKind.Success, StampRules.For(Expedition(ExtractStatus.Extracted)));
            Assert.AreEqual(StampKind.Success, StampRules.For(Expedition(ExtractStatus.Stranded)), "늦게 돌아와도 다치지 않았으면 무사 귀환");
        }

        [Test]
        public void Expedition_ReturnedInjured_IsInjuredStamp()
        {
            Assert.AreEqual(StampKind.Injured, StampRules.For(Expedition(ExtractStatus.Extracted, wound: 1)), "이 칸에서 새로 부상");
            Assert.AreEqual(StampKind.Injured, StampRules.For(Expedition(ExtractStatus.Stranded, wound: 4)));
            Assert.AreEqual(StampKind.Injured, StampRules.For(Expedition(ExtractStatus.Extracted, bitten: true)), "물려서 돌아옴");

            var flagged = Expedition(ExtractStatus.Extracted);
            flagged.Expedition.Injuries = InjuryFlags.Sprain;
            Assert.AreEqual(StampKind.Injured, StampRules.For(flagged), "탐험 결과에 상처가 적혀 있다");
        }

        [Test]
        public void Expedition_DownedByZombies_IsFail_EvenThoughInjured()
        {
            Assert.AreEqual(StampKind.Fail, StampRules.For(Expedition(ExtractStatus.Down)));
            Assert.AreEqual(StampKind.Fail, StampRules.For(Expedition(ExtractStatus.Down, wound: 6, bitten: true)), "실패가 부상보다 먼저");
        }

        [Test]
        public void Expedition_CaughtBySurvivors_IsFail_AtEveryStage()
        {
            foreach (var hostile in new[] { HostileOutcome.Evicted, HostileOutcome.Robbed, HostileOutcome.Beaten })
            {
                Assert.AreEqual(StampKind.Fail, StampRules.For(Expedition(ExtractStatus.Extracted, hostile)), hostile.ToString());
                Assert.AreEqual(StampKind.Fail, StampRules.For(Expedition(ExtractStatus.Extracted, hostile, wound: 3)), hostile + " + 부상");
            }
        }

        [Test]
        public void PlainSlots_FollowTheCheckResult()
        {
            SlotOutcome Slot(CheckResult result) => new SlotOutcome { ActionId = TestContent.Humanities, Result = result };
            Assert.AreEqual(StampKind.Great, StampRules.For(Slot(CheckResult.GreatSuccess)));
            Assert.AreEqual(StampKind.Success, StampRules.For(Slot(CheckResult.Success)));
            Assert.AreEqual(StampKind.Fail, StampRules.For(Slot(CheckResult.Failure)));

            // 다른 칸의 부상(습격 등)은 그 칸의 도장을 바꾸지 않는다 — 부상 도장은 탐험만
            var raided = Slot(CheckResult.Success);
            raided.WoundInfection = 5;
            Assert.AreEqual(StampKind.Success, StampRules.For(raided));
        }

        [Test]
        public void CraftSlots_StampOnlyWhenFinished()
        {
            SlotOutcome Craft(CraftStep step) => new SlotOutcome
            {
                ActionId = TestContent.Craft,
                Result = CheckResult.Success,
                Craft = new CraftOutcome { Step = step },
            };

            Assert.AreEqual(StampKind.None, StampRules.For(Craft(CraftStep.Started)), "착수: 아직 결과가 없다");
            Assert.AreEqual(StampKind.None, StampRules.For(Craft(CraftStep.Working)), "제작 중");
            Assert.AreEqual(StampKind.Success, StampRules.For(Craft(CraftStep.Done)));
            Assert.AreEqual(StampKind.Success, StampRules.For(Craft(CraftStep.Maintained)));
            Assert.AreEqual(StampKind.Great, StampRules.For(Craft(CraftStep.Fine)));
            Assert.AreEqual(StampKind.Fail, StampRules.For(Craft(CraftStep.Failed)));
            Assert.AreEqual(StampKind.Fail, StampRules.For(Craft(CraftStep.NoMaterials)));

            // "제작 중" 칸인데 이어 갈 제작이 없으면 보통 칸처럼 판정 결과를 따른다
            Assert.AreEqual(StampKind.Success, StampRules.For(Craft(CraftStep.None)));
        }

        [Test]
        public void NoAction_NoStamp()
        {
            Assert.AreEqual(StampKind.None, StampRules.For(null));
            Assert.AreEqual(StampKind.None, StampRules.For(new SlotOutcome { ActionId = "" }), "이벤트만 치른 빈 칸");
            Assert.AreEqual(StampKind.None, StampRules.ForExpedition(null, true, true));
        }

        /// <summary>헤드리스(자동) 탐험도 같은 규칙: 쓰러진 판·붙잡힌 판만 실패이고, 그 밖의 판은 새 부상이 없으면 성공이다.</summary>
        [Test]
        public void HeadlessRuns_FollowTheSameRule()
        {
            var db = TestContent.CreateDatabase();
            var runner = new HeadlessExpeditionRunner(db);
            var results = Enumerable.Range(1, 400).Select(seed => runner.Run(new ExpeditionRequest
            {
                LocationId = TestContent.Location,
                Seed = seed,
                Week = 30,
                TimeOfDay = seed % 2 == 0 ? ExpeditionTime.Day : ExpeditionTime.Night,
                Hp = 100,
            })).ToList();

            Assert.IsTrue(results.Any(r => r.Status == ExtractStatus.Down), "쓰러진 판이 섞여 있어야 한다");
            Assert.IsTrue(results.Any(r => r.Status != ExtractStatus.Down), "돌아온 판이 섞여 있어야 한다");
            foreach (var result in results)
            {
                var failed = result.Status == ExtractStatus.Down || result.Hostile != HostileOutcome.None;
                Assert.AreEqual(failed ? StampKind.Fail : StampKind.Success, StampRules.ForExpedition(result, false, false));
                if (!failed)
                {
                    Assert.AreEqual(StampKind.Injured, StampRules.ForExpedition(result, true, false), "돌아왔지만 새로 다쳤다");
                }
            }
        }
    }
}
