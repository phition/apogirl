using System;
using System.Collections.Generic;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Endings;
using ApoGirl.Core.State;
using ApoGirl.Presentation.Art;
using UnityEngine;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 엔딩 컷씬 설정 (Resources/Art/ending_cinema.json): 시간·막별 색조·카메라 움직임·어느 글에 어느 그림을 깔지.
    /// 그림 경로는 Resources/Art/Story 아래 (예: Endings/ENDING_SURVIVOR).
    /// </summary>
    [Serializable]
    internal sealed class EndingCinema
    {
        /// <summary>막마다의 색조: 그림에 곱하는 색, 막 제목 카드의 글자색.</summary>
        [Serializable]
        public sealed class ActLook
        {
            public string Act = "";
            public string Tint = "#FFFFFF";
            public string TitleColor = "#EEECE1";
        }

        /// <summary>글 키의 머리글이 맞으면 그 글 아래에 까는 그림. 위에서부터 첫 줄.</summary>
        [Serializable]
        public sealed class KeyImage
        {
            public string Prefix = "";
            public string Image = "";
        }

        /// <summary>조각의 그림을 따로 정한다: 제 그림이 없어 빌리거나, 인원에 맞춰 사람을 얹는 그림(Crew/…, CrewArt).</summary>
        [Serializable]
        public sealed class PieceImage
        {
            public string Id = "";
            public string Image = "";
        }

        /// <summary>카메라: 크기와 자리(그림 크기의 %)를 처음에서 끝까지 천천히. 자리는 (크기 − 1) ÷ 2를 넘지 않게 (넘으면 가장자리가 보인다).</summary>
        [Serializable]
        public sealed class Shot
        {
            public float ScaleFrom = 1.04f;
            public float ScaleTo = 1.12f;
            public float XFrom;
            public float XTo;
            public float YFrom;
            public float YTo;
        }

        public float OpenSeconds = 1.6f;
        public float CurtainSeconds = 1.4f;
        public float BlackSeconds = 0.5f;
        public float ActFadeSeconds = 1.1f;
        public float ActHoldSeconds = 1.8f;
        public float RevealSeconds = 2.4f;
        public float DissolveSeconds = 1.8f;
        public float CaptionOutSeconds = 0.45f;
        public float SentenceSeconds = 0.9f;
        public float SentenceGap = 0.55f;
        public float SecondsPerChar = 0.028f;
        public float CaptionRise = 10f;
        public float LastLineDelay = 1.2f;
        public float TitleDelay = 1.4f;
        public float RosterLineGap = 0.7f;
        public float HintDelay = 3.5f;
        public float SkipSpeed = 8f;
        public float ShotSeconds = 26f;
        public int PagesPerShot = 2;
        public float LetterboxHeight = 96f;
        public float DimBridge = 0.86f;
        public float DimLast = 0.88f;
        public float DimTitle = 0.86f;
        public float DimRoster = 0.93f;
        public float Vignette = 0.7f;
        public int RosterWrapChars = 48;
        public float CaptionShade = 0.94f;
        public float ActRuleWidth = 120f;

        /// <summary>구조의 날 대화 장면 뒤에 까는 그림 (엔딩 화면이 이 그림에서 이어진다).</summary>
        public string RescueScene = "";

        /// <summary>화면 가운데에 홀로 놓는 글 (다리 문장).</summary>
        public string CenterPrefix = "line.bridge";

        public ActLook[] Acts = Array.Empty<ActLook>();
        public PieceImage[] Pieces = Array.Empty<PieceImage>();
        public KeyImage[] Images = Array.Empty<KeyImage>();
        public Shot[] Shots = Array.Empty<Shot>();

        private static EndingCinema _config;

        public static EndingCinema Config
        {
            get
            {
                if (_config == null)
                {
                    var asset = Resources.Load<TextAsset>("Art/ending_cinema");
                    _config = asset != null ? JsonUtility.FromJson<EndingCinema>(asset.text) ?? new EndingCinema() : new EndingCinema();
                }

                return _config;
            }
        }

        public Texture2D RescueSceneArt(GameState state) => string.IsNullOrEmpty(RescueScene) ? null : StoryArt.Story(RescueScene, state);

        public ActLook LookOf(EndingAct act)
        {
            foreach (var look in Acts)
            {
                if (look.Act == act.ToString())
                {
                    return look;
                }
            }

            return new ActLook();
        }

        /// <summary>글 한 장 아래에 깔 그림: 글마다 정한 그림 → 다른 막·다른 엔딩에서 온 꼬리 글이면 그쪽 그림 → 그 막의 그림.</summary>
        public Texture2D ArtFor(EndingResult result, EndingAct act, string key, GameState state)
        {
            foreach (var entry in Images)
            {
                if (key.StartsWith(entry.Prefix, StringComparison.Ordinal))
                {
                    var art = StoryArt.Story(entry.Image, state);
                    if (art != null)
                    {
                        return art;
                    }
                }
            }

            foreach (var other in result.Acts)
            {
                if (other.Act != act && (Contains(other.Variant?.CodaKeys, key) || Contains(other.Piece?.CodaKeys, key)))
                {
                    return ArtOf(result, other.Act, state);
                }
            }

            // 관계 꼬리 (함께한 사람들·혼자 걸은 길): 그 엔딩의 그림
            if (act == EndingAct.Future && result.Ending != null && !key.StartsWith("ending." + result.Ending.Id + ".", StringComparison.Ordinal))
            {
                var parts = key.Split('.');
                var tail = parts.Length > 1 ? PieceArt(parts[1], state) : null;
                if (tail != null)
                {
                    return tail;
                }
            }

            return ArtOf(result, act, state);
        }

        /// <summary>그 막의 그림: 변형 그림 → 표(Pieces)에서 정한 그림 → 조각 이름의 그림. 막의 조각이 없으면(배드·남기로 한 판) 대표 엔딩.</summary>
        public Texture2D ArtOf(EndingResult result, EndingAct act, GameState state)
        {
            var chosen = result.Of(act);
            var piece = chosen?.Piece ?? result.Ending;
            var variant = chosen != null ? chosen.Variant : result.Variant;
            if (piece == null)
            {
                return null;
            }

            return StoryArt.Ending(variant?.Image) ?? PieceArt(piece.Id, state);
        }

        private Texture2D PieceArt(string id, GameState state)
        {
            foreach (var entry in Pieces)
            {
                if (entry.Id == id)
                {
                    return StoryArt.Story(entry.Image, state) ?? StoryArt.Ending(id);
                }
            }

            return StoryArt.Ending(id);
        }

        private static bool Contains(List<string> keys, string key) => keys != null && keys.Contains(key);

        public static Color Parse(string hex, Color fallback) => !string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out var color) ? color : fallback;
    }
}
