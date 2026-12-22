using ApoGirl.Exploration.Runtime;
using NUnit.Framework;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>무기 겹치기: 겹쳐 그리는 차림은 무기를 드는 모든 프레임에 손 자리와 무기 그림이 있어야 한다 (없으면 무기가 사라진다).</summary>
    public sealed class WeaponOverlayTests
    {
        private static readonly string[] Outfits = { "uniform", "winter", "padding", "summer", "guard", "riot", "magazine", "matpad", "plated" };
        private static readonly string[] Weapons = { "bat", "pipe", "mop", "baton", "club", "club_taped", "club_rebar" };
        private static readonly string[] Held = { "idle", "walk", "run", "crouch", "exhausted", "hurt" };

        [Test]
        public void EveryHeldFrame_HasHandAndWeaponSprite()
        {
            var overlays = 0;
            foreach (var outfit in Outfits)
            {
                foreach (var weapon in Weapons)
                {
                    var attack = ExplorationArt.OverlayAttackPrefix(outfit, weapon);
                    if (attack == null)
                    {
                        continue;
                    }

                    overlays++;
                    Assert.IsTrue(ExplorationArt.HasPixel(ExplorationArt.FistKey(outfit)), outfit + " 주먹 그림");
                    Check(attack + "attack_", weapon);
                    foreach (var action in Held)
                    {
                        Check($"player_{outfit}_none_{action}_", weapon);
                    }
                }
            }

            Assert.AreEqual(Outfits.Length * Weapons.Length, overlays, "모든 옷 × 무기를 겹쳐 그린다");
        }

        private static void Check(string prefix, string weapon)
        {
            var count = ExplorationArt.FrameCount(prefix, 0);
            Assert.Greater(count, 1, prefix);
            for (var i = 0; i < count; i++)
            {
                Assert.IsTrue(ExplorationArt.TryGetHand(prefix + i, weapon, out var pose), prefix + i + " 손 자리");
                Assert.IsTrue(ExplorationArt.HasPixel($"weapon_{weapon}_{pose.Direction}"), $"weapon_{weapon}_{pose.Direction}");
                Assert.IsTrue(ExplorationArt.TryGetBackAnchor(prefix + i, out _, out _), prefix + i + " 가방 자리");
            }
        }
    }
}
