using ApoGirl.Exploration.Runtime;
using NUnit.Framework;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>
    /// 가방 메는 방식 (exploration_art.json Bags): 장바구니는 가까운 쪽 어깨에 걸어 몸 앞 겹에 그리고,
    /// 낮은 자세에서는 짧은 끈 그림을 쓴다. 배낭은 줄이 없어 예전처럼 등 뒤 겹.
    /// </summary>
    public sealed class BagStyleTests
    {
        [Test]
        public void Tote_HangsInFront_BackpacksStayBehind()
        {
            var tote = ExplorationArt.BagStyle("tote");
            Assert.IsNotNull(tote);
            Assert.IsTrue(tote.Front, "장바구니는 몸 앞 겹");
            Assert.Less(tote.Tilt, 1f, "매단 가방은 몸보다 덜 기운다");
            foreach (var kind in new[] { "school", "hiking", "rucksack", "frame" })
            {
                Assert.IsNull(ExplorationArt.BagStyle(kind), kind);
            }
        }

        [Test]
        public void Tote_UsesShortStrap_InLowPoses_ForEveryColor()
        {
            var tote = ExplorationArt.BagStyle("tote");
            for (var seed = 0; seed < ExplorationArt.BagColors.Length; seed++)
            {
                var key = ExplorationArt.BagKey("tote", seed);
                StringAssert.StartsWith("bag_tote_", key);
                Assert.AreEqual(key, ExplorationArt.BagSprite(key, tote, "player_uniform_none_walk_3").name);
                Assert.AreEqual(key, ExplorationArt.BagSprite(key, tote, "player_uniform_club_taped_attack_3").name);
                Assert.AreEqual(key + "_short", ExplorationArt.BagSprite(key, tote, "player_uniform_club_taped_crouch_12").name);
                Assert.AreEqual(key + "_short", ExplorationArt.BagSprite(key, tote, "player_winter_none_hide_23").name);
            }
        }

        [Test]
        public void MissingFrameKey_FallsBackToTheNormalSprite()
        {
            var tote = ExplorationArt.BagStyle("tote");
            Assert.AreEqual("bag_tote", ExplorationArt.BagSprite("bag_tote", tote, null).name);
            Assert.AreEqual("bag_tote", ExplorationArt.BagSprite("bag_tote", tote, "").name);
            Assert.AreEqual("bag_school", ExplorationArt.BagSprite("bag_school", null, "player_uniform_none_crouch_0").name);
        }
    }
}
