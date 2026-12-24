using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Data;
using ApoGirl.Presentation.App;
using ApoGirl.Presentation.Art;
using ApoGirl.Presentation.Audio;
using ApoGirl.Presentation.Dialogue;
using ApoGirl.Presentation.Text;
using ApoGirl.Systems.Save;
using ApoGirl.Systems.Session;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 거점 허브 화면 (문서 10장): 상단 바, 스탯, 행동 팔레트, 주간 플래너, 실행·결과 카드·주간 정산, 디버그(F1).
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class HubScreen : MonoBehaviour
    {
        private static readonly string[] FontClasses = { "font-small", "font-normal", "font-large" };

        [Tooltip("Boot 씬을 거치지 않고 Hub를 바로 실행할 때 쓸 정의 DB")]
        [SerializeField] private DefinitionDatabaseAsset _fallbackDatabase;

        private GameSession _session;
        private VisualElement _root;
        private TopBarView _topBar;
        private FactionAddonView _factionAddon;
        private BaseBoardView _baseBoard;
        private PaletteView _palette;
        private PlanAlertsView _planAlerts;
        private PlannerView _planner;
        private PlanSideView _planSide;
        private PlanFlowView _flow;
        private List<string> _pins = new List<string>();
        private Button _teacherButton;
        private Button _undoButton;
        private Button _redoButton;
        private Button _clearButton;

        // 선생님 추천 직후 한마디 (그 주 계획 단계 동안)
        private string _teacherSay;
        private int _teacherSayWeek = -1;
        private CardOverlay _card;

        /// <summary>방 해금 연출 (어둠 막 + 핀 조명)과, 지금 그 연출 코루틴이 도는 중인가.</summary>
        private HubRevealView _reveal;
        private bool _revealRunning;
        private DebugPanelView _debug;
        private BalanceLabView _lab;
        private EndingView _ending;
        private Label _teacherLine;
        private Button _runButton;
        private Label _toast;
        private ExecutionSpeed _speed = ExecutionSpeed.Fast;
        private WeekSummary _pendingSummary;
        private int _fontIndex = 1;
        private DialogueView _dialogueView;
        private ExpeditionPrepView _prep;
        private SettlementView _settlement;
        private FactionView _faction;
        private CraftTreeView _craftTree;
        private RecordDiaryView _diary;
        private StorageView _storage;
        private PowerAddonView _power;
        private EventDialoguePlayer _dialoguePlayer;
        private VisualElement _teacherAvatar;
        private HubLayers _layers;
        private DockView _dock;
        private MiniVitalsView _miniVitals;
        private StandingView _standing;
        private VisualElement _ticker;
        private VisualElement _standingArea;
        private HubSectionView _section;
        private VisualElement _sectionFrame;
        private VisualElement _teacherBox;
        private BbsView _bbs;

        // 선생님 한마디는 내용이 바뀌면 잠깐 펼쳐졌다가 뱃지만 남는다 (사용자 요청 2026-11-26). 뱃지를 누르면 마지막 말이 다시 펼쳐진다.
        private const long TeacherNoteMs = 5000;
        private string _teacherShown;
        private IVisualElementScheduledItem _teacherFold;
        private int _lastWarningCount = -1;
        private PeopleDrawerView _people;
        private GiveSheetView _give;

        /// <summary>허브 한 줄 멘트를 누를 때마다 다음 사람·다음 말로 (기획 D.5).</summary>
        private int _lineOffset;

        /// <summary>테스트용: 허브 진입 시 시작 이벤트를 자동으로 띄우지 않는다.</summary>
        public static bool AutoPlayOpening = true;

        /// <summary>Yarn 프로젝트 (Resources/Dialogue/ApoGirl.yarnproject).</summary>
        public const string YarnProjectResource = "Dialogue/ApoGirl";

        private void OnEnable()
        {
            _session = GameApp.EnsureSession(_fallbackDatabase);
            if (!_session.HasGame)
            {
                _session.NewGame(System.Environment.TickCount);
            }

            _root = GetComponent<UIDocument>().rootVisualElement;
            KoreanFont.Apply(_root);
            _root.Q("screen").AddToClassList(FontClasses[_fontIndex]);

            _topBar = new TopBarView(_root, _session);
            _baseBoard = new BaseBoardView(_root, _session);   // 거점 상황판 (BASE_TAB_PROPOSAL P1): 서랍 맨 위
            _factionAddon = new FactionAddonView(_root, _session) { FactionClicked = ShowFactionCard };   // 세력: 인물 서랍 왼쪽 덧판
            _diary = new RecordDiaryView(_root, _session);
            _storage = new StorageView(_root, _session);
            _power = new PowerAddonView(_root, _session);   // 전력 덧판: 보관함 탭 아래, 한 번에 하나만 펼친다
            _storage.Toggled = () =>
            {
                if (_storage.Expanded) _power.Collapse();
                _power.SetCovered(_storage.Expanded);
            };
            _power.Toggled = () =>
            {
                if (_power.Expanded) _storage.Collapse();
                _power.SetCovered(false);
            };
            _palette = new PaletteView(_root, _session);
            _craftTree = new CraftTreeView(_root, _session) { Picked = id => _palette.Select(id) };
            _palette.OpenTree = _craftTree.Show;
            _planner = new PlannerView(_root, _session, _palette.ActionFor, ShowToast);
            // 카드 끌어다 놓기: 팔레트 카드를 끌어 계획 칸에 놓는다
            _palette.DragBegan = _planner.BeginCardDrag;
            _palette.DragMoved = _planner.MoveCardDrag;
            _palette.DragEnded = _planner.EndCardDrag;
            _planSide = new PlanSideView(_root, _session);
            _flow = new PlanFlowView(_root, _session);
            _pins = TeacherPinPrefs.Load(_session.Definitions.Balance);
            _session.TeacherPins = _pins;
            _planner.Picked = id =>
            {
                _palette.Select(id);
                ShowToast(Loc.F("plan.picked", Loc.Action(id, "short")));
            };
            _planAlerts = new PlanAlertsView(_root, _session)
            {
                Hovered = text =>
                {
                    if (text == null) ShowIdleDetail();
                    else _planSide.ShowText(text);
                },
                // 식량·물은 식단을 고르면 바로 달라지니 식단 화면으로, 나머지는 도움이 되는 행동이 모인 "지금" 탭으로
                Clicked = alert =>
                {
                    if (alert.Id == "food_short" || alert.Id == "water_short") _give.ShowDiet();
                    else _palette.ShowNow();
                },
            };
            _palette.NowActions = () => PlanNow.Collect(_session.State, _session.Definitions, PlanAlertsView.VisibleRaid(_session), _planAlerts.Supply?.Food, _planAlerts.Supply?.Water);
            _palette.CardHovered = id =>
            {
                if (id == null) ShowIdleDetail();
                else _planSide.ShowAction(id, CardName(id));
            };
            _palette.SelectionChanged = OnHeldChanged;
            _planner.Hovered = slot =>
            {
                _flow.SetFocus(slot);
                if (slot < 0) ShowIdleDetail();
                else _planSide.ShowSlot(slot, _flow.Current, _planAlerts.Supply);
            };
            _planner.Placing = (slot, id) =>
            {
                _flow.SetFocus(slot);
                _planSide.ShowPlacing(slot, id, CardName(_palette.SelectedActionId), _planAlerts.Supply);
            };
            // 카드를 들고 있을 때의 우클릭은 보드 어디서든 내려놓기 (칸 비우기보다 먼저 받는다)
            _root.Q("board").RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button == 1 && _palette.Drop())
                {
                    evt.StopImmediatePropagation();
                }
            }, TrickleDown.TrickleDown);
            _planner.GhostChanged = ids => _flow.SetGhost(ids);
            _planner.Pins = () => TeacherPins.Parse(_pins);
            _planner.TogglePin = TogglePin;
            _layers = new HubLayers(_root) { CanPlan = () => _session.IsPlanning, Opened = () => { _storage.Refresh(); _power.Refresh(); } };
            _layers.BaseOpened = () =>
            {
                _baseBoard.MarkSeen();
                _layers.SetBaseAlert(false);
            };
            _baseBoard.ActionPicked = id =>
            {
                _layers.CloseBase();
                _palette.Select(id);
                _layers.SetBoard(true);
                ShowToast(Loc.T("plan.pick_slot"));
            };
            _baseBoard.BoardRequested = () =>
            {
                _layers.CloseBase();
                _layers.SetBoard(true);
            };
            _dock = new DockView(_root, _session, () => _layers.ToggleBoard());
            _miniVitals = new MiniVitalsView(_root, _session, () => _layers.ToggleRecord());
            _standing = new StandingView(_root.Q("standing"), () => _session.State, () => _session.Definitions.Balance);
            _ticker = _root.Q("ticker");
            CdPlayer.Resume(_session.State); // 고른 CD가 있으면 허브에 들어올 때 이어서 (기획 A)
            _standingArea = _root.Q("standing-area");
            _sectionFrame = _root.Q("section-frame");
            _section = new HubSectionView(_root.Q("section"), _session)
            {
                ActionPicked = id =>
                {
                    _palette.Select(id);
                    _layers.SetBoard(true);
                    ShowToast(Loc.T("plan.pick_slot"));
                },
            };
            // 거점 상황판 시설 칸 (P2): 마우스를 올리면 단면도의 그 방이 빛나고, 누르면 서랍을 닫고 그 방을 보여 준다
            _baseBoard.RoomHovered = id => _section.Highlight(id);
            _baseBoard.RoomPicked = id =>
            {
                _layers.CloseBase();
                _section.FocusRoom(id);
            };
            _teacherBox = _root.Q("teacher-box");
            // 방 해금 연출: 화면 전체 어둠 막 + 방금 열린 방의 핀 조명 (값은 hub_section.json Reveal)
            var sectionConfig = HubSectionConfig.Load();
            _reveal = new HubRevealView(_root.Q("screen") ?? _root, sectionConfig.Reveal, sectionConfig.Lighting.AlphaGamma);
            _revealRunning = false;
            _card = new CardOverlay(_root);
            _lab = new BalanceLabView(_root, _session, Refresh);
            _debug = new DebugPanelView(_root.Q("debug-panel"), _session, ForceEvent, () => ShowEnd(true), () => _lab.Toggle());
            _dialogueView = new DialogueView(_root)
            {
                PortraitFor = speaker => StoryArt.Portrait(speaker, YarnFunctions.Name(), _session.State),
            };
            Sound.AttachUiClicks(_root);
            _teacherAvatar = new VisualElement { name = "teacher-avatar", pickingMode = PickingMode.Ignore };
            _teacherAvatar.AddToClassList("teacher-avatar");
            _root.Q("teacher-box").Add(_teacherAvatar);
            _prep = new ExpeditionPrepView(_root, _session);
            _settlement = new SettlementView(_root, _session);
            _faction = new FactionView(_root, _session)
            {
                Traded = message =>
                {
                    ShowToast(message);
                    Refresh();
                },
            };
            _people = new PeopleDrawerView(_root, _session) { Changed = Refresh, RolesRequested = ShowRoles };
            _section.RolesRequested = ShowRoles;
            _bbs = new BbsView(_root.Q("screen") ?? _root, _session)
            {
                // 컴퓨터가 멎었다: 남은 시간은 알려 주지 않고 이 말만 남긴다
                WentDown = () => _card.ShowMessage(Loc.T("bbs.title"), Loc.T("bbs.down")),
            };
            _section.BbsRequested = OpenBbs;
            if (Core.Rules.BbsRules.IsKnown(_session.State))
            {
                _bbs.Warm();   // 온라인 게시판의 이용자 기록을 미리 (새 계정 대기가 컴퓨터 앞에 앉기 전에 끝나게)
            }
            _give = new GiveSheetView(_root, _session);
            _teacherBox.RegisterCallback<ClickEvent>(_ =>
            {
                if (_teacherBox.ClassListContains("collapsed"))
                {
                    // 뱃지를 누르면 마지막 말을 다시 보여 준다
                    ShowTeacherNote();
                    return;
                }

                // 펼쳐진 쪽지를 누르면 다음 말
                _lineOffset++;
                Refresh();
                ShowTeacherNote();
            });
            var yarnProject = Resources.Load<Yarn.Unity.YarnProject>(YarnProjectResource);
            if (yarnProject != null && yarnProject.Program != null)
            {
                _dialoguePlayer = new EventDialoguePlayer(yarnProject, _dialogueView) { CommandHandler = HandleDialogueCommand };
            }
            else
            {
                Debug.LogWarning("Yarn 프로젝트를 불러오지 못함: Resources/" + YarnProjectResource);
            }
            _teacherLine = _root.Q<Label>("teacher-line");
            _toast = _root.Q<Label>("toast");
            _root.Q<Label>("teacher-name").text = Loc.T("hub.teacher_name");
            _root.Q<Label>("backdrop-label").text = Loc.T("hub.backdrop");

            BindButtons();

            _session.StateChanged += Refresh;
            _session.WeekEnded += OnWeekEnded;
            Refresh();

            if (_session.IsEnded)
            {
                ShowEnd();
            }
            else if (_session.HasPendingOpening && AutoPlayOpening)
            {
                StartCoroutine(OpeningRoutine());
            }
        }

        /// <summary>
        /// Unity 6.6은 UIDocument 옆에 PanelRenderer를 붙여 같은 UXML 사본을 따로 그린다.
        /// 탐험 중 허브를 숨길 때 그 사본도 함께 꺼야 탐험 화면이 가려지지 않는다.
        /// </summary>
        private void SetPanelRendererEnabled(bool enabled)
        {
            var renderer = GetComponent<PanelRenderer>();
            if (renderer != null)
            {
                renderer.enabled = enabled;
            }
        }

        /// <summary>새 게임 직후: 1막 시작 이벤트 (선생님과의 만남).</summary>
        private IEnumerator OpeningRoutine()
        {
            yield return null;
            while (_session.HasPendingOpening && _session.IsPlanning)
            {
                _session.StartOpening();
                while (_session.HasPendingEvent)
                {
                    yield return PlayPendingEvent();
                }
            }

            Refresh();
        }

        /// <summary>허브 위에 다른 창(결과 카드·대화·엔딩·결산·출정 준비·배분)이 떠 있는지.</summary>
        private bool AnyWindowOpen() =>
            _card.IsOpen || _dialogueView.IsOpen || (_ending != null && _ending.IsOpen) || _settlement.IsOpen || _prep.IsOpen || _give.IsOpen;

        private void OnDisable()
        {
            if (_session == null)
            {
                return;
            }

            _session.StateChanged -= Refresh;
            _session.WeekEnded -= OnWeekEnded;
            CdPlayer.Pause(); // 허브를 떠나면 (타이틀·엔딩) CD도 멈춘다
        }

        private void Update()
        {
            // 계획 중에 방이 열렸으면(디버그 해금·계획 중 이벤트) 다른 창이 없을 때 바로 보여 준다. 실행 중에는 RunWeek가 칸 사이에 끼운다
            if (_section != null && _section.HasNewlyOpened && !_revealRunning && _session.IsPlanning && _session.HasMetTeacher
                && !AnyWindowOpen() && (_bbs == null || !_bbs.IsOpen) && (_lab == null || !_lab.IsOpen))
            {
                StartCoroutine(PlayRoomReveals());
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            // 방 해금 연출 중: 아무 키나 누르면 넘기고, 다른 단축키는 쉰다
            if (_reveal != null && _reveal.IsPlaying)
            {
                if (keyboard.anyKey.wasPressedThisFrame)
                {
                    _reveal.Skip();
                }

                return;
            }

            if (keyboard.f1Key.wasPressedThisFrame && DebugAccess.Enabled)
            {
                _debug.Toggle();
            }

            // PC통신 화면에서는 글자를 치고 있으니 허브 단축키를 모두 쉰다 (Esc·명령은 그 화면이 받는다)
            if (_bbs != null && _bbs.IsOpen)
            {
                return;
            }

            // 밸런스 표가 열려 있으면 허브 단축키는 쉬고, Esc는 표를 닫는다
            if (_lab.IsOpen)
            {
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    _lab.Hide();
                }

                return;
            }

            var busy = AnyWindowOpen();

            // Esc: 배분 화면이 열려 있으면 닫는다 (실행하지 않고 계획으로)
            if (_give.IsOpen && keyboard.escapeKey.wasPressedThisFrame)
            {
                _give.Hide();
                return;
            }

            // Esc: 설계도가 열려 있으면 닫는다 (계획 보드는 그대로)
            if (_craftTree.IsOpen && keyboard.escapeKey.wasPressedThisFrame)
            {
                _craftTree.Hide();
                return;
            }

            // Esc: 세력 화면이 열려 있으면 먼저 닫는다
            if (_faction.IsOpen && keyboard.escapeKey.wasPressedThisFrame)
            {
                _faction.Hide();
                return;
            }

            // 대화 중에는 말하는 사람 초상이 왼쪽에 나오므로 입상·요약·선생님 한마디를 잠시 숨긴다
            _standingArea.EnableInClassList("hidden", _dialogueView.IsOpen);
            _teacherBox.EnableInClassList("hidden", _dialogueView.IsOpen);
            if (!busy && keyboard.tabKey.wasPressedThisFrame)
            {
                _layers.ToggleBoard();
            }

            // 계획 되돌리기·다시 하기 (Docs/TEACHER_PLAN_PROPOSAL.md 5.3)
            if (!busy && _session.IsPlanning && keyboard.ctrlKey.isPressed)
            {
                if (keyboard.zKey.wasPressedThisFrame)
                {
                    if (keyboard.shiftKey.isPressed) RedoPlan();
                    else UndoPlan();
                }
                else if (keyboard.yKey.wasPressedThisFrame)
                {
                    RedoPlan();
                }
            }

            // Esc: 카드를 들고 있으면 내려놓기만 한다 (보드는 그대로)
            if (!busy && _layers.BoardOpen && keyboard.escapeKey.wasPressedThisFrame && _palette.Drop())
            {
                return;
            }

            if (!busy && keyboard.escapeKey.wasPressedThisFrame)
            {
                _section.HideRoomPanel();
                _layers.CloseTop();
            }

            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)
            {
                if (_ending != null && _ending.IsOpen)
                {
                    _ending.Advance();
                }
                else
                {
                    _dialogueView.Advance();
                }
            }
        }

        private void BindButtons()
        {
            _root.Q<Button>("save-button").text = Loc.T("hub.save");
            _root.Q<Button>("save-button").clicked += ShowSaveCard;
            _root.Q<Button>("menu-button").text = Loc.T("hub.menu");
            StoryArt.SetIcon(_root.Q<Button>("menu-button"), StoryArt.Icon("menu.settings"), 22f);
            _root.Q<Button>("menu-button").clicked += ShowMenuCard;
            _root.Q<Button>("plan-open-button").clicked += () => _layers.ToggleBoard();

            _runButton = _root.Q<Button>("run-button");
            _runButton.clicked += () =>
            {
                if (!_session.IsPlanning || _card.IsOpen || _give.IsOpen)
                {
                    return;
                }

                // 한 주 실행: ① 이번 주 식단·배분 → ② 스케줄 실행 (1주차 창고에 갇힌 주는 바로 실행)
                _layers.CloseAll();
                if (!_give.Show(received => StartCoroutine(RunWeek(received))))
                {
                    StartCoroutine(RunWeek(null));
                }
            };

            BindBoardTools();
            var planButtons = _root.Q("plan-buttons");
            planButtons.Add(SmallButton(Loc.T("plan.copy_last"), () => _session.CopyLastWeek()));
            planButtons.Add(SmallButton(Loc.T("plan.save_preset"), ShowSavePresetCard));
            planButtons.Add(SmallButton(Loc.T("plan.load_preset"), ShowPresetListCard));

            var speedButtons = _root.Q("speed-buttons");
            foreach (var speed in new[] { ExecutionSpeed.Normal, ExecutionSpeed.Fast, ExecutionSpeed.EventsOnly })
            {
                var button = SmallButton(Loc.T("speed." + speed), () =>
                {
                    _speed = speed;
                    Refresh();
                });
                button.name = "speed-" + speed;
                StoryArt.SetIcon(button, StoryArt.Icon(speed == ExecutionSpeed.Normal ? "ctl.speed_1" : speed == ExecutionSpeed.Fast ? "ctl.speed_2" : "ctl.skip"), 18f);
                speedButtons.Add(button);
            }
        }

        /// <summary>거점 서랍을 열고 역할 판까지 내린다 (인물 서랍 역할 글·방 패널 "○○ 자리" 줄에서, P3).</summary>
        private void ShowRoles()
        {
            _layers.OpenBase();
            _baseBoard.ScrollToRoles();
        }

        private void Refresh()
        {
            if (_session?.State == null)
            {
                return;
            }

            _topBar.Refresh();
            _baseBoard.Refresh();
            if (_layers.BaseOpen) _baseBoard.MarkSeen();   // 열어 둔 채 생긴 알림은 이미 보고 있다
            _layers.SetBaseAlert(_baseBoard.HasUnseenAlert);
            _diary.Refresh();
            _storage.Refresh();
            _power.Refresh();
            _planAlerts.Refresh();   // "지금" 탭이 여기서 센 예상을 쓴다
            _palette.Refresh();
            var warned = _planSide.Refresh();
            _planner.Refresh(warned);
            _planner.ShowShortDays(_planAlerts.Supply?.Food.ShortDay ?? 0, _planAlerts.Supply?.Water.ShortDay ?? 0);
            _flow.Refresh();
            RefreshBoardTools();
            _dock.Refresh(warned);
            _miniVitals.Refresh();
            _people.Refresh();
            _factionAddon.Refresh();
            _debug.Refresh();

            // 입상: 계획을 고치다 경고가 늘면 잠깐 놀란 얼굴
            var warningCount = _session.IsPlanning ? _session.Warnings().Count : 0;
            if (_session.IsPlanning && _lastWarningCount >= 0 && warningCount > _lastWarningCount)
            {
                _standing.React("surprised", 1.4f);
            }
            else
            {
                _standing.Refresh(warningCount > 0);
            }

            _lastWarningCount = _session.IsPlanning ? warningCount : -1;
            var planButton = _root.Q<Button>("plan-open-button");
            planButton.text = _session.IsPlanning ? Loc.T("hud.plan") : Loc.T("hud.plan_running");
            planButton.SetEnabled(_session.IsPlanning);

            _runButton.text = _session.IsExecuting ? Loc.T("plan.running") : Loc.T("plan.run");
            _runButton.SetEnabled(_session.IsPlanning);
            foreach (var speed in new[] { ExecutionSpeed.Normal, ExecutionSpeed.Fast, ExecutionSpeed.EventsOnly })
            {
                _root.Q("speed-" + speed).EnableInClassList("selected", speed == _speed);
            }

            // 0겹: 선생님을 만난 뒤에는 학교 단면도, 그 전(창고에 갇힌 1주차)에는 거처 그림
            var withSection = _session.HasMetTeacher;
            _sectionFrame.EnableInClassList("hidden", !withSection);
            _root.Q("screen").EnableInClassList("with-section", withSection);
            if (withSection)
            {
                if (_session.IsPlanning)
                {
                    _section.SetTime(Core.State.DayPhase.Day, false);
                }

                _section.Refresh();
            }

            // 그림 (M6-5): 거처 배경, 선생님 얼굴 (그림이 없으면 지금처럼 글자)
            var backdrop = StoryArt.Backdrop(_session.State);
            StoryArt.SetCover(_root.Q("backdrop"), backdrop);
            _root.Q("backdrop-label").EnableInClassList("hidden", backdrop != null);
            // 한 줄 멘트: 보통은 윤 선생님, 가까워진 동료가 가끔 대신 말한다 (기획 D.5)
            var speaker = _session.HasMetTeacher ? CompanionSpeaker(warned.Count > 0) : null;
            var avatar = !_session.HasMetTeacher ? null : speaker != null ? StoryArt.Icon("npc." + speaker) : StoryArt.Ui("avatar_teacher");
            StoryArt.SetContain(_teacherAvatar, avatar);
            _teacherAvatar.EnableInClassList("hidden", avatar == null);

            // 선생님을 만나기 전 (1주차 창고): 혼잣말
            _root.Q<Label>("teacher-name").text = !_session.HasMetTeacher ? Loc.T("hub.alone_name") : speaker != null ? Loc.T("npc." + speaker) : Loc.T("hub.teacher_name");
            _teacherLine.text = !_session.HasMetTeacher ? Loc.T(_session.IsExecuting ? "hub.alone_running" : "hub.alone_line")
                : speaker != null ? CompanionLine(speaker) : TeacherLine(warned.Count > 0);
            _teacherBox.EnableInClassList("no-avatar", avatar == null);

            // 말이 바뀌었을 때만 펼친다
            var shown = _root.Q<Label>("teacher-name").text + "|" + _teacherLine.text;
            if (shown != _teacherShown)
            {
                _teacherShown = shown;
                ShowTeacherNote();
            }
        }

        /// <summary>대본 명령. &lt;&lt;mock_exam&gt;&gt; = 수능날 모의고사 화면을 띄우고 끝날 때까지 기다린다 (점수는 대본 함수 exam_score()).</summary>
        private async System.Threading.Tasks.Task HandleDialogueCommand(Yarn.Command command, System.Threading.CancellationToken token)
        {
            if (command.Text.Trim() == "mock_exam")
            {
                MockExamView.LastScore = -1;
                await new MockExamView(_root.Q("screen") ?? _root).Run();
                // 높은 점수는 깃발로 남는다 (연구자 엔딩이 읽는다). 점수 자체는 수치에 쓰지 않는다
                Core.Rules.ExamRules.Record(_session.State, MockExamView.LastScore, _session.Definitions.Balance);
                return;
            }

            Debug.LogWarning("[Yarn] 처리하지 않는 명령: " + command.Text);
        }

        /// <summary>컴퓨터실 컴퓨터로 PC통신 '이제누리'에 접속한다 (계획 중에만, 이번 주에 멎었으면 못 켠다).</summary>
        private void OpenBbs()
        {
            if (!_session.IsPlanning || _card.IsOpen || _dialogueView.IsOpen)
            {
                ShowToast(Loc.T("bbs.busy"));
                return;
            }

            if (Core.Rules.BbsRules.IsDown(_session.State))
            {
                ShowToast(Loc.T("bbs.down_again"));
                return;
            }

            // 전화선은 전력 없이도 살아 있지만, 컴퓨터를 켜려면 여유 전력이 있어야 한다
            if (!Core.Rules.BbsRules.HasPower(_session.State, _session.Definitions.Balance))
            {
                ShowToast(Loc.F("bbs.no_power", _session.Definitions.Balance.Appliances?.FirstOrDefault(a => a.Id == _session.Definitions.Balance.BbsAppliance)?.Power ?? 0));
                return;
            }

            _layers.CloseAll();
            _bbs.Open();
        }

        /// <summary>한마디 쪽지를 펼치고, 잠시 뒤 뱃지만 남기고 접는다.</summary>
        private void ShowTeacherNote()
        {
            _teacherBox.RemoveFromClassList("collapsed");
            _teacherFold?.Pause();
            _teacherFold = _teacherBox.schedule.Execute(() => _teacherBox.AddToClassList("collapsed")).StartingIn(TeacherNoteMs);
        }

        /// <summary>
        /// 이번에 한 줄 멘트를 할 동료 (없으면 null = 선생님). 실행 중·경고·수면 부채는 늘 선생님이 말한다.
        /// 호감이 일정 이상인 동료만, 주마다(또는 멘트를 누를 때마다) 몇 번에 한 번 차례로 나온다.
        /// </summary>
        private string CompanionSpeaker(bool hasWarnings)
        {
            var state = _session.State;
            var balance = _session.Definitions.Balance;
            if (_session.IsExecuting || hasWarnings || state.Player.SleepDebt >= 3 || balance.HubCompanionLineEvery <= 0)
            {
                return null;
            }

            var close = state.Npcs.Where(n => n.Value.Status == NpcStatus.Joined && n.Value.Affinity >= balance.HubCompanionLineAffinity)
                .Select(n => n.Key).OrderBy(k => k, System.StringComparer.Ordinal).ToList();
            var turn = state.Calendar.Week + _lineOffset;
            if (close.Count == 0 || turn % balance.HubCompanionLineEvery != 0)
            {
                return null;
            }

            return close[turn / balance.HubCompanionLineEvery % close.Count];
        }

        private string CompanionLine(string npcId)
        {
            var index = (_session.State.Calendar.Week + _lineOffset) % 3;

            // 적성 방이 아직 없으면 가끔 바람을 말한다 (방 이름은 말하지 않는다)
            if (index == 0 && ApoGirl.Core.Rules.TogetherRules.WishesForAptitudeRoom(_session.State, _session.Definitions, npcId))
            {
                var wish = Loc.Lookup(Loc.UiTable, "hubline.wish." + npcId);
                if (!string.IsNullOrEmpty(wish))
                {
                    return wish;
                }
            }

            var text = Loc.Lookup(Loc.UiTable, "hubline." + npcId + "." + index);
            return string.IsNullOrEmpty(text) ? Loc.T("hubline.generic." + index) : text;
        }

        private string TeacherLine(bool hasWarnings)
        {
            var state = _session.State;
            if (_session.IsExecuting)
            {
                return Loc.T("teacher.running");
            }

            if (_teacherSay != null && _teacherSayWeek == state.Calendar.Week && _session.IsPlanning)
            {
                return _teacherSay;
            }

            if (state.Player.SleepDebt >= 3)
            {
                return Loc.T("teacher.sleep_debt");
            }

            if (hasWarnings)
            {
                return Loc.T("teacher.warn");
            }

            var line = ApoGirl.Core.Rules.LineRules.Pick(state, _session.Definitions, ApoGirl.Core.Definitions.LineKind.TeacherComment,
                ApoGirl.Core.Events.EventContext.FromCalendar(state));
            if (line != null)
            {
                return Loc.T(line.TextKey);
            }

            // 가까워진 선생님은 말투가 조금 풀린다 (기획 C.1)
            var close = state.Teacher.Affinity >= _session.Definitions.Balance.HubCompanionLineAffinity;
            return Loc.T((close ? "teacher.idle_close." : "teacher.idle.") + (state.Calendar.Week + _lineOffset) % 4);
        }

        // ── 실행 ──

        /// <summary>배분을 받은 사람들이 차례로 고마워한다: 단면도 머리 위 말풍선, 안 보이면 알림 한 줄.</summary>
        private void ShowThanks(List<(string Id, bool Liked)> received)
        {
            if (received == null || received.Count == 0)
            {
                return;
            }

            var hidden = new List<string>();
            for (var i = 0; i < received.Count; i++)
            {
                var (id, liked) = received[i];
                var text = PeopleUi.Thanks(id, liked, _session.State.Calendar.Week * 7 + i);
                if (!_session.HasMetTeacher || !_section.ShowBubble(id, text, i * 0.7f))
                {
                    hidden.Add(Loc.F("give.thanks_toast", Loc.T("npc." + id), HubSectionConfig.Spoken(id, text)));
                }
            }

            if (hidden.Count > 0)
            {
                ShowToast(string.Join("\n", hidden));
            }
        }

        /// <summary>희망 덕에 남기로 한 동료: "{이름}, 너랑 같이 있으면 희망이 느껴져." (동료별 문구 hope.bubble.{NPC}, 없으면 hope.bubble)</summary>
        private void ShowHopeHeld(string npcId)
        {
            if (string.IsNullOrEmpty(npcId))
            {
                return;
            }

            var text = HopeBubble(npcId);
            if (!_session.HasMetTeacher || !_section.ShowBubble(npcId, text, 0.4f, 3.6f))
            {
                ShowToast(Loc.F("give.thanks_toast", Loc.T("npc." + npcId), HubSectionConfig.Spoken(npcId, text)));
            }
        }

        /// <summary>말풍선 문구: {0} 부르는 이름, {1} 부르는 말(이름+아/야), {2} 성까지 붙인 이름.</summary>
        public static string HopeBubble(string npcId)
        {
            var given = YarnFunctions.Given();
            var key = "hope.bubble." + npcId;
            var format = Loc.T(key);
            if (format == key)
            {
                format = Loc.T("hope.bubble");
            }

            return string.Format(format, given, ApoGirl.Core.Text.KoreanJosa.Attach(given, "아/야"), YarnFunctions.Name());
        }

        /// <summary>함께한 시간: 곁에 있던 사람 머리 위 말풍선 (단면도에 안 보이면 생략, 결과 한 줄에 이름이 남는다).</summary>
        private void ShowTogether(SlotOutcome outcome)
        {
            if (outcome.Together == null || !_session.HasMetTeacher)
            {
                return;
            }

            var seed = outcome.Week * 31 + outcome.Day * 3 + (int)outcome.Phase;
            var shown = 0;
            for (var i = 0; i < outcome.Together.Count; i++)
            {
                var entry = outcome.Together[i];
                if (!entry.Absent)
                {
                    _section.ShowBubble(entry.Id, PeopleUi.Together(entry.Id, entry.Aptitude, seed + i * 7), 0.2f + shown++ * 0.6f);
                }
            }

            // 동아리 (확장 7): 같이 한 사람 말풍선
            if (outcome.Club != null)
            {
                _section.ShowBubble(outcome.Club.NpcId, Loc.T("club.bubble." + outcome.Club.Activity), 0.2f + shown++ * 0.6f);
            }

            // 동료 탐험에서 돌아온 사람: 구해 온 것 말풍선
            foreach (var back in outcome.OutingReturns ?? new List<OutingReturn>())
            {
                _section.ShowBubble(back.NpcId, PeopleUi.ReturnBubble(back), 0.2f + shown++ * 0.6f, 3f);
            }
        }

        private IEnumerator RunWeek(List<(string Id, bool Liked)> received)
        {
            _pendingSummary = null;
            _layers.CloseAll();
            _session.BeginWeek();
            ShowThanks(received);
            var daySlots = new List<SlotOutcome>();   // 하루 보고 (보통 속도): 오늘 지난 칸들
            while (_session.IsExecuting)
            {
                // 단면도: 이번 칸의 방으로 걸어간다 (이벤트만이 아니면 걷는 모습을 조금 보여 준다)
                if (_session.HasMetTeacher)
                {
                    var calendar = _session.State.Calendar;
                    var slot = _session.State.Plan.Slots[CalendarRules.SlotIndex(calendar.Day, calendar.Phase)];
                    _section.SetTime(calendar.Phase, true);
                    var travel = _section.Act(slot.ActionId);
                    var wait = ExecutionPacer.WalkSeconds(travel, _speed);
                    if (wait > 0.05f)
                    {
                        yield return new WaitForSeconds(wait);
                    }
                }

                var outcome = _session.Step();
                ShowTogether(outcome);
                if (outcome.AwaitingExpedition)
                {
                    // 출정 준비 (목적지·예보·로드아웃) → 실시간 탐험: 허브 UI를 숨기고 탐험 씬을 추가 로드 → 결과를 세션에 반영
                    var departed = false;
                    var dispatched = false;
                    _prep.Show(outcome.ExpeditionRequest, () => departed = true, () => dispatched = true);
                    while (!departed && !dispatched)
                    {
                        yield return null;
                    }

                    if (dispatched)
                    {
                        // 이야기 중심: 자동 수색 (헤드리스, 보상 감소)
                        outcome = _session.DispatchExpedition();
                    }
                    else
                    {
                        ExpeditionResult expeditionResult = null;
                        _root.style.display = DisplayStyle.None;
                        SetPanelRendererEnabled(false);
                        CdPlayer.Pause(); // 탐험을 떠나면 멈추고, 돌아오면 같은 곡이 이어진다 (기획 A)
                        yield return GameApp.RunExpedition(outcome.ExpeditionRequest, result => expeditionResult = result);
                        _root.style.display = DisplayStyle.Flex;
                        SetPanelRendererEnabled(true);
                        CdPlayer.Resume(_session.State);
                        outcome = _session.CompleteExpedition(expeditionResult);
                    }
                }

                // 탐험에서 돌아오면 탐험 정산(결과 카드)부터 보여 주고, 그 뒤에 이어지는 이벤트를 진행한다
                var expeditionSlot = outcome.Expedition != null;
                if (expeditionSlot && outcome.StopForPresentation)
                {
                    var closed = false;
                    ShowResult(outcome, () => closed = true);
                    while (!closed)
                    {
                        yield return null;
                    }
                }

                while (_session.HasPendingEvent)
                {
                    yield return PlayPendingEvent();
                }

                // 창고에 갇혀 있는 날: 그날의 대사가 곧 연출이라 결과 카드는 생략한다 (끝난 판은 그대로 보여 줌)
                var confined = !_session.IsEnded && _session.Definitions.TryGetAction(outcome.ActionId ?? "", out var slotAction) && slotAction.Confined;
                var resultShown = expeditionSlot && outcome.StopForPresentation;
                if (resultShown)
                {
                    // 결과 카드는 이벤트 앞에서 이미 보여 줬다
                }
                else if (outcome.StopForPresentation && !confined)
                {
                    var closed = false;
                    ShowResult(outcome, () => closed = true);
                    while (!closed)
                    {
                        yield return null;
                    }
                }
                else
                {
                    if (!confined)
                    {
                        ShowTicker(outcome);
                    }

                    var delay = ExecutionPacer.DelayAfter(outcome, _speed);
                    if (delay > 0f)
                    {
                        yield return new WaitForSeconds(delay);
                    }
                }

                // 이 칸에서 방이 새로 열렸으면 (이벤트·탐험·시설): 결과 카드·대화가 끝난 지금, 하루 보고 앞에서 비춘다
                if (!_session.IsEnded)
                {
                    yield return PlayRoomReveals();
                }

                // 보통 속도: 하루(밤 칸)가 끝나면 그날 보고를 확인창으로 (갇혀 있는 날·끝난 판은 넘긴다)
                if (!confined && !string.IsNullOrEmpty(outcome.ActionId))
                {
                    daySlots.Add(outcome);
                }

                if (outcome.Phase == Core.State.DayPhase.Night || !_session.IsExecuting)
                {
                    if (ExecutionPacer.DailyReport(_speed) && daySlots.Count > 0 && !_session.IsEnded)
                    {
                        var closed = false;
                        ShowDayReport(outcome.Day, daySlots, () => closed = true);
                        while (!closed)
                        {
                            yield return null;
                        }
                    }

                    daySlots = new List<SlotOutcome>();
                }
            }

            _section.SetTime(Core.State.DayPhase.Day, false);
            Refresh();
            if (!_session.IsEnded)
            {
                // 주 끝 정산에서 열린 방
                yield return PlayRoomReveals();
            }

            if (_pendingSummary != null)
            {
                var closed = false;
                ShowSummary(_pendingSummary, () => closed = true);
                _pendingSummary = null;
                while (!closed)
                {
                    yield return null;
                }
            }

            if (_session.IsEnded)
            {
                ShowEnd(true);
            }
        }

        /// <summary>
        /// 방 해금 연출 (사용자 결정 2026-12-09): 단면도에서 잠겨 있다가 방금 열린 방을 어둠 막 + 핀 조명으로 한 방씩 비춘다.
        /// 끝나거나(클릭·아무 키로 넘기거나) 보여 줄 방이 없으면 돌아온다. 빠름·이벤트만에서는 머무는 시간이 짧다.
        /// </summary>
        private IEnumerator PlayRoomReveals()
        {
            // 이미 보여 주는 중이면 끝나길 기다렸다가, 그 사이 또 열린 방이 있는지 본다
            while (_revealRunning)
            {
                yield return null;
            }

            if (!_session.HasMetTeacher)
            {
                yield break;
            }

            _section.Refresh();   // 방금 바뀐 상태로 단면도를 맞춘다 (열린 방을 여기서 알아챈다)
            if (!_section.HasNewlyOpened)
            {
                yield break;
            }

            _revealRunning = true;
            yield return null;   // 다시 지은 단면도가 자리를 잡은 뒤에 방의 화면 자리를 읽는다
            var targets = _section.TakeNewlyOpened().Select(id => new HubRevealView.Target
            {
                Name = _section.RoomTitle(id),
                Bounds = () => _section.RoomWorldBound(id),
            }).ToList();
            var done = targets.Count == 0;
            if (!done)
            {
                _section.HideRoomPanel();
                _reveal.Play(targets, _speed != ExecutionSpeed.Normal, () => done = true);
            }

            while (!done)
            {
                yield return null;
            }

            _revealRunning = false;
        }

        /// <summary>
        /// 대기 중인 이벤트 하나를 보여준다. Yarn 노드가 있으면 대화로, 없으면 카드로.
        /// 선택지를 고르는 즉시 세션에 반영하고(판정 결과를 대화가 읽을 수 있게), 대화가 선택 없이 끝나면 첫 선택지로 마무리한다.
        /// </summary>
        private IEnumerator PlayPendingEvent()
        {
            var ev = _session.PendingEvent;
            var choices = _session.PendingChoices;
            var resolved = false;
            EventDialoguePlayer.LastChoiceResult = null;

            void Choose(string choiceId)
            {
                if (resolved || _session.PendingEvent != ev)
                {
                    return;
                }

                resolved = true;
                var outcome = _session.ResolveEvent(choiceId);
                EventDialoguePlayer.LastChoiceResult = outcome.Events.Count > 0 ? outcome.Events[outcome.Events.Count - 1] : null;
            }

            if (_dialoguePlayer != null && _dialoguePlayer.HasNode(ev.Node))
            {
                _dialogueView.SetScene(StoryArt.EventImage(ev.Id, _session.State));
                Sound.OnEvent(ev.Id);
                // 디버그 "선택지 결과 미리 보기": 아직 고르기 전일 때만 (고른 뒤의 대사 분기에는 띄우지 않는다)
                _dialoguePlayer.ChoicePreview = DebugAccess.ChoicePreview
                    ? id => resolved || _session.PendingEvent != ev ? "" : ChoicePreviewText.Text(_session.PreviewChoice(ev, id))
                    : null;
                var task = _dialoguePlayer.Run(ev.Node, choices, Choose, destroyCancellationToken);
                while (!task.IsCompleted)
                {
                    yield return null;
                }

                if (task.IsFaulted)
                {
                    Debug.LogException(task.Exception);
                }
            }
            else
            {
                var closed = false;
                ShowEventCard(ev, choices, id =>
                {
                    Choose(id);
                    closed = true;
                });
                while (!closed)
                {
                    yield return null;
                }
            }

            if (!resolved && _session.PendingEvent == ev)
            {
                var first = choices.FirstOrDefault(c => c.Enabled);
                Choose(first?.Id ?? "");
            }

            // 프롤로그의 메아리 G: 희망 덕에 설득이 통했으면 그 동료 머리 위 말풍선 (안 보이면 알림 한 줄)
            ShowHopeHeld(EventDialoguePlayer.LastChoiceResult?.HopeHeldNpcId);

            // M6: 막 평가 카드 (그 막의 능력치 그래프 + 선생님 한마디)
            if (ev.ReviewAct > 0 && !_session.IsEnded)
            {
                var closed = false;
                ShowReviewCard(ev, () => closed = true);
                while (!closed)
                {
                    yield return null;
                }
            }
        }

        private void ShowReviewCard(ApoGirl.Core.Definitions.EventDef ev, System.Action onClosed)
        {
            var state = _session.State;
            // 그래프와 "가장 많이 자란 것" 문장이 같은 값을 쓴다
            var chart = StatGraph.Act(state, ev.ReviewFromWeek, ev.ReviewAct);
            var top = chart.TopGain();
            var lines = new List<string> { Loc.F("review.weeks", ev.ReviewFromWeek, state.Calendar.Week) };
            if (top.Gain > 0)
            {
                lines.Add(Loc.F("review.growth", UiText.Stat(top.Stat), top.Gain));
            }

            var line = ApoGirl.Core.Rules.LineRules.Pick(state, _session.Definitions, ApoGirl.Core.Definitions.LineKind.ActReview,
                ApoGirl.Core.Events.EventContext.FromCalendar(state));
            if (line != null)
            {
                lines.Add("");
                lines.Add(StoryText.Format(Loc.T(line.TextKey), state));
            }

            _card.Show(Loc.F("review.title", ev.ReviewAct), string.Join("\n", lines), true, (Loc.T("common.ok"), () =>
            {
                _card.Hide();
                onClosed();
            }));
            _card.Extra.Add(new StatGraph(chart));
            KoreanFont.ApplyDeep(_card.Extra);
        }

        /// <summary>Yarn 노드가 없는 이벤트: 문자열 테이블(event.{ID}.title/body, 선택지 TextKey)로 카드 표시.</summary>
        private void ShowEventCard(ApoGirl.Core.Definitions.EventDef ev, IReadOnlyList<ApoGirl.Core.Events.EventChoiceView> choices, System.Action<string> onPick)
        {
            var buttons = new List<(string, System.Action)>();
            foreach (var choice in choices)
            {
                var id = choice.Id;
                var label = string.IsNullOrEmpty(choice.Def.TextKey) ? id : Loc.T(choice.Def.TextKey);
                if (choice.Enabled)
                {
                    buttons.Add((label, () =>
                    {
                        _card.Hide();
                        onPick(id);
                    }));
                }
            }

            if (buttons.Count == 0)
            {
                buttons.Add((Loc.T("common.ok"), () =>
                {
                    _card.Hide();
                    onPick("");
                }));
            }

            var title = Loc.Lookup(Loc.UiTable, "event." + ev.Id + ".title") ?? ev.Id;
            var body = Loc.Lookup(Loc.UiTable, "event." + ev.Id + ".body") ?? "";
            if (DebugAccess.ChoicePreview)
            {
                // 카드 이벤트(Yarn 대사 없음)는 마우스를 올릴 칸이 없어 본문 아래에 선택지별로 적는다
                foreach (var choice in choices)
                {
                    var label = string.IsNullOrEmpty(choice.Def.TextKey) ? choice.Id : Loc.T(choice.Def.TextKey);
                    body += "\n\n" + Loc.F("preview.card_choice", label) + "\n" + ChoicePreviewText.Text(_session.PreviewChoice(ev, choice.Id));
                }
            }

            _card.Show(title, body, true, buttons.ToArray());
        }

        /// <summary>디버그 패널: 계획 단계에서 이벤트를 강제로 발생시킨다.</summary>
        private void ForceEvent(string eventId)
        {
            if (!_session.IsPlanning || _card.IsOpen || _dialogueView.IsOpen)
            {
                ShowToast(Loc.T("debug.force_event_planning"));
                return;
            }

            StartCoroutine(ForceEventRoutine(eventId));
        }

        private IEnumerator ForceEventRoutine(string eventId)
        {
            var outcome = _session.DebugForceEvent(eventId);
            while (_session.HasPendingEvent)
            {
                yield return PlayPendingEvent();
            }

            var closed = false;
            var lines = UiText.DeltaLines(outcome.Delta);
            _card.Show(Loc.F("debug.event_result", eventId), string.Join("\n", lines.Count > 0 ? lines : new List<string> { Loc.T("result.no_change") }), false,
                (Loc.T("common.ok"), () =>
                {
                    _card.Hide();
                    closed = true;
                }));
            while (!closed)
            {
                yield return null;
            }

            Refresh();
        }

        private void OnWeekEnded(WeekSummary summary)
        {
            _pendingSummary = summary;
        }

        private void ShowResult(SlotOutcome outcome, System.Action onClosed)
        {
            var title = Loc.F("result.title", outcome.Day, UiText.Phase(outcome.Phase), Loc.Action(outcome.ActionId))
                        + "  —  " + UiText.Result(outcome.Result);
            var lines = new List<string>();
            if (outcome.ForcedRestViolated)
            {
                lines.Add(Loc.T("result.violation"));
            }

            if (outcome.ConsecutiveExpedition)
            {
                lines.Add(Loc.T("result.consecutive"));
            }

            // 소리 (M6-5): 습격이면 경보, 아니면 성공·실패
            if (outcome.Raid != null)
            {
                Sound.Play("Sfx/ui_raid_alarm", SoundCategory.Sfx);
            }
            else
            {
                Sound.Play(outcome.Craft != null && outcome.Craft.Finished ? CraftDoneSfx
                    : outcome.Result == Core.Rules.CheckResult.Failure ? "Sfx/ui_failure" : "Sfx/ui_success", SoundCategory.Ui);
            }

            if (outcome.Raid != null)
            {
                if (outcome.Raid.WhileExpedition)
                {
                    lines.Add(Loc.T("result.raid_while_out"));   // 밤 탐험에 나간 사이에 왔다
                }

                lines.Add(Loc.F(outcome.Raid.Repelled ? "result.raid_repelled" : "result.raid_breached", outcome.Raid.Strength, outcome.Raid.Power));
                if (!string.IsNullOrEmpty(outcome.Raid.CoveredNpcId))
                {
                    lines.Add(Loc.F("result.raid_covered", Loc.T("npc." + outcome.Raid.CoveredNpcId)));
                }

                if (outcome.Raid.CatWarned)
                {
                    lines.Add(Loc.T("result.raid_cat"));   // 확장 2: 고양이가 먼저 털을 세웠다
                }

                if (outcome.Raid.ScarecrowRelief > 0)
                {
                    // 제작 P6: 교문 허수아비
                    lines.Add(Loc.F("result.raid_scarecrow", outcome.Raid.ScarecrowRelief));
                    if (outcome.Raid.ScarecrowFell)
                    {
                        lines.Add(Loc.T("result.raid_scarecrow_fell"));
                    }
                }
            }

            if (outcome.Intrusion != null)
            {
                var intrusion = outcome.Intrusion;
                lines.Add(Loc.F("result.intrusion_" + intrusion.Response + (intrusion.Held ? "_held" : "_lost"), intrusion.Strength, intrusion.Power));
                if (!string.IsNullOrEmpty(intrusion.InjuredNpcId))
                {
                    lines.Add(Loc.F("result.intrusion_injured", Loc.T("npc." + intrusion.InjuredNpcId)));
                }
            }

            if (outcome.FirstAidPatched)
            {
                var skilled = _session.State.Player.ProficiencyLevel(ProficiencyType.Medicine) >= _session.Definitions.Balance.FirstAidSkilledLevel;
                lines.Add(Loc.T(skilled ? "result.first_aid_skilled" : "result.first_aid"));
            }

            if (outcome.WoundInfection > 0)
            {
                lines.Add(Loc.T(_session.State.Player.Vitals.Cleanliness < _session.Definitions.Balance.WoundCleanThreshold ? "result.injured_dirty" : "result.injured"));
            }

            // 병 (Docs/PROPOSAL_ILLNESS.md P2): 아침의 조짐·발병·심해짐·나음, 약
            lines.AddRange(IllnessText.SlotLines(outcome, _session.State));

            if (outcome.Expedition != null && outcome.ExpeditionRequest != null && outcome.ExpeditionRequest.Restocked)
            {
                lines.Add(Loc.T("result.restocked"));
            }

            if (outcome.Expedition != null)
            {
                lines.Add(outcome.Expedition.Hostile != HostileOutcome.None
                    ? Loc.T("result.hostile_" + outcome.Expedition.Hostile)
                    : Loc.T("result.expedition_" + outcome.Expedition.Status));
                if (outcome.Expedition.Hostile == HostileOutcome.Beaten)
                {
                    lines.Add(Loc.T("result.trauma"));
                }

                // 들키지 않은 탐험 (1년의 기록 QuietRuns와 같은 조건 — RecordRules.ApplyExpedition)
                if (outcome.Expedition.Undetected && outcome.Expedition.Status == ExtractStatus.Extracted)
                {
                    lines.Add(Loc.T("result.undetected"));
                }

                if (outcome.Bite != null)
                {
                    lines.Add(Loc.T(outcome.Bite.Treated ? "result.bite_treated" : "result.bite"));
                }

                if (outcome.Expedition.Loot.Count > 0)
                {
                    lines.Add(Loc.F("result.items", string.Join("  ", outcome.Expedition.Loot.Select(i => Loc.Item(i.ItemId) + " ×" + i.Count))));
                }

                // 정보: 이 탐험에 건 정보와, 그 덕에 더 챙긴 자원 (빈손이면 건 정보만 잃었다)
                if (outcome.IntelSpent > 0)
                {
                    var extra = string.Join(" · ", outcome.IntelBonus.Where(b => b.Value > 0).Select(b => Loc.T("res." + b.Key) + " +" + b.Value));
                    lines.Add(extra.Length > 0 ? Loc.F("result.intel", outcome.IntelSpent, extra) : Loc.F("result.intel_none", outcome.IntelSpent));
                }

                // 논문: 창고 대신 읽어서 그 과목 수업 몇 번만큼 (능력치·숙련 변화는 아래 변화 줄에)
                foreach (var paper in outcome.PapersRead)
                {
                    var study = Core.Rules.PaperRules.StudyAction(_session.Definitions, paper);
                    if (study != null)
                    {
                        lines.Add(Loc.F("result.paper", Loc.Item(paper), Loc.T("prof." + study.Proficiency), _session.Definitions.Balance.PaperClassCount));
                    }
                }

                // 출석부의 이름 (RollNameRules): 대화창 없이 한 줄
                if (outcome.RollNameFound)
                {
                    lines.Add(Loc.T("result.roll_name"));
                }
            }

            var deltas = UiText.DeltaLines(outcome.Delta);
            lines.AddRange(deltas.Count > 0 ? deltas : new List<string> { Loc.T("result.no_change") });

            _card.Show(title, string.Join("\n", lines), true, (Loc.T("common.ok"), () =>
            {
                _card.Hide();
                onClosed();
            }));
        }

        /// <summary>주간 결산: 펼친 일기장 (일기·이번 주 일 / 자란 것·살림·몸과 마음·선생님 한마디).</summary>
        private void ShowSummary(WeekSummary summary, System.Action onClosed)
        {
            System.Action undo = null;
            if (_session.CanUndoWeek)
            {
                // 이야기 중심: 이번 주를 시작 직전으로 되돌린다 (같은 주는 한 번)
                undo = () =>
                {
                    _session.UndoWeek();
                    ShowToast(Loc.T("summary.undone"));
                    onClosed();
                };
            }

            _settlement.Show(summary, onClosed, undo);
        }

        /// <summary>구조의 날 장면: 엔딩 화면 앞에서 대화로 치르는 대본 노드 (친구와의 재회·선생님과의 작별).</summary>
        private const string RescueSceneNode = "ENDING_SCENE_RESCUE";

        private bool _rescueScenePlaying;

        /// <summary>
        /// 엔딩 연출 (M5). 판정은 세션이 게임 종료 시점에 한 번 해 둔다.
        /// withScene: 마지막 주가 막 끝났을 때만 true — 구조 엔딩이면 엔딩 화면 앞에 구조의 날 장면을 먼저 치른다
        /// (끝난 세이브를 다시 열었을 때는 장면 없이 바로 엔딩 화면).
        /// </summary>
        private void ShowEnd(bool withScene = false)
        {
            if (_rescueScenePlaying || (_ending != null && _ending.IsOpen))
            {
                return;
            }

            _card.Hide();
            var result = _session.Ending ?? Core.Endings.EndingResolver.Resolve(_session.State, _session.Definitions);
            var rescued = result.Ending != null && result.Ending.Act != Core.Definitions.EndingAct.Whole;
            if (withScene && rescued && _dialoguePlayer != null && _dialoguePlayer.HasNode(RescueSceneNode))
            {
                StartCoroutine(PlayRescueScene(result));
                return;
            }

            OpenEnding(result);
        }

        private void OpenEnding(Core.Endings.EndingResult result, Texture2D opening = null)
        {
            _ending = new EndingView(_root, _session.State, result, _session.EndingIsNew, () => GameApp.GoTo(GameApp.TitleScene), opening);
        }

        /// <summary>구조의 날 장면을 대화로 치른 뒤 엔딩 화면을 연다. 장면의 선택지는 대사만 가른다 (상태를 바꾸지 않는다).</summary>
        private IEnumerator PlayRescueScene(Core.Endings.EndingResult result)
        {
            _rescueScenePlaying = true;
            // 장면 그림은 대화창 아래에 따로 깐다: 대화가 닫히고 엔딩 화면이 열리는 사이에 허브가 비치지 않고, 같은 그림에서 엔딩이 이어진다
            var art = StoryArt.EventImage(RescueSceneNode, _session.State) ?? EndingCinema.Config.RescueSceneArt(_session.State);
            var layer = _root.Q("dialogue");
            var backdrop = new VisualElement { name = "rescue-scene" };
            backdrop.AddToClassList("ending-layer");
            backdrop.style.backgroundColor = Color.black;
            StoryArt.SetCover(backdrop, art);
            backdrop.style.opacity = 0f;
            layer.parent.Insert(layer.parent.IndexOf(layer), backdrop);
            // 허브가 서서히 장면 그림으로 덮인다
            var fade = Mathf.Max(0.01f, EndingCinema.Config.OpenSeconds);
            for (var t = 0f; t < fade; t += Time.unscaledDeltaTime)
            {
                backdrop.style.opacity = Mathf.SmoothStep(0f, 1f, t / fade);
                yield return null;
            }

            backdrop.style.opacity = 1f;
            _dialoguePlayer.ChoicePreview = null;
            var task = _dialoguePlayer.Run(RescueSceneNode, new List<ApoGirl.Core.Events.EventChoiceView>(), _ => { }, destroyCancellationToken);
            while (!task.IsCompleted)
            {
                yield return null;
            }

            if (task.IsFaulted)
            {
                Debug.LogException(task.Exception);
            }

            _rescueScenePlaying = false;
            OpenEnding(result, art);
            backdrop.RemoveFromHierarchy();
        }

        // ── 저장·메뉴·프리셋 ──

        private void ShowSaveCard()
        {
            if (!_session.IsPlanning)
            {
                ShowToast(Loc.T("save.only_planning"));
                return;
            }

            var buttons = new List<(string, System.Action)>();
            for (var i = 1; i <= SaveService.ManualSlotCount; i++)
            {
                var slot = i;
                var slotName = SaveService.ManualSlot(slot);
                var label = Loc.F("save.slot", slot) + (_session.HasSave(slotName) ? "" : " (" + Loc.T("save.empty") + ")");
                buttons.Add((label, () =>
                {
                    _session.Save(slotName);
                    _card.ShowMessage(Loc.T("save.title"), Loc.F("save.done", slot));
                }));
            }

            buttons.Add((Loc.T("common.close"), _card.Hide));
            _card.Show(Loc.T("save.title"), "", false, buttons.ToArray());
        }

        private void ShowMenuCard()
        {
            _card.Show(
                Loc.T("menu.title"),
                "",
                false,
                (Loc.F("menu.font_size", Loc.T("font." + FontClasses[_fontIndex])), CycleFontSize),
                (Loc.T(_session.UseRealtimeExpeditions ? "menu.explore_manual" : "menu.explore_auto"), ToggleAutoExplore),
                (Loc.T("menu.to_title"), () => GameApp.GoTo(GameApp.TitleScene)),
                (Loc.T("common.close"), _card.Hide));
        }

        /// <summary>탐험 직접 조작 ↔ 자동(헤드리스). 다음 탐험부터.</summary>
        private void ToggleAutoExplore()
        {
            ControlPrefs.AutoExplore = _session.UseRealtimeExpeditions;
            _session.UseRealtimeExpeditions = !ControlPrefs.AutoExplore;
            ShowMenuCard();
        }

        private void CycleFontSize()
        {
            var screen = _root.Q("screen");
            screen.RemoveFromClassList(FontClasses[_fontIndex]);
            _fontIndex = (_fontIndex + 1) % FontClasses.Length;
            screen.AddToClassList(FontClasses[_fontIndex]);
            ShowMenuCard();
        }

        private void ShowSavePresetCard()
        {
            if (!_session.IsPlanning)
            {
                return;
            }

            _card.Show(Loc.T("plan.save_preset"), "", false,
                (Loc.T("common.ok"), () =>
                {
                    var name = _card.Extra.Q<TextField>()?.value?.Trim();
                    if (_session.SavePreset(name))
                    {
                        _card.ShowMessage(Loc.T("plan.save_preset"), Loc.T("plan.preset_saved"));
                    }
                    else
                    {
                        ShowToast(Loc.F("plan.preset_full", Core.Planning.PlanEditing.MaxPresets));
                    }
                }),
                (Loc.T("common.cancel"), _card.Hide));
            var field = new TextField(Loc.T("plan.preset_name")) { value = Loc.F("plan.preset_default", _session.State.Calendar.Week) };
            field.AddToClassList("preset-field");
            _card.Extra.Add(field);
        }

        private void ShowPresetListCard()
        {
            if (!_session.IsPlanning)
            {
                return;
            }

            var presets = _session.State.PlanPresets.Select(p => p.Name).ToList();
            _card.Show(Loc.T("plan.load_preset"), presets.Count == 0 ? Loc.T("plan.preset_empty") : "", false,
                (Loc.T("common.close"), _card.Hide));
            foreach (var name in presets)
            {
                var row = new VisualElement();
                row.AddToClassList("preset-row");
                var label = new Label(name);
                label.AddToClassList("preset-name");
                row.Add(label);
                row.Add(SmallButton(Loc.T("plan.preset_apply"), () =>
                {
                    _session.ApplyPreset(name);
                    _card.Hide();
                }));
                row.Add(SmallButton(Loc.T("plan.preset_delete"), () =>
                {
                    _session.DeletePreset(name);
                    ShowPresetListCard();
                }));
                _card.Extra.Add(row);
            }
        }

        /// <summary>세력 화면 (3겹 전용): 얼굴·소개·평판 눈금·영향, 거래 카드, 최근 일.</summary>
        private void ShowFactionCard(string factionId)
        {
            if (_card.IsOpen || _dialogueView.IsOpen || !_session.IsPlanning)
            {
                return;
            }

            _layers.CloseAll();
            _faction.Show(factionId);
        }

        /// <summary>제작 완성 소리 (힉스필드 15차): 결과 한 줄·결과 카드에서 성공 소리 대신.</summary>
        private const string CraftDoneSfx = "Sfx/sfx_craft_done";

        /// <summary>
        /// 실행 중 평범한 칸: 카드로 멈추지 않고 장면 위에 결과 한 줄을 흘려보낸다 (최근 4줄, 몇 초 뒤 사라짐).
        /// 대성공이면 입상이 밝게 웃는다.
        /// </summary>
        private void ShowTicker(SlotOutcome outcome)
        {
            if (string.IsNullOrEmpty(outcome.ActionId))
            {
                return;
            }

            if (outcome.Craft != null && outcome.Craft.Finished)
            {
                Sound.Play(CraftDoneSfx, SoundCategory.Ui);   // 15차: 마지막 망치질 (완성·잘 만듦·손질)
            }

            var line = new Label(Loc.F("hud.ticker", outcome.Day, UiText.Phase(outcome.Phase), Loc.Action(outcome.ActionId, "short"), SlotDetail(outcome, 3)));
            line.AddToClassList("ticker-line");
            line.EnableInClassList("great", outcome.Result == Core.Rules.CheckResult.GreatSuccess);
            line.EnableInClassList("fail", outcome.Result == Core.Rules.CheckResult.Failure);
            _ticker.Add(line);
            while (_ticker.childCount > 4)
            {
                _ticker.RemoveAt(0);
            }

            line.schedule.Execute(() => line.AddToClassList("fading")).ExecuteLater(2600);
            line.schedule.Execute(() => line.RemoveFromHierarchy()).ExecuteLater(3000);
            if (outcome.Result == Core.Rules.CheckResult.GreatSuccess)
            {
                _standing.React("bright", 1.6f);
            }
        }

        /// <summary>
        /// 실행 속도 '보통': 하루(낮·밤 두 칸)가 끝나면 그날 있었던 일을 확인창으로 보여 주고 확인을 받는다.
        /// 내용 종류마다 문단을 나눈다 — 한 일(칸마다 낮·밤 표 · 행동 · 결과, 줄 맞춤) / 달라진 것(하루 합계, 종류마다 한 줄)
        /// / 사람들(함께한 시간·동아리·동료 외출) / 거점(습격·침입·정수기·방송). 이벤트·결과 카드는 그대로 따로 뜬다.
        /// </summary>
        private void ShowDayReport(int day, List<SlotOutcome> slots, System.Action onClosed)
        {
            var weekday = Loc.T("weekday." + CalendarRules.Weekday(day, _session.Definitions.Balance));
            _card.Show(Loc.F("dayreport.title", _session.State.Calendar.Week, day, weekday), "", false, (Loc.T("dayreport.ok"), () =>
            {
                _card.Hide();
                onClosed();
            }));
            _card.SetVariant("day-report");

            var box = _card.Extra;
            var total = new Core.Effects.StateDelta();
            var people = new List<string>();
            var home = new List<string>();
            var body = new List<string>();

            // ── 한 일 ──
            DayReportHead(box, "dayreport.sec_done").AddToClassList("first");
            var stamped = 0;   // 도장은 줄 차례대로 하나씩 찍힌다
            foreach (var outcome in slots)
            {
                total.Merge(outcome.Delta);
                string what;
                string result;
                var tone = "";
                if (outcome.Expedition != null && outcome.ExpeditionRequest != null)
                {
                    what = Loc.T("location." + outcome.ExpeditionRequest.LocationId);
                    result = Loc.T("settle.exp_" + outcome.Expedition.Status);
                }
                else
                {
                    what = Loc.Action(outcome.ActionId, "short");
                    var craft = CraftUi.TickerLine(outcome.Craft);
                    result = craft.Length > 0 ? craft : UiText.Result(outcome.Result);
                    if (craft.Length == 0)
                    {
                        tone = outcome.Result == CheckResult.GreatSuccess ? "great" : outcome.Result == CheckResult.Failure ? "fail" : "";
                    }
                }

                var row = new VisualElement();
                row.AddToClassList("dr-row");
                var phase = new Label(UiText.Phase(outcome.Phase));
                phase.AddToClassList("dr-phase");
                phase.AddToClassList(outcome.Phase == DayPhase.Night ? "night" : "day");
                row.Add(phase);
                var name = new Label(what);
                name.AddToClassList("dr-action");
                row.Add(name);

                // 결과는 글 대신 도장 (StampRules: 탐험은 무사 귀환만 성공·다치면 부상·쓰러지거나 붙잡히면 실패).
                // 아직 결과가 없는 칸(제작 착수·제작 중)과 도장 그림이 없을 때만 글로 둔다
                var stampSeed = outcome.Week * 100 + outcome.Day * 2 + (int)outcome.Phase;
                if (DayStamps.Add(row, StampRules.For(outcome), stamped, stampSeed))
                {
                    stamped++;
                }
                else
                {
                    var mark = new Label(result);
                    mark.AddToClassList("dr-result");
                    if (tone.Length > 0)
                    {
                        mark.AddToClassList(tone);
                    }

                    row.Add(mark);
                }

                box.Add(row);

                // 몸: 병 (아침 소식·약) — 동료·선생님의 병은 '사람들'에
                body.AddRange(IllnessText.MorningLines(outcome.Illness));
                body.AddRange(IllnessText.TreatLines(outcome.Delta, _session.State));
                people.AddRange(IllnessText.PeopleLines(outcome));

                // 사람들
                var together = PeopleUi.TogetherLine(outcome.Together);
                if (together.Length > 0)
                {
                    people.Add(together);
                }

                people.AddRange(PeopleUi.ClubLines(outcome.Club));
                people.AddRange(PeopleUi.OutingLines(outcome.OutingDepartures, outcome.OutingReturns));

                // 거점
                if (outcome.Raid != null)
                {
                    home.Add(Loc.T(outcome.Raid.WhileExpedition
                        ? (outcome.Raid.Repelled ? "settle.raid_held_out" : "settle.raid_lost_out")
                        : (outcome.Raid.Repelled ? "settle.raid_held" : "settle.raid_lost")));
                    if (!string.IsNullOrEmpty(outcome.Raid.CoveredNpcId))
                    {
                        home.Add(Loc.F("settle.raid_covered", Loc.T("npc." + outcome.Raid.CoveredNpcId)));
                    }
                }

                if (outcome.Intrusion != null)
                {
                    home.Add(Loc.T(outcome.Intrusion.Held ? "dayreport.intrusion_held" : "dayreport.intrusion_lost"));
                }

                var heating = HeatingLine(outcome);
                if (heating.Length > 0)
                {
                    home.Add(heating);
                }

                if (outcome.MorningPurified > 0)
                {
                    home.Add(Loc.F("result.purifier", outcome.MorningPurified));
                }
                else if (outcome.PurifierStopped)
                {
                    home.Add(Loc.T("result.purifier_stopped"));
                }

                // 식량 줄: 살림 동료가 거른 물·거둔 밭 식량, 스프링클러
                var garden = outcome.Garden;
                if (garden != null && garden.Water > 0)
                {
                    home.Add(Loc.F("result.house_purify", garden.Water));
                }

                if (garden != null && garden.Food > 0)
                {
                    home.Add(Loc.F(garden.Sprinkled ? "result.garden_sprinkled" : "result.garden", garden.Food));
                }
                else if (outcome.SprinklerStopped)
                {
                    home.Add(Loc.T("result.sprinkler_stopped"));
                }
            }

            // ── 달라진 것 (하루 합계) ──
            var changes = UiText.DeltaLines(total);
            DayReportSection(box, "dayreport.sec_body", body);
            DayReportSection(box, "dayreport.sec_changes", changes);
            DayReportSection(box, "dayreport.sec_people", people);
            DayReportSection(box, "dayreport.sec_base", home);
            KoreanFont.ApplyDeep(box);
        }

        private static Label DayReportHead(VisualElement box, string key)
        {
            var head = new Label(Loc.T(key));
            head.AddToClassList("dr-head");
            box.Add(head);
            return head;
        }

        /// <summary>문단 하나: 머리 + 한 줄씩 (비었으면 문단째 뺀다).</summary>
        private static void DayReportSection(VisualElement box, string key, List<string> lines)
        {
            if (lines.Count == 0)
            {
                return;
            }

            DayReportHead(box, key);
            foreach (var text in lines.Distinct())
            {
                // 점과 글을 나눠 둬서 줄이 넘어가도 글 머리가 맞는다
                var line = new VisualElement();
                line.AddToClassList("dr-line");
                var dot = new Label("·");
                dot.AddToClassList("dr-dot");
                line.Add(dot);
                var body = new Label(text);
                body.AddToClassList("dr-text");
                line.Add(body);
                box.Add(line);
            }
        }

        /// <summary>겨울 주 첫 칸의 난방 한 줄 (땐 단계·연료, 못 땠으면 그 말). 그 칸이 아니면 빈 글.</summary>
        private string HeatingLine(SlotOutcome outcome)
        {
            if (outcome.Heating == null)
            {
                return "";
            }

            var level = outcome.Heating.Value;
            return level == HeatingLevel.None
                ? Loc.T("result.heating_none")
                : Loc.F("result.heating", Loc.T("heating." + level), HeatingRules.Fuel(level, _session.Definitions.Balance));
        }

        /// <summary>결과 한 줄(티커)에 쓰는 칸 내용: 판정(제작이면 제작 단계)·변화 몇 개·함께한 사람·정수기·동아리·방송·동료 외출.</summary>
        private string SlotDetail(SlotOutcome outcome, int maxDeltas)
        {
            var deltas = UiText.DeltaLines(outcome.Delta);
            // 제작 칸은 판정 결과 대신 제작 단계(착수·제작 중·완성…)를 보인다
            var craft = CraftUi.TickerLine(outcome.Craft);
            var detail = (craft.Length > 0 ? craft : UiText.Result(outcome.Result)) + (deltas.Count > 0 ? "  " + string.Join("  ", deltas.Take(maxDeltas)) : "");
            var together = PeopleUi.TogetherLine(outcome.Together);
            if (together.Length > 0)
            {
                detail += "  · " + together;
            }

            // 겨울 난방: 주의 첫 칸에 땐 단계와 연료
            var heating = HeatingLine(outcome);
            if (heating.Length > 0)
            {
                detail += "  · " + heating;
            }

            // 자동 정수기 (제작 P5): 아침에 거른 물, 정전으로 멈춤
            if (outcome.MorningPurified > 0)
            {
                detail += "  · " + Loc.F("result.purifier", outcome.MorningPurified);
            }
            else if (outcome.PurifierStopped)
            {
                detail += "  · " + Loc.T("result.purifier_stopped");
            }

            // 식량 줄: 살림 동료가 거른 물·거둔 밭 식량, 스프링클러
            var garden = outcome.Garden;
            if (garden != null && garden.Water > 0)
            {
                detail += "  · " + Loc.F("result.house_purify", garden.Water);
            }

            if (garden != null && garden.Food > 0)
            {
                detail += "  · " + Loc.F(garden.Sprinkled ? "result.garden_sprinkled" : "result.garden", garden.Food);
            }
            else if (outcome.SprinklerStopped)
            {
                detail += "  · " + Loc.T("result.sprinkler_stopped");
            }

            foreach (var club in PeopleUi.ClubLines(outcome.Club))
            {
                detail += "  · " + club;
            }

            // 병 (조짐·발병·나음·약)
            foreach (var ill in IllnessText.SlotLines(outcome, _session.State))
            {
                detail += "  · " + ill;
            }

            var outings = PeopleUi.OutingLines(outcome.OutingDepartures, outcome.OutingReturns);
            if (outings.Count > 0)
            {
                detail += "  · " + string.Join(" · ", outings);
            }

            return detail;
        }

        private void ShowToast(string message)
        {
            _toast.text = message;
            _toast.RemoveFromClassList("hidden");
            _toast.schedule.Execute(() => _toast.AddToClassList("hidden")).ExecuteLater(1800);
        }

        // ── 선생님 추천 · 되돌리기 (Docs/TEACHER_PLAN_PROPOSAL.md) ──

        /// <summary>카드 이름: 지역 탐험은 낮·밤이 한 장이라 지역 이름만.</summary>
        private string CardName(string actionId)
        {
            if (string.IsNullOrEmpty(actionId))
            {
                return "";
            }

            return _session.Definitions.TryGetAction(actionId, out var action) && action.IsExpedition && !string.IsNullOrEmpty(action.LocationId)
                ? Loc.T("palette.exp." + action.LocationId)
                : Loc.Action(actionId);
        }

        /// <summary>아무 데도 마우스를 올리지 않았을 때의 설명: 든 카드, 없으면 안내.</summary>
        private void ShowIdleDetail()
        {
            if (_palette.Holding) _planSide.ShowAction(_palette.SelectedActionId, CardName(_palette.SelectedActionId));
            else _planSide.ShowHint();
        }

        /// <summary>카드를 들거나 내려놓았다: 칸 밝히기와 보드 머리 안내를 바꾼다.</summary>
        private void OnHeldChanged()
        {
            _planner.MarkHeld();
            var hint = _root.Q<Label>("board-hint");
            hint.text = _palette.Holding ? Loc.F("hud.board_holding", CardName(_palette.SelectedActionId)) : Loc.T("hud.board_hint");
            hint.EnableInClassList("holding", _palette.Holding);
            ShowIdleDetail();
        }

        private void BindBoardTools()
        {
            var tools = _root.Q("board-tools");
            _teacherButton = BoardTool(Loc.T("teacher.recommend"), Recommend);
            _teacherButton.AddToClassList("teacher");
            _undoButton = BoardTool(Loc.T("plan.undo"), UndoPlan);
            _redoButton = BoardTool(Loc.T("plan.redo"), RedoPlan);
            _clearButton = BoardTool(Loc.T("plan.clear_all"), ClearPlan);
            tools.Add(_teacherButton);
            tools.Add(_undoButton);
            tools.Add(_redoButton);
            tools.Add(_clearButton);
        }

        private static Button BoardTool(string text, System.Action onClick)
        {
            var button = SmallButton(text, onClick);
            button.AddToClassList("board-tool");
            return button;
        }

        private void RefreshBoardTools()
        {
            var planning = _session.IsPlanning;
            _teacherButton.SetEnabled(planning);
            _teacherButton.EnableInClassList("dim", !_session.TeacherAvailable);
            _undoButton.SetEnabled(_session.CanUndoPlan);
            _redoButton.SetEnabled(_session.CanRedoPlan);
            _clearButton.SetEnabled(planning);
        }

        /// <summary>선생님 추천: 빈 칸·선생님 칸을 채운다 (Shift를 누르고 있으면 플레이어 칸까지 전부 다시).</summary>
        private void Recommend()
        {
            if (!_session.IsPlanning)
            {
                return;
            }

            if (!_session.TeacherAvailable)
            {
                ShowToast(Loc.T(_session.HasMetTeacher ? "teacher.absent" : "teacher.not_met"));
                return;
            }

            var all = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
            _session.TeacherPins = _pins;
            var result = _session.Recommend(all);
            if (result == null)
            {
                return;
            }

            Sound.Play("Sfx/ui_slot_place", SoundCategory.Ui);
            _planner.PlayChalk(result.Placed);
            _standing.React("smile", 1.6f);
            _teacherSay = TeacherSay(result);
            _teacherSayWeek = _session.State.Calendar.Week;
            Refresh();
        }

        /// <summary>추천 직후 선생님 한마디: 급한 까닭이 있으면 그것, 아니면 무난한 말.</summary>
        private string TeacherSay(TeacherResult result)
        {
            var keys = result.Reasons.Where(r => r != null).Select(r => r.Key).ToList();
            var balance = _session.Definitions.Balance;
            var story = result.Reasons.FirstOrDefault(r => r != null && (r.Key == "teacher.why.story" || r.Key == "teacher.why.story_person"));
            if (keys.Contains("teacher.why.medicine")) return Loc.T("teacher.say.medicine");
            if (keys.Contains("teacher.why.short") || keys.Contains("teacher.why.short_late")) return Loc.T("teacher.say.short");
            if (story != null) return Loc.F("teacher.say.story", TeacherText.Token(story.Args.FirstOrDefault(), balance));
            if (keys.Contains("teacher.why.tidy") || keys.Contains("teacher.why.tidy_music")) return Loc.T("teacher.say.tidy");
            if (keys.Contains("teacher.why.daily_care")) return Loc.T("teacher.say.care");
            return Loc.T("teacher.say.default." + _session.State.Calendar.Week % 3);
        }

        private void UndoPlan()
        {
            if (_session.UndoPlan())
            {
                ShowToast(Loc.T("plan.undone"));
            }
        }

        private void RedoPlan()
        {
            if (_session.RedoPlan())
            {
                ShowToast(Loc.T("plan.redone"));
            }
        }

        private void ClearPlan()
        {
            if (_session.ClearPlan())
            {
                ShowToast(Loc.T("plan.cleared"));
            }
        }

        /// <summary>고정 시간표 켜고 끄기 (칸 오른쪽 위 꼬리표). 플레이어 설정이라 다른 판에도 남는다 (D2).</summary>
        private void TogglePin(int slot)
        {
            var pins = TeacherPins.Parse(_pins);
            var db = _session.Definitions;
            bool on;
            if (pins.ContainsKey(slot))
            {
                pins.Remove(slot);
                on = false;
            }
            else
            {
                var id = _session.State.Plan.Slots[slot].ActionId;
                if (string.IsNullOrEmpty(id) || !db.TryGetAction(id, out var action))
                {
                    ShowToast(Loc.T("teacher.pin_need_action"));
                    return;
                }

                if (action.IsExpedition || action.IsCraft || id == db.Balance.CraftContinueActionId)
                {
                    ShowToast(Loc.T("teacher.pin_not_this"));
                    return;
                }

                pins[slot] = TeacherPins.TokenFor(db, id);
                on = true;
            }

            _pins = TeacherPins.Format(pins).ToList();
            TeacherPinPrefs.Save(_pins);
            _session.TeacherPins = _pins;
            Sound.Play("Sfx/ui_slot_place", SoundCategory.Ui);
            ShowToast(Loc.T(on ? "teacher.pin_on" : "teacher.pin_off"));
            Refresh();
        }

        private static Button SmallButton(string text, System.Action onClick)
        {
            var button = new Button(onClick) { text = text };
            button.AddToClassList("small-button");
            return button;
        }
    }
}
