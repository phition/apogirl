using ApoGirl.Presentation.Screens;
using NUnit.Framework;
using UnityEngine;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>
    /// 허브 조명 빛 계산 (HubLightModel, 사용자 결정 2026-12-08 A안): 낮·밤, 잠긴 방, 전력·정전, 문틈 빛, 들고 다니는 촛불.
    /// 1층에 방 둘(A 0~150, B 170~320)과 그 사이 계단실(150~170)만 있는 작은 단면도로 본다.
    /// </summary>
    public sealed class HubLightModelTests
    {
        private const float FloorZero = 456f;
        private const float FloorHeight = 120f;
        private const float MidY = FloorZero - 50f;

        private static HubLightModel Model(HubLightingConfig config = null) =>
            new HubLightModel(config ?? new HubLightingConfig(), 320f, FloorHeight, FloorZero, 150f, 20f,
                new[] { (0, 0f, 150f), (0, 170f, 150f) });

        private static HubLightScene Scene(bool night, bool power = true)
        {
            var scene = new HubLightScene { Night = night, PowerOn = power, Restored = true };
            scene.Rooms.Add(new HubLightScene.Room { Id = "A", Floor = 0, X = 0f, Width = 150f, Open = true });
            scene.Rooms.Add(new HubLightScene.Room { Id = "B", Floor = 0, X = 170f, Width = 150f, Open = true });
            return scene;
        }

        private static float Level(HubLightModel model, float x, float y)
        {
            var c = model.Sample(model.Light, x, y);
            return Mathf.Max(c.r, Mathf.Max(c.g, c.b));
        }

        [Test]
        public void Night_PoweredOccupiedRoom_CeilingOn_EmptyRoomStaysDark()
        {
            var model = Model();
            var scene = Scene(night: true);
            scene.Rooms[0].Occupied = true;
            scene.Rooms[0].CeilingX.Add(75f);
            scene.Rooms[1].CeilingX.Add(245f);
            model.Compute(scene);

            var lit = Level(model, 75f, FloorZero - 100f);
            var empty = Level(model, 245f, FloorZero - 100f);
            Assert.Greater(lit, empty + 0.2f, "사람이 있는 방만 천장등이 켜진다");
            Assert.Less(empty, 0.3f, "빈 방은 밤 바탕 그대로");
        }

        [Test]
        public void Outage_CeilingOff_CandleAndExitSignStay()
        {
            var model = Model();
            var powered = Scene(night: true);
            powered.Rooms[0].Occupied = true;
            powered.Rooms[0].CeilingX.Add(75f);
            model.Compute(powered);
            var poweredLevel = Level(model, 75f, FloorZero - 100f);

            var outage = Scene(night: true, power: false);
            outage.Outage = true;
            outage.Rooms[0].Occupied = true;
            outage.Rooms[0].CeilingX.Add(75f);
            outage.Rooms[1].Lights = new[]
            {
                new HubRoomLightDef { X = 30f, Y = 60f, Color = "#4cff8a", Intensity = 0.75f, Radius = 34f, When = "Night", Power = "Restored", NeedsOpen = false },
            };
            model.Compute(outage);

            Assert.Less(Level(model, 75f, FloorZero - 100f), poweredLevel, "정전이면 천장등이 꺼진다");
            var candleY = FloorZero - new HubLightingConfig().Candle.Height;
            Assert.Greater(Level(model, 75f, candleY), Level(model, 10f, candleY), "사람이 있는 방에는 촛불");
            var sign = model.Sample(model.Light, 200f, FloorZero - 8f - 60f);
            Assert.Greater(sign.g, sign.r + 0.2f, "고친 적 있는 발전기면 비상구 표시등은 초록으로 남는다");
        }

        [Test]
        public void Day_LockedRoom_IsDarkerThanOpenRoom()
        {
            var model = Model();
            var scene = Scene(night: false);
            scene.Rooms[1].Open = false;
            model.Compute(scene);

            Assert.Greater(Level(model, 75f, MidY), Level(model, 245f, MidY) * 2f, "잠긴 방은 낮에도 어둡다");
        }

        [Test]
        public void Light_StaysInsideItsRoom()
        {
            var model = Model();
            var scene = Scene(night: true);
            scene.Rooms[0].Occupied = true;
            scene.Rooms[0].CeilingX.Add(140f);
            model.Compute(scene);
            var stairs = Level(model, 160f, FloorZero - 110f);

            var dark = Scene(night: true);
            model.Compute(dark);
            Assert.AreEqual(Level(model, 160f, FloorZero - 110f), stairs, 0.001f, "벽 너머 계단실까지 번지지 않는다");
        }

        [Test]
        public void OpenDoor_LeaksLightIntoDarkerSide()
        {
            var model = Model();
            var closed = Scene(night: true);
            closed.Rooms[0].Occupied = true;
            closed.Rooms[0].Lantern = new Vector2(140f, 20f);
            closed.Doors.Add(new HubLightScene.Door { Floor = 0, X = 150f, Open = false });
            model.Compute(closed);
            var shut = Level(model, 160f, FloorZero - 36f);

            var open = Scene(night: true);
            open.Rooms[0].Occupied = true;
            open.Rooms[0].Lantern = new Vector2(140f, 20f);
            open.Doors.Add(new HubLightScene.Door { Floor = 0, X = 150f, Open = true });
            var dynamic = model.Compute(open);

            Assert.Greater(Level(model, 160f, FloorZero - 36f), shut + 0.02f, "열린 문으로 빛이 샌다");
            Assert.IsTrue(dynamic);
        }

        [Test]
        public void NoPowerNight_Carrier_LightsAroundThem()
        {
            var model = Model();
            var scene = Scene(night: true, power: false);
            model.Compute(scene);
            var y = FloorZero - new HubLightingConfig().Carried.Height;
            var before = Level(model, 245f, y);

            scene.Carriers.Add(new HubLightScene.Carrier { Floor = 0, X = 245f });
            var dynamic = model.Compute(scene);

            Assert.Greater(Level(model, 245f, y), before + 0.1f, "걷는 사람은 촛불을 든다");
            Assert.IsTrue(dynamic, "움직이는 빛이니 계속 다시 그린다");
        }

        [Test]
        public void Night_OuterWallDarkens_YardBeyondIsLeftToSky()
        {
            var model = new HubLightModel(new HubLightingConfig(), 320f, FloorHeight, FloorZero, 150f, 20f,
                new[] { (0, 0f, 150f), (0, 170f, 150f) }, outerWall: 8f);
            model.Compute(Scene(night: true));
            var cy = model.Height - 10;

            // x = −5: 바깥 벽돌 벽 (껍데기) / x = −11: 벽 너머 마당
            Assert.IsFalse(model.IsOutside(3, cy), "바깥 벽은 건물 껍데기");
            Assert.Less(Level(model, -5f, FloorZero - 20f), 0.5f, "밤에는 바깥 벽도 어둡다");
            Assert.IsTrue(model.IsOutside(0, cy), "벽 너머는 하늘·마당 그림이 맡는다");
        }

        [Test]
        public void Overlay_FullLightIsClear_DarkIsCovered_OutsideOnlyGlows()
        {
            var model = Model();
            Assert.AreEqual(0, model.Overlay(1f, 1f, 1f).a, "세기 1 = 그림 그대로");
            Assert.Greater(model.Overlay(0f, 0f, 0f).a, 200, "세기 0 = 어둠으로 거의 덮임");
            Assert.AreEqual(0, model.Overlay(0f, 0f, 0f, darken: false).a, "건물 밖은 어둡게 덮지 않는다");
        }
    }
}
