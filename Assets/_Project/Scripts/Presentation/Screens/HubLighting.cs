using System;
using System.Collections.Generic;
using UnityEngine;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 허브 단면도 조명 설정 (hub_section.json의 "Lighting", 사용자 결정 2026-12-08 A안).
    /// 빛은 그림 픽셀 단위로 계산해 Cell 크기 칸의 빛 지도로 단면도 위에 덮는다 (경계는 칸을 따르고 밝기는 부드럽게).
    /// 세기 1 = 그림 그대로, 0 = 어둠 색(DarkColor)으로 MaxDark만큼 덮임.
    /// </summary>
    [Serializable]
    public sealed class HubLightingConfig
    {
        /// <summary>실내 바탕 빛: 창 없는 방·창 있는 방·계단실·건물 밖(바깥 벽·지붕 턱), 잠긴 방 배율, 색.</summary>
        [Serializable]
        public sealed class AmbientDef
        {
            public float Room = 0.9f;
            public float WindowRoom = 1f;
            public float Stairs = 0.85f;
            public float Outside = 1f;
            public float LockedScale = 0.75f;
            public string Color = "#ffffff";

            /// <summary>비·눈 오는 날의 배율.</summary>
            public float WetScale = 0.85f;
        }

        /// <summary>창으로 드는 빛줄기 (낮 햇빛·밤 달빛). Slant = 한 칸 내려갈 때 옆으로 가는 양 (양수 = 오른쪽 아래).</summary>
        [Serializable]
        public sealed class WindowDef
        {
            public string SunColor = "#ffe2b0";
            public float SunIntensity = 0.2f;
            public float SunSlant = 0.45f;
            public string MoonColor = "#9fb4e6";
            public float MoonIntensity = 0.16f;
            public float MoonSlant = -0.3f;

            /// <summary>빛줄기가 바닥까지 가며 옅어지는 정도 (0 = 그대로, 1 = 바닥에서 0).</summary>
            public float Fade = 0.7f;

            /// <summary>줄기 양옆이 옅어지는 폭 (줄기 폭에 대한 비율, 0 = 칼같은 경계, 1 = 가운데만 온전).</summary>
            public float Soft = 0.6f;

            /// <summary>판자를 덧댄 창·비 오는 날의 배율.</summary>
            public float PlankScale = 0.35f;
            public float WetScale = 0.3f;
        }

        /// <summary>점 광원 하나의 모양 (천장등·랜턴·촛불·들고 다니는 촛불).</summary>
        [Serializable]
        public sealed class LampDef
        {
            public string Color = "#ffffff";
            public float Intensity = 1f;
            public float Radius = 60f;

            /// <summary>세로로 늘이는 배율 (천장등은 아래로 길게).</summary>
            public float Stretch = 1f;

            /// <summary>일렁임 세기 (0 = 없음).</summary>
            public float Flicker;

            /// <summary>바닥에서 빛 가운데까지 (그림 픽셀). 천장등은 쓰지 않는다 (천장 바로 아래).</summary>
            public float Height = 30f;
        }

        /// <summary>문이 열리면 밝은 쪽 빛이 어두운 쪽으로 새어 든다.</summary>
        [Serializable]
        public sealed class LeakDef
        {
            public float Radius = 70f;
            public float Strength = 0.75f;

            /// <summary>두 쪽 밝기 차가 이보다 작으면 새지 않는다.</summary>
            public float MinDifference = 0.12f;
        }

        /// <summary>캐릭터: 발에서 Height 위의 빛으로 색을 칠한다, 그림자.</summary>
        [Serializable]
        public sealed class ActorDef
        {
            public float Height = 30f;
            public float Response = 1.1f;
            public float MinTint = 0.28f;

            /// <summary>발밑 그림자: 폭(그림 픽셀), 진하기, 가장 센 광원 반대쪽으로 늘이는 최대 길이.</summary>
            public float ShadowWidth = 26f;
            public float ShadowAlpha = 0.45f;
            public float ShadowStretch = 18f;

            /// <summary>이만큼 이상 밝은 광원이 곁에 있어야 그림자가 한쪽으로 늘어난다.</summary>
            public float ShadowLightMin = 0.25f;
        }

        public bool Enabled = true;

        /// <summary>빛 지도 한 칸 (그림 픽셀).</summary>
        public int Cell = 2;

        /// <summary>상태가 바뀔 때 빛이 따라가는 시간(초), 움직이는 빛·일렁임이 있을 때 다시 그리는 횟수(초당).</summary>
        public float Transition = 0.6f;
        public float UpdateHz = 15f;

        /// <summary>세기 0일 때 덮는 어둠의 진하기와 색, 색 있는 빛이 그림을 물들이는 정도, 1을 넘는 빛의 번짐.</summary>
        public float MaxDark = 0.88f;
        public string DarkColor = "#060a18";
        public float TintStrength = 0.35f;
        public float GlowStrength = 0.5f;

        /// <summary>
        /// 선형 색공간 보정: UI는 선형으로 섞여 덮개 짙기 a가 화면 밝기를 (1 − a)^0.45만 줄인다.
        /// 눈에 보이는 어둠 d를 내려면 a = 1 − (1 − d)^AlphaGamma (감마 색공간 프로젝트면 1).
        /// </summary>
        public float AlphaGamma = 2.2f;

        public AmbientDef Day = new AmbientDef { LockedScale = 0.12f };
        public AmbientDef Night = new AmbientDef { Room = 0.14f, WindowRoom = 0.22f, Stairs = 0.1f, Outside = 0.3f, LockedScale = 0.35f, Color = "#8696c8", WetScale = 0.8f };

        /// <summary>정전(발전기 고장) 밤의 바탕 배율 (전력이 원래 없던 밤보다 짙다).</summary>
        public float OutageScale = 0.8f;

        /// <summary>정전 직후 천장등이 깜빡이다 꺼지는 시간(초)과 초당 깜빡임.</summary>
        public float OutageFlickerSeconds = 1.6f;
        public float OutageFlickerRate = 9f;

        public WindowDef Window = new WindowDef();

        /// <summary>천장등: 이 소품 자리에 켜고(없으면 방 폭 Spacing마다 하나씩 천장 가운데에), 전력이 있고 사람이 있는 열린 방만.</summary>
        public LampDef Ceiling = new LampDef { Color = "#fff1d6", Intensity = 1f, Radius = 95f, Stretch = 1.15f };
        public List<string> CeilingProps = new List<string> { "prop_ceiling_lamp" };
        public float CeilingSpacing = 110f;

        /// <summary>거처 랜턴 (ShelterProps의 이 소품 자리), 전력 없는 밤 사람 있는 방의 촛불, 걷는 사람이 드는 촛불.</summary>
        public LampDef Lantern = new LampDef { Color = "#ffb060", Intensity = 1f, Radius = 72f, Flicker = 0.1f, Height = 12f };
        public string LanternProp = "decor_lantern";
        public LampDef Candle = new LampDef { Color = "#ffa04a", Intensity = 0.8f, Radius = 46f, Flicker = 0.16f, Height = 34f };
        public LampDef Carried = new LampDef { Color = "#ffa850", Intensity = 0.7f, Radius = 42f, Flicker = 0.14f, Height = 32f };

        public LeakDef Leak = new LeakDef();
        public ActorDef Actor = new ActorDef();

        public static Color ParseColor(string hex, Color fallback)
        {
            return !string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out var color) ? color : fallback;
        }
    }

    /// <summary>방에 놓인 빛 (hub_section.json 방마다 "Lights"): 비상구 표시등·기기 화면 등.</summary>
    [Serializable]
    public sealed class HubRoomLightDef
    {
        /// <summary>방 왼쪽에서 (그림 픽셀), 바닥선에서 빛 가운데까지 높이.</summary>
        public float X;
        public float Y;
        public string Color = "#ffffff";
        public float Intensity = 0.5f;
        public float Radius = 30f;
        public float Stretch = 1f;
        public float Flicker;

        /// <summary>Night = 밤에만, Always = 낮에도.</summary>
        public string When = "Night";

        /// <summary>
        /// 전력 조건: Any(늘) · On(발전기가 돌 때) · Off(전력이 없을 때 — 복구 전이거나 정전) · Outage(정전 때만)
        /// · Restored(발전기를 한 번이라도 고친 뒤 — 배터리 비상등).
        /// </summary>
        public string Power = "Any";

        /// <summary>이 전기 기기가 켜져 있을 때만 (BalanceConfig.Appliances ID).</summary>
        public string Appliance = "";

        /// <summary>방이 열려 있어야 켜지는가.</summary>
        public bool NeedsOpen = true;
    }

    /// <summary>조명 계산에 넣는 지금 상황 (HubSectionView가 상태를 읽어 채운다, 규칙은 모른다).</summary>
    public sealed class HubLightScene
    {
        public bool Night;
        public bool Wet;

        /// <summary>발전기가 돈다 / 정전(고장) / 한 번이라도 고쳤다.</summary>
        public bool PowerOn;
        public bool Outage;
        public bool Restored;

        /// <summary>정전 직후 깜빡이는 중이면 천장등 세기 (0~1, 음수 = 깜빡임 없음).</summary>
        public float OutageFlicker = -1f;

        public float Time;
        public readonly List<Room> Rooms = new List<Room>();
        public readonly List<Door> Doors = new List<Door>();
        public readonly List<Carrier> Carriers = new List<Carrier>();
        public readonly HashSet<string> Appliances = new HashSet<string>();

        public sealed class Room
        {
            public string Id = "";
            public int Floor;
            public float X;
            public float Width;
            public bool Open;
            public bool Occupied;
            public bool Shelter;
            public bool Planked;

            /// <summary>창 (가운데 X·위·아래·폭, 방 왼쪽 기준이 아니라 단면도 기준 그림 픽셀).</summary>
            public readonly List<Rect> Windows = new List<Rect>();

            /// <summary>천장등 자리 (단면도 기준 X).</summary>
            public readonly List<float> CeilingX = new List<float>();

            /// <summary>거처 랜턴 자리 (단면도 기준 X, 바닥선에서 높이). 거처가 아니면 null.</summary>
            public Vector2? Lantern;
            public HubRoomLightDef[] Lights = Array.Empty<HubRoomLightDef>();
        }

        public struct Door
        {
            public int Floor;
            public float X;
            public bool Open;
        }

        public struct Carrier
        {
            public int Floor;
            public float X;
            public float Phase;
        }
    }

    /// <summary>
    /// 허브 조명 계산 (UI를 모르는 순수 계산): 단면도 모양을 받아 칸마다 빛(RGB, 1 = 그림 그대로)을 채우고,
    /// 빛 지도를 덮을 색(어둠 + 빛 물듦)으로 바꾼다. 빛은 제 방(층·방 폭) 안에만 퍼지고, 열린 문으로만 이웃 방에 샌다.
    /// </summary>
    public sealed class HubLightModel
    {
        private const int RegionOutside = -1;
        private const int RegionStairs = -2;

        /// <summary>건물 껍데기: 바깥 벽돌 벽·맨 위층 천장 위 턱 (바깥 바탕 빛으로 어두워진다, 방 빛은 닿지 않는다).</summary>
        private const int RegionShell = -3;

        private readonly HubLightingConfig _config;
        private readonly float _floorHeight;
        private readonly float _floorZero;
        private readonly float _stairsX;
        private readonly float _stairsWidth;
        private readonly int[] _region;
        private readonly int[] _regionFloor;
        private readonly List<(int Floor, float X0, float X1)> _rooms = new List<(int, float, float)>();
        private readonly Color _dark;

        public readonly float X0;
        public readonly float Y0;
        public readonly int Width;
        public readonly int Height;
        public readonly int Cell;

        /// <summary>칸마다 빛 (R, G, B 이어서).</summary>
        public readonly float[] Light;

        /// <summary>
        /// 단면도 모양: 건물 폭, 층 높이, 1층 바닥선(위에서부터 그림 픽셀), 계단실, 방(층·왼쪽·폭 — HubLightScene.Rooms와 같은 차례).
        /// 빛 지도는 바깥 벽까지 덮도록 건물 양옆 Margin, 맨 위층 천장 위 Top만큼 넓힌다.
        /// 건물 양옆 OuterWall 폭(바깥 벽돌 벽)과 천장 위 Top 띠는 껍데기로 어두워지고, 그 밖(마당·하늘)은 덮지 않는다.
        /// </summary>
        public HubLightModel(HubLightingConfig config, float buildingWidth, float floorHeight, float floorZeroBottom, float stairsX, float stairsWidth,
            IEnumerable<(int Floor, float X, float Width)> rooms, float margin = 12f, float top = 6f, float outerWall = 0f)
        {
            _config = config ?? new HubLightingConfig();
            Cell = Mathf.Max(1, _config.Cell);
            _floorHeight = floorHeight;
            _floorZero = floorZeroBottom;
            _stairsX = stairsX;
            _stairsWidth = stairsWidth;
            foreach (var room in rooms)
            {
                _rooms.Add((room.Floor, room.X, room.X + room.Width));
            }

            X0 = -margin;
            Y0 = floorZeroBottom - floorHeight * 3 - top;
            Width = Mathf.CeilToInt((buildingWidth + margin * 2) / Cell);
            Height = Mathf.CeilToInt((floorZeroBottom - Y0) / Cell);
            Light = new float[Width * Height * 3];
            _region = new int[Width * Height];
            _regionFloor = new int[Width * Height];
            _dark = HubLightingConfig.ParseColor(_config.DarkColor, new Color(0.02f, 0.04f, 0.09f));

            for (var cy = 0; cy < Height; cy++)
            {
                for (var cx = 0; cx < Width; cx++)
                {
                    var (x, y) = CellCenter(cx, cy);
                    var floor = FloorAt(y);
                    var index = cy * Width + cx;
                    _regionFloor[index] = floor;
                    var inShell = x >= -outerWall && x < buildingWidth + outerWall && y >= Y0 && y < floorZeroBottom;
                    _region[index] = floor >= 0 && x >= 0f && x < buildingWidth ? RegionAt(floor, x)
                        : inShell ? RegionShell
                        : RegionOutside;
                }
            }
        }

        public (float X, float Y) CellCenter(int cx, int cy) => (X0 + (cx + 0.5f) * Cell, Y0 + (cy + 0.5f) * Cell);

        /// <summary>건물 밖 칸인가 — 바깥은 하늘·마당 그림(HubSkyView·밤 색조)이 맡으니 덮개는 빛 번짐만 그린다.</summary>
        public bool IsOutside(int cx, int cy) => _region[cy * Width + cx] == RegionOutside;

        /// <summary>그 높이가 몇 층 안인가 (건물 위·아래 밖이면 −1).</summary>
        public int FloorAt(float y)
        {
            var fromBottom = _floorZero - y;
            if (fromBottom < 0f)
            {
                return -1;
            }

            var floor = (int)(fromBottom / _floorHeight);
            return floor > 2 ? -1 : floor;
        }

        public float FloorBottom(int floor) => _floorZero - floor * _floorHeight;

        private int RegionAt(int floor, float x)
        {
            if (x >= _stairsX && x < _stairsX + _stairsWidth)
            {
                return RegionStairs;
            }

            for (var i = 0; i < _rooms.Count; i++)
            {
                var room = _rooms[i];
                if (room.Floor == floor && x >= room.X0 && x < room.X1)
                {
                    return i;
                }
            }

            return RegionStairs;   // 방이 없는 틈은 복도처럼
        }

        /// <summary>그 자리의 방 번호 (Rooms 차례), 계단실이면 −2, 건물 밖이면 −1.</summary>
        public int RegionOf(int floor, float x) => floor < 0 ? RegionOutside : RegionAt(floor, x);

        /// <summary>빛을 다 채운다. 움직이는 빛·일렁임이 있으면 true (자주 다시 그려야 한다).</summary>
        public bool Compute(HubLightScene scene)
        {
            var dynamic = false;
            var ambient = scene.Night ? _config.Night : _config.Day;
            var ambientColor = HubLightingConfig.ParseColor(ambient.Color, Color.white);
            var wet = scene.Wet ? ambient.WetScale : 1f;
            var outage = scene.Night && scene.Outage ? _config.OutageScale : 1f;

            // 1) 바탕
            var roomLevel = new float[scene.Rooms.Count];
            for (var i = 0; i < scene.Rooms.Count; i++)
            {
                var room = scene.Rooms[i];
                var level = room.Windows.Count > 0 ? ambient.WindowRoom : ambient.Room;
                roomLevel[i] = level * (room.Open ? 1f : ambient.LockedScale) * wet * outage;
            }

            for (var index = 0; index < _region.Length; index++)
            {
                var region = _region[index];
                var level = region >= 0 && region < roomLevel.Length ? roomLevel[region]
                    : region == RegionStairs ? ambient.Stairs * wet * outage
                    : ambient.Outside * wet;   // 껍데기·바깥 (바깥은 그릴 때 어둡게 덮지 않는다)
                Light[index * 3] = ambientColor.r * level;
                Light[index * 3 + 1] = ambientColor.g * level;
                Light[index * 3 + 2] = ambientColor.b * level;
            }

            // 2) 방마다 빛
            for (var i = 0; i < scene.Rooms.Count; i++)
            {
                dynamic |= AddRoomLights(scene, i);
            }

            // 3) 들고 다니는 촛불 (그 사람이 있는 방·계단실 안)
            if (scene.Night && !scene.PowerOn)
            {
                foreach (var carrier in scene.Carriers)
                {
                    var region = RegionOf(carrier.Floor, carrier.X);
                    var (x0, x1) = RegionSpan(carrier.Floor, region);
                    AddPoint(_config.Carried, carrier.X, FloorBottom(carrier.Floor) - _config.Carried.Height, carrier.Floor, x0, x1, scene.Time, carrier.Phase);
                    dynamic = true;
                }
            }

            // 4) 열린 문으로 새는 빛 (바탕·방 빛을 다 채운 뒤, 두 쪽 밝기를 비교)
            foreach (var door in scene.Doors)
            {
                if (door.Open)
                {
                    AddLeak(door);
                    dynamic = true;
                }
            }

            return dynamic || scene.OutageFlicker >= 0f;
        }

        private bool AddRoomLights(HubLightScene scene, int index)
        {
            var room = scene.Rooms[index];
            var floor = room.Floor;
            var x0 = room.X;
            var x1 = room.X + room.Width;
            var top = FloorBottom(floor) - _floorHeight;
            var dynamic = false;

            // 창: 낮 햇빛·밤 달빛 줄기
            var window = _config.Window;
            foreach (var rect in room.Windows)
            {
                var scale = (room.Planked ? window.PlankScale : 1f) * (scene.Wet ? window.WetScale : 1f) * (room.Open ? 1f : 0.6f);
                if (scene.Night)
                {
                    AddShaft(rect, floor, x0, x1, HubLightingConfig.ParseColor(window.MoonColor, Color.white), window.MoonIntensity * scale, window.MoonSlant);
                }
                else
                {
                    AddShaft(rect, floor, x0, x1, HubLightingConfig.ParseColor(window.SunColor, Color.white), window.SunIntensity * scale, window.SunSlant);
                }
            }

            if (!room.Open)
            {
                // 잠긴 방은 창빛만 (비상등·기기도 없다)
                dynamic |= AddDataLights(scene, room, true);
                return dynamic;
            }

            if (scene.Night)
            {
                // 천장등: 전력이 있고 사람이 있는 방 (정전 직후엔 깜빡이다 꺼진다)
                var ceilingOn = room.Occupied && (scene.PowerOn || scene.OutageFlicker >= 0f);
                if (ceilingOn)
                {
                    var factor = scene.PowerOn ? 1f : scene.OutageFlicker;
                    foreach (var x in room.CeilingX)
                    {
                        AddPoint(_config.Ceiling, x, top + 8f, floor, x0, x1, scene.Time, x, factor);
                    }
                }

                if (room.Lantern.HasValue)
                {
                    var lantern = room.Lantern.Value;
                    AddPoint(_config.Lantern, lantern.x, FloorBottom(floor) - 8f - lantern.y, floor, x0, x1, scene.Time, lantern.x);
                    dynamic = true;
                }
                else if (room.Occupied && !scene.PowerOn)
                {
                    // 전력이 없는 밤, 사람이 있는 방에는 촛불 하나
                    var x = room.X + room.Width * 0.5f;
                    AddPoint(_config.Candle, x, FloorBottom(floor) - _config.Candle.Height, floor, x0, x1, scene.Time, x);
                    dynamic = true;
                }
            }

            dynamic |= AddDataLights(scene, room, false);
            return dynamic;
        }

        private bool AddDataLights(HubLightScene scene, HubLightScene.Room room, bool lockedOnly)
        {
            var dynamic = false;
            if (room.Lights == null)
            {
                return false;
            }

            foreach (var light in room.Lights)
            {
                if (light == null || (lockedOnly && light.NeedsOpen) || !IsOn(scene, room, light))
                {
                    continue;
                }

                var lamp = new HubLightingConfig.LampDef
                {
                    Color = light.Color, Intensity = light.Intensity, Radius = light.Radius, Stretch = light.Stretch, Flicker = light.Flicker,
                };
                var x = room.X + light.X;
                AddPoint(lamp, x, FloorBottom(room.Floor) - 8f - light.Y, room.Floor, room.X, room.X + room.Width, scene.Time, x);
                dynamic |= light.Flicker > 0f;
            }

            return dynamic;
        }

        /// <summary>방에 놓인 빛이 지금 켜져 있는가.</summary>
        public static bool IsOn(HubLightScene scene, HubLightScene.Room room, HubRoomLightDef light)
        {
            if (light.NeedsOpen && !room.Open)
            {
                return false;
            }

            if (light.When != "Always" && !scene.Night)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(light.Appliance) && !scene.Appliances.Contains(light.Appliance))
            {
                return false;
            }

            switch (light.Power)
            {
                case "On": return scene.PowerOn;
                case "Off": return !scene.PowerOn;
                case "Outage": return scene.Outage;
                case "Restored": return scene.Restored;
                default: return true;
            }
        }

        private (float X0, float X1) RegionSpan(int floor, int region)
        {
            if (region >= 0 && region < _rooms.Count)
            {
                return (_rooms[region].X0, _rooms[region].X1);
            }

            return (_stairsX, _stairsX + _stairsWidth);
        }

        /// <summary>점 광원: 같은 층, X0~X1 안에만 (벽을 넘지 않는다).</summary>
        public void AddPoint(HubLightingConfig.LampDef lamp, float lx, float ly, int floor, float x0, float x1, float time, float phase, float factor = 1f)
        {
            var color = HubLightingConfig.ParseColor(lamp.Color, Color.white);
            var intensity = lamp.Intensity * factor * Flicker(lamp.Flicker, time, phase);
            if (intensity <= 0f || lamp.Radius <= 0f)
            {
                return;
            }

            var top = FloorBottom(floor) - _floorHeight;
            var bottom = FloorBottom(floor);
            var stretch = Mathf.Max(0.1f, lamp.Stretch);
            ForEachCell(Mathf.Max(x0, lx - lamp.Radius), Mathf.Min(x1, lx + lamp.Radius), Mathf.Max(top, ly - lamp.Radius * stretch), Mathf.Min(bottom, ly + lamp.Radius * stretch),
                (index, x, y) =>
                {
                    var dx = x - lx;
                    var dy = (y - ly) / stretch;
                    var d = Mathf.Sqrt(dx * dx + dy * dy) / lamp.Radius;
                    if (d >= 1f)
                    {
                        return;
                    }

                    var f = (1f - d) * (1f - d) * intensity;
                    Add(index, color, f);
                });
        }

        /// <summary>창 빛줄기: 창에서 바닥까지 비스듬한 띠, 바닥으로 갈수록 옅다.</summary>
        private void AddShaft(Rect window, int floor, float x0, float x1, Color color, float intensity, float slant)
        {
            if (intensity <= 0f)
            {
                return;
            }

            var bottom = FloorBottom(floor) - 6f;
            var length = Mathf.Max(1f, bottom - window.yMin);
            var reach = Mathf.Abs(slant) * length;
            ForEachCell(Mathf.Max(x0, window.xMin - reach), Mathf.Min(x1, window.xMax + reach), window.yMin, bottom, (index, x, y) =>
            {
                var below = Mathf.Max(0f, y - window.yMax);
                var offset = below * slant;
                if (x < window.xMin + offset || x >= window.xMax + offset)
                {
                    return;
                }

                // 가장자리는 Soft만큼 옅어진다 (줄기 폭에 대한 비율, 0 = 칼같은 경계)
                var edge = 1f;
                var soft = _config.Window.Soft;
                if (soft > 0f)
                {
                    var u = (x - (window.xMin + offset)) / Mathf.Max(1f, window.width);
                    edge = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(u, 1f - u) / (soft * 0.5f)));
                }

                var f = intensity * edge * (1f - _config.Window.Fade * Mathf.Clamp01((y - window.yMin) / length));
                Add(index, color, f);
            });
        }

        /// <summary>열린 문: 더 밝은 쪽의 빛이 문 높이로 어두운 쪽에 부채꼴로 샌다.</summary>
        private void AddLeak(HubLightScene.Door door)
        {
            var leak = _config.Leak;
            var bottom = FloorBottom(door.Floor) - 6f;
            var y = bottom - 30f;
            var left = SampleLevel(door.X - 8f, y);
            var right = SampleLevel(door.X + 8f, y);
            if (Mathf.Abs(left.Level - right.Level) < leak.MinDifference)
            {
                return;
            }

            var toRight = left.Level > right.Level;
            var source = toRight ? left.Color : right.Color;
            var level = Mathf.Abs(left.Level - right.Level) * leak.Strength;
            var region = RegionOf(door.Floor, toRight ? door.X + 4f : door.X - 4f);
            var (sx0, sx1) = RegionSpan(door.Floor, region);
            var x0 = toRight ? door.X : sx0;
            var x1 = toRight ? sx1 : door.X;
            var top = bottom - 72f;
            ForEachCell(x0, x1, top, bottom, (index, x, cy) =>
            {
                var dx = Mathf.Abs(x - door.X);
                var dy = Mathf.Abs(cy - y);
                // 부채꼴: 문에서 멀어질수록 위아래로 퍼지고 옅어진다
                if (dy > 30f + dx * 0.5f)
                {
                    return;
                }

                var d = dx / leak.Radius;
                if (d >= 1f)
                {
                    return;
                }

                Add(index, source, (1f - d) * (1f - d) * level);
            });
        }

        private (float Level, Color Color) SampleLevel(float x, float y)
        {
            var cx = Mathf.Clamp((int)((x - X0) / Cell), 0, Width - 1);
            var cy = Mathf.Clamp((int)((y - Y0) / Cell), 0, Height - 1);
            var i = (cy * Width + cx) * 3;
            var r = Light[i];
            var g = Light[i + 1];
            var b = Light[i + 2];
            var level = Mathf.Max(r, Mathf.Max(g, b));
            return (level, level > 0f ? new Color(r / level, g / level, b / level) : Color.black);
        }

        /// <summary>그 자리의 빛 (캐릭터 색칠용, 빛 지도에서 읽는다).</summary>
        public Color Sample(float[] light, float x, float y)
        {
            var cx = Mathf.Clamp((int)((x - X0) / Cell), 0, Width - 1);
            var cy = Mathf.Clamp((int)((y - Y0) / Cell), 0, Height - 1);
            var i = (cy * Width + cx) * 3;
            return new Color(light[i], light[i + 1], light[i + 2]);
        }

        private void ForEachCell(float x0, float x1, float y0, float y1, Action<int, float, float> visit)
        {
            var cx0 = Mathf.Max(0, Mathf.FloorToInt((x0 - X0) / Cell));
            var cx1 = Mathf.Min(Width - 1, Mathf.CeilToInt((x1 - X0) / Cell) - 1);
            var cy0 = Mathf.Max(0, Mathf.FloorToInt((y0 - Y0) / Cell));
            var cy1 = Mathf.Min(Height - 1, Mathf.CeilToInt((y1 - Y0) / Cell) - 1);
            for (var cy = cy0; cy <= cy1; cy++)
            {
                for (var cx = cx0; cx <= cx1; cx++)
                {
                    var (x, y) = CellCenter(cx, cy);
                    if (x < x0 || x >= x1 || y < y0 || y >= y1)
                    {
                        continue;
                    }

                    visit(cy * Width + cx, x, y);
                }
            }
        }

        private void Add(int index, Color color, float amount)
        {
            Light[index * 3] += color.r * amount;
            Light[index * 3 + 1] += color.g * amount;
            Light[index * 3 + 2] += color.b * amount;
        }

        /// <summary>일렁임: 몇 개의 사인을 겹친 1 ± amp.</summary>
        public static float Flicker(float amp, float time, float phase)
        {
            if (amp <= 0f)
            {
                return 1f;
            }

            var n = Mathf.Sin(time * 7.3f + phase) * 0.5f + Mathf.Sin(time * 13.1f + phase * 2.1f) * 0.3f + Mathf.Sin(time * 23.7f + phase * 3.3f) * 0.2f;
            return Mathf.Max(0f, 1f + amp * n);
        }

        /// <summary>빛 한 칸을 덮을 색으로: 어두운 만큼 어둠 색, 색 있는 빛은 그 색으로 조금 물들이고, 1을 넘는 빛은 번진다.</summary>
        public Color32 Overlay(float r, float g, float b, bool darken = true)
        {
            var level = Mathf.Max(r, Mathf.Max(g, b));
            var darkA = darken ? Mathf.Clamp01(1f - level) * _config.MaxDark : 0f;
            var tintA = 0f;
            var hue = Color.black;
            if (level > 0.001f)
            {
                hue = new Color(r / level, g / level, b / level);
                var chroma = 1f - Mathf.Min(hue.r, Mathf.Min(hue.g, hue.b));
                tintA = Mathf.Clamp01(_config.TintStrength * chroma * Mathf.Min(level, 1f) + _config.GlowStrength * Mathf.Max(0f, level - 1f));
            }

            var gamma = Mathf.Max(1f, _config.AlphaGamma);
            // 보정은 어둠에만: 밝은 색으로 섞는 물듦·번짐은 선형에서 오히려 세게 보이니 그대로 둔다
            darkA = 1f - Mathf.Pow(1f - Mathf.Clamp01(darkA), gamma);
            var a = darkA + tintA * (1f - darkA);
            if (a <= 0.0001f)
            {
                return new Color32(0, 0, 0, 0);
            }

            var tintShare = tintA * (1f - darkA);
            var cr = (_dark.r * darkA + hue.r * tintShare) / a;
            var cg = (_dark.g * darkA + hue.g * tintShare) / a;
            var cb = (_dark.b * darkA + hue.b * tintShare) / a;
            return new Color32((byte)(Mathf.Clamp01(cr) * 255f), (byte)(Mathf.Clamp01(cg) * 255f), (byte)(Mathf.Clamp01(cb) * 255f), (byte)(Mathf.Clamp01(a) * 255f));
        }
    }
}
