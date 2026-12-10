using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Rules;
using ApoGirl.Presentation.Art;
using ApoGirl.Presentation.Audio;
using ApoGirl.Presentation.Screens;
using NUnit.Framework;
using UnityEngine;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>
    /// 허브 방 해금 연출의 셈(HubRevealModel)과, 연출·하루 보고 도장이 쓰는 그림·소리가 실제로 있는지 (사용자 결정 2026-12-09).
    /// </summary>
    public sealed class HubRevealTests
    {
        private static readonly Rect Room = new Rect(400f, 500f, 300f, 240f);

        [Test]
        public void NewlyOpened_OnlyRoomsThatWereLocked_InOrder_Capped()
        {
            var order = new[] { "A", "B", "C", "D", "E" };
            var before = new HashSet<string> { "A" };
            var now = new HashSet<string> { "A", "C", "B", "E", "D" };
            CollectionAssert.AreEqual(new[] { "B", "C", "D" }, HubRevealModel.NewlyOpened(before, now, order, 3), "단면도 차례대로, 세 방까지만");
            CollectionAssert.AreEqual(new[] { "B", "C", "D", "E" }, HubRevealModel.NewlyOpened(before, now, order, 9));
            CollectionAssert.IsEmpty(HubRevealModel.NewlyOpened(now, now, order, 3), "이미 열려 있던 방은 연출하지 않는다");
            CollectionAssert.IsEmpty(HubRevealModel.NewlyOpened(now, before, order, 3), "닫힌 방은 연출하지 않는다");
            CollectionAssert.IsEmpty(HubRevealModel.NewlyOpened(null, now, order, 3), "처음 지을 때(불러온 판)는 비교할 것이 없다");
        }

        [Test]
        public void Light_PoolOnTheRoom_FadesOut_ConeOnlyAbove()
        {
            var config = new HubRevealConfig();
            var source = HubRevealModel.Source(Room, 1920f, config);
            Assert.AreEqual(0f, source.y, 0.001f, "광원은 화면 위 끝");
            Assert.That(source.x, Is.InRange(Room.center.x, 960f), "방 위에서 화면 가운데 쪽으로 기운다");

            Assert.AreEqual(1f, HubRevealModel.Light(Room.center.x, Room.center.y, Room, source, config), 0.001f, "방 가운데는 환하다");
            Assert.That(HubRevealModel.Light(Room.xMin + 8f, Room.yMin + 8f, Room, source, config), Is.GreaterThan(0.25f), "방 구석에도 빛이 닿는다");
            Assert.AreEqual(0f, HubRevealModel.Light(40f, 1000f, Room, source, config), 0.001f, "먼 곳은 어둡다");
            Assert.AreEqual(0f, HubRevealModel.Light(Room.center.x, Room.yMax + 400f, Room, source, config), 0.001f, "방 아래로는 빛 줄기가 없다");

            // 빛 줄기: 광원과 방 사이 한가운데는 옅게 밝고, 줄기 밖은 어둡다
            var midY = Room.center.y * 0.4f;
            var beamX = Mathf.Lerp(source.x, Room.center.x, 0.4f);
            var beam = HubRevealModel.Light(beamX, midY, Room, source, config);
            Assert.That(beam, Is.GreaterThan(0.05f).And.LessThanOrEqualTo(config.ConeStrength + 0.001f));
            Assert.AreEqual(0f, HubRevealModel.Light(beamX + 700f, midY, Room, source, config), 0.001f);

            config.ConeStrength = 0f;
            Assert.AreEqual(0f, HubRevealModel.Light(beamX, midY, Room, source, config), 0.001f, "줄기를 끄면 웅덩이만");
        }

        [Test]
        public void Alpha_FollowsVeilAndLamp_WithLinearCorrection()
        {
            const float darkness = 0.8f;
            Assert.AreEqual(0f, HubRevealModel.Alpha(darkness, 0f, 0f, 0f, 2.2f), 0.001f, "막이 걷혀 있으면 투명");
            Assert.AreEqual(0f, HubRevealModel.Alpha(darkness, 1f, 1f, 1f, 2.2f), 0.001f, "불이 켜진 자리는 투명");
            Assert.AreEqual(1f - Mathf.Pow(0.2f, 2.2f), HubRevealModel.Alpha(darkness, 1f, 0f, 1f, 2.2f), 0.001f, "빛이 없는 자리: 보이는 어둠 0.8을 선형 색공간 알파로");
            Assert.AreEqual(darkness, HubRevealModel.Alpha(darkness, 1f, 0f, 1f, 1f), 0.001f, "감마 색공간이면 그대로");
            Assert.AreEqual(HubRevealModel.Alpha(darkness, 1f, 0f, 1f, 2.2f), HubRevealModel.Alpha(darkness, 1f, 1f, 0f, 2.2f), 0.001f, "불이 꺼져 있으면 방도 어둡다");
            Assert.Less(HubRevealModel.Alpha(darkness, 0.5f, 0f, 0f, 2.2f), HubRevealModel.Alpha(darkness, 1f, 0f, 0f, 2.2f), "어두워지는 중");
        }

        [Test]
        public void Flicker_EndsFullyLit()
        {
            Assert.AreEqual(1f, HubRevealModel.Flicker(0f), 0.001f, "탁 켜진다");
            Assert.AreEqual(1f, HubRevealModel.Flicker(1f), 0.001f);
            Assert.IsTrue(Enumerable.Range(0, 20).Any(i => HubRevealModel.Flicker(i / 20f) < 0.5f), "한 번은 꺼질 듯 어두워진다");
        }

        [Test]
        public void RevealTable_IsLoaded_AndItsSoundExists()
        {
            var config = HubSectionConfig.Load().Reveal;
            Assert.IsTrue(config.Enabled);
            Assert.That(config.Darkness, Is.InRange(0.3f, 1f));
            Assert.Greater(config.MaxRooms, 0);
            Assert.Greater(config.Hold, config.HoldFast, "빠름·이벤트만에서는 더 짧게 머문다");
            Assert.IsNotNull(Sound.Clip(config.Sound), "방 해금 효과음: " + config.Sound);
        }

        [Test]
        public void StampTable_HasAnImageForEveryKind_AndItsSoundExists()
        {
            var config = DayStampConfig.Load();
            foreach (var kind in new[] { StampKind.Success, StampKind.Great, StampKind.Fail, StampKind.Injured })
            {
                var def = config.For(kind);
                Assert.IsNotNull(def, kind + " 도장 줄");
                Assert.IsNotNull(StoryArt.Load(def.Image), kind + " 도장 그림: " + def.Image);
            }

            Assert.IsNull(config.For(StampKind.None), "도장 없는 칸");
            Assert.AreEqual(4, config.Stamps.Select(s => s.Image).Distinct().Count(), "도장마다 다른 그림");
            Assert.IsNotNull(Sound.Clip(config.Sound), "도장 효과음: " + config.Sound);
            Assert.Greater(config.StartScale, 1f, "크게 떠 있다가 떨어진다");
        }
    }
}
