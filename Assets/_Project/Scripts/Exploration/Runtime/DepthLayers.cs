using System;
using System.Collections.Generic;
using UnityEngine;

namespace ApoGirl.Exploration.Runtime
{
    /// <summary>
    /// 탐험 단면도의 공간감 (2026-12-05, 시안 claude/exploration-depth-preview를 정식으로): 새 그림 없이 코드로 세 겹을 더한다.
    /// ① 앞쪽 바닥판 — 바닥 줄 아래에 카메라 쪽으로 다가오는 바닥(도트 디더 그러데이션), 줄눈은 카메라 가운데로 모인다(원근이 움직임)
    /// ② 천장 띠 — 천장 줄 위의 천장면 (바깥·옥상은 없음)
    /// ③ 앞 겹 — 화면 맨 앞을 지나가는 기둥·배관·물건 실루엣, 카메라보다 빨리 흐른다(시차). 주인공·좀비·사람 근처에서는 반투명
    /// 지역 × 공간(복도·방·지하·지하 방·바깥 길·옥상)마다 색·기둥·물건은 표 Resources/Art/exploration_depth.json (DepthTable).
    /// 지금 층(방)에 카메라가 있을 때만 보인다. 디버그 F10으로 켜고 끈다.
    /// </summary>
    public static class DepthLayers
    {
        /// <summary>켜져 있는가 (디버그 F10).</summary>
        public static bool On = true;

        /// <summary>
        /// 앞 겹이 가리면 안 되는 자리 (월드): 주인공 발, 지금 구역의 좀비·사람 — ExpeditionDirector가 매 프레임 채운다.
        /// </summary>
        public static readonly List<Vector3> Foci = new List<Vector3>();

        /// <summary>앞쪽 바닥판 깊이·천장 띠 높이 (유닛, 그림 화소를 PPU로).</summary>
        public static float FloorDepth => Table.FloorPx / ExplorationArt.PixelsPerUnit;
        public static float CeilingDepth => Table.CeilingPx / ExplorationArt.PixelsPerUnit;

        /// <summary>바닥판·천장 띠는 층 가리개(45) 바로 위, 앞 겹은 그보다 앞 (빛 선은 그 위).</summary>
        public const int PlaneOrder = 46;
        public const int FgOrder = 50;

        public static DepthTable Table => DepthTable.Current;

        private static Material _unlit;

        private static Material Unlit => _unlit != null ? _unlit : _unlit = Resources.Load<Material>("Art/exploration_fx_unlit");

        /// <summary>복도 한 층 (지하가 아닌 층).</summary>
        public static void Corridor(Transform parent, string locationId, float y, float length, float h, int seed)
            => Build(parent, "Depth_Corridor", Table.Find(locationId, DepthSpace.Corridor, ""), 0f, length, y, h, seed);

        /// <summary>깊은 곳(지하) 한 층.</summary>
        public static void Deep(Transform parent, string locationId, float y, float length, float h, int seed)
            => Build(parent, "Depth_Deep", Table.Find(locationId, DepthSpace.Deep, ""), 0f, length, y, h, seed);

        /// <summary>방 하나 (1점 투시 방의 옆벽 바깥 끝까지 덮는다). 깊은 곳 특별한 방은 DeepRoom 공간.</summary>
        public static void Room(Transform parent, string locationId, string templateId, bool deep, float width, float h, int seed)
            => Build(parent, "Depth_Room", Table.Find(locationId, deep ? DepthSpace.DeepRoom : DepthSpace.Room, templateId), -2.3f, width + 4.6f, 0f, h, seed, 1.5f);

        /// <summary>바깥 길 (진입로·탈출로).</summary>
        public static void Outdoor(Transform parent, string locationId, float width, float h, int seed)
            => Build(parent, "Depth_Outdoor", Table.Find(locationId, DepthSpace.Outdoor, ""), -6f, width + 12f, 0f, h, seed);

        /// <summary>옥상 한 층.</summary>
        public static void Rooftop(Transform parent, string locationId, float y, float length, float h, int seed)
            => Build(parent, "Depth_Rooftop", Table.Find(locationId, DepthSpace.Rooftop, ""), -0.6f, length + 1.2f, y, h, seed);

        /// <summary>
        /// 한 공간: 바닥판·천장 띠 → 기둥 → 앞 배관 → 물건. x0~x0+width가 바닥판, 기둥·물건은 margin 안쪽에만.
        /// </summary>
        private static void Build(Transform parent, string name, DepthStyle style, float x0, float width, float y, float h, int seed, float margin = 0f)
        {
            if (style == null)
            {
                return;
            }

            var group = Group(parent, name, new Rect(x0 - 20f, y - 0.2f, width + 40f, h + 0.4f));
            var random = new System.Random(seed);
            Planes(group, style, x0, width, y, h);

            var from = x0 + margin;
            var to = x0 + width - margin;
            if (!string.IsNullOrEmpty(style.Pillar) && style.PillarGap != null && style.PillarGap.Length >= 2 && style.PillarGap[0] > 0.5f)
            {
                for (var x = from + style.PillarStart + (float)random.NextDouble() * 3f; x < to - 2f; x += Range(style.PillarGap, random))
                {
                    Pillar(group, style, x, y, h);
                }
            }

            if (style.Overhead == "Pipe")
            {
                FrontPipe(group, style, x0, width, y, h, random);
            }

            if (style.Props != null && style.Props.Length > 0 && style.PropGap != null && style.PropGap.Length >= 2 && style.PropGap[0] > 0.5f)
            {
                for (var x = from + style.PropStart + (float)random.NextDouble() * 4f; x < to - 1.5f; x += Range(style.PropGap, random))
                {
                    Prop(group, style, style.Props[random.Next(style.Props.Length)], x, y, random);
                }
            }
        }

        private static float Range(float[] range, System.Random random) => range[0] + (float)random.NextDouble() * Mathf.Max(0f, range[1] - range[0]);

        private static Transform Group(Transform parent, string name, Rect bounds)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<DepthGroup>().Bounds = bounds;
            return go.transform;
        }

        /// <summary>앞쪽 바닥판(아래로 갈수록 가까워 어두워짐)·벽 밑 그늘·줄눈·바닥 칠 선, 천장 띠.</summary>
        private static void Planes(Transform group, DepthStyle style, float x0, float width, float y, float h)
        {
            var floor = DepthTable.ParseColor(style.Floor, new Color(0.6f, 0.56f, 0.5f));
            var top = y + 0.15f;   // 벽 밑(발 줄)부터: 바닥 슬래브의 검은 줄을 덮는다
            Gradient(group, "FrontFloor", FloorSprite, new Vector2(x0, top - FloorDepth), new Vector2(width, FloorDepth), floor);

            // 벽과 바닥이 만나는 곳의 그늘 한 줄
            Plane(group, "WallFoot", new Vector2(x0, top - 0.05f), new Vector2(width, 0.05f), floor * 0.5f);

            if (style.SeamGap > 0.3f)
            {
                var seams = new GameObject("FloorSeams");
                seams.transform.SetParent(group, false);
                var converge = seams.AddComponent<FloorSeams>();
                for (var x = x0 + style.SeamGap * 0.5f; x < x0 + width; x += style.SeamGap)
                {
                    var seam = Plane(seams.transform, "Seam", Vector2.zero, Vector2.one, floor * 0.6f);
                    seam.transform.localPosition = new Vector3(x, top, 0f);
                    seam.transform.localScale = new Vector3(0.045f, -FloorDepth, 1f);   // 위(벽 밑)에서 아래로
                    converge.Add(seam.transform, x);
                }
            }

            // 바닥 칠 선 (안전선·점자 블록·차선): 바닥판 위에서 LineAt만큼 내려온 자리, 점선이면 띄엄띄엄
            if (!string.IsNullOrEmpty(style.Line))
            {
                var lineColor = DepthTable.ParseColor(style.Line, Color.yellow);
                var lineY = top - FloorDepth * Mathf.Clamp01(style.LineAt);
                var thick = Mathf.Max(1f, style.LinePx) / ExplorationArt.PixelsPerUnit;
                if (style.LineDash > 0.1f)
                {
                    for (var x = x0; x < x0 + width; x += style.LineDash * 2f)
                    {
                        Plane(group, "FloorLine", new Vector2(x, lineY), new Vector2(style.LineDash, thick), lineColor);
                    }
                }
                else
                {
                    Plane(group, "FloorLine", new Vector2(x0, lineY), new Vector2(width, thick), lineColor);
                }
            }

            // 천장 띠: 천장 줄 위, 위로 갈수록 가까워 어두워짐 (빈 값이면 하늘 — 바깥·옥상)
            if (!string.IsNullOrEmpty(style.Ceiling))
            {
                Gradient(group, "CeilingBand", CeilingSprite, new Vector2(x0, y + h + 0.15f), new Vector2(width, CeilingDepth),
                    DepthTable.ParseColor(style.Ceiling, new Color(0.4f, 0.4f, 0.4f)));
            }
        }

        private static Sprite _floorSprite;
        private static Sprite _ceilingSprite;

        /// <summary>바닥판: 위(벽 밑) 밝음 → 아래(가까운 곳) 어두움.</summary>
        private static Sprite FloorSprite => _floorSprite != null ? _floorSprite : _floorSprite = DitherRamp(Table.FloorPx, 0.2f, 1f, "DepthFloorRamp");

        /// <summary>천장 띠: 아래(천장 줄) 밝음 → 위(가까운 곳) 어두움.</summary>
        private static Sprite CeilingSprite => _ceilingSprite != null ? _ceilingSprite : _ceilingSprite = DitherRamp(Table.CeilingPx, 0.85f, 0.25f, "DepthCeilingRamp");

        /// <summary>
        /// 세로 그러데이션을 몇 단계 밝기로 줄이고 단계 사이를 4×4 베이어 디더로 메운 4화소 폭 타일 (점 필터 — 도트 격자 그대로).
        /// bottom·top은 맨 아래·맨 위 화소의 밝기.
        /// </summary>
        private static Sprite DitherRamp(int height, float bottom, float top, string name)
        {
            const int levels = 6;
            int[,] bayer = { { 0, 8, 2, 10 }, { 12, 4, 14, 6 }, { 3, 11, 1, 9 }, { 15, 7, 13, 5 } };
            height = Mathf.Max(2, height);
            var tex = new Texture2D(4, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat, name = name };
            for (var py = 0; py < height; py++)
            {
                var v = Mathf.Lerp(bottom, top, py / (float)(height - 1));
                var scaled = v * levels;
                var low = Mathf.Floor(scaled);
                for (var px = 0; px < 4; px++)
                {
                    var threshold = (bayer[py % 4, px] + 0.5f) / 16f;
                    var level = scaled - low > threshold ? low + 1f : low;
                    var g = Mathf.Clamp01(level / levels);
                    tex.SetPixel(px, py, new Color(g, g, g, 1f));
                }
            }

            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, 4, height), Vector2.zero, ExplorationArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            return sprite;
        }

        private static void Gradient(Transform group, string name, Sprite sprite, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(group, false);
            go.transform.localPosition = position;
            var renderer = ExplorationArt.Lit(go.AddComponent<SpriteRenderer>());
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = size;
            renderer.color = color;
            renderer.sortingOrder = PlaneOrder;
        }

        private static GameObject Plane(Transform parent, string name, Vector2 position, Vector2 size, Color color)
            => BuildingView.Rect(parent, name, position, size, color, PlaneOrder);

        /// <summary>
        /// 앞 겹 기둥 (Pillar 값):
        /// Beam = 바닥판 끝에서 천장 띠 끝까지 가는 기둥 + 머리의 보 (학교·관공서) · Column = 굵은 콘크리트 기둥, 넓어지는 머리와 발 (지하·창고·역)
        /// Square = 가는 각기둥 (빌라·약국) · Pole = 화면 위로 넘어가는 전봇대와 변압기 통 (바깥 길).
        /// </summary>
        private static void Pillar(Transform group, DepthStyle style, float x, float y, float h)
        {
            var silhouette = SilhouetteOf(style);
            var bottom = y + 0.15f - FloorDepth;
            var top = string.IsNullOrEmpty(style.Ceiling) ? y + h + 4f : y + h + 0.15f + CeilingDepth;
            var pillar = new GameObject("FgPillar");
            pillar.transform.SetParent(group, false);
            pillar.transform.localPosition = new Vector3(x, 0f, 0f);
            switch (style.Pillar)
            {
                case "Column":
                {
                    const float width = 1.15f;
                    Block(pillar.transform, "Shaft", new Vector2(-width * 0.5f, bottom), new Vector2(width, top - bottom), silhouette);
                    Block(pillar.transform, "Capital", new Vector2(-width * 0.8f, top - 0.3f), new Vector2(width * 1.6f, 0.3f), silhouette);
                    Block(pillar.transform, "Foot", new Vector2(-width * 0.62f, bottom), new Vector2(width * 1.24f, 0.25f), silhouette);
                    Rim(style, pillar.transform, new Vector2(width * 0.5f - Px(2f), bottom + 0.25f), new Vector2(Px(2f), top - bottom - 0.55f));
                    break;
                }

                case "Square":
                {
                    const float width = 0.5f;
                    Block(pillar.transform, "Shaft", new Vector2(-width * 0.5f, bottom), new Vector2(width, top - bottom), silhouette);
                    Rim(style, pillar.transform, new Vector2(width * 0.5f - Px(2f), bottom), new Vector2(Px(2f), top - bottom));
                    break;
                }

                case "Pole":
                {
                    // 완목은 하늘에서 십자가처럼 읽혀 뺐다 — 기둥은 화면 위로 넘어가고 변압기 통만 단다
                    const float width = 0.26f;
                    var poleTop = y + h + 14f;
                    Block(pillar.transform, "Pole", new Vector2(-width * 0.5f, bottom), new Vector2(width, poleTop - bottom), silhouette);
                    Block(pillar.transform, "Box", new Vector2(width * 0.5f, y + h + 0.6f), new Vector2(0.3f, 0.5f), silhouette);
                    break;
                }

                default:   // Beam
                {
                    const float width = 0.7f;
                    Block(pillar.transform, "Shaft", new Vector2(-width * 0.5f, bottom), new Vector2(width, top - bottom), silhouette);
                    Block(pillar.transform, "Beam", new Vector2(-width * 0.9f, top - 0.45f), new Vector2(width * 1.8f, 0.45f), silhouette);
                    Rim(style, pillar.transform, new Vector2(width * 0.5f - Px(2f), bottom), new Vector2(Px(2f), top - bottom - 0.45f));
                    break;
                }
            }

            Parallax(pillar, x, Table.PillarParallax);
        }

        /// <summary>화면 앞 천장 띠를 가로지르는 굵은 배관 한 줄과 걸쇠 (길어서 반투명 대상에서 빠진다).</summary>
        private static void FrontPipe(Transform group, DepthStyle style, float x0, float width, float y, float h, System.Random random)
        {
            var silhouette = SilhouetteOf(style);
            var pipeY = y + h + 0.15f + CeilingDepth * 0.35f;
            var center = x0 + width * 0.5f;
            var half = width * 0.5f + 40f;
            var pipe = new GameObject("FgPipe");
            pipe.transform.SetParent(group, false);
            pipe.transform.localPosition = new Vector3(center, 0f, 0f);
            Block(pipe.transform, "Pipe", new Vector2(-half, pipeY), new Vector2(half * 2f, 0.2f), silhouette);
            Rim(style, pipe.transform, new Vector2(-half, pipeY + 0.2f - Px(2f)), new Vector2(half * 2f, Px(2f)));
            for (var x = -half + 2f; x < half; x += 4.5f + (float)random.NextDouble() * 1.5f)
            {
                Block(pipe.transform, "Hanger", new Vector2(x, pipeY + 0.2f), new Vector2(0.08f, CeilingDepth * 0.65f + 0.05f), silhouette);
                Block(pipe.transform, "Clamp", new Vector2(x - 0.07f, pipeY - 0.03f), new Vector2(0.22f, 0.26f), silhouette);
            }

            Parallax(pipe, center, Table.PillarParallax * 0.9f);
        }

        /// <summary>앞쪽 바닥에 놓인 물건 실루엣: PropScale배(너무 크면 MaxPropHeight에 맞춤), 바닥판 아래쪽(가까운 곳)에 선다.</summary>
        private static void Prop(Transform group, DepthStyle style, string key, float x, float y, System.Random random)
        {
            var sprite = ExplorationArt.Get(key);
            if (sprite == null)
            {
                return;
            }

            var scale = style.PropScale > 0f ? style.PropScale : 1.5f;
            var height = sprite.bounds.size.y * scale;
            if (Table.MaxPropHeight > 0f && height > Table.MaxPropHeight)
            {
                scale *= Table.MaxPropHeight / height;
            }

            var go = new GameObject("FgProp_" + key);
            go.transform.SetParent(group, false);
            go.transform.localPosition = new Vector3(x, y + 0.15f - FloorDepth * (0.75f + (float)random.NextDouble() * 0.2f), 0f);
            go.transform.localScale = new Vector3(random.Next(2) == 0 ? scale : -scale, scale, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = DepthTable.ParseColor(string.IsNullOrEmpty(style.PropSilhouette) ? Table.PropSilhouette : style.PropSilhouette, Color.black);
            renderer.sortingOrder = FgOrder;
            if (Unlit != null)
            {
                renderer.sharedMaterial = Unlit;
            }

            Parallax(go, x, Table.PropParallax);
        }

        /// <summary>모서리에 닿은 희미한 빛 선 (표의 Rim 색이 있을 때만, 실루엣 앞에).</summary>
        private static void Rim(DepthStyle style, Transform parent, Vector2 position, Vector2 size)
        {
            if (!string.IsNullOrEmpty(style.Rim))
            {
                Block(parent, "Rim", position, size, DepthTable.ParseColor(style.Rim, Color.gray)).sortingOrder = FgOrder + 1;
            }
        }

        /// <summary>기둥·배관 실루엣 색: 표 줄에 있으면 그것, 없으면 표 전체 값.</summary>
        private static Color SilhouetteOf(DepthStyle style)
            => DepthTable.ParseColor(string.IsNullOrEmpty(style.Silhouette) ? Table.Silhouette : style.Silhouette, Color.black);

        private static float Px(float pixels) => pixels / ExplorationArt.PixelsPerUnit;

        private static SpriteRenderer Block(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = BuildingView.Square;
            renderer.color = color;
            renderer.sortingOrder = FgOrder;
            if (Unlit != null)
            {
                renderer.sharedMaterial = Unlit;
            }

            return renderer;
        }

        private static void Parallax(GameObject go, float centerX, float factor)
        {
            // 자리를 먼저 정한 뒤 붙인다 (ParallaxLayer.Awake가 그 자리를 기준으로 삼는다)
            var layer = go.AddComponent<ParallaxLayer>();
            layer.Factor = factor;
            layer.CenterX = centerX;
        }
    }

    /// <summary>공간 종류 (표의 Space 값).</summary>
    public enum DepthSpace
    {
        Corridor,
        Room,
        Deep,
        DeepRoom,
        Outdoor,
        Rooftop,
    }

    /// <summary>표 한 줄: 한 지역(들)·한 공간의 바닥·천장·기둥·물건.</summary>
    [Serializable]
    public sealed class DepthStyle
    {
        /// <summary>표를 읽는 사람을 위한 이름 (코드는 쓰지 않는다).</summary>
        public string Name = "";

        /// <summary>지역 ID에 들어 있는 글자, 쉼표로 여럿. 비면 모든 지역 (위에서부터 맞는 첫 줄).</summary>
        public string Location = "";

        /// <summary>Corridor · Room · Deep · DeepRoom · Outdoor · Rooftop.</summary>
        public string Space = "Corridor";

        /// <summary>방 템플릿 ID에 들어 있는 글자 (Room·DeepRoom만). 비면 모든 방.</summary>
        public string Template = "";

        /// <summary>앞쪽 바닥판 색 (#RRGGBB, 빛을 받는다 — 위가 이 색, 아래로 갈수록 어두움).</summary>
        public string Floor = "#9E8F78";

        /// <summary>천장 띠 색. 비면 천장 띠 없음 (하늘).</summary>
        public string Ceiling = "#6B6660";

        /// <summary>바닥 줄눈 간격 (유닛). 0이면 줄눈 없음.</summary>
        public float SeamGap = 2.2f;

        /// <summary>바닥 칠 선 색 (안전선·점자 블록·차선). 비면 없음.</summary>
        public string Line = "";

        /// <summary>칠 선 자리: 바닥판 위에서 아래로 몇 할 (0 = 벽 밑, 1 = 맨 앞).</summary>
        public float LineAt = 0.32f;

        /// <summary>칠 선 굵기 (화소).</summary>
        public float LinePx = 2f;

        /// <summary>점선 한 칸 길이 (유닛). 0이면 이어진 선.</summary>
        public float LineDash;

        /// <summary>앞 겹 기둥: "" 없음 · Beam · Column · Square · Pole.</summary>
        public string Pillar = "";

        /// <summary>기둥 간격 [최소, 최대] (유닛), 첫 기둥 자리.</summary>
        public float[] PillarGap = { 14f, 20f };
        public float PillarStart = 6f;

        /// <summary>화면 앞 천장 쪽: "" 없음 · Pipe (배관 한 줄).</summary>
        public string Overhead = "";

        /// <summary>기둥·배관 모서리 빛 선 색 (어두운 곳에서 모양이 읽히게). 비면 없음.</summary>
        public string Rim = "";

        /// <summary>이 줄만의 기둥·배관·물건 실루엣 색 (낮 하늘 아래처럼 새까마면 떠 보이는 곳). 비면 표 전체 값.</summary>
        public string Silhouette = "";
        public string PropSilhouette = "";

        /// <summary>앞에 놓을 물건 그림 키 (실루엣으로 모양이 읽히는 것만).</summary>
        public string[] Props = Array.Empty<string>();

        /// <summary>물건 간격 [최소, 최대] (유닛), 첫 물건 자리, 크기 배율.</summary>
        public float[] PropGap = { 9f, 17f };
        public float PropStart = 8f;
        public float PropScale = 1.5f;
    }

    /// <summary>공간감 표 (Resources/Art/exploration_depth.json). 탐험마다 다시 읽는다 (Reload).</summary>
    [Serializable]
    public sealed class DepthTable
    {
        /// <summary>앞쪽 바닥판 깊이·천장 띠 높이 (그림 화소 — 도트 격자에 맞춘다).</summary>
        public int FloorPx = 42;
        public int CeilingPx = 22;

        /// <summary>주인공·좀비 근처 앞 겹의 불투명도, 그 거리 (유닛).</summary>
        public float NearAlpha = 0.28f;
        public float NearRange = 1.2f;

        /// <summary>시차: 음수 = 카메라보다 빨리 흐름 (가까움).</summary>
        public float PillarParallax = -0.55f;
        public float PropParallax = -0.4f;

        /// <summary>물건 실루엣 최대 높이 (유닛) — 큰 그림(차·소파)이 화면을 덮지 않게.</summary>
        public float MaxPropHeight = 1.9f;

        /// <summary>
        /// 기둥·배관 실루엣 색과 물건 실루엣 색 (빛을 받지 않는 재질). 거의 검정이어야 밤에 주변보다 밝게 뜨지 않는다.
        /// </summary>
        public string Silhouette = "#000001";
        public string PropSilhouette = "#030304";

        public DepthStyle[] Styles = Array.Empty<DepthStyle>();

        private static DepthTable _current;

        public static DepthTable Current => _current ?? Reload();

        public static DepthTable Reload()
        {
            var asset = Resources.Load<TextAsset>("Art/exploration_depth");
            _current = asset != null ? JsonUtility.FromJson<DepthTable>(asset.text) ?? new DepthTable() : new DepthTable();
            return _current;
        }

        /// <summary>맞는 첫 줄 (없으면 null — 그 공간에는 아무것도 더하지 않는다).</summary>
        public DepthStyle Find(string locationId, DepthSpace space, string templateId)
        {
            var name = space.ToString();
            foreach (var style in Styles)
            {
                if (style == null || style.Space != name)
                {
                    continue;
                }

                var place = string.IsNullOrEmpty(style.Location)
                    || Array.Exists(style.Location.Split(','), part => !string.IsNullOrEmpty(locationId) && locationId.Contains(part.Trim()));
                var template = string.IsNullOrEmpty(style.Template) || (!string.IsNullOrEmpty(templateId) && templateId.Contains(style.Template));
                if (place && template)
                {
                    return style;
                }
            }

            return null;
        }

        public static Color ParseColor(string hex, Color fallback) => ColorUtility.TryParseHtmlString(hex ?? "", out var c) ? c : fallback;
    }

    /// <summary>
    /// 앞 겹 묶음: 카메라가 이 층(방) 안에 있을 때만 보인다 — 층 가리개보다 앞에 그리므로 다른 층 것은 숨긴다.
    /// </summary>
    public sealed class DepthGroup : MonoBehaviour
    {
        public Rect Bounds;
        private SpriteRenderer[] _renderers;
        private bool _shown = true;

        public bool Shown => _shown;

        private void LateUpdate()
        {
            var cam = ParallaxLayer.ViewCamera != null ? ParallaxLayer.ViewCamera : Camera.main;
            if (cam == null || transform.parent == null)
            {
                return;
            }

            var local = transform.parent.InverseTransformPoint(cam.transform.position);
            var show = DepthLayers.On && Bounds.Contains(new Vector2(local.x, local.y));
            if (show != _shown || _renderers == null)
            {
                _shown = show;
                _renderers = GetComponentsInChildren<SpriteRenderer>(true);
                foreach (var renderer in _renderers)
                {
                    renderer.enabled = show;
                }
            }

            if (show)
            {
                FadeNearFoci();
            }
        }

        /// <summary>앞 겹(기둥·물건)이 주인공·좀비·사람을 가리면 반투명하게 (화면에 보이는 자리 기준).</summary>
        private void FadeNearFoci()
        {
            var table = DepthLayers.Table;
            var step = Time.unscaledDeltaTime * 5f;
            foreach (var renderer in _renderers)
            {
                if (renderer == null || renderer.sortingOrder < DepthLayers.FgOrder)
                {
                    continue;   // 바닥판·천장 띠는 그대로
                }

                var bounds = renderer.bounds;
                if (bounds.size.x > 6f)
                {
                    continue;   // 화면을 가로지르는 배관은 늘 머리 위라 그대로
                }

                var near = false;
                foreach (var focus in DepthLayers.Foci)
                {
                    if (focus.x > bounds.min.x - table.NearRange && focus.x < bounds.max.x + table.NearRange)
                    {
                        near = true;
                        break;
                    }
                }

                var c = renderer.color;
                c.a = Mathf.MoveTowards(c.a, near ? table.NearAlpha : 1f, step);
                renderer.color = c;
            }
        }
    }

    /// <summary>
    /// 앞쪽 바닥판 줄눈: 위 끝(벽 밑)은 제자리, 아래 끝(가까운 곳)은 카메라 가운데에서 멀수록 바깥으로 벌어진다 — 1점 투시.
    /// </summary>
    public sealed class FloorSeams : MonoBehaviour
    {
        /// <summary>가까운 끝이 카메라에서 떨어진 거리의 몇 배만큼 벌어지는가.</summary>
        public float Spread = 0.3f;

        private readonly List<(Transform Seam, float X)> _seams = new List<(Transform, float)>();

        public void Add(Transform seam, float x) => _seams.Add((seam, x));

        private void LateUpdate()
        {
            var cam = ParallaxLayer.ViewCamera != null ? ParallaxLayer.ViewCamera : Camera.main;
            if (cam == null || transform.parent == null || !DepthLayers.On)
            {
                return;
            }

            var group = transform.parent.GetComponent<DepthGroup>();
            if (group != null && !group.Shown)
            {
                return;
            }

            var camX = transform.InverseTransformPoint(cam.transform.position).x;
            var depth = DepthLayers.FloorDepth;
            foreach (var (seam, x) in _seams)
            {
                // 아래로 뻗은 줄(0,-1)을 반시계로 돌리면 아래 끝이 오른쪽으로: 카메라보다 오른쪽 줄은 오른쪽으로 벌어진다
                var offset = (x - camX) * Spread;
                var angle = Mathf.Atan2(offset, depth) * Mathf.Rad2Deg;
                seam.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }
}
