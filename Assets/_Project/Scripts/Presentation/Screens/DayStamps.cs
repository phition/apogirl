using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Rules;
using ApoGirl.Presentation.Art;
using ApoGirl.Presentation.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 하루 보고 도장 설정 (Resources/Art/day_stamps.json). 그림 경로는 Resources/Art 아래, 소리는 Resources/Audio 아래.
    /// 길이는 화면 픽셀, 시간은 초, 기울기는 도.
    /// </summary>
    [Serializable]
    public sealed class DayStampConfig
    {
        [Serializable]
        public sealed class StampDef
        {
            /// <summary>StampKind 이름 (Success·Great·Fail·Injured).</summary>
            public string Kind = "";
            public string Image = "";

            /// <summary>이 도장만 다른 소리를 낼 때 (비우면 공통 Sound).</summary>
            public string Sound = "";
        }

        public StampDef[] Stamps =
        {
            new StampDef { Kind = "Success", Image = "UI/Paper/ui_stamp_day_good" },
            new StampDef { Kind = "Great", Image = "UI/Paper/ui_stamp_day_great" },
            new StampDef { Kind = "Fail", Image = "UI/Paper/ui_stamp_day_fail" },
            new StampDef { Kind = "Injured", Image = "UI/Paper/ui_stamp_day_hurt" },
        };

        /// <summary>도장 한 변.</summary>
        public float Size = 60f;

        /// <summary>찍힌 도장의 기울기 범위 (줄마다 그 안에서 고른다).</summary>
        public float TiltMin = -16f;
        public float TiltMax = 9f;

        /// <summary>확인창이 뜬 뒤 첫 도장까지, 도장과 도장 사이.</summary>
        public float FirstDelay = 0.3f;
        public float Interval = 0.34f;

        /// <summary>떨어지는 시간과 떨어지기 시작할 때의 크기 배율, 찍힌 뒤 짙기.</summary>
        public float DropSeconds = 0.12f;
        public float StartScale = 2.8f;
        public float Opacity = 0.92f;

        /// <summary>잉크 번짐: 찍힌 자리 밑에 같은 그림이 조금 크게 옅게 퍼진다.</summary>
        public float BleedScale = 1.12f;
        public float BleedOpacity = 0.26f;
        public float BleedSeconds = 0.55f;

        /// <summary>찍히는 순간 그 줄이 눌렸다 돌아온다.</summary>
        public float JoltPixels = 3f;
        public float JoltSeconds = 0.09f;

        public string Sound = "Sfx/ui_slot_place";
        public float Volume = 1f;

        private static DayStampConfig _loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetLoaded() => _loaded = null;

        public static DayStampConfig Load()
        {
            if (_loaded == null)
            {
                var asset = Resources.Load<TextAsset>("Art/day_stamps");
                _loaded = asset != null ? JsonUtility.FromJson<DayStampConfig>(asset.text) ?? new DayStampConfig() : new DayStampConfig();
            }

            return _loaded;
        }

        public StampDef For(StampKind kind)
        {
            var name = kind.ToString();
            return Stamps?.FirstOrDefault(s => s != null && s.Kind == name);
        }
    }

    /// <summary>
    /// 하루 보고의 도장 (사용자 결정 2026-12-09): 칸의 성공·실패를 글 대신 도장이 쿵 찍히는 것으로 보여 준다.
    /// 크게 떠 있다가 떨어져 찍히고(살짝 기울어), 잉크가 조금 번지고, 그 줄이 눌렸다 돌아온다. 어떤 도장인지는 Core StampRules가 정한다.
    /// </summary>
    internal static class DayStamps
    {
        /// <summary>
        /// 그 줄 오른쪽에 도장 자리를 놓고 order번째로 찍는다. 그림이 없으면 아무것도 놓지 않고 false (부르는 쪽이 글로 대신한다).
        /// </summary>
        public static bool Add(VisualElement row, StampKind kind, int order, int seed)
        {
            var config = DayStampConfig.Load();
            var def = config.For(kind);
            var texture = def == null || string.IsNullOrEmpty(def.Image) ? null : StoryArt.Load(def.Image);
            if (row == null || kind == StampKind.None || texture == null)
            {
                return false;
            }

            var size = Mathf.Max(16f, config.Size);
            var random = new System.Random(seed * 31 + order * 7 + (int)kind);
            var tilt = Mathf.Lerp(config.TiltMin, config.TiltMax, (float)random.NextDouble());

            row.AddToClassList("stamped");
            row.style.minHeight = size + 4f;
            var slot = new VisualElement { pickingMode = PickingMode.Ignore };
            slot.AddToClassList("dr-stamp-slot");
            slot.style.width = size;
            slot.style.height = size;

            // 번짐 겹 (도장 밑): 찍힌 뒤 천천히 퍼진다
            var bleed = Layer(slot, "dr-stamp-bleed", texture, tilt);
            bleed.style.opacity = 0f;
            Transition(bleed, config.BleedSeconds, EasingMode.EaseOut);

            // 도장: 크게 떠 있다가 떨어진다
            var mark = Layer(slot, "dr-stamp", texture, tilt);
            mark.style.opacity = 0f;
            mark.style.scale = new Scale(Vector3.one * Mathf.Max(1f, config.StartScale));
            Transition(mark, config.DropSeconds, EasingMode.EaseIn);
            row.Add(slot);

            var start = Mathf.Max(0f, config.FirstDelay + order * config.Interval);
            var sound = !string.IsNullOrEmpty(def.Sound) ? def.Sound : config.Sound;
            slot.schedule.Execute(() =>
            {
                mark.style.opacity = Mathf.Clamp01(config.Opacity);
                mark.style.scale = new Scale(Vector3.one);
            }).StartingIn(Ms(start));

            // 닿는 순간: 소리, 번짐, 줄 눌림
            slot.schedule.Execute(() =>
            {
                if (!string.IsNullOrEmpty(sound))
                {
                    Sound.Play(sound, SoundCategory.Ui, config.Volume);
                }

                bleed.style.opacity = Mathf.Clamp01(config.BleedOpacity);
                bleed.style.scale = new Scale(Vector3.one * Mathf.Max(1f, config.BleedScale));
                if (config.JoltPixels > 0f)
                {
                    row.style.translate = new Translate(0f, config.JoltPixels);
                }
            }).StartingIn(Ms(start + config.DropSeconds));

            if (config.JoltPixels > 0f)
            {
                slot.schedule.Execute(() => row.style.translate = new Translate(0f, 0f)).StartingIn(Ms(start + config.DropSeconds + config.JoltSeconds));
            }

            return true;
        }

        /// <summary>도장이 다 찍히기까지 걸리는 시간 (도장 n개).</summary>
        public static float Duration(int count)
        {
            var config = DayStampConfig.Load();
            return count <= 0 ? 0f : config.FirstDelay + (count - 1) * config.Interval + config.DropSeconds + config.BleedSeconds;
        }

        private static VisualElement Layer(VisualElement slot, string cssClass, Texture2D texture, float tilt)
        {
            var layer = new VisualElement { pickingMode = PickingMode.Ignore };
            layer.AddToClassList(cssClass);
            layer.style.backgroundImage = new StyleBackground(texture);
            layer.style.rotate = new Rotate(new Angle(tilt, AngleUnit.Degree));
            slot.Add(layer);
            return layer;
        }

        private static void Transition(VisualElement element, float seconds, EasingMode easing)
        {
            element.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("scale") };
            element.style.transitionDuration = new List<TimeValue> { new TimeValue(Mathf.Max(0f, seconds), TimeUnit.Second) };
            element.style.transitionTimingFunction = new List<EasingFunction> { new EasingFunction(easing) };
        }

        private static long Ms(float seconds) => (long)Mathf.Round(Mathf.Max(0f, seconds) * 1000f);
    }
}
