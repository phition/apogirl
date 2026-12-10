using System;
using System.Collections.Generic;
using ApoGirl.Presentation.Audio;
using ApoGirl.Presentation.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 허브 방 해금 연출 값 (hub_section.json `Reveal`, 사용자 결정 2026-12-09).
    /// 길이는 화면 픽셀, 시간은 초.
    /// </summary>
    [Serializable]
    public sealed class HubRevealConfig
    {
        public bool Enabled = true;

        /// <summary>어둠 막의 짙기 (눈에 보이는 어둠 0~1 — 선형 색공간 보정은 Lighting.AlphaGamma로 한다).</summary>
        public float Darkness = 0.84f;

        /// <summary>어두워지는 시간, 다 어두워진 뒤 불이 켜지기까지, 켜지며 깜빡이는 시간.</summary>
        public float FadeIn = 0.45f;
        public float SnapDelay = 0.2f;
        public float FlickerSeconds = 0.24f;

        /// <summary>불이 켜진 채 머무는 시간 (보통 / 빠름·이벤트만).</summary>
        public float Hold = 2.0f;
        public float HoldFast = 1.1f;

        /// <summary>여러 방이 한꺼번에 열렸을 때: 다음 방으로 옮기는 사이 불이 꺼져 있는 시간, 한 번에 보여 줄 방 수 (넘는 방은 연출 없이 열린다).</summary>
        public float Between = 0.28f;
        public int MaxRooms = 3;

        public float FadeOut = 0.55f;

        /// <summary>
        /// 빛 웅덩이: 방의 가운데 Core(방 크기 대비 0~1) 안은 온전히 밝고, 거기서 바깥 끝(방 크기 × PoolScale, 가장 작게는 PoolMinRadius)까지 번지며 어두워진다.
        /// 모서리 모양 Roundness (2 = 둥글게, 클수록 네모).
        /// </summary>
        public float PoolScaleX = 1.3f;
        public float PoolScaleY = 1.6f;
        public float PoolMinRadius = 90f;
        public float Core = 0.8f;
        public float Roundness = 2f;

        /// <summary>위에서 내려오는 빛 줄기: 밝기(0 = 없음), 꼭대기 폭, 광원이 화면 가운데 쪽으로 기운 정도(0 = 방 바로 위), 가장자리 번짐.</summary>
        public float ConeStrength = 0.2f;
        public float ConeTopWidth = 40f;
        public float ConeLean = 0.25f;
        public float ConeFeather = 0.65f;

        /// <summary>어둠 막 텍스처 한 칸의 크기 (작을수록 곱고 무겁다).</summary>
        public int Cell = 6;

        /// <summary>불이 켜질 때 소리 (Resources/Audio 아래).</summary>
        public string Sound = "Sfx/sfx_mic_on";
        public float Volume = 1f;

        /// <summary>방 이름 글과 방 사이 간격.</summary>
        public float CaptionGap = 16f;
    }

    /// <summary>방 해금 연출의 셈 (화면 없이 시험할 수 있게 따로 둔다).</summary>
    public static class HubRevealModel
    {
        /// <summary>전에 잠겨 있다가 지금 열린 방 (order 차례대로, 최대 max개 — 넘는 방은 버린다).</summary>
        public static List<string> NewlyOpened(ICollection<string> before, ICollection<string> now, IEnumerable<string> order, int max)
        {
            var list = new List<string>();
            if (before == null || now == null || order == null)
            {
                return list;
            }

            foreach (var id in order)
            {
                if (list.Count >= Mathf.Max(0, max))
                {
                    break;
                }

                if (now.Contains(id) && !before.Contains(id) && !list.Contains(id))
                {
                    list.Add(id);
                }
            }

            return list;
        }

        /// <summary>빛 웅덩이의 반지름 (가로·세로).</summary>
        public static Vector2 PoolRadius(Rect room, HubRevealConfig config) => new Vector2(
            Mathf.Max(config.PoolMinRadius, room.width * 0.5f * config.PoolScaleX),
            Mathf.Max(config.PoolMinRadius, room.height * 0.5f * config.PoolScaleY));

        /// <summary>광원 자리 (화면 위 끝): 방 바로 위에서 화면 가운데 쪽으로 ConeLean만큼 기운다.</summary>
        public static Vector2 Source(Rect room, float screenWidth, HubRevealConfig config) =>
            new Vector2(Mathf.Lerp(room.center.x, screenWidth * 0.5f, Mathf.Clamp01(config.ConeLean)), 0f);

        /// <summary>그 자리에 닿는 빛 0~1: 방 위의 빛 웅덩이(가운데 1, 가장자리로 번짐)와 위에서 내려오는 옅은 빛 줄기 중 밝은 쪽.</summary>
        public static float Light(float x, float y, Rect room, Vector2 source, HubRevealConfig config)
        {
            var radius = PoolRadius(room, config);
            var center = room.center;
            var core = Mathf.Clamp01(config.Core);
            var coreX = room.width * 0.5f * core;
            var coreY = room.height * 0.5f * core;
            // 방 안쪽(Core)은 0, 바깥 끝은 1 — 방 구석까지 환하고 방 밖으로 번진다
            var dx = Mathf.Clamp01((Mathf.Abs(x - center.x) - coreX) / Mathf.Max(1f, radius.x - coreX));
            var dy = Mathf.Clamp01((Mathf.Abs(y - center.y) - coreY) / Mathf.Max(1f, radius.y - coreY));
            var n = Mathf.Max(1f, config.Roundness);
            var d = Mathf.Pow(Mathf.Pow(dx, n) + Mathf.Pow(dy, n), 1f / n);
            var pool = 1f - Smooth(0f, 1f, d);

            var cone = 0f;
            if (config.ConeStrength > 0f && y < center.y && center.y > source.y + 1f)
            {
                var t = Mathf.Clamp01((y - source.y) / (center.y - source.y));
                var beamX = Mathf.Lerp(source.x, center.x, t);
                var half = Mathf.Max(1f, Mathf.Lerp(config.ConeTopWidth * 0.5f, radius.x, t));
                var e = Mathf.Abs(x - beamX) / half;
                cone = (1f - Smooth(1f - Mathf.Clamp01(config.ConeFeather), 1f, e)) * config.ConeStrength;
            }

            return Mathf.Clamp01(Mathf.Max(pool, cone));
        }

        /// <summary>
        /// 그 자리의 막 알파: 눈에 보이는 어둠 = Darkness × veil × (1 − 빛 × lamp), 선형 색공간이면 a = 1 − (1 − d)^gamma (HubLighting과 같은 보정).
        /// </summary>
        public static float Alpha(float darkness, float veil, float light, float lamp, float gamma)
        {
            var d = Mathf.Clamp01(darkness) * Mathf.Clamp01(veil) * (1f - Mathf.Clamp01(light) * Mathf.Clamp01(lamp));
            return 1f - Mathf.Pow(1f - Mathf.Clamp01(d), Mathf.Max(1f, gamma));
        }

        /// <summary>불이 켜질 때의 깜빡임 (0~1 진행도 → 밝기): 탁 켜졌다 한 번 꺼질 듯하다 붙는다.</summary>
        public static float Flicker(float progress)
        {
            if (progress >= 1f) return 1f;
            if (progress < 0.28f) return 1f;
            if (progress < 0.46f) return 0.2f;
            if (progress < 0.68f) return 0.85f;
            if (progress < 0.82f) return 0.45f;
            return 1f;
        }

        private static float Smooth(float from, float to, float value)
        {
            if (to - from < 1e-4f)
            {
                return value >= to ? 1f : 0f;
            }

            var t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }
    }

    /// <summary>
    /// 허브 방 해금 연출 (사용자 결정 2026-12-09): 화면 전체를 어둠 막으로 덮고, 방금 열린 방에만 핀 조명이 떨어진다.
    /// 어둠 막은 한 장의 텍스처 — 방 위에 빛 웅덩이와 위에서 내려오는 빛 줄기만큼 뚫려 있다. 불이 탁 켜질 때 소리가 나고,
    /// 방 이름이 곁에 뜬다. 여러 방이면 한 방씩 차례로. 클릭·아무 키로 넘긴다(HubScreen이 Skip을 부른다).
    /// </summary>
    internal sealed class HubRevealView
    {
        /// <summary>보여 줄 방 하나: 이름과, 화면에서의 자리(패널 좌표 — 지금 안 보이면 null).</summary>
        public sealed class Target
        {
            public string Name = "";
            public Func<Rect?> Bounds;
        }

        private enum Phase
        {
            Idle,
            FadeIn,
            Wait,
            On,
            Hold,
            Between,
            FadeOut,
        }

        private readonly VisualElement _overlay;
        private readonly VisualElement _veil;
        private readonly VisualElement _caption;
        private readonly Label _captionTag;
        private readonly Label _captionName;
        private readonly Label _hint;
        private readonly HubRevealConfig _config;
        private readonly float _gamma;
        private readonly byte[] _alphaTable = new byte[256];
        private readonly List<Target> _targets = new List<Target>();
        private Texture2D _texture;
        private Color32[] _pixels;
        private float[] _light;
        private int _width;
        private int _height;
        private Phase _phase = Phase.Idle;
        private float _time;
        private int _index;
        private bool _fast;
        private bool _hasRoom;
        private Action _done;
        private float _drawnVeil = -1f;
        private float _drawnLamp = -1f;

        public HubRevealView(VisualElement root, HubRevealConfig config, float alphaGamma)
        {
            _config = config ?? new HubRevealConfig();
            _gamma = Mathf.Max(1f, alphaGamma);
            _overlay = new VisualElement { name = "hub-reveal", pickingMode = PickingMode.Position };
            _overlay.AddToClassList("hub-reveal");
            _overlay.AddToClassList("hidden");
            _veil = new VisualElement { pickingMode = PickingMode.Ignore };
            _veil.AddToClassList("hub-reveal-veil");
            _overlay.Add(_veil);
            _caption = new VisualElement { pickingMode = PickingMode.Ignore };
            _caption.AddToClassList("hub-reveal-caption");
            _captionTag = new Label(Loc.T("hub.reveal.tag")) { pickingMode = PickingMode.Ignore };
            _captionTag.AddToClassList("hub-reveal-tag");
            _captionName = new Label { pickingMode = PickingMode.Ignore };
            _captionName.AddToClassList("hub-reveal-name");
            _caption.Add(_captionTag);
            _caption.Add(_captionName);
            _overlay.Add(_caption);
            _hint = new Label(Loc.T("hub.reveal.skip")) { pickingMode = PickingMode.Ignore };
            _hint.AddToClassList("hub-reveal-hint");
            _overlay.Add(_hint);
            root.Add(_overlay);

            // 클릭으로 넘긴다 (막이 아래 화면의 클릭을 막는다)
            _overlay.RegisterCallback<PointerDownEvent>(evt =>
            {
                Skip();
                evt.StopPropagation();
            });
            _overlay.schedule.Execute(timer => Tick(timer.deltaTime / 1000f)).Every(16);
        }

        public bool IsPlaying => _phase != Phase.Idle;

        /// <summary>방들을 차례로 비춘다. 다 끝나면(또는 보여 줄 방이 없으면) onDone.</summary>
        public void Play(IEnumerable<Target> targets, bool fast, Action onDone)
        {
            if (IsPlaying)
            {
                // 이미 보여 주는 중이면 뒤에 잇는다
                _targets.AddRange(targets);
                var earlier = _done;
                _done = () =>
                {
                    earlier?.Invoke();
                    onDone?.Invoke();
                };
                return;
            }

            _targets.Clear();
            _targets.AddRange(targets);
            _done = onDone;
            if (!_config.Enabled || _targets.Count == 0)
            {
                Finish();
                return;
            }

            _fast = fast;
            _index = 0;
            _hasRoom = false;
            _overlay.RemoveFromClassList("hidden");
            _overlay.BringToFront();
            _caption.RemoveFromClassList("on");
            Enter(Phase.FadeIn);
            Draw(0f, 0f, true);
        }

        /// <summary>지금 방을 넘긴다: 다음 방이 있으면 그 방으로, 없으면 걷힌다. 걷히는 중이면 바로 끝낸다.</summary>
        public void Skip()
        {
            switch (_phase)
            {
                case Phase.Idle:
                    return;
                case Phase.FadeOut:
                    Finish();
                    return;
                default:
                    Next();
                    return;
            }
        }

        private void Enter(Phase phase)
        {
            _phase = phase;
            _time = 0f;
        }

        private void Tick(float dt)
        {
            if (_phase == Phase.Idle)
            {
                return;
            }

            _time += Mathf.Min(dt, 0.1f);
            switch (_phase)
            {
                case Phase.FadeIn:
                {
                    var k = Progress(_config.FadeIn);
                    Draw(k, 0f, false);
                    if (k >= 1f)
                    {
                        Enter(Phase.Wait);
                    }

                    break;
                }
                case Phase.Wait:
                    if (_time >= _config.SnapDelay)
                    {
                        TurnOn();
                    }

                    break;
                case Phase.On:
                {
                    var k = Progress(_config.FlickerSeconds);
                    Draw(1f, HubRevealModel.Flicker(k), false);
                    if (k >= 1f)
                    {
                        Enter(Phase.Hold);
                    }

                    break;
                }
                case Phase.Hold:
                    Draw(1f, 1f, false);
                    if (_time >= (_fast ? _config.HoldFast : _config.Hold))
                    {
                        Next();
                    }

                    break;
                case Phase.Between:
                    Draw(1f, 0f, false);
                    if (_time >= _config.Between)
                    {
                        TurnOn();
                    }

                    break;
                case Phase.FadeOut:
                {
                    var k = Progress(_config.FadeOut);
                    Draw(1f - k, 1f, false);
                    if (k >= 1f)
                    {
                        Finish();
                    }

                    break;
                }
            }
        }

        private float Progress(float seconds) => seconds <= 0.001f ? 1f : Mathf.Clamp01(_time / seconds);

        /// <summary>다음 방으로 (지금 방의 불을 끄고), 더 없으면 막을 걷는다.</summary>
        private void Next()
        {
            // 아직 비추기 전(어두워지는 중·옮기는 중)에 넘겨도 그 방은 본 셈 친다 — 누를 때마다 한 방씩 넘어간다
            _caption.RemoveFromClassList("on");
            _index++;
            if (_index < _targets.Count)
            {
                Enter(Phase.Between);
                return;
            }

            if (!_hasRoom)
            {
                // 한 방도 비추지 못했다 (단면도가 안 보이는 화면): 빛 없이 걷는다
                Finish();
                return;
            }

            Enter(Phase.FadeOut);
        }

        /// <summary>지금 차례 방에 불을 켠다 (자리를 못 찾는 방은 건너뛴다).</summary>
        private void TurnOn()
        {
            while (_index < _targets.Count)
            {
                var target = _targets[_index];
                var bounds = target.Bounds?.Invoke();
                if (bounds.HasValue && Usable(bounds.Value))
                {
                    var room = ToLocal(bounds.Value);
                    BuildLight(room);
                    PlaceCaption(room, target.Name);
                    _hasRoom = true;
                    if (!string.IsNullOrEmpty(_config.Sound))
                    {
                        Sound.Play(_config.Sound, SoundCategory.Ui, _config.Volume);
                    }

                    Enter(Phase.On);
                    Draw(1f, HubRevealModel.Flicker(0f), true);
                    return;
                }

                _index++;
            }

            if (_hasRoom)
            {
                Enter(Phase.FadeOut);
            }
            else
            {
                Finish();
            }
        }

        private void Finish()
        {
            _phase = Phase.Idle;
            _targets.Clear();
            _overlay.AddToClassList("hidden");
            _caption.RemoveFromClassList("on");
            var done = _done;
            _done = null;
            done?.Invoke();
        }

        private static bool Usable(Rect rect) =>
            !float.IsNaN(rect.x) && !float.IsNaN(rect.y) && !float.IsNaN(rect.width) && !float.IsNaN(rect.height) && rect.width > 1f && rect.height > 1f;

        /// <summary>패널 좌표의 방 자리를 막 안 좌표로.</summary>
        private Rect ToLocal(Rect world)
        {
            var min = _overlay.WorldToLocal(world.min);
            var max = _overlay.WorldToLocal(world.max);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private Vector2 ScreenSize()
        {
            var layout = _overlay.layout;
            var width = float.IsNaN(layout.width) || layout.width < 1f ? _overlay.parent?.layout.width ?? 0f : layout.width;
            var height = float.IsNaN(layout.height) || layout.height < 1f ? _overlay.parent?.layout.height ?? 0f : layout.height;
            return new Vector2(float.IsNaN(width) ? 0f : width, float.IsNaN(height) ? 0f : height);
        }

        /// <summary>막 텍스처를 화면 크기에 맞춘다 (칸 수가 바뀌면 새로 만든다). 화면 크기를 아직 모르면 false.</summary>
        private bool EnsureTexture()
        {
            var size = ScreenSize();
            var cell = Mathf.Max(2, _config.Cell);
            var width = Mathf.CeilToInt(size.x / cell);
            var height = Mathf.CeilToInt(size.y / cell);
            if (width < 2 || height < 2)
            {
                return false;
            }

            if (_texture != null && width == _width && height == _height)
            {
                return true;
            }

            if (_texture != null)
            {
                UnityEngine.Object.Destroy(_texture);
            }

            _width = width;
            _height = height;
            _texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "HubRevealVeil",
            };
            _pixels = new Color32[width * height];
            _light = new float[width * height];
            _veil.style.backgroundImage = new StyleBackground(_texture);
            _drawnVeil = -1f;
            _drawnLamp = -1f;
            return true;
        }

        /// <summary>그 방의 빛 지도를 한 번 계산해 둔다 (머무는 동안은 바뀌지 않는다).</summary>
        private void BuildLight(Rect room)
        {
            if (!EnsureTexture())
            {
                return;
            }

            var cell = Mathf.Max(2, _config.Cell);
            var source = HubRevealModel.Source(room, ScreenSize().x, _config);
            for (var cy = 0; cy < _height; cy++)
            {
                var y = (cy + 0.5f) * cell;
                for (var cx = 0; cx < _width; cx++)
                {
                    _light[cy * _width + cx] = HubRevealModel.Light((cx + 0.5f) * cell, y, room, source, _config);
                }
            }

            _drawnLamp = -1f;
        }

        /// <summary>막을 다시 칠한다: veil = 막이 덮인 정도, lamp = 불의 밝기. 값이 그대로면 건너뛴다.</summary>
        private void Draw(float veil, float lamp, bool force)
        {
            if (!EnsureTexture())
            {
                return;
            }

            if (!force && Mathf.Abs(veil - _drawnVeil) < 0.002f && Mathf.Abs(lamp - _drawnLamp) < 0.002f)
            {
                return;
            }

            _drawnVeil = veil;
            _drawnLamp = lamp;

            // 빛 0~1을 256칸으로 나눠 알파를 미리 계산해 둔다 (칸마다 거듭제곱을 하지 않게)
            for (var i = 0; i < 256; i++)
            {
                _alphaTable[i] = (byte)Mathf.RoundToInt(HubRevealModel.Alpha(_config.Darkness, veil, i / 255f, lamp, _gamma) * 255f);
            }

            for (var cy = 0; cy < _height; cy++)
            {
                // 텍스처는 아래가 0번 줄
                var row = (_height - 1 - cy) * _width;
                var from = cy * _width;
                for (var cx = 0; cx < _width; cx++)
                {
                    var light = _hasRoom ? _light[from + cx] : 0f;
                    _pixels[row + cx] = new Color32(0, 0, 0, _alphaTable[(int)(light * 255f)]);
                }
            }

            _texture.SetPixels32(_pixels);
            _texture.Apply(false);
            _veil.MarkDirtyRepaint();
        }

        /// <summary>방 이름 글: 방 아래 가운데, 아래에 자리가 없으면 방 위.</summary>
        private void PlaceCaption(Rect room, string name)
        {
            _captionName.text = name ?? "";
            var size = ScreenSize();
            const float width = 420f;
            const float height = 84f;
            var left = Mathf.Clamp(room.center.x - width * 0.5f, 8f, Mathf.Max(8f, size.x - width - 8f));
            var top = room.yMax + _config.CaptionGap;
            // 맨 아래층 방은 글이 화면 아래 안내 글과 겹치니 방 위에 놓는다
            const float bottomReserve = 64f;
            if (top + height > size.y - bottomReserve)
            {
                top = Mathf.Max(8f, room.yMin - _config.CaptionGap - height);
            }

            _caption.style.left = left;
            _caption.style.top = top;
            _caption.style.width = width;
            _caption.AddToClassList("on");
        }
    }
}
