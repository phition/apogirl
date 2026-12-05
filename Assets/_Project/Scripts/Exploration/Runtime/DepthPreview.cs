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

        /// <summary>앞쪽 바닥판 깊이·천장 띠 높이 (유닛).</summary>
        public const float FloorDepth = 1.15f;
        public const float CeilingDepth = 0.6f;

        /// <summary>바닥판·천장 띠는 층 가리개(45) 바로 위, 앞 겹은 그보다 앞.</summary>
        private const int PlaneOrder = 46;
        private const int FgOrder = 50;

        private const float PillarParallax = -0.55f;
        private const float PropParallax = -0.4f;

        private static readonly Color Near = new Color(0.035f, 0.035f, 0.045f, 1f);
        private static readonly Color PropColor = new Color(0.06f, 0.06f, 0.075f, 1f);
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
        private static void Planes(Transform group, float x0, float width, float y, float h, Color floor, float seamGap)
        {
            const int bands = 7;
            var top = y + 0.15f;   // 벽 밑(발 줄)부터: 바닥 슬래브의 검은 줄을 덮는다
            for (var i = 0; i < bands; i++)
            {
                var t = i / (float)(bands - 1);
                var c = Color.Lerp(floor, floor * 0.22f, t);
                c.a = 1f;
                var bandHeight = FloorDepth / bands;
                Plane(group, "FrontFloor", new Vector2(x0, top - (i + 1) * bandHeight), new Vector2(width, bandHeight + 0.01f), c);
            }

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
            for (var i = 0; i < 4; i++)
            {
                var c = Color.Lerp(Ceiling, Ceiling * 0.3f, i / 3f);
                c.a = 1f;
                Plane(group, "CeilingBand", new Vector2(x0, y + h + 0.15f + i * CeilingDepth / 4f), new Vector2(width, CeilingDepth / 4f + 0.01f), c);
            }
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

        private static void Block(Transform parent, string name, Vector2 position, Vector2 size, Color color)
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
            if (show == _shown && _renderers != null)
            {
                return;
            }

            _shown = show;
            _renderers = GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var renderer in _renderers)
            {
                renderer.enabled = show;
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
