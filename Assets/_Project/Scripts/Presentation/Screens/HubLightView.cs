using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 허브 단면도 빛 지도 (사용자 결정 2026-12-08 A안): HubLightModel이 채운 빛을 따라가며(Transition) 한 장의 텍스처로 단면도 위에 덮고,
    /// 캐릭터는 발 위 자리의 빛으로 색을 칠하고 발밑 그림자를 가장 센 빛 반대쪽으로 늘인다.
    /// 움직이는 빛·일렁임·문틈 빛이 있으면 UpdateHz로, 없으면 빛이 다 따라온 뒤 텍스처를 다시 쓰지 않는다.
    /// </summary>
    internal sealed class HubLightView
    {
        /// <summary>디버그(F1)에서 끈다 — 끄면 예전 방 막(hub-dark·hub-glow)으로 돌아간다.</summary>
        public static bool DebugOff;

        /// <summary>디버그(F1): 계획 중에도 밤 빛으로 본다 (실행하지 않고 밤 조명 확인).</summary>
        public static bool DebugNight;

        /// <summary>
        /// 플레이를 시작할 때 디버그 값을 끈다 — 이 프로젝트는 플레이 진입 때 도메인 리로드를 하지 않아(Enter Play Mode Options)
        /// 정적 값이 지난 플레이에서 그대로 남는다 (켜 둔 밤 빛 미리 보기가 다음 플레이의 낮까지 밤으로 만들었다).
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetDebug()
        {
            DebugOff = false;
            DebugNight = false;
        }

        private static Texture2D _shadowTexture;

        private readonly VisualElement _layer;
        private readonly HubLightingConfig _config;
        private readonly int _scale;
        private HubLightModel _model;
        private Texture2D _texture;
        private Color32[] _pixels;
        private float[] _current;
        private float _timer;
        private float _time;
        private bool _snap = true;
        private bool _settled;
        private bool _lastPowerOn;
        private bool _hasLast;
        private float _outageTimer = -1f;

        public HubLightView(VisualElement layer, HubLightingConfig config, int scale)
        {
            _layer = layer;
            _config = config ?? new HubLightingConfig();
            _scale = Mathf.Max(1, scale);
            _layer.pickingMode = PickingMode.Ignore;
        }

        /// <summary>조명을 쓰는가 (설정이 켜져 있고 디버그로 끄지 않았다).</summary>
        public bool Active => _config.Enabled && !DebugOff && _model != null;

        public HubLightModel Model => _model;

        /// <summary>단면도를 다시 지었을 때: 모양이 바뀌었으니 빛 지도를 새로 만들고 다음 그림은 바로 맞춘다.</summary>
        public void Rebuild(HubLightModel model)
        {
            _model = model;
            _current = new float[model.Light.Length];
            _pixels = new Color32[model.Width * model.Height];
            if (_texture == null || _texture.width != model.Width || _texture.height != model.Height)
            {
                _texture = new Texture2D(model.Width, model.Height, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp,
                    name = "HubLightMap",
                };
            }

            _layer.style.position = Position.Absolute;
            _layer.style.left = model.X0 * _scale;
            _layer.style.top = model.Y0 * _scale;
            _layer.style.width = model.Width * model.Cell * _scale;
            _layer.style.height = model.Height * model.Cell * _scale;
            _layer.style.backgroundImage = new StyleBackground(_texture);
            _layer.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(Length.Percent(100), Length.Percent(100)));
            _snap = true;
            _settled = false;
            _timer = float.MaxValue;
        }

        /// <summary>바로 다음 Tick에 다시 계산한다 (낮·밤이 바뀌었을 때 등).</summary>
        public void Poke()
        {
            _settled = false;
            _timer = float.MaxValue;
        }

        public void Tick(float dt, Func<HubLightScene> sceneFor)
        {
            _layer.EnableInClassList("hidden", !Active);
            if (!Active)
            {
                return;
            }

            _time += dt;
            if (_outageTimer >= 0f)
            {
                _outageTimer += dt;
            }

            _timer += dt;
            var interval = 1f / Mathf.Max(1f, _config.UpdateHz);
            if (_timer < interval)
            {
                return;
            }

            var step = Mathf.Min(_timer, 0.25f);
            _timer = 0f;
            var scene = sceneFor();
            if (scene == null)
            {
                return;
            }

            // 정전 직후: 천장등이 깜빡이다 꺼진다
            if (_hasLast && _lastPowerOn && !scene.PowerOn && scene.Outage)
            {
                _outageTimer = 0f;
            }

            _lastPowerOn = scene.PowerOn;
            _hasLast = true;
            scene.Time = _time;
            scene.OutageFlicker = OutageFlicker();
            var dynamic = _model.Compute(scene);
            if (_settled && !dynamic && !Differs())
            {
                return;
            }

            var target = _model.Light;
            var k = _snap ? 1f : 1f - Mathf.Exp(-step * 3f / Mathf.Max(0.05f, _config.Transition));
            var change = 0f;
            for (var i = 0; i < target.Length; i++)
            {
                var next = _current[i] + (target[i] - _current[i]) * k;
                change = Mathf.Max(change, Mathf.Abs(next - _current[i]));
                _current[i] = next;
            }

            _snap = false;
            _settled = !dynamic && change < 0.002f;
            WriteTexture();
        }

        /// <summary>계산한 빛이 지금 보이는 빛과 다른가 (멈춰 있던 빛 지도를 다시 깨울지).</summary>
        private bool Differs()
        {
            var target = _model.Light;
            for (var i = 0; i < target.Length; i++)
            {
                if (Mathf.Abs(target[i] - _current[i]) > 0.004f)
                {
                    return true;
                }
            }

            return false;
        }

        private float OutageFlicker()
        {
            if (_outageTimer < 0f)
            {
                return -1f;
            }

            if (_outageTimer >= _config.OutageFlickerSeconds)
            {
                _outageTimer = -1f;
                return -1f;
            }

            var tick = Mathf.FloorToInt(_outageTimer * _config.OutageFlickerRate);
            var on = Mathf.Abs(Mathf.Sin(tick * 12.9898f) * 43758.5453f) % 1f > 0.45f;
            var fade = 1f - _outageTimer / Mathf.Max(0.01f, _config.OutageFlickerSeconds);
            return on ? fade : 0.05f;
        }

        private void WriteTexture()
        {
            var width = _model.Width;
            var height = _model.Height;
            for (var cy = 0; cy < height; cy++)
            {
                // 텍스처는 아래가 0번 줄
                var row = (height - 1 - cy) * width;
                for (var cx = 0; cx < width; cx++)
                {
                    var i = (cy * width + cx) * 3;
                    _pixels[row + cx] = _model.Overlay(_current[i], _current[i + 1], _current[i + 2], !_model.IsOutside(cx, cy));
                }
            }

            _texture.SetPixels32(_pixels);
            _texture.Apply(false);
            _layer.MarkDirtyRepaint();
        }

        /// <summary>그 자리에 보이는 빛 (따라가는 중인 값).</summary>
        public Color Sample(float x, float y) => _model == null || _current == null ? Color.white : _model.Sample(_current, x, y);

        /// <summary>캐릭터에 칠할 색: 빛 × Response, 채널마다 MinTint 이상.</summary>
        public Color ActorTint(float x, float feetY)
        {
            var actor = _config.Actor;
            var light = Sample(x, feetY - actor.Height);
            return new Color(
                Mathf.Clamp(light.r * actor.Response, actor.MinTint, 1f),
                Mathf.Clamp(light.g * actor.Response, actor.MinTint, 1f),
                Mathf.Clamp(light.b * actor.Response, actor.MinTint, 1f));
        }

        /// <summary>
        /// 발밑 그림자 자리: 양옆 빛을 비교해 어두운 쪽으로 늘인다. (왼쪽 끝 X, 폭, 진하기) 그림 픽셀.
        /// </summary>
        public (float Left, float Width, float Alpha) Shadow(float x, float feetY)
        {
            var actor = _config.Actor;
            var y = feetY - actor.Height * 0.5f;
            var left = Level(Sample(x - 14f, y));
            var right = Level(Sample(x + 14f, y));
            var here = Level(Sample(x, y));
            var diff = right - left;   // 양수 = 오른쪽이 밝다 → 그림자는 왼쪽으로
            var stretch = Mathf.Abs(diff) >= actor.ShadowLightMin * 0.25f ? Mathf.Clamp01(Mathf.Abs(diff) / Mathf.Max(0.01f, actor.ShadowLightMin)) * actor.ShadowStretch : 0f;
            var width = actor.ShadowWidth + stretch;
            var shift = diff > 0f ? -stretch * 0.5f : stretch * 0.5f;
            var alpha = actor.ShadowAlpha * Mathf.Clamp(here, 0.35f, 1f);
            return (x - width * 0.5f + shift, width, alpha);
        }

        private static float Level(Color c) => Mathf.Max(c.r, Mathf.Max(c.g, c.b));

        /// <summary>그림자 그림: 가운데가 진하고 가장자리로 옅어지는 납작한 타원 (코드로 한 번 만든다).</summary>
        public static Texture2D ShadowTexture()
        {
            if (_shadowTexture != null)
            {
                return _shadowTexture;
            }

            const int w = 32;
            const int h = 8;
            _shadowTexture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "HubActorShadow" };
            var pixels = new Color32[w * h];
            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    var dx = (x + 0.5f - w * 0.5f) / (w * 0.5f);
                    var dy = (y + 0.5f - h * 0.5f) / (h * 0.5f);
                    var d = Mathf.Sqrt(dx * dx + dy * dy);
                    var a = d >= 1f ? 0f : Mathf.Clamp01((1f - d) * 1.6f);
                    pixels[y * w + x] = new Color32(0, 0, 0, (byte)(a * 255f));
                }
            }

            _shadowTexture.SetPixels32(pixels);
            _shadowTexture.Apply(false);
            return _shadowTexture;
        }
    }
}
