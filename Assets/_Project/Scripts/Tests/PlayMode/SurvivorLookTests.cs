using System.Linq;
using ApoGirl.Exploration.Runtime;
using NUnit.Framework;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>
    /// 적대 생존자 겉모습 (exploration_art.json SurvivorLooks·SurvivorPlaces): 정수장은 군인만, 다른 곳은 교복·등산복·트레이닝복.
    /// </summary>
    public sealed class SurvivorLookTests
    {
        private static readonly string[] Poses = { "idle_", "walk_", "run_", "hit_", "pushed_", "stun_" };

        [Test]
        public void Waterworks_HasOnlySoldiers()
        {
            CollectionAssert.AreEqual(new[] { "soldier" }, ExplorationArt.SurvivorLooks("LOC_WATERWORKS").ToArray());
        }

        [Test]
        public void OtherPlaces_HaveNoSoldier()
        {
            foreach (var place in new[] { "LOC_STORE", "LOC_PHARMACY", "LOC_RESIDENTIAL", "LOC_SUBWAY", null })
            {
                CollectionAssert.AreEqual(new[] { "survivor", "hiker", "woman" }, ExplorationArt.SurvivorLooks(place).ToArray(), place);
            }
        }

        [Test]
        public void EveryLook_HasEveryPose_AtTheSameScale()
        {
            // 동작 프레임 수는 파일 수로 센다 — 묶음이 하나라도 빠지면 그 동작에서 그림이 사라진다
            foreach (var look in new[] { "hiker", "woman", "soldier" })
            {
                foreach (var pose in Poses)
                {
                    var key = look + "_" + pose;
                    Assert.AreEqual(ExplorationArt.FrameCount("survivor_" + pose, 0), ExplorationArt.FrameCount(key, 0), key);
                    var sprite = ExplorationArt.Get(key + "0");
                    Assert.AreEqual(36f, sprite.pixelsPerUnit, 0.01f, key + " 화소 크기가 주인공과 같다");
                    Assert.AreEqual(0f, sprite.pivot.y, 0.01f, key + " 발이 바닥 줄");
                }
            }

            Assert.AreEqual(32, ExplorationArt.FrameCount("hiker_sit_", 0));
            Assert.AreEqual(32, ExplorationArt.FrameCount("woman_phone_", 0));
        }
    }
}
