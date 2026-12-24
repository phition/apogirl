using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Endings;
using ApoGirl.Core.Events;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Systems.Save;

namespace ApoGirl.Systems.Session
{
    /// <summary>
    /// 게임 1판의 진입점 (MonoBehaviour 없음). UI는 이 클래스의 이벤트를 구독하고 명령만 호출한다.
    /// 흐름: NewGame/Load → 계획 편집 → BeginWeek → Step × 14 (마지막 Step이 주간 정산 + 자동 저장) → 계획 …
    /// </summary>
    public sealed class GameSession
    {
        private readonly IDefinitionDatabase _db;
        private readonly SaveService _saves;
        private readonly DebugExpeditionRunner _expedition;
        private WeekRunner _runner;
        private bool _executing;
        private bool _useRealtimeExpeditions;
        private bool _interactiveEvents;
        private bool _forcedEvent;
        private readonly PlanBoardMemory _board = new PlanBoardMemory();

        public GameSession(IDefinitionDatabase db, SaveService saves, IExpeditionRunner expeditionRunner = null, EndingGallery gallery = null)
        {
            Gallery = gallery;
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _saves = saves ?? throw new ArgumentNullException(nameof(saves));
            _expedition = new DebugExpeditionRunner(expeditionRunner ?? new HeadlessExpeditionRunner(db));
        }

        /// <summary>상태가 바뀜 (화면 전체 갱신 신호).</summary>
        public event Action StateChanged;

        public event Action<SlotOutcome> SlotResolved;

        /// <summary>주간 정산 완료 (자동 저장 이후).</summary>
        public event Action<WeekSummary> WeekEnded;

        /// <summary>마지막으로 끝난 주의 결산 (생활기록부의 "이번 주에 오른 것"). 불러오기·새 게임이면 비어 있다.</summary>
        public WeekSummary LastWeekSummary { get; private set; }

        public event Action<GameStatus> GameEnded;

        /// <summary>실시간 탐험 슬롯 도달: UI가 탐험 씬을 열고 CompleteExpedition(result)로 돌려줘야 한다.</summary>
        public event Action<ExpeditionRequest> ExpeditionStarted;

        /// <summary>이벤트 시작 (InteractiveEvents일 때): UI가 대화를 보여주고 ResolveEvent(choiceId)로 돌려줘야 한다.</summary>
        public event Action<EventDef> EventStarted;

        public IDefinitionDatabase Definitions => _db;

        public GameState State { get; private set; }

        public DebugExpeditionRunner DebugExpedition => _expedition;

        /// <summary>엔딩 갤러리 (없으면 기록하지 않음).</summary>
        public EndingGallery Gallery { get; }

        /// <summary>이번 판의 엔딩 (게임이 끝난 뒤에만, 그 전에는 null).</summary>
        public EndingResult Ending { get; private set; }

        /// <summary>이번 엔딩을 갤러리에서 처음 봤는가.</summary>
        public bool EndingIsNew { get; private set; }

        public bool HasGame => State != null;

        public bool IsPlanning => HasGame && !_executing && !HasPendingEvent && PlanEditing.CanEdit(State);

        public bool IsExecuting => _executing;

        public bool IsEnded => HasGame && State.Status != GameStatus.Playing;

        /// <summary>true: 탐험 슬롯에서 실시간 탐험을 기다린다. false: 헤드리스 확률 모델로 즉시 처리 (테스트·봇·디버그).</summary>
        public bool UseRealtimeExpeditions
        {
            get => _useRealtimeExpeditions;
            set
            {
                _useRealtimeExpeditions = value;
                if (_runner != null && !_runner.HasPendingExpedition)
                {
                    _runner.DeferExpeditions = value;
                }
            }
        }

        public ExpeditionRequest PendingExpedition => _runner?.PendingRequest;

        /// <summary>true: 이벤트에서 멈추고 선택을 기다린다. false: 첫 선택지로 즉시 진행 (테스트·봇).</summary>
        public bool InteractiveEvents
        {
            get => _interactiveEvents;
            set
            {
                _interactiveEvents = value;
                if (_runner != null && !_runner.HasPendingEvent)
                {
                    _runner.DeferEvents = value;
                }
            }
        }

        public bool HasPendingEvent => _runner != null && _runner.HasPendingEvent;

        public EventDef PendingEvent => _runner?.PendingEvent;

        public IReadOnlyList<EventChoiceView> PendingChoices => _runner?.PendingChoices;

        /// <summary>
        /// 탐험 중 그 자리에서 이어 치를 이벤트 미리 보기: 탐험에서 방금 생긴 플래그(runFlags)까지 켠 셈 치고
        /// 이벤트 조건과 선택지를 판정한다. 지금 치를 수 없으면 null. 상태는 바꾸지 않는다.
        /// </summary>
        public IReadOnlyList<EventChoiceView> PreviewFieldEvent(string eventId, IEnumerable<string> runFlags, out EventDef ev)
        {
            ev = null;
            var action = _runner?.PendingExpeditionAction;
            if (State == null || action == null || !_db.TryGetEvent(eventId ?? "", out var def) || !EventScheduler.IsAvailable(State, def))
            {
                return null;
            }

            var added = new List<string>();
            foreach (var flag in runFlags ?? Enumerable.Empty<string>())
            {
                if (State.Flags.Add(flag))
                {
                    added.Add(flag);
                }
            }

            try
            {
                var calendar = State.Calendar;
                var context = new EventContext { Phase = calendar.Phase, Day = calendar.Day, ActionId = action.Id, ActionCategory = action.Category };
                if (!ConditionEvaluator.IsMet(State, def.Condition, context, _db.Balance))
                {
                    return null;
                }

                ev = def;
                return EventResolver.Choices(State, def, context, _db.Balance);
            }
            finally
            {
                foreach (var flag in added)
                {
                    State.Flags.Remove(flag);
                }
            }
        }

        /// <summary>
        /// 디버그 "선택지 결과 미리 보기": 이 선택지를 고르면 바뀔 값. 세이브 직렬화로 만든 상태 사본에 적용해 보므로
        /// 지금 상태와 난수는 바뀌지 않는다. extraFlags: 탐험 중 켜진 깃발 (현장 이벤트).
        /// </summary>
        public ChoicePreviewResult PreviewChoice(EventDef ev, string choiceId, IEnumerable<string> extraFlags = null)
        {
            var choice = ev?.Choices.Find(c => c.Id == choiceId);
            if (State == null || choice == null)
            {
                return null;
            }

            var json = _snapshotSerializer.Serialize(State);
            var flags = extraFlags?.ToList();
            return ChoicePreview.Build(() =>
            {
                var copy = _snapshotSerializer.Deserialize(json);
                foreach (var flag in flags ?? Enumerable.Empty<string>())
                {
                    copy.Flags.Add(flag);
                }

                return copy;
            }, _db, ev, choice, _db.Balance);
        }

        // ── 게임 시작·저장 ──

        /// <summary>다음 NewGame에 적용할 회차 시작 보너스 (타이틀에서 고른다). 적용 후 비운다.</summary>
        public StartBonusDef PendingStartBonus { get; set; }

        /// <summary>엔딩을 하나라도 본 적 있는가 (회차 요소 해금).</summary>
        public bool IsNewGamePlus => Gallery != null && Gallery.Entries.Count > 0;

        // ── 난이도 (M7-3) ──

        /// <summary>다음 NewGame에 쓸 난이도 (null이면 밸런스 기본값). 한 번 쓰면 지운다.</summary>
        public string PendingDifficulty { get; set; }

        public DifficultyDef Difficulty => DifficultyRules.Get(State, _db.Balance);

        private readonly GameStateSerializer _snapshotSerializer = new GameStateSerializer();
        private string _weekSnapshot;
        private int _snapshotWeek;

        /// <summary>
        /// 되돌리기가 열렸는가: 한 번이라도 52주차까지 가서 엔딩을 봤다 (엔딩 갤러리에 52주차 기록이 있다).
        /// 처음 1년은 되돌리지 않고 끝까지 가 보게 한다.
        /// </summary>
        public bool UndoUnlocked => Gallery != null && Gallery.Entries.Values.Any(e => e.FirstWeek >= CalendarState.TotalWeeks);

        /// <summary>이야기 중심: 방금 실행한 주를 되돌릴 수 있는가 (같은 주는 한 번, 52주차 엔딩을 본 뒤에만).</summary>
        public bool CanUndoWeek => HasGame && Difficulty.WeeklyUndo && UndoUnlocked && _weekSnapshot != null && IsPlanning
                                   && State.Status == GameStatus.Playing && State.LastUndoWeek != _snapshotWeek;

        /// <summary>이번 주를 시작 직전 상태로 되돌린다 (계획을 다시 짤 수 있다).</summary>
        public bool UndoWeek()
        {
            if (!CanUndoWeek)
            {
                return false;
            }

            var restored = _snapshotSerializer.Deserialize(_weekSnapshot);
            restored.LastUndoWeek = _snapshotWeek;
            _weekSnapshot = null;
            Attach(restored);
            return true;
        }

        /// <summary>이야기 중심: 대기 중인 탐험을 직접 들어가지 않고 자동 수색으로 처리 (자원 보상 ×DispatchYield).</summary>
        public bool CanDispatch => HasGame && Difficulty.Dispatch && PendingExpedition != null
                                   && !(_db.TryGetLocation(PendingExpedition.LocationId, out var location) && location.Tutorial);

        public SlotOutcome DispatchExpedition()
        {
            if (!CanDispatch)
            {
                throw new InvalidOperationException("자동 수색을 쓸 수 없음");
            }

            var result = _expedition.Run(PendingExpedition);
            foreach (var loot in result.ResourceLoot)
            {
                loot.Amount = (int)Math.Round(loot.Amount * Difficulty.DispatchYield, MidpointRounding.AwayFromZero);
            }

            result.ResourceLoot.RemoveAll(r => r.Amount <= 0);
            return CompleteExpedition(result);
        }

        public void NewGame(int seed, ProfileState profile = null, GameEffect prologue = null)
        {
            var state = NewGameFactory.Create(_db.Balance, seed, profile);
            var difficulty = DifficultyRules.Find(PendingDifficulty, _db.Balance) ?? DifficultyRules.Find(_db.Balance.DefaultDifficulty, _db.Balance);
            state.Difficulty = difficulty?.Id ?? DifficultyRules.Standard;
            PendingDifficulty = null;
            if (prologue != null)
            {
                EffectApplier.Apply(state, prologue, _db.Balance, new StateDelta());
            }

            // M6 회차 요소: 시작 보너스 + 2회차 표시 ("창고 안의 7일")
            if (IsNewGamePlus)
            {
                state.Flags.Add(NgPlusFlag);
            }

            if (PendingStartBonus != null)
            {
                EffectApplier.Apply(state, PendingStartBonus.Effect, _db.Balance, new StateDelta());
                state.Flags.Add("BONUS_" + PendingStartBonus.Id);
                PendingStartBonus = null;
            }

            // 1주차: 창고에 갇혀 버티다가 마지막 날 탈출 (튜토리얼 런 고정, 문서 6.3.3)
            TutorialWeekRules.Apply(state, _db);

            Attach(state);
        }

        /// <summary>새 게임 직후 아직 보지 않은 도입 이벤트 (BalanceConfig.IntroEventId, 창고에 갇힘).</summary>
        public bool HasPendingOpening => HasGame && NextOpeningEventId() != null;

        public const string NgPlusFlag = "NG_PLUS";

        /// <summary>도입 이벤트를 띄운다 (계획 단계에서, 슬롯 밖). 선생님이 문을 여는 장면은 탈출 전날 밤 끝에 따로 뜬다.</summary>
        public SlotOutcome StartOpening()
        {
            return DebugForceEvent(NextOpeningEventId());
        }

        private string NextOpeningEventId()
        {
            var balance = _db.Balance;
            return IsUnseen(balance.IntroEventId) && !IsSeen(balance.OpeningEventId) ? balance.IntroEventId : null;
        }

        /// <summary>선생님이 창고 문을 열었는가 (그 전에는 허브에 선생님이 보이지 않는다).</summary>
        public bool HasMetTeacher => HasGame && IsSeen(_db.Balance.OpeningEventId);

        private bool IsUnseen(string eventId) =>
            !string.IsNullOrEmpty(eventId) && _db.TryGetEvent(eventId, out _) && !State.Events.Records.ContainsKey(eventId);

        private bool IsSeen(string eventId) => !string.IsNullOrEmpty(eventId) && State.Events.Records.ContainsKey(eventId);

        /// <summary>출정 준비 화면에서 로드아웃을 바꾼 뒤 대기 중인 탐험 요청에 반영한다.</summary>
        public void RefreshPendingLoadout()
        {
            var request = _runner?.PendingRequest;
            if (request != null)
            {
                ExpeditionRequestFactory.RefreshLoadout(request, State, _db);
                StateChanged?.Invoke();
            }
        }

        /// <summary>계획 화면 팔레트: 지금 해금된 행동인가.</summary>
        public bool IsUnlocked(ActionDef action) => PlanEditing.IsUnlocked(State, _db, action);

        public bool HasSave(string slot) => _saves.Exists(slot);

        public void Load(string slot)
        {
            Attach(_saves.Load(slot));
        }

        /// <summary>계획 단계에서만 저장할 수 있다 (주 진행 중 상태는 저장하지 않음).</summary>
        public void Save(string slot)
        {
            if (!IsPlanning)
            {
                throw new InvalidOperationException("계획 단계에서만 저장할 수 있음");
            }

            _saves.Save(slot, State);
        }

        // ── 계획 ──

        public PlanEditResult SetSlot(int slotIndex, string actionId)
        {
            return PlanEdit(() => PlanEditing.SetSlot(State, _db, slotIndex, actionId));
        }

        public PlanEditResult ClearSlot(int slotIndex)
        {
            return PlanEdit(() => PlanEditing.ClearSlot(State, _db, slotIndex));
        }

        /// <summary>칸 옮기기 (끌어 놓기): 차 있는 칸이면 서로 바꾼다.</summary>
        public PlanEditResult MoveSlot(int from, int to)
        {
            return PlanEdit(() => PlanEditing.Move(State, _db, from, to));
        }

        /// <summary>잠기지 않은 칸을 모두 비운다.</summary>
        public bool ClearPlan() => PlanEdit(() => PlanEditing.ClearAll(State, _db) ? PlanEditResult.Ok : PlanEditResult.NotPlanning) == PlanEditResult.Ok;

        public bool CopyLastWeek() => PlanEdit(() => PlanEditing.CopyLastWeek(State, _db) ? PlanEditResult.Ok : PlanEditResult.NotPlanning) == PlanEditResult.Ok;

        // ── 선생님 추천 · 편집 기록 (Docs/TEACHER_PLAN_PROPOSAL.md) ──

        /// <summary>고정 시간표 ("D1"~"N7"=행동, 동료 동아리는 "@CLUB"). 표현 계층이 PlayerPrefs에서 넣는다. null이면 BalanceConfig 기본값.</summary>
        public IList<string> TeacherPins { get; set; }

        /// <summary>선생님이 추천해 줄 수 있는가 (합류했고 자리를 비우지 않았다).</summary>
        public bool TeacherAvailable => HasGame && TeacherPlanner.Available(State, _db.Balance);

        public bool IsTeacherSlot(int slot) => Board.Teacher[slot];

        public bool IsPinnedSlot(int slot) => Board.Pinned[slot];

        public TeacherNote TeacherReason(int slot) => Board.Reasons[slot];

        public IReadOnlyList<TeacherNote> TeacherNotes => Board.Notes;

        public bool CanUndoPlan => IsPlanning && Board.CanUndo;

        public bool CanRedoPlan => IsPlanning && Board.CanRedo;

        /// <summary>
        /// 선생님 추천으로 이번 주를 채운다 (한 번의 되돌리기 단위). all이 아니면 플레이어가 넣은 칸은 둔다.
        /// </summary>
        public TeacherResult Recommend(bool all = false)
        {
            if (!IsPlanning || !TeacherAvailable)
            {
                return null;
            }

            var board = Board;
            var keep = new HashSet<int>();
            if (!all)
            {
                var slots = State.Plan.Slots;
                for (var i = 0; i < slots.Count; i++)
                {
                    if (!slots[i].Locked && !string.IsNullOrEmpty(slots[i].ActionId) && !board.Teacher[i])
                    {
                        keep.Add(i);
                    }
                }
            }

            board.Push(State);
            var result = TeacherPlanner.Recommend(State, _db, TeacherPins, keep);
            board.SetTeacher(result);
            StateChanged?.Invoke();
            return result;
        }

        public bool UndoPlan()
        {
            if (!IsPlanning || !Board.Undo(State, _db))
            {
                return false;
            }

            StateChanged?.Invoke();
            return true;
        }

        public bool RedoPlan()
        {
            if (!IsPlanning || !Board.Redo(State, _db))
            {
                return false;
            }

            StateChanged?.Invoke();
            return true;
        }

        /// <summary>지금 계획 칸의 행동 ID.</summary>
        public string[] PlanIds() => PlanEditing.Snapshot(State);

        /// <summary>이번 주 흐름 예측 (피로·스트레스·수면 부채·능력치). ids를 주면 그 계획으로 (끌기 중 유령 미리 보기).</summary>
        public WeekProjection Projection(IList<string> ids = null) => WeekForecast.Project(State, _db, ids);

        /// <summary>
        /// 놓아 보기: from 칸을 to로 옮기거나(from ≥ 0) actionId를 to에 넣으면 계획이 어떻게 되는지. 계획은 바꾸지 않는다.
        /// 놓을 수 없으면 null.
        /// </summary>
        public string[] PreviewIds(int from, int to, string actionId)
        {
            TryPlace(from, to, actionId, out var ids);
            return ids;
        }

        /// <summary>놓아 보기 + 놓을 수 없는 까닭. ids는 놓은 뒤의 계획 (못 놓으면 null). 계획은 바꾸지 않는다.</summary>
        public PlanEditResult TryPlace(int from, int to, string actionId, out string[] ids)
        {
            ids = null;
            if (!IsPlanning)
            {
                return PlanEditResult.NotPlanning;
            }

            var before = PlanEditing.Snapshot(State);
            var result = from >= 0 ? PlanEditing.Move(State, _db, from, to) : PlanEditing.SetSlot(State, _db, to, actionId);
            if (result == PlanEditResult.Ok)
            {
                ids = PlanEditing.Snapshot(State);
                PlanEditing.Restore(State, _db, before);
            }

            return result;
        }

        /// <summary>계획까지 센 이번 주 식량·물과 칸마다 드는 자원 (ids가 null이면 지금 계획).</summary>
        public PlanSupply Supply(IList<string> ids = null) => PlanSupplyForecast.Project(State, _db, ids);

        private PlanBoardMemory Board
        {
            get
            {
                _board.Sync(HasGame ? State.Calendar.Week : -1);
                return _board;
            }
        }

        /// <summary>계획 편집 하나: 되돌리기 기록을 쌓고, 바뀐 칸의 분필 자국을 지운다.</summary>
        private PlanEditResult PlanEdit(Func<PlanEditResult> edit)
        {
            if (!IsPlanning)
            {
                return PlanEditResult.NotPlanning;
            }

            var board = Board;
            var before = PlanEditing.Snapshot(State);
            board.Push(State);
            var result = edit();
            var after = PlanEditing.Snapshot(State);
            if (result != PlanEditResult.Ok || before.SequenceEqual(after))
            {
                board.Drop();
                return result;
            }

            board.ForgetChanged(before, after);
            StateChanged?.Invoke();
            return result;
        }

        /// <summary>M6: 합류한 동료의 역할을 바꾼다 (계획 단계에서만, 빈 문자열 = 역할 없음).</summary>
        public bool SetNpcRole(string npcId, string roleId) => EditBool(() => Core.Rules.RoleRules.Assign(State, _db, npcId, roleId));

        /// <summary>세력 거래 (계획 단계, 세력마다 주 1회). 할 수 없으면 false.</summary>
        public bool Trade(string factionId, string offerId) => EditBool(() => FactionRules.Trade(State, _db, factionId, offerId, new StateDelta()));

        /// <summary>거래할 수 없는 이유 (UI 키), 할 수 있으면 null.</summary>
        public string TradeBlocker(string factionId, string offerId) =>
            IsPlanning ? FactionRules.TradeBlocker(State, _db, factionId, offerId) : "faction.trade.planning";

        /// <summary>이번 주 배분 (기획 D.3): 한 주 실행 직전, 계획 단계에서만. 줄 수 없는 이유(UI 키), 줄 수 있으면 null.</summary>
        public string GiveBlocker(string recipientId, GiveKind kind, string itemId = null) =>
            IsPlanning ? GiveRules.Blocker(State, _db.Balance, recipientId, kind, itemId) : "give.blocked.planning";

        /// <summary>이번 주 식단 (식량·물 따로, 계획 단계에서만). 다음 주에도 남는다.</summary>
        public void SetDiet(ResourceType resource, DietLevel level)
        {
            if (!IsPlanning)
            {
                return;
            }

            if (resource == ResourceType.Food)
            {
                State.FoodDiet = level;
            }
            else
            {
                State.WaterDiet = level;
            }

            StateChanged?.Invoke();
        }

        /// <summary>겨울 난방 (배분 화면, 계획 단계에서만, HeatingRules). 다음 주에도 남는다.</summary>
        public void SetHeating(HeatingLevel level)
        {
            if (!IsPlanning || level == HeatingLevel.None || State.Heating == level)
            {
                return;
            }

            State.Heating = level;
            StateChanged?.Invoke();
        }

        /// <summary>약 아끼기 (배분 화면, 질병 P3, 계획 단계에서만). 다음 주에도 남는다.</summary>
        public void SetSaveMedicine(bool save)
        {
            if (!IsPlanning || State.SaveMedicine == save)
            {
                return;
            }

            State.SaveMedicine = save;
            StateChanged?.Invoke();
        }

        /// <summary>앓는 동료를 따로 쉬게 한다 / 돌아오게 한다 (인물 서랍, 질병 P3 격리, 계획 단계에서만).</summary>
        public bool SetIsolated(string npcId, bool isolated)
        {
            if (!IsPlanning || !CompanionIllnessRules.SetIsolated(State, npcId, isolated))
            {
                return false;
            }

            StateChanged?.Invoke();
            return true;
        }

        /// <summary>1주차 창고에 갇힌 주: 배분·식단 화면 없이 바로 실행한다 (식단은 챙겨 먹는다).</summary>
        public bool IsConfinedWeek => OutingRules.IsConfinedWeek(State, _db);

        /// <summary>준다. liked = 그 사람이 좋아하는 물건이었는가.</summary>
        public bool Give(string recipientId, GiveKind kind, string itemId, out bool liked)
        {
            liked = false;
            if (!IsPlanning || !GiveRules.Give(State, _db.Balance, recipientId, kind, itemId, new StateDelta(), out liked))
            {
                return false;
            }

            StateChanged?.Invoke();
            return true;
        }

        public bool SavePreset(string name) => EditBool(() => PlanEditing.SavePreset(State, name));

        public bool ApplyPreset(string name) => PlanEdit(() => PlanEditing.ApplyPreset(State, _db, name) ? PlanEditResult.Ok : PlanEditResult.NotPlanning) == PlanEditResult.Ok;

        public bool DeletePreset(string name) => EditBool(() => PlanEditing.DeletePreset(State, name));

        public List<PlanWarning> Warnings() => PlanValidator.Validate(State, _db);

        public int[] ProjectedSleepDebt() => PlanForecast.ProjectSleepDebt(State, _db);

        public ActionPreview Preview(string actionId) => ActionPreviewer.Preview(State, _db, actionId);

        public IEnumerable<ActionDef> ActionsIn(ActionCategory category)
        {
            return _db.Actions.Where(a => a.Category == category);
        }

        // ── 실행 ──

        public void BeginWeek()
        {
            if (!IsPlanning)
            {
                throw new InvalidOperationException("계획 단계가 아님");
            }

            // 이야기 중심: 주를 시작하기 직전 상태를 기억해 둔다 (주간 되돌리기)
            if (Difficulty.WeeklyUndo)
            {
                _weekSnapshot = _snapshotSerializer.Serialize(State);
                _snapshotWeek = State.Calendar.Week;
            }

            _runner.PrepareWeek();
            _executing = true;
            StateChanged?.Invoke();
        }

        /// <summary>슬롯 하나 실행. 마지막 슬롯이면 주간 정산과 자동 저장까지 처리한다.</summary>
        public SlotOutcome Step()
        {
            if (!_executing)
            {
                throw new InvalidOperationException("주가 시작되지 않음");
            }

            var outcome = _runner.ExecuteNextSlot();
            if (outcome.AwaitingExpedition)
            {
                _expedition.ApplyForcedHostile(outcome.ExpeditionRequest);
                StateChanged?.Invoke();
                ExpeditionStarted?.Invoke(outcome.ExpeditionRequest);
                return outcome;
            }

            return AfterSlot(outcome);
        }

        /// <summary>진행 중인 이벤트에 선택을 반영한다. 연쇄 이벤트가 이어지면 다시 EventStarted.</summary>
        public SlotOutcome ResolveEvent(string choiceId)
        {
            if (!HasPendingEvent)
            {
                throw new InvalidOperationException("대기 중인 이벤트가 없음");
            }

            return AfterSlot(_runner.ResolveEvent(choiceId));
        }

        /// <summary>디버그: 계획 단계에서 이벤트를 강제로 시작한다.</summary>
        public SlotOutcome DebugForceEvent(string eventId)
        {
            if (!IsPlanning)
            {
                throw new InvalidOperationException("계획 단계에서만 강제 발생할 수 있음");
            }

            _forcedEvent = true;
            var outcome = _runner.ForceEvent(eventId);
            return AfterSlot(outcome);
        }

        /// <summary>실시간 탐험 결과를 반영하고 슬롯을 끝낸다 (주 마지막 슬롯이면 정산까지).</summary>
        public SlotOutcome CompleteExpedition(ExpeditionResult result)
        {
            if (_runner == null || !_runner.HasPendingExpedition)
            {
                throw new InvalidOperationException("대기 중인 탐험이 없음");
            }

            return AfterSlot(_runner.CompleteExpedition(result));
        }

        private SlotOutcome AfterSlot(SlotOutcome outcome)
        {
            if (outcome.AwaitingEvent)
            {
                StateChanged?.Invoke();
                EventStarted?.Invoke(_runner.PendingEvent);
                return outcome;
            }

            if (_forcedEvent)
            {
                // 강제 이벤트는 슬롯이 아니므로 정산·진행 없이 끝
                _forcedEvent = false;
                if (State.Status != GameStatus.Playing)
                {
                    ResolveEnding();
                }

                CheckEnded();
                StateChanged?.Invoke();
                return outcome;
            }

            SlotResolved?.Invoke(outcome);

            if (_runner.IsGameOver)
            {
                _executing = false;
                ResolveEnding();
                StateChanged?.Invoke();
                GameEnded?.Invoke(State.Status);
                return outcome;
            }

            if (_runner.IsWeekComplete)
            {
                var summary = _runner.FinishWeek();
                LastWeekSummary = summary;
                _executing = false;
                if (State.Status == GameStatus.Playing)
                {
                    _saves.Save(SaveService.AutoSlot, State);
                }

                if (State.Status != GameStatus.Playing)
                {
                    ResolveEnding();
                }

                StateChanged?.Invoke();
                WeekEnded?.Invoke(summary);
                if (State.Status != GameStatus.Playing)
                {
                    GameEnded?.Invoke(State.Status);
                }

                return outcome;
            }

            StateChanged?.Invoke();
            return outcome;
        }

        // ── 디버그 (문서 11.4 치트 콘솔) ──

        public void DebugChangeResource(ResourceType type, int amount)
        {
            EffectApplier.ChangeResource(State, type, amount, new StateDelta());
            StateChanged?.Invoke();
        }

        public void DebugChangeAllStats(int amount)
        {
            foreach (StatType stat in Enum.GetValues(typeof(StatType)))
            {
                EffectApplier.ChangeStat(State, stat, amount, _db.Balance, new StateDelta());
            }

            StateChanged?.Invoke();
        }

        public void DebugChangeSleepDebt(int amount)
        {
            EffectApplier.ChangeSleepDebt(State, amount, _db.Balance, new StateDelta());
            StateChanged?.Invoke();
        }

        public void DebugChangeVital(VitalType type, int amount)
        {
            EffectApplier.ChangeVital(State, type, amount, _db.Balance, new StateDelta());
            StateChanged?.Invoke();
        }

        /// <summary>계획 단계에서 지정 주차로 이동 (새 계획).</summary>
        public void DebugJumpToWeek(int week)
        {
            if (!IsPlanning)
            {
                return;
            }

            State.Calendar.Week = Math.Min(Math.Max(week, 1), CalendarState.TotalWeeks);
            State.Plan = PlanPreparer.CreateWeekPlan(State, _db.Balance);
            StateChanged?.Invoke();
        }

        /// <summary>디버그: 생존 상태 회복 (체력 최대, 배고픔·갈증·피로·스트레스 0). 감염·수면 부채는 그대로.</summary>
        public void DebugRestoreVitals()
        {
            var vitals = State.Player.Vitals;
            vitals.Hp = _db.Balance.VitalMax;
            vitals.Satiety = 0;
            vitals.Hydration = 0;
            vitals.Fatigue = 0;
            vitals.Stress = 0;
            State.Player.BreakdownWeeks = 0;
            StateChanged?.Invoke();
        }

        /// <summary>디버그 "지역·시설 전부 해금"에서 지역 플래그 외에 함께 켜는 플래그 (UI·1막 계획).</summary>
        private static readonly string[] DebugUnlockExtraFlags =
        {
            "NIGHT_RUNS", "UI_ALL", "UI_DEFENSE", "CRUTCH_PLAN", "POWER_PLAN",
            // 거처 선택별 해금(교실 / 창고)은 둘 다 켠다 — 디버그에서는 모든 거점 행동을 본다
            "CLASSROOM_MOVED_IN", "STAYED_STORAGE",
            // 교실동 특수실 발견 (단면도 방·수업이 열린다)
            "SEARCHED_NURSE", "SEARCHED_HOMEEC", "SEARCHED_COMPUTER", "SEARCHED_SCIENCE", "SEARCHED_MUSIC", "SEARCHED_BROADCAST", "SEARCHED_OFFICE",
        };

        /// <summary>
        /// 디버그: 모든 탐험 지역과 시설을 연다.
        /// 지역은 데이터에서 읽는다: 탐험 행동(LocationId 있음)의 해금 조건 FlagsAll을 전부 켠다. 막이 늘어나도 따로 고칠 필요가 없다.
        /// 시설은 정의된 것 전부를 최소 1레벨로 만든다(이미 높으면 그대로).
        /// </summary>
        /// <summary>PC통신 중에 컴퓨터가 멎었다: 이번 주에는 다시 접속할 수 없다 (BbsRules).</summary>
        public void BbsWentDown()
        {
            if (State != null)
            {
                BbsRules.MarkDown(State);
            }
        }

        /// <summary>허브 잡담의 두 사람 대화를 한 번 보였다: 다시 나오지 않게 깃발만 남긴다 (수치 변화 없음).</summary>
        public void MarkHubPairTalk(string flag)
        {
            if (State != null && !string.IsNullOrEmpty(flag))
            {
                State.Flags.Add(flag);
            }
        }

        /// <summary>PC통신에 접속했다 (1년의 기록, 한 주에 한 번만 센다).</summary>
        public void BbsConnected()
        {
            if (State != null)
            {
                RecordRules.BbsConnected(State);
            }
        }

        public void DebugUnlockAll()
        {
            foreach (var flag in DebugUnlockExtraFlags)
            {
                State.Flags.Add(flag);
            }

            foreach (var action in _db.Actions)
            {
                if (string.IsNullOrEmpty(action.LocationId) || action.Unlock == null)
                {
                    continue;
                }

                foreach (var flag in action.Unlock.FlagsAll)
                {
                    State.Flags.Add(flag);
                }
            }

            foreach (var facility in _db.Extras.Facilities)
            {
                State.Base.Facilities.TryGetValue(facility.Id, out var level);
                State.Base.Facilities[facility.Id] = Math.Max(level, 1);
            }

            StateChanged?.Invoke();
        }

        /// <summary>디버그: 아이템을 창고에 넣는다 (장비는 해당 칸이 비어 있으면 바로 장착).</summary>
        public void DebugGiveItem(string itemId)
        {
            if (!_db.TryGetItem(itemId, out var item))
            {
                return;
            }

            EffectApplier.AddItem(State, itemId, 1, new StateDelta());
            var loadout = State.Loadout;
            switch (item.Slot)
            {
                case EquipSlot.Backpack when string.IsNullOrEmpty(loadout.Backpack):
                    loadout.Backpack = itemId;
                    break;
                case EquipSlot.Weapon when string.IsNullOrEmpty(loadout.MainWeapon):
                    loadout.MainWeapon = itemId;
                    break;
                case EquipSlot.Tool when string.IsNullOrEmpty(loadout.Tool):
                    loadout.Tool = itemId;
                    break;
                case EquipSlot.Tool when string.IsNullOrEmpty(loadout.Tool2) && loadout.Tool != itemId:
                    loadout.Tool2 = itemId;
                    break;
                case EquipSlot.Armor when string.IsNullOrEmpty(loadout.Armor):
                    loadout.Armor = itemId;
                    break;
            }

            StateChanged?.Invoke();
        }

        /// <summary>M6 디버그: 주인공 감염도 변화.</summary>
        public void DebugInfect(int amount)
        {
            EffectApplier.ChangeVital(State, VitalType.Infection, amount, _db.Balance, new StateDelta());
            StateChanged?.Invoke();
        }

        /// <summary>M6 디버그: 선생님 재감염 (이미 재감염이면 진행도 +amount).</summary>
        public void DebugTeacherInfection(int amount)
        {
            var effect = new GameEffect { TeacherReinfect = true, TeacherInfection = State.Teacher.Reinfected ? amount : 0 };
            EffectApplier.Apply(State, effect, _db.Balance, new StateDelta());
            StateChanged?.Invoke();
        }

        /// <summary>병 디버그: 앓지 않음 → 표의 병 차례로 → 앓지 않음 (Docs/PROPOSAL_ILLNESS.md).</summary>
        public void DebugCycleIllness()
        {
            var balance = _db.Balance;
            var illnesses = balance.Illnesses ?? Array.Empty<IllnessDef>();
            var current = Array.FindIndex(illnesses, d => d != null && d.Id == (State.Player.Illness?.Id ?? ""));
            IllnessRules.Clear(State, balance, new StateDelta(), immune: false);
            var next = current + 1;   // 앓지 않으면 −1 → 첫 병, 마지막 병이면 → 없음
            if (next < illnesses.Length && illnesses[next] != null)
            {
                IllnessRules.Start(State, balance, illnesses[next].Id, new StateDelta());
            }

            StateChanged?.Invoke();
        }

        /// <summary>병 디버그: 앓는 병의 가벼움 ↔ 심함.</summary>
        public void DebugToggleIllnessSevere()
        {
            var illness = State.Player.Illness;
            if (IllnessRules.IsIll(State))
            {
                illness.Stage = illness.Stage == IllnessStage.Severe ? IllnessStage.Mild : IllnessStage.Severe;
                illness.SevereDays = 0;
                illness.DaysLeft = Math.Max(1, illness.DaysLeft);
            }

            StateChanged?.Invoke();
        }

        /// <summary>M6 디버그: 날씨 순환.</summary>
        public void DebugCycleWeather()
        {
            var values = (WeatherType[])Enum.GetValues(typeof(WeatherType));
            State.Base.Weather = values[((int)State.Base.Weather + 1) % values.Length];
            StateChanged?.Invoke();
        }

        /// <summary>M6 디버그: 구조 공지 플래그 토글.</summary>
        public void DebugToggleFlag(string flag)
        {
            if (!State.Flags.Remove(flag))
            {
                State.Flags.Add(flag);
            }

            StateChanged?.Invoke();
        }

        public void DebugTogglePowerRestored()
        {
            State.Base.PowerRestored = !State.Base.PowerRestored;
            StateChanged?.Invoke();
        }

        /// <summary>디버그: 지금 상태로 판을 끝낸다 (구조 또는 원인을 지정한 게임오버). 계획 단계에서만.</summary>
        public void DebugEndGame(GameStatus status, string endCause = "")
        {
            if (!IsPlanning || status == GameStatus.Playing)
            {
                return;
            }

            State.Status = status;
            State.EndCause = status == GameStatus.GameOver ? (string.IsNullOrEmpty(endCause) ? WeekRunner.EndCauseHpZero : endCause) : "";
            ResolveEnding();
            StateChanged?.Invoke();
            GameEnded?.Invoke(status);
        }

        /// <summary>엔딩 판정과 갤러리 기록 (판마다 한 번).</summary>
        private void ResolveEnding()
        {
            if (Ending != null)
            {
                return;
            }

            Ending = EndingResolver.Resolve(State, _db);
            EndingIsNew = Ending.Ending != null && Gallery != null && Gallery.Record(Ending.Ending.Id, State.Calendar.Week, Ending.Variant?.Id);
            if (Gallery != null && Ending.Acts.Count > 0)
            {
                // 세 막 엔딩: 막마다 고른 조각(구조 장면·회고 축)도 갤러리에 남기고, 세 조각의 조합을 "보낸 1년" 하나로 센다
                foreach (var act in Ending.Acts)
                {
                    if (act.Piece != null && act.Piece != Ending.Ending)
                    {
                        Gallery.Record(act.Piece.Id, State.Calendar.Week, act.Variant?.Id);
                    }
                }

                Gallery.RecordCombo(Ending.PieceId(EndingAct.Rescue), Ending.PieceId(EndingAct.Reflection), Ending.PieceId(EndingAct.Future));
            }
        }

        private void Attach(GameState state)
        {
            LastWeekSummary = null;
            State = state ?? throw new ArgumentNullException(nameof(state));
            _weekSnapshot = null;
            Ending = null;
            EndingIsNew = false;
            _executing = false;
            _board.Clear();
            _runner = new WeekRunner(state, _db, new SeededRandom(state.Rng), _expedition)
            {
                DeferExpeditions = _useRealtimeExpeditions,
                DeferEvents = _interactiveEvents,
            };
            StateChanged?.Invoke();
        }

        private void CheckEnded()
        {
            if (State.Status != GameStatus.Playing)
            {
                GameEnded?.Invoke(State.Status);
            }
        }

        private PlanEditResult Edit(Func<PlanEditResult> edit)
        {
            if (!IsPlanning)
            {
                return PlanEditResult.NotPlanning;
            }

            var result = edit();
            if (result == PlanEditResult.Ok)
            {
                StateChanged?.Invoke();
            }

            return result;
        }

        private bool EditBool(Func<bool> edit)
        {
            if (!IsPlanning)
            {
                return false;
            }

            var ok = edit();
            if (ok)
            {
                StateChanged?.Invoke();
            }

            return ok;
        }
    }

    /// <summary>디버그용: 다음 탐험 결과를 강제로 지정할 수 있는 실행기 래퍼.</summary>
    public sealed class DebugExpeditionRunner : IExpeditionRunner
    {
        private readonly IExpeditionRunner _inner;

        public DebugExpeditionRunner(IExpeditionRunner inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        /// <summary>null이면 정상 실행. 지정하면 다음 탐험 1회에만 적용.</summary>
        public ExtractStatus? ForceNext { get; set; }

        /// <summary>디버그: 다음 낮 탐험에 적대적 생존자를 이 성향으로 (0 = 정상 판정). 1회만.</summary>
        public int ForceHostile { get; set; }

        /// <summary>강제 성향이 있으면 요청에 싣고 지운다 (낮 탐험만). 실시간·헤드리스 모두 출발 전에 부른다.</summary>
        public void ApplyForcedHostile(ExpeditionRequest request)
        {
            if (ForceHostile > 0 && request != null && request.TimeOfDay == ExpeditionTime.Day)
            {
                request.HostileTemperament = ForceHostile;
                ForceHostile = 0;
            }
        }

        public ExpeditionResult Run(ExpeditionRequest request)
        {
            ApplyForcedHostile(request);
            var forced = ForceNext;
            ForceNext = null;
            var result = _inner.Run(request);
            if (forced == ExtractStatus.Down && result.Status != ExtractStatus.Down)
            {
                return new ExpeditionResult
                {
                    Status = ExtractStatus.Down,
                    HpDelta = -30,
                    StressDelta = result.StressDelta + 30,
                    FatigueDelta = result.FatigueDelta,
                    Injuries = InjuryFlags.Fracture,
                };
            }

            if (forced == ExtractStatus.Extracted && result.Status == ExtractStatus.Down)
            {
                result.Status = ExtractStatus.Extracted;
                result.HpDelta = 0;
                result.Injuries = InjuryFlags.None;
            }

            return result;
        }
    }

    public enum ExecutionSpeed
    {
        /// <summary>하루(낮·밤)가 끝날 때마다 그날 보고를 확인창으로 띄워 확인을 받는다 (사용자 결정 2026-11-26).</summary>
        Normal,

        /// <summary>확인 없이 흘려보낸다. 2026-11-26부터 예전 '보통'의 빠르기 (걷기 3초까지·칸 사이 1초).</summary>
        Fast,

        /// <summary>멈출 슬롯만 보여주고 나머지는 즉시 진행.</summary>
        EventsOnly,
    }

    /// <summary>실행 연출 속도 (문서 4.3). 멈춤 판단은 SlotOutcome.StopForPresentation을 따른다.</summary>
    public static class ExecutionPacer
    {
        public static float DelayAfter(SlotOutcome outcome, ExecutionSpeed speed)
        {
            if (outcome.StopForPresentation)
            {
                return 0f;
            }

            return speed == ExecutionSpeed.EventsOnly ? 0f : 1f;
        }

        /// <summary>단면도에서 방까지 걷는 모습을 보여 줄 시간 (이벤트만이면 0).</summary>
        public static float WalkSeconds(float travel, ExecutionSpeed speed) =>
            speed == ExecutionSpeed.EventsOnly ? 0f : Math.Min(travel, 3f);

        /// <summary>하루가 끝날 때 그날 보고를 확인창으로 띄우는가 (보통만).</summary>
        public static bool DailyReport(ExecutionSpeed speed) => speed == ExecutionSpeed.Normal;
    }
}
