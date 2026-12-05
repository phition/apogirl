using UnityEngine;

namespace ApoGirl.Exploration.Runtime
{
    /// <summary>
    /// 시안 (브랜치 claude/exploration-depth-preview): 2D 단면도에 깊이감을 더한다. 새 그림 없이 코드로.
    /// ① 앞쪽 바닥판 — 바닥 줄 아래(예전엔 층 가리개의 검은 곳)에 카메라 쪽으로 다가오는 바닥, 줄눈은 카메라 가운데로 모인다(원근이 움직임)
    /// ② 천장 띠 — 천장 줄 위에 어두운 천장면
    /// ③ 앞 겹 — 화면 맨 앞을 지나가는 기둥과 소품 실루엣, 카메라보다 빨리 흐른다(시차)
    /// 지금 층(방)에 카메라가 있을 때만 보인다. 디버그 F10으로 켜고 끈다.
    /// </summary>
    public static class DepthPreview
    {
        /// <summary>켜져 있는가 (F10).</summary>
        public static bool On = true;

        /// <summary>앞쪽 바닥판 깊이·천장 띠 높이 (그림 화소 — 도트 격자에 맞춘다).</summary>
        private const int FloorPx = 42;
        private const int CeilingPx = 22;

        /// <summary>앞쪽 바닥판 깊이·천장 띠 높이 (유닛).</summary>
        public const float FloorDepth = FloorPx / ExplorationArt.PixelsPerUnit;
        public const float CeilingDepth = CeilingPx / ExplorationArt.PixelsPerUnit;

        /// <summary>주인공 발 자리 (월드). 앞 겹이 이 근처를 가리면 반투명해진다 — ExpeditionDirector가 매 프레임 채운다.</summary>
        public static Vector3 Focus;

        /// <summary>주인공 근처 앞 겹의 불투명도, 그 거리 (유닛).</summary>
        public const float NearAlpha = 0.28f;
        public const float NearRange = 1.2f;

        /// <summary>바닥판·천장 띠는 층 가리개(45) 바로 위, 앞 겹은 그보다 앞.</summary>
        private const int PlaneOrder = 46;
        private const int FgOrder = 50;

        private const float PillarParallax = -0.55f;
        private const float PropParallax = -0.4f;

        // 빛을 받지 않으니 밤에는 주변보다 밝게 뜬다 — 거의 검정으로 (밤 복도 확인 2026-12-05)
        private static readonly Color Near = new Color(0f, 0f, 0.005f, 1f);
        private static readonly Color PropColor = new Color(0.012f, 0.012f, 0.018f, 1f);
        private static readonly Color CorridorFloor = new Color(0.62f, 0.56f, 0.47f);
        private static readonly Color RoomFloor = new Color(0.66f, 0.52f, 0.38f);
        private static readonly Color Ceiling = new Color(0.42f, 0.40f, 0.37f);

        /// <summary>실루엣으로도 모양이 읽히는 것들.</summary>
        private static readonly string[] CorridorProps = { "decor_plant", "decor_chair_fallen", "decor_trashbin", "decor_extinguisher", "decor_bucket", "decor_cones", "decor_stool" };
        private static readonly string[] RoomProps = { "prop_desk", "decor_chair_fallen", "decor_stool", "decor_plant", "decor_bag" };

        private static Material _unlit;

        private static Material Unlit => _unlit != null ? _unlit : _unlit = Resources.Load<Material>("Art/exploration_fx_unlit");

        /// <summary>복도 한 층.</summary>
        public static void Corridor(Transform parent, float y, float length, float h, int seed)
        {
            var group = Group(parent, "Depth_Corridor", new Rect(-20f, y - 0.2f, length + 40f, h + 0.4f));
            var random = new System.Random(seed);
            Planes(group, 0f, length, y, h, CorridorFloor, 2.2f);
            for (var x = 7f + (float)random.NextDouble() * 4f; x < length - 2f; x += 14f + (float)random.NextDouble() * 6f)
            {
                Pillar(group, x, y, h);
            }

            for (var x = 12f + (float)random.NextDouble() * 6f; x < length - 3f; x += 9f + (float)random.NextDouble() * 8f)
            {
                Prop(group, CorridorProps[random.Next(CorridorProps.Length)], x, y, random);
            }
        }

        /// <summary>
        /// 깊은 곳(지하) 한 층: 콘크리트 바닥판·안전선, 굵은 콘크리트 기둥, 화면 앞을 가로지르는 배관, 지역 물건 실루엣.
        /// </summary>
        public static void Deep(Transform parent, float y, float length, float h, int seed, string locationId)
        {
            var group = Group(parent, "Depth_Deep", new Rect(-20f, y - 0.2f, length + 40f, h + 0.4f));
            var random = new System.Random(seed);
            Planes(group, 0f, length, y, h, DeepFloor, 3.2f, DeepCeiling);

            // 바닥의 노란 안전선 (하역장·주차장 바닥 칠)
            var line = Plane(group, "SafetyLine", new Vector2(0f, y + 0.15f - FloorDepth * 0.32f), new Vector2(length, 2f / ExplorationArt.PixelsPerUnit), SafetyYellow);
            ExplorationArt.Lit(line.GetComponent<SpriteRenderer>());

            for (var x = 6f + (float)random.NextDouble() * 3f; x < length - 2f; x += 11f + (float)random.NextDouble() * 4f)
            {
                Column(group, x, y, h);
            }

            FrontPipe(group, length, y, h, random);

            var props = DeepProps(locationId);
            for (var x = 9f + (float)random.NextDouble() * 5f; x < length - 3f; x += 7f + (float)random.NextDouble() * 7f)
            {
                Prop(group, props[random.Next(props.Length)], x, y, random);
            }
        }

        private static readonly Color DeepFloor = new Color(0.7f, 0.71f, 0.74f);   // 늘 어두운 곳이라 밝게 둬야 실루엣이 읽힌다
        private static readonly Color DeepCeiling = new Color(0.5f, 0.52f, 0.55f);
        /// <summary>비상등 빛이 모서리에 살짝 닿은 선 (빛을 받지 않는 재질 — 어둠 속에서도 모양이 읽히게).</summary>
        private static readonly Color DeepRim = new Color(0.07f, 0.1f, 0.085f, 1f);
        private static readonly Color SafetyYellow = new Color(0.62f, 0.5f, 0.12f);

        /// <summary>지역별 지하 물건: 실루엣으로 모양이 읽히는 것만.</summary>
        private static string[] DeepProps(string locationId)
        {
            switch (locationId)
            {
                case "LOC_MART": return new[] { "decor_deep_pallet", "decor_cart", "decor_crates", "decor_bottlecrate", "decor_ramenbox", "decor_deep_pallet" };
                case "LOC_SUBWAY": return new[] { "decor_deep_cart", "decor_deep_fan", "decor_trashbin" };
                case "LOC_WATERWORKS": return new[] { "decor_deep_drums", "decor_deep_valve", "decor_bucket" };
                case "LOC_POLICE": return new[] { "decor_deep_shelf", "decor_crates", "decor_bucket" };
                default: return new[] { "decor_deep_drums", "decor_crates", "decor_cones" };
            }
        }

        /// <summary>지하 콘크리트 기둥: 굵고, 천장 띠에서 넓어지는 머리. 바닥판 끝에서 천장 띠 끝까지.</summary>
        private static void Column(Transform group, float x, float y, float h)
        {
            const float width = 1.15f;
            var bottom = y + 0.15f - FloorDepth;
            var top = y + h + 0.15f + CeilingDepth;
            var column = new GameObject("FgColumn");
            column.transform.SetParent(group, false);
            column.transform.localPosition = new Vector3(x, 0f, 0f);
            Block(column.transform, "Shaft", new Vector2(-width * 0.5f, bottom), new Vector2(width, top - bottom), Near);
            Block(column.transform, "Capital", new Vector2(-width * 0.8f, top - 0.3f), new Vector2(width * 1.6f, 0.3f), Near);
            Block(column.transform, "Foot", new Vector2(-width * 0.62f, bottom), new Vector2(width * 1.24f, 0.25f), Near);
            Block(column.transform, "Rim", new Vector2(width * 0.5f - 2f / ExplorationArt.PixelsPerUnit, bottom + 0.25f), new Vector2(2f / ExplorationArt.PixelsPerUnit, top - bottom - 0.55f), DeepRim).sortingOrder = FgOrder + 1;
            Parallax(column, x, PillarParallax);
        }

        /// <summary>화면 앞 천장 띠를 가로지르는 굵은 배관 한 줄과 걸쇠 (길어서 반투명 대상에서 빠진다).</summary>
        private static void FrontPipe(Transform group, float length, float y, float h, System.Random random)
        {
            var pipeY = y + h + 0.15f + CeilingDepth * 0.35f;
            var pipe = new GameObject("FgPipe");
            pipe.transform.SetParent(group, false);
            pipe.transform.localPosition = new Vector3(length * 0.5f, 0f, 0f);
            Block(pipe.transform, "Pipe", new Vector2(-length * 0.5f - 40f, pipeY), new Vector2(length + 80f, 0.2f), Near);
            Block(pipe.transform, "PipeRim", new Vector2(-length * 0.5f - 40f, pipeY + 0.2f - 2f / ExplorationArt.PixelsPerUnit), new Vector2(length + 80f, 2f / ExplorationArt.PixelsPerUnit), DeepRim).sortingOrder = FgOrder + 1;
            for (var x = -length * 0.5f - 40f + 2f; x < length * 0.5f + 40f; x += 4.5f + (float)random.NextDouble() * 1.5f)
            {
                Block(pipe.transform, "Hanger", new Vector2(x, pipeY + 0.2f), new Vector2(0.08f, CeilingDepth * 0.65f + 0.05f), Near);
                Block(pipe.transform, "Clamp", new Vector2(x - 0.07f, pipeY - 0.03f), new Vector2(0.22f, 0.26f), Near);
            }

            Parallax(pipe, length * 0.5f, PillarParallax * 0.9f);
        }

        /// <summary>방 하나.</summary>
        public static void Room(Transform parent, float width, float h, int seed)
        {
            var group = Group(parent, "Depth_Room", new Rect(-20f, -0.2f, width + 40f, h + 0.4f));
            var random = new System.Random(seed);
            Planes(group, -2.3f, width + 4.6f, 0f, h, RoomFloor, 1.6f);   // 1점 투시 방의 옆벽 바깥 끝에 맞춤
            for (var x = 2.5f + (float)random.NextDouble() * 2f; x < width - 1.5f; x += 4.5f + (float)random.NextDouble() * 3f)
            {
                Prop(group, RoomProps[random.Next(RoomProps.Length)], x, 0f, random);
            }
        }

        private static Transform Group(Transform parent, string name, Rect bounds)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<DepthGroup>().Bounds = bounds;
            return go.transform;
        }

        /// <summary>앞쪽 바닥판(아래로 갈수록 가까워 어두워짐)·벽 밑 그늘·줄눈, 천장 띠.</summary>
        private static void Planes(Transform group, float x0, float width, float y, float h, Color floor, float seamGap, Color? ceiling = null)
        {
            var top = y + 0.15f;   // 벽 밑(발 줄)부터: 바닥 슬래브의 검은 줄을 덮는다
            // 아래로 갈수록(가까울수록) 어두워지는 도트 디더 그러데이션 한 장
            Gradient(group, "FrontFloor", FloorSprite, new Vector2(x0, top - FloorDepth), new Vector2(width, FloorDepth), floor);

            // 벽과 바닥이 만나는 곳의 그늘 한 줄
            Plane(group, "WallFoot", new Vector2(x0, top - 0.05f), new Vector2(width, 0.05f), floor * 0.5f);

            var seams = new GameObject("FloorSeams");
            seams.transform.SetParent(group, false);
            var converge = seams.AddComponent<FloorSeams>();
            for (var x = x0 + seamGap * 0.5f; x < x0 + width; x += seamGap)
            {
                var seam = Plane(seams.transform, "Seam", Vector2.zero, Vector2.one, floor * 0.6f);
                seam.transform.localPosition = new Vector3(x, top, 0f);
                seam.transform.localScale = new Vector3(0.045f, -FloorDepth, 1f);   // 위(벽 밑)에서 아래로
                converge.Add(seam.transform, x);
            }

            // 천장 띠: 천장 줄 위, 위로 갈수록 가까워 어두워짐
            Gradient(group, "CeilingBand", CeilingSprite, new Vector2(x0, y + h + 0.15f), new Vector2(width, CeilingDepth), ceiling ?? Ceiling);
        }

        private static Sprite _floorSprite;
        private static Sprite _ceilingSprite;

        /// <summary>바닥판: 위(벽 밑) 밝음 → 아래(가까운 곳) 어두움.</summary>
        private static Sprite FloorSprite => _floorSprite != null ? _floorSprite : _floorSprite = DitherRamp(FloorPx, 0.2f, 1f, "DepthFloorRamp");

        /// <summary>천장 띠: 아래(천장 줄) 밝음 → 위(가까운 곳) 어두움.</summary>
        private static Sprite CeilingSprite => _ceilingSprite != null ? _ceilingSprite : _ceilingSprite = DitherRamp(CeilingPx, 0.85f, 0.25f, "DepthCeilingRamp");

        /// <summary>
        /// 세로 그러데이션을 몇 단계 밝기로 줄이고 단계 사이를 4×4 베이어 디더로 메운 4화소 폭 타일 (점 필터 — 도트 격자 그대로).
        /// bottom·top은 맨 아래·맨 위 화소의 밝기.
        /// </summary>
        private static Sprite DitherRamp(int height, float bottom, float top, string name)
        {
            const int levels = 6;
            int[,] bayer = { { 0, 8, 2, 10 }, { 12, 4, 14, 6 }, { 3, 11, 1, 9 }, { 15, 7, 13, 5 } };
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
        {
            var go = BuildingView.Rect(parent, name, position, size, color, PlaneOrder);
            return go;
        }

        /// <summary>앞쪽 바닥판 끝에서 천장 띠 끝까지 가는 어두운 기둥 (머리에 보).</summary>
        private static void Pillar(Transform group, float x, float y, float h)
        {
            const float width = 0.7f;
            var bottom = y + 0.15f - FloorDepth;
            var top = y + h + 0.15f + CeilingDepth;
            var pillar = new GameObject("FgPillar");
            pillar.transform.SetParent(group, false);
            pillar.transform.localPosition = new Vector3(x, 0f, 0f);
            Block(pillar.transform, "Shaft", new Vector2(-width * 0.5f, bottom), new Vector2(width, top - bottom), Near);
            Block(pillar.transform, "Beam", new Vector2(-width * 0.9f, top - 0.45f), new Vector2(width * 1.8f, 0.45f), Near);
            Parallax(pillar, x, PillarParallax);
        }

        /// <summary>앞쪽 바닥에 놓인 소품 실루엣: 1.5배, 바닥판 아래쪽(가까운 곳)에 선다.</summary>
        private static void Prop(Transform group, string key, float x, float y, System.Random random)
        {
            var sprite = ExplorationArt.Get(key);
            if (sprite == null)
            {
                return;
            }

            var go = new GameObject("FgProp_" + key);
            go.transform.SetParent(group, false);
            go.transform.localPosition = new Vector3(x, y + 0.15f - FloorDepth * (0.75f + (float)random.NextDouble() * 0.2f), 0f);
            go.transform.localScale = new Vector3(random.Next(2) == 0 ? 1.5f : -1.5f, 1.5f, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = PropColor;
            renderer.sortingOrder = FgOrder;
            if (Unlit != null)
            {
                renderer.sharedMaterial = Unlit;
            }

            Parallax(go, x, PropParallax);
        }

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
            var show = DepthPreview.On && Bounds.Contains(new Vector2(local.x, local.y));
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
                FadeNearFocus();
            }
        }

        /// <summary>앞 겹(기둥·소품)이 주인공 근처를 가리면 반투명하게 (화면에 보이는 자리 기준).</summary>
        private void FadeNearFocus()
        {
            var focus = DepthPreview.Focus.x;
            var step = Time.unscaledDeltaTime * 5f;
            foreach (var renderer in _renderers)
            {
                if (renderer == null || renderer.sortingOrder < 50)
                {
                    continue;   // 바닥판·천장 띠는 그대로
                }

                var bounds = renderer.bounds;
                if (bounds.size.x > 6f)
                {
                    continue;   // 화면을 가로지르는 배관은 늘 주인공 위라 그대로
                }

                var near = focus > bounds.min.x - DepthPreview.NearRange && focus < bounds.max.x + DepthPreview.NearRange;
                var c = renderer.color;
                c.a = Mathf.MoveTowards(c.a, near ? DepthPreview.NearAlpha : 1f, step);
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

        private readonly System.Collections.Generic.List<(Transform Seam, float X)> _seams = new System.Collections.Generic.List<(Transform, float)>();

        public void Add(Transform seam, float x) => _seams.Add((seam, x));

        private void LateUpdate()
        {
            var cam = ParallaxLayer.ViewCamera != null ? ParallaxLayer.ViewCamera : Camera.main;
            if (cam == null || transform.parent == null || !DepthPreview.On)
            {
                return;
            }

            var group = transform.parent.GetComponent<DepthGroup>();
            if (group != null && !group.Shown)
            {
                return;
            }

            var camX = transform.InverseTransformPoint(cam.transform.position).x;
            foreach (var (seam, x) in _seams)
            {
                // 아래로 뻗은 줄(0,-1)을 반시계로 돌리면 아래 끝이 오른쪽으로: 카메라보다 오른쪽 줄은 오른쪽으로 벌어진다
                var offset = (x - camX) * Spread;
                var angle = Mathf.Atan2(offset, DepthPreview.FloorDepth) * Mathf.Rad2Deg;
                seam.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }
    }
}
