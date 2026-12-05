using System.Collections.Generic;
using UnityEngine;

namespace ApoGirl.Exploration.Runtime
{
    /// <summary>
    /// 시안 (브랜치 claude/exploration-depth-preview): 2D 단면도에 깊이감을 더한다 — 화면 맨 앞을 지나가는
    /// 어두운 기둥과 소품 실루엣이 카메라보다 빨리 흘러(시차) 단면도 앞에 공간이 있는 것처럼 보인다.
    /// 새 그림 없이 코드 사각형과 기존 소품 그림을 검게 칠해 쓴다. 빛을 받지 않는다. 디버그 F10으로 켜고 끈다.
    /// </summary>
    public static class DepthPreview
    {
        /// <summary>켜져 있는가 (F10).</summary>
        public static bool On = true;

        /// <summary>층 가리개(45)보다 앞, 화면 어둡게 하기(1000)보다 뒤.</summary>
        private const int Order = 50;

        /// <summary>앞 겹이 카메라를 따라 더 빨리 흐르는 비율 (음수 = 앞쪽).</summary>
        private const float PillarParallax = -0.55f;
        private const float PropParallax = -0.35f;

        private static readonly Color Near = new Color(0.03f, 0.03f, 0.04f, 1f);
        private static readonly Color Mid = new Color(0.055f, 0.055f, 0.07f, 1f);

        private static readonly string[] CorridorProps = { "prop_box", "prop_cabinet", "prop_desk", "prop_locker" };
        private static readonly string[] RoomProps = { "prop_desk", "prop_desk", "prop_box", "prop_cabinet" };

        private static Material _unlit;

        private static Material Unlit => _unlit != null ? _unlit : _unlit = Resources.Load<Material>("Art/exploration_fx_unlit");

        /// <summary>복도 한 층의 앞 겹: 띄엄띄엄 기둥, 기둥 사이 바닥 앞에 낮은 소품.</summary>
        public static void Corridor(Transform parent, float y, float length, float h, int seed)
        {
            var group = Group(parent, "DepthFg_Corridor", new Rect(-20f, y - 0.2f, length + 40f, h + 0.4f));
            var random = new System.Random(seed);
            for (var x = 7f + (float)random.NextDouble() * 4f; x < length - 2f; x += 13f + (float)random.NextDouble() * 5f)
            {
                Pillar(group, x, y, h);
            }

            for (var x = 13f + (float)random.NextDouble() * 6f; x < length - 3f; x += 15f + (float)random.NextDouble() * 9f)
            {
                Prop(group, CorridorProps[random.Next(CorridorProps.Length)], x, y, random);
            }
        }

        /// <summary>방 하나의 앞 겹: 앞줄 책상·상자 실루엣 (화면 아래에서 올라온다), 양쪽 끝 문틀.</summary>
        public static void Room(Transform parent, float width, float h, int seed)
        {
            var group = Group(parent, "DepthFg_Room", new Rect(-20f, -0.2f, width + 40f, h + 0.4f));
            var random = new System.Random(seed);
            Pillar(group, -0.9f, 0f, h);
            Pillar(group, width + 0.9f, 0f, h);
            for (var x = 2.5f + (float)random.NextDouble() * 2f; x < width - 1.5f; x += 5.5f + (float)random.NextDouble() * 3f)
            {
                Prop(group, RoomProps[random.Next(RoomProps.Length)], x, 0f, random);
            }
        }

        private static Transform Group(Transform parent, string name, Rect bounds)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var group = go.AddComponent<DepthGroup>();
            group.Bounds = bounds;
            return go.transform;
        }

        /// <summary>바닥 아래부터 천장 위까지 가는 어두운 기둥 (머리에 보 한 칸).</summary>
        private static void Pillar(Transform group, float x, float y, float h)
        {
            var width = 0.75f;
            var go = Block(group, "FgPillar", new Vector2(x - width * 0.5f, y - 1.6f), new Vector2(width, h + 3.2f), Near);
            Parallax(go, x, PillarParallax);
            var cap = Block(go.transform, "Cap", Vector2.zero, Vector2.one, Near);
            // 기둥 머리: 천장 쪽이 넓어지는 보 (기둥 크기에 대한 비율)
            cap.transform.localPosition = new Vector3(-0.35f, (h + 1.6f - 0.35f) / (h + 3.2f), 0f);
            cap.transform.localScale = new Vector3(1.7f, 0.5f / (h + 3.2f), 1f);
        }

        /// <summary>앞쪽 바닥에 놓인 소품: 그림을 1.5배로 키워 검게 칠하고 바닥 줄 아래로 내려 윗부분만 보이게.</summary>
        private static void Prop(Transform group, string key, float x, float y, System.Random random)
        {
            var sprite = ExplorationArt.Get(key);
            if (sprite == null)
            {
                return;
            }

            var go = new GameObject("FgProp_" + key);
            go.transform.SetParent(group, false);
            go.transform.localPosition = new Vector3(x, y - 0.85f - (float)random.NextDouble() * 0.3f, 0f);
            go.transform.localScale = new Vector3(random.Next(2) == 0 ? 1.5f : -1.5f, 1.5f, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Mid;
            renderer.sortingOrder = Order;
            if (Unlit != null)
            {
                renderer.sharedMaterial = Unlit;
            }

            Parallax(go, x, PropParallax);
        }

        private static GameObject Block(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = BuildingView.Square;
            renderer.color = color;
            renderer.sortingOrder = Order;
            if (Unlit != null)
            {
                renderer.sharedMaterial = Unlit;
            }

            return go;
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
}
