using System;
using System.Collections.Generic;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Endings;
using ApoGirl.Core.State;
using ApoGirl.Core.Text;
using ApoGirl.Presentation.Audio;
using ApoGirl.Presentation.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 엔딩 컷씬: 막 이름(암전 위에 잠깐) → 글(아래 자막, 한 문장씩) → 다리 문장(가운데 홀로) … → 엔딩 제목 → 명단 → 1년의 기록 → 타이틀로.
    /// 그림은 막과 글마다 갈아 끼우고(겹쳐 넘기기), 카메라는 늘 아주 느리게 움직인다. 시간·색조·그림은 Resources/Art/ending_cinema.json.
    /// 클릭·Space: 글이 떠오르는 중이면 빨리 감고, 다 떴으면 다음 장. 막 이름은 저절로 넘어간다.
    /// </summary>
    public sealed class EndingView
    {
        private const float RecordFadeSeconds = 0.8f;

        private enum CueKind
        {
            ActTitle,
            Text,
            Title,
            Roster,
            Record,
        }

        private sealed class Cue
        {
            public CueKind Kind;
            public EndingAct Act;
            public string Key = "";
            public List<string> Lines;
            public bool Last;
        }

        /// <summary>값 하나를 시간에 따라 옮긴다. 시작값은 차례가 왔을 때 읽는다. Seconds 0 = 그때 한 번 부르기.</summary>
        private sealed class Tween
        {
            public float Delay;
            public float Seconds;
            public Func<float> Get;
            public Action<float> Set;
            public float To;
            public float From;
            public bool Started;
            public bool Done;
            public Action Finished;
        }

        private sealed class Picture
        {
            public VisualElement Element;
            public EndingCinema.Shot Shot;
            public float Age;
        }

        private readonly EndingCinema _cinema = EndingCinema.Config;
        private readonly VisualElement _root;
        private readonly GameState _state;
        private readonly EndingResult _result;
        private readonly bool _isNew;
        private readonly Action _onFinished;

        private readonly VisualElement _frame;
        private readonly VisualElement _shade;
        private readonly VisualElement _scrim;
        private readonly VisualElement _curtain;
        private readonly VisualElement _texts;
        private readonly VisualElement _stage;
        private readonly Label _hint;
        private readonly VisualElement[] _bars = new VisualElement[2];

        private readonly List<Cue> _cues = new List<Cue>();
        private readonly List<Tween> _page = new List<Tween>();
        private readonly List<Tween> _ambient = new List<Tween>();
        private readonly List<Picture> _pictures = new List<Picture>();
        private readonly List<Texture2D> _made = new List<Texture2D>();

        private int _index = -1;
        private int _shots;
        private int _pagesOnShot;
        private Texture2D _art;
        private VisualElement _block;
        private float _last;
        private float _idle;
        private float _rate = 1f;
        private bool _busy;
        private bool _auto;
        private bool _queued;
        private bool _recordShown;

        /// <param name="opening">앞 장면(구조의 날 대화)의 그림. 있으면 그 그림에서 그대로 이어지고, 없으면 검은 화면으로 연다.</param>
        public EndingView(VisualElement parent, GameState state, EndingResult result, bool isNew, Action onFinished, Texture2D opening = null)
        {
            _state = state;
            _result = result;
            _isNew = isNew;
            _onFinished = onFinished;

            _root = new VisualElement { name = "ending-view" };
            _root.AddToClassList("ending-view");
            _frame = Layer("ending-frame");
            Stretch(Layer("ending-vignette"), Vignette());
            _shade = Layer("ending-shade");
            Stretch(_shade, Gradient());
            _shade.style.opacity = 0f;
            _scrim = Layer("ending-scrim");
            _scrim.style.opacity = 0f;
            _curtain = Layer("ending-curtain");
            _curtain.style.opacity = 1f;
            for (var i = 0; i < _bars.Length; i++)
            {
                _bars[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                _bars[i].AddToClassList("ending-bar");
                _bars[i].AddToClassList(i == 0 ? "top" : "bottom");
                _bars[i].style.height = 0f;
                _root.Add(_bars[i]);
            }

            _texts = Layer("ending-texts");
            _hint = new Label(Loc.T("ending.click")) { pickingMode = PickingMode.Ignore };
            _hint.AddToClassList("ending-hint");
            _hint.style.opacity = 0f;
            _root.Add(_hint);
            _stage = new VisualElement { name = "ending-stage" };
            _stage.AddToClassList("ending-stage");
            _stage.AddToClassList("hidden");
            _root.Add(_stage);
            parent.Add(_root);
            KoreanFont.ApplyDeep(_root);

            _root.RegisterCallback<PointerDownEvent>(_ => Advance());
            _root.RegisterCallback<DetachFromPanelEvent>(_ => _made.ForEach(UnityEngine.Object.Destroy));

            BuildCues();
            Open(opening);
            _last = Time.realtimeSinceStartup;
            Next();
            _root.schedule.Execute(Tick).Every(16);
        }

        public bool IsOpen => _root.parent != null;

        /// <summary>1년의 기록까지 왔는지 (그 뒤로는 단추로만 나간다).</summary>
        public bool RecordShown => _recordShown;

        /// <summary>글이 떠오르는 중이면 빨리 감고, 다 떴으면 다음 장으로 (기록 화면에서는 무시).</summary>
        public void Advance()
        {
            if (_recordShown)
            {
                return;
            }

            if (_busy)
            {
                // 빨리 감는 중에 또 누르면 끝나는 대로 다음 장
                _queued = _rate > 1f && !_auto;
                _rate = Mathf.Max(1f, _cinema.SkipSpeed);
                return;
            }

            Next();
        }

        // ── 차례 ──

        /// <summary>판정이 정한 장 차례에 엔딩 제목(이야기가 끝난 뒤, 명단 앞)과 기록을 끼운다.</summary>
        private void BuildCues()
        {
            Cue lastText = null;
            Cue roster = null;
            foreach (var page in _result.Pages)
            {
                switch (page.Kind)
                {
                    case EndingPageKind.ActTitle:
                        _cues.Add(new Cue { Kind = CueKind.ActTitle, Act = page.Act, Key = page.Key });
                        break;
                    case EndingPageKind.Roster:
                        roster = new Cue { Kind = CueKind.Roster, Act = page.Act, Lines = page.Lines };
                        break;
                    default:
                        lastText = new Cue { Kind = CueKind.Text, Act = page.Act, Key = page.Key };
                        _cues.Add(lastText);
                        break;
                }
            }

            if (lastText != null)
            {
                lastText.Last = true;
            }

            _cues.Add(new Cue { Kind = CueKind.Title, Act = _result.IsBad ? EndingAct.Whole : EndingAct.Future });
            if (roster != null)
            {
                _cues.Add(roster);
            }

            _cues.Add(new Cue { Kind = CueKind.Record });
        }

        private void Open(Texture2D opening)
        {
            foreach (var bar in _bars)
            {
                Height(bar, _cinema.OpenSeconds, 0f, _cinema.LetterboxHeight);
            }

            if (opening != null)
            {
                _curtain.style.opacity = 0f;
                ShowPicture(opening, EndingAct.Rescue, false);
            }
            else
            {
                // 검은 화면이 앞 화면을 천천히 덮는다
                _root.style.opacity = 0f;
                Fade(_ambient, _root, 0f, _cinema.OpenSeconds, 1f);
            }

            // 방송반 CD는 이야기가 시작되면 잦아든다
            Add(_ambient, 0f, _cinema.OpenSeconds * 2f, () => Sound.LoopVolume(CdPlayer.Channel), v => Sound.SetLoopVolume(CdPlayer.Channel, v), 0f, CdPlayer.Pause);
        }

        private void Next()
        {
            _index++;
            if (_index >= _cues.Count)
            {
                return;
            }

            var cue = _cues[_index];
            _page.Clear();
            _idle = 0f;
            _rate = 1f;
            _busy = true;
            _queued = false;
            _auto = cue.Kind == CueKind.ActTitle;
            var start = _index == 0 ? _cinema.OpenSeconds : TextOut();
            switch (cue.Kind)
            {
                case CueKind.ActTitle:
                    ShowActTitle(cue, start);
                    break;
                case CueKind.Text:
                    ShowText(cue, start);
                    break;
                case CueKind.Title:
                    ShowTitle(cue, start);
                    break;
                case CueKind.Roster:
                    ShowRoster(cue, start);
                    break;
                default:
                    ShowRecord();
                    break;
            }
        }

        /// <summary>암전 → 막 이름 → 다음 그림이 천천히 밝아진다. 저절로 다음 글로 넘어간다.</summary>
        private void ShowActTitle(Cue cue, float start)
        {
            Fade(_page, _curtain, start * 0.5f, _cinema.CurtainSeconds, 1f);
            var at = start * 0.5f + _cinema.CurtainSeconds;
            At(at, () => Swap(FirstArt(cue.Act), cue.Act, 0f));

            var block = Block("center");
            var name = Line(block, Loc.T(cue.Key), "ending-act-name");
            name.style.color = EndingCinema.Parse(_cinema.LookOf(cue.Act).TitleColor, Color.white);
            var rule = new VisualElement { pickingMode = PickingMode.Ignore };
            rule.AddToClassList("ending-act-rule");
            rule.style.width = 0f;
            block.Add(rule);
            var piece = _result.Of(cue.Act)?.Piece;
            if (piece != null && piece != _result.Ending)
            {
                // 대표 엔딩의 제목은 이야기가 끝난 뒤에만 보인다
                Line(block, StoryText.T(piece.TitleKey, _state), "ending-act-piece");
            }

            KoreanFont.ApplyDeep(block);
            at += _cinema.BlackSeconds;
            block.style.opacity = 0f;
            Fade(_page, block, at, _cinema.ActFadeSeconds, 1f);
            Add(_page, at, _cinema.ActFadeSeconds * 1.6f, () => 0f, v => rule.style.width = v, _cinema.ActRuleWidth);
            at += _cinema.ActFadeSeconds + _cinema.ActHoldSeconds;
            Fade(_page, block, at, _cinema.ActFadeSeconds, 0f);
            Fade(_page, _curtain, at + _cinema.ActFadeSeconds, _cinema.RevealSeconds, 0f);
        }

        /// <summary>글 한 장: 보통은 아래 자막, 다리 문장과 맺는 글은 어두워진 그림 가운데에.</summary>
        private void ShowText(Cue cue, float start)
        {
            var bridge = !string.IsNullOrEmpty(_cinema.CenterPrefix) && cue.Key.StartsWith(_cinema.CenterPrefix, StringComparison.Ordinal);
            var center = bridge || cue.Last;
            var art = _cinema.ArtFor(_result, cue.Act, cue.Key, _state);
            if (_index == 0)
            {
                // 막 이름 없이 바로 시작하는 이야기 (배드 엔딩)
                Swap(art, cue.Act, 0f);
                Fade(_page, _curtain, start, _cinema.RevealSeconds, 0f);
                start += _cinema.RevealSeconds;
            }
            else if (art != _art || _pagesOnShot >= _cinema.PagesPerShot)
            {
                ShowPicture(art, cue.Act, true);
                start += _cinema.DissolveSeconds * 0.5f;
            }

            _pagesOnShot++;
            if (cue.Last)
            {
                start += _cinema.LastLineDelay;
            }

            Fade(_ambient, _scrim, 0f, _cinema.DissolveSeconds, bridge ? _cinema.DimBridge : cue.Last ? _cinema.DimLast : 0f);
            Fade(_ambient, _shade, 0f, _cinema.DissolveSeconds * 0.5f, center ? 0f : 1f);

            var block = Block(center ? "center" : "caption");
            foreach (var sentence in SentenceSplitter.Split(StoryText.T(cue.Key, _state)))
            {
                Rise(Line(block, sentence, center ? "ending-line-center" : "ending-line"), start, _cinema.SentenceSeconds);
                start += _cinema.SentenceSeconds * 0.5f + _cinema.SentenceGap + sentence.Length * _cinema.SecondsPerChar;
            }

            KoreanFont.ApplyDeep(block);
        }

        /// <summary>엔딩 제목: 이야기가 끝나고 한 번 어두워진 뒤, 대표 그림 위에.</summary>
        private void ShowTitle(Cue cue, float start)
        {
            Fade(_page, _curtain, 0f, _cinema.CurtainSeconds, 1f);
            var at = Mathf.Max(start, _cinema.CurtainSeconds);
            At(at, () =>
            {
                Swap(_cinema.ArtOf(_result, cue.Act, _state), cue.Act, _cinema.DimTitle);
                _shade.style.opacity = 0f;
            });
            Fade(_page, _curtain, at + _cinema.BlackSeconds, _cinema.RevealSeconds, 0f);
            at += _cinema.TitleDelay;

            var ending = _result.Ending;
            var block = Block("center");
            if (ending != null)
            {
                at = Rise(Line(block, Loc.T("ending.cat." + ending.Category), "ending-category"), at, _cinema.ActFadeSeconds);
            }

            var title = ending == null ? Loc.T("end." + _state.Status) : StoryText.T(ending.TitleKey, _state);
            at = Rise(Line(block, title, "ending-title"), at, _cinema.ActFadeSeconds * 1.4f);
            var sub = SubTitle();
            if (sub.Length > 0)
            {
                // 큰 제목(그 뒤의 나) 아래에 작게 구조 장면 · 회고 축
                at = Rise(Line(block, sub, "ending-subtitle"), at, _cinema.ActFadeSeconds);
            }

            if (_isNew)
            {
                Rise(Line(block, Loc.T("ending.new"), "ending-new"), at, _cinema.ActFadeSeconds);
            }

            KoreanFont.ApplyDeep(block);
        }

        /// <summary>명단: 함께한 사람들과 세력의 '그 뒤'. 영화 끝의 이름들처럼 한 줄씩 떠오른다.</summary>
        private void ShowRoster(Cue cue, float start)
        {
            Fade(_ambient, _scrim, 0f, _cinema.DissolveSeconds, _cinema.DimRoster);
            var block = Block("center");
            var at = Rise(Line(block, Loc.T("ending.roster"), "ending-category"), start, _cinema.ActFadeSeconds);
            foreach (var key in cue.Lines)
            {
                Rise(Line(block, SentenceSplitter.Wrap(StoryText.T(key, _state), _cinema.RosterWrapChars), "ending-epilogue-line"), at, _cinema.SentenceSeconds);
                at += _cinema.RosterLineGap;
            }

            KoreanFont.ApplyDeep(block);
        }

        /// <summary>큰 제목 아래의 작은 줄: 구조 장면 · 회고 축 (대표 엔딩과 같은 조각은 뺀다). 배드 엔딩은 없다.</summary>
        private string SubTitle()
        {
            var parts = new List<string>();
            foreach (var act in new[] { EndingAct.Rescue, EndingAct.Reflection })
            {
                var piece = _result.Of(act)?.Piece;
                if (piece != null && piece != _result.Ending)
                {
                    parts.Add(StoryText.T(piece.TitleKey, _state));
                }
            }

            return string.Join(" · ", parts);
        }

        // ── 그림 ──

        /// <summary>막이 열릴 때의 그림: 그 막 첫 글의 그림.</summary>
        private Texture2D FirstArt(EndingAct act)
        {
            var next = _index + 1 < _cues.Count ? _cues[_index + 1] : null;
            return next != null && next.Kind == CueKind.Text ? _cinema.ArtFor(_result, act, next.Key, _state) : _cinema.ArtOf(_result, act, _state);
        }

        /// <summary>검은 막 뒤에서 그림을 바로 바꾼다.</summary>
        private void Swap(Texture2D art, EndingAct act, float dim)
        {
            _scrim.style.opacity = dim;
            ShowPicture(art, act, false);
        }

        private void ShowPicture(Texture2D art, EndingAct act, bool dissolve)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.AddToClassList("ending-layer");
            element.style.backgroundColor = EndingCinema.Parse(_result.Ending?.Color, new Color(0.12f, 0.13f, 0.18f));
            Art.StoryArt.SetCover(element, art);
            element.style.unityBackgroundImageTintColor = EndingCinema.Parse(_cinema.LookOf(act).Tint, Color.white);
            _frame.Add(element);
            var shots = _cinema.Shots;
            var picture = new Picture { Element = element, Shot = shots.Length > 0 ? shots[_shots++ % shots.Length] : new EndingCinema.Shot() };
            _pictures.Add(picture);
            Move(picture);
            _art = art;
            _pagesOnShot = 0;
            if (!dissolve)
            {
                RemoveBelow(picture);
                return;
            }

            element.style.opacity = 0f;
            Fade(_ambient, element, 0f, _cinema.DissolveSeconds, 1f, () => RemoveBelow(picture));
        }

        /// <summary>이 그림에 다 가려진 아래 그림들을 치운다.</summary>
        private void RemoveBelow(Picture top)
        {
            if (!_pictures.Contains(top))
            {
                return;
            }

            while (_pictures[0] != top)
            {
                _pictures[0].Element.RemoveFromHierarchy();
                _pictures.RemoveAt(0);
            }
        }

        private void Move(Picture picture)
        {
            var shot = picture.Shot;
            var k = Mathf.Sin(Mathf.Clamp01(picture.Age / Mathf.Max(1f, _cinema.ShotSeconds)) * Mathf.PI * 0.5f); // 천천히 멎는다
            var scale = Mathf.Lerp(shot.ScaleFrom, shot.ScaleTo, k);
            picture.Element.style.scale = new Scale(new Vector2(scale, scale));
            picture.Element.style.translate = new Translate(Length.Percent(Mathf.Lerp(shot.XFrom, shot.XTo, k)), Length.Percent(Mathf.Lerp(shot.YFrom, shot.YTo, k)));
        }

        // ── 글 ──

        private VisualElement Block(string place)
        {
            _block = new VisualElement { pickingMode = PickingMode.Ignore };
            _block.AddToClassList("ending-block");
            _block.AddToClassList(place);
            _texts.Add(_block);
            return _block;
        }

        private static Label Line(VisualElement block, string text, string cls)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(cls);
            block.Add(label);
            return label;
        }

        /// <summary>글 한 줄이 조금 아래에서 제자리로 떠오른다. 끝나는 때를 돌려준다.</summary>
        private float Rise(VisualElement line, float at, float seconds)
        {
            var rise = _cinema.CaptionRise;
            line.style.opacity = 0f;
            line.style.translate = new Translate(0f, rise);
            Add(_page, at, seconds, () => 0f, v =>
            {
                line.style.opacity = v;
                line.style.translate = new Translate(0f, rise * (1f - v));
            }, 1f);
            return at + seconds;
        }

        /// <summary>앞 글을 거둔다. 다음 글이 시작할 때를 돌려준다.</summary>
        private float TextOut()
        {
            var old = _block;
            if (old == null)
            {
                return 0f;
            }

            _block = null;
            Fade(_ambient, old, 0f, _cinema.CaptionOutSeconds, 0f, old.RemoveFromHierarchy);
            return _cinema.CaptionOutSeconds;
        }

        // ── 시간 ──

        private void Tick()
        {
            var now = Time.realtimeSinceStartup;
            var dt = Mathf.Min(now - _last, 0.1f);
            _last = now;
            foreach (var picture in _pictures)
            {
                picture.Age += dt;
                Move(picture);
            }

            Run(_ambient, dt);
            _ambient.RemoveAll(t => t.Done);
            if (_recordShown)
            {
                return;
            }

            if (!_busy)
            {
                _idle += dt;
                _hint.style.opacity = Mathf.Clamp01(_idle - _cinema.HintDelay) * 0.6f;
                return;
            }

            _hint.style.opacity = 0f;
            if (Run(_page, dt * _rate))
            {
                _busy = false;
                if (_auto || _queued)
                {
                    Next();
                }
            }
        }

        /// <summary>목록의 값들을 dt만큼 진행한다. 모두 끝났으면 true.</summary>
        private static bool Run(List<Tween> tweens, float dt)
        {
            var done = true;
            // 끝날 때 부르는 일이 목록을 늘릴 수 있어 차례 번호로 돈다
            for (var i = 0; i < tweens.Count; i++)
            {
                var tween = tweens[i];
                if (tween.Done)
                {
                    continue;
                }

                tween.Delay -= dt;
                if (tween.Delay > 0f)
                {
                    done = false;
                    continue;
                }

                if (!tween.Started)
                {
                    tween.Started = true;
                    tween.From = tween.Get?.Invoke() ?? 0f;
                }

                var k = tween.Seconds <= 0f ? 1f : Mathf.Clamp01(-tween.Delay / tween.Seconds);
                tween.Set?.Invoke(Mathf.Lerp(tween.From, tween.To, Mathf.SmoothStep(0f, 1f, k)));
                if (k >= 1f)
                {
                    tween.Done = true;
                    tween.Finished?.Invoke();
                }
                else
                {
                    done = false;
                }
            }

            return done;
        }

        private static void Add(List<Tween> tweens, float delay, float seconds, Func<float> get, Action<float> set, float to, Action finished = null)
        {
            tweens.Add(new Tween { Delay = delay, Seconds = seconds, Get = get, Set = set, To = to, Finished = finished });
        }

        private void At(float delay, Action action) => _page.Add(new Tween { Delay = delay, Finished = action });

        /// <summary>투명도를 지금 값에서 to로 (쓰기 전에 style.opacity를 한 번 정해 둔 요소, 안 정했으면 1).</summary>
        private static void Fade(List<Tween> tweens, VisualElement element, float delay, float seconds, float to, Action finished = null)
        {
            Add(tweens, delay, seconds, () => element.style.opacity.keyword == StyleKeyword.Undefined ? element.style.opacity.value : 1f, v => element.style.opacity = v, to, finished);
        }

        private void Height(VisualElement bar, float seconds, float from, float to)
        {
            Add(_ambient, 0f, seconds, () => from, v => bar.style.height = v, to);
        }

        // ── 층 ──

        private VisualElement Layer(string name)
        {
            var layer = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            layer.AddToClassList("ending-layer");
            layer.AddToClassList(name);
            _root.Add(layer);
            return layer;
        }

        private static void Stretch(VisualElement element, Texture2D texture)
        {
            element.style.backgroundImage = new StyleBackground(texture);
            element.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(Length.Percent(100f), Length.Percent(100f)));
        }

        /// <summary>가장자리 어둠.</summary>
        private Texture2D Vignette() => Make(96, 54, (x, y) =>
        {
            var d = new Vector2(x - 0.5f, y - 0.5f).magnitude / 0.707f;
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.05f, d)) * _cinema.Vignette;
        });

        /// <summary>자막 자리 어둠: 아래에서 위로 옅어진다.</summary>
        private Texture2D Gradient() => Make(2, 128, (_, y) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 0.08f, y)) * _cinema.CaptionShade);

        private Texture2D Make(int width, int height, Func<float, float, float> alpha)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, new Color(0f, 0f, 0f, alpha((x + 0.5f) / width, (y + 0.5f) / height)));
                }
            }

            texture.Apply();
            _made.Add(texture);
            return texture;
        }

        // ── 1년의 기록 ──

        private void ShowRecord()
        {
            _recordShown = true;
            _hint.AddToClassList("hidden");
            Fade(_ambient, _scrim, 0f, _cinema.DissolveSeconds, _cinema.DimRoster);
            foreach (var bar in _bars)
            {
                Height(bar, _cinema.OpenSeconds, _cinema.LetterboxHeight, 0f);
            }

            _stage.RemoveFromClassList("hidden");
            _stage.AddToClassList("ending-record");
            _stage.style.opacity = 0f;
            Fade(_ambient, _stage, _cinema.CaptionOutSeconds, RecordFadeSeconds, 1f);

            var header = new Label(Loc.T("ending.record_title"));
            header.AddToClassList("ending-record-title");
            _stage.Add(header);

            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.AddToClassList("ending-record-scroll");
            _stage.Add(scroll);

            var ending = _result.Ending;
            if (ending != null)
            {
                AddLine(scroll, Loc.T("ending.cat." + ending.Category) + " · " + StoryText.T(ending.TitleKey, _state), "ending-record-ending");
            }

            // 세 막 한 줄씩: 구조의 날 · 돌아보는 밤 · 그 뒤의 나
            foreach (var act in _result.Acts)
            {
                if (act.Piece != null)
                {
                    AddLine(scroll, Loc.T("ending.act." + act.Act) + " — " + StoryText.T(act.Piece.TitleKey, _state), "ending-record-line");
                }
            }

            AddLine(scroll, Loc.F("ending.weeks", _state.Calendar.Week), "ending-record-line");

            // 능력치 막대 그래프 (주간 기록에서 막이 끝날 때마다의 값)
            AddSection(scroll, Loc.T("ending.stats"));
            scroll.Add(new StatGraph(_state));

            var exploration = _state.Exploration;
            AddLine(scroll, Loc.F("ending.tendency", exploration.DayExplorations, exploration.NightExplorations, exploration.Downs), "ending-record-line");
            // 1년의 기록: 들키지 않은 탐험, 깊은 층, 세력 거래 (있었던 것만)
            var records = _state.Records;
            if (records.QuietRuns > 0) AddLine(scroll, Loc.F("ending.record.quiet", records.QuietRuns), "ending-record-line");
            if (records.DeepVisited.Count > 0) AddLine(scroll, Loc.F("ending.record.deep", records.DeepVisited.Count), "ending-record-line");
            if (records.TradeCount > 0) AddLine(scroll, Loc.F("ending.record.trades", records.TradeCount), "ending-record-line");
            AddLine(scroll, Companions(), "ending-record-line");

            if (_result.MomentKeys.Count > 0)
            {
                AddSection(scroll, Loc.T("ending.moments"));
                foreach (var key in _result.MomentKeys)
                {
                    AddLine(scroll, "· " + StoryText.T(key, _state), "ending-record-line");
                }
            }

            if (_result.EpilogueKeys.Count + _result.MoreEpilogueKeys.Count > 0)
            {
                // 명단에 실은 줄과, 다 못 실은 나머지 소식
                AddSection(scroll, Loc.T("ending.epilogue"));
                foreach (var key in _result.EpilogueKeys)
                {
                    AddLine(scroll, "· " + StoryText.T(key, _state), "ending-record-line");
                }

                foreach (var key in _result.MoreEpilogueKeys)
                {
                    AddLine(scroll, "· " + StoryText.T(key, _state), "ending-record-line");
                }
            }

            if (_state.Diary.Count > 0)
            {
                AddSection(scroll, Loc.T("ending.diary"));
                foreach (var entry in _state.Diary)
                {
                    var text = Loc.Lookup(Loc.UiTable, entry.TextKey);
                    if (!string.IsNullOrEmpty(text))
                    {
                        AddLine(scroll, Loc.F("ending.diary_line", entry.Week, StoryText.Format(text, _state)), "ending-record-diary");
                    }
                }
            }

            var button = new Button(Finish) { text = Loc.T("ending.to_title") };
            button.AddToClassList("ending-button");
            _stage.Add(button);
            KoreanFont.ApplyDeep(_stage);
        }

        private string Companions()
        {
            var names = new List<string>();
            foreach (var pair in _state.Npcs)
            {
                if (pair.Value.Status == NpcStatus.Joined)
                {
                    names.Add(Loc.T("npc." + pair.Key));
                }
            }

            return names.Count == 0 ? Loc.T("ending.companions_none") : Loc.F("ending.companions", string.Join(", ", names));
        }

        private void Finish()
        {
            _root.RemoveFromHierarchy();
            _onFinished?.Invoke();
        }

        private static void AddSection(VisualElement parent, string text)
        {
            var label = new Label(text);
            label.AddToClassList("ending-record-section");
            parent.Add(label);
        }

        private static void AddLine(VisualElement parent, string text, string cls)
        {
            var label = new Label(text);
            label.AddToClassList(cls);
            parent.Add(label);
        }
    }
}
