using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using ApoGirl.Presentation.Art;
using ApoGirl.Presentation.Text;
using ApoGirl.Systems.Session;
using UnityEngine;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>인물 화면에서 함께 쓰는 것: 둥근 뱃지, 호감 느낌 문구, 몸 상태 막대.</summary>
    internal static class PeopleUi
    {
        /// <summary>호감 단계 (수치는 보이지 않는다, 기획 D.1): 0 서먹 · 1 데면데면 · 2 편함 · 3 가까움 · 4 믿음.</summary>
        public static int BondTier(int affinity, BalanceConfig balance) => BondRules.Tier(affinity, balance);

        public static int Affinity(GameState state, string id)
        {
            if (id == GiveRules.TeacherId)
            {
                return state.Teacher.Affinity;
            }

            return state.Npcs.TryGetValue(id, out var npc) ? npc.Affinity : 0;
        }

        /// <summary>그 사람과의 거리를 말로: bond.{ID}.{단계}, 없으면 bond.generic.{단계}.</summary>
        public static string BondPhrase(GameState state, BalanceConfig balance, string id)
        {
            var tier = BondTier(Affinity(state, id), balance);
            var text = Loc.Lookup(Loc.UiTable, "bond." + id + "." + tier);
            return string.IsNullOrEmpty(text) ? Loc.T("bond.generic." + tier) : text;
        }

        public static string Name(string id) => Loc.T("npc." + id);

        /// <summary>앓는 사람의 한 줄 "독감 앓는 중 (가벼움) · 2일째" (질병 P3). 앓지 않으면 "".</summary>
        public static string IllnessLine(GameState state, BalanceConfig balance, string id)
        {
            var def = CompanionIllnessRules.Current(state, balance, id);
            if (def == null)
            {
                return "";
            }

            var stage = CompanionIllnessRules.IsSevere(state, id) ? "Severe" : "Mild";
            return Loc.F("people.ill", IllnessText.Name(def.Id), IllnessText.Stage(stage), CompanionIllnessRules.DaysIll(state, id));
        }

        /// <summary>동아리 결과 한 줄들 (확장 7): 누구와, 좋아하는 활동이었는지, 개인 장면이 열렸는지.</summary>
        public static List<string> ClubLines(ClubOutcome club)
        {
            var lines = new List<string>();
            if (club == null)
            {
                return lines;
            }

            var name = Name(club.NpcId);
            lines.Add(Loc.F("result.club", ApoGirl.Core.Text.KoreanJosa.Attach(name, "과/와")));
            if (club.Liked)
            {
                lines.Add(Loc.F("result.club_liked", ApoGirl.Core.Text.KoreanJosa.Attach(name, "은/는")));
            }

            if (club.SceneUnlocked)
            {
                lines.Add(Loc.F("result.club_scene", ApoGirl.Core.Text.KoreanJosa.Attach(name, "이/가")));
            }

            return lines;
        }

        /// <summary>둥근 뱃지 (그림이 없으면 이름 첫 글자).</summary>
        public static VisualElement Badge(string id, float size)
        {
            var badge = new VisualElement();
            badge.AddToClassList("person-badge");
            badge.style.width = size;
            badge.style.height = size;
            var texture = StoryArt.Icon("npc." + id);
            if (texture != null)
            {
                StoryArt.SetContain(badge, texture);
            }
            else
            {
                badge.AddToClassList("empty");
                var name = Name(id);
                var initial = new Label(string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1));
                initial.AddToClassList("person-initial");
                badge.Add(initial);
            }

            return badge;
        }

        /// <summary>
        /// 동료 몸 상태 막대. centered(포만·수분, −100~+100)는 0이 빈 막대이고 크기만큼 찬다 —
        /// 음수면 붉은 막대(.deficit)가 모자란 만큼 차올라 '비어 가는 것'보다 '모자람이 쌓이는 것'으로 읽힌다.
        /// </summary>
        public static ProgressBar Bar(string iconKey, string css, bool centered, int value, string title)
        {
            var bar = new ProgressBar { lowValue = 0, highValue = 100, value = centered ? Math.Abs(value) : value, title = title };
            if (centered && value < 0)
            {
                bar.AddToClassList("deficit");
            }

            bar.AddToClassList("vital-bar");
            bar.AddToClassList("person-bar");
            bar.AddToClassList(css);
            StoryArt.SetIcon(bar, StoryArt.Icon(iconKey), 18f);
            return bar;
        }

        /// <summary>함께한 시간 말풍선: 적성 역할이면 가끔 전용 문구(together.{ID}.apt.n), 아니면 그 사람 문구 셋 중 하나, 없으면 공용.</summary>
        public static string Together(string id, bool aptitude, int seed)
        {
            seed = Math.Abs(seed);
            if (aptitude && seed % 2 == 0)
            {
                var special = Loc.Lookup(Loc.UiTable, "together." + id + ".apt." + seed / 2 % 2);
                if (!string.IsNullOrEmpty(special))
                {
                    return special;
                }
            }

            var own = Loc.Lookup(Loc.UiTable, "together." + id + "." + seed % 3);
            return string.IsNullOrEmpty(own) ? Loc.T("together.generic." + seed % 3) : own;
        }

        /// <summary>결과 한 줄 꼬리: "윤 선생님, 도현과 함께 했다" / "하린은 탐험을 나가 자리에 없었다" (조사는 마지막 이름에 맞춘다).</summary>
        public static string TogetherLine(IReadOnlyList<TogetherEntry> together)
        {
            if (together == null || together.Count == 0)
            {
                return "";
            }

            var parts = new List<string>();
            var present = together.Where(t => !t.Absent).Select(t => Name(t.Id)).ToList();
            if (present.Count > 0)
            {
                present[present.Count - 1] = ApoGirl.Core.Text.KoreanJosa.Attach(present[present.Count - 1], "과/와");
                parts.Add(Loc.F("together.with", string.Join(", ", present)));
            }

            var absent = together.Where(t => t.Absent).Select(t => Name(t.Id)).ToList();
            if (absent.Count > 0)
            {
                absent[absent.Count - 1] = ApoGirl.Core.Text.KoreanJosa.Attach(absent[absent.Count - 1], "은/는");
                parts.Add(Loc.F("together.absent", string.Join(", ", absent)));
            }

            return string.Join(" · ", parts);
        }

        /// <summary>동료 탐험 한 줄: 나감 / 돌아옴(구해 온 것·다침).</summary>
        public static List<string> OutingLines(IReadOnlyList<string> departures, IReadOnlyList<OutingReturn> returns)
        {
            var lines = new List<string>();
            foreach (var id in departures ?? new List<string>())
            {
                lines.Add(Loc.F("outing.left", ApoGirl.Core.Text.KoreanJosa.Attach(Name(id), "이/가")));
            }

            foreach (var back in returns ?? new List<OutingReturn>())
            {
                var who = ApoGirl.Core.Text.KoreanJosa.Attach(Name(back.NpcId), "이/가");
                var haul = Haul(back.Resources, back.ItemId);
                var line = haul.Length > 0 ? Loc.F("outing.back", who, haul) : Loc.F("outing.back_empty", who);
                if (back.Wound != OutingWound.None)
                {
                    line += " · " + Loc.T(back.Wound == OutingWound.Severe ? "outing.wound_severe" : "outing.wound_minor");
                }

                lines.Add(line);
            }

            return lines;
        }

        /// <summary>"식량 3, 식수 2, 사탕" (자원 + 기호품).</summary>
        public static string Haul(IEnumerable<ResourceAmount> resources, string itemId = "")
        {
            var parts = resources.Where(r => r.Amount > 0).Select(r => UiText.Resource(r.Resource) + " " + r.Amount).ToList();
            if (!string.IsNullOrEmpty(itemId))
            {
                parts.Add(Loc.Item(itemId));
            }

            return string.Join(", ", parts);
        }

        /// <summary>돌아온 동료 머리 위 말풍선: 기호품을 주웠으면 그 이야기, 아니면 구해 온 것.</summary>
        public static string ReturnBubble(OutingReturn back)
        {
            if (!string.IsNullOrEmpty(back.ItemFor))
            {
                return back.ItemFor == back.NpcId ? Loc.F("outing.bubble_item_self", Loc.Item(back.ItemId))
                    : Loc.F("outing.bubble_item_for", Name(back.ItemFor), Loc.Item(back.ItemId));
            }

            var haul = Haul(back.Resources);
            return haul.Length > 0 ? Loc.F("outing.bubble_haul", haul) : Loc.T("outing.bubble_empty");
        }

        /// <summary>고마워하는 말 한 줄: 좋아하는 물건이면 전용 문구, 아니면 그 사람 문구 셋 중 하나.</summary>
        public static string Thanks(string id, bool liked, int seed)
        {
            if (liked)
            {
                var special = Loc.Lookup(Loc.UiTable, "give.thanks." + id + ".liked");
                if (!string.IsNullOrEmpty(special))
                {
                    return special;
                }
            }

            var own = Loc.Lookup(Loc.UiTable, "give.thanks." + id + "." + Math.Abs(seed) % 3);
            return string.IsNullOrEmpty(own) ? Loc.T("give.thanks.generic." + Math.Abs(seed) % 3) : own;
        }
    }

    /// <summary>
    /// 2겹 인물 서랍 (기획 D.1): 사람마다 카드 한 장 — 뱃지, 이름·역할, 호감은 느낌 문구로만,
    /// 스트레스·포만·수분 막대, 부상. 맨 위는 윤 선생님(이동·감염 단계). 보기 전용이고 배분은 한 주 실행 직전에 한다.
    /// </summary>
    internal sealed class PeopleDrawerView
    {
        private readonly GameSession _session;
        private readonly ScrollView _panel;
        private Dictionary<string, List<OutingPlan>> _outings = new Dictionary<string, List<OutingPlan>>();

        public PeopleDrawerView(VisualElement root, GameSession session)
        {
            _session = session;
            _panel = root.Q<ScrollView>("people-panel");
        }

        /// <summary>"이번 주는 남아 줘"를 바꿨을 때 (허브가 계획 보드·서랍을 새로 그린다).</summary>
        public Action Changed { get; set; }

        /// <summary>역할 글을 눌렀을 때 (허브가 거점 서랍의 역할 판을 연다).</summary>
        public Action RolesRequested { get; set; }

        public void Refresh()
        {
            if (_panel == null)
            {
                return;
            }

            _panel.Clear();
            var state = _session.State;
            var balance = _session.Definitions.Balance;
            _outings = _session.IsPlanning ? OutingRules.Plan(state, _session.Definitions) : new Dictionary<string, List<OutingPlan>>();
            var recipients = GiveRules.Recipients(state, balance);
            if (recipients.Count == 0)
            {
                var none = new Label(Loc.T("people.none"));
                none.AddToClassList("people-dim");
                _panel.Add(none);
                return;
            }

            foreach (var id in recipients)
            {
                _panel.Add(Card(state, balance, id));
            }

            var hint = new Label(Loc.T("people.hint"));
            hint.AddToClassList("people-dim");
            _panel.Add(hint);
        }

        private VisualElement Card(GameState state, BalanceConfig balance, string id)
        {
            var card = new VisualElement();
            card.AddToClassList("person-card");
            var top = new VisualElement();
            top.AddToClassList("person-top");
            top.Add(PeopleUi.Badge(id, 64f));
            var info = new VisualElement();
            info.AddToClassList("person-info");
            var nameRow = new VisualElement();
            nameRow.AddToClassList("person-name-row");
            var name = new Label(PeopleUi.Name(id));
            name.AddToClassList("person-name");
            nameRow.Add(name);
            var roleText = RoleText(state, id);
            if (!string.IsNullOrEmpty(roleText))
            {
                var role = new Label(roleText);
                role.AddToClassList("person-role");
                if (state.Npcs.TryGetValue(id, out var roleNpc) && !string.IsNullOrEmpty(roleNpc.Role))
                {
                    StoryArt.SetIcon(role, StoryArt.Icon("role." + roleNpc.Role), 18f);   // 에셋 8차 역할 아이콘
                }

                // 거점 상황판 P3: 동료의 역할 글을 누르면 거점 서랍의 역할 판으로 (선생님은 역할이 없다)
                if (id != GiveRules.TeacherId && RolesRequested != null)
                {
                    role.AddToClassList("clickable");
                    role.tooltip = Loc.T("hub.room_people_hint");
                    role.RegisterCallback<ClickEvent>(evt =>
                    {
                        evt.StopPropagation();
                        RolesRequested?.Invoke();
                    });
                }

                nameRow.Add(role);
            }

            info.Add(nameRow);
            var bond = new Label(PeopleUi.BondPhrase(state, balance, id));
            bond.AddToClassList("person-bond");
            info.Add(bond);
            top.Add(info);
            card.Add(top);

            var body = GiveRules.Body(state, id) ?? new BodyState();
            var cat = CatRules.IsCat(id);   // 고양이는 관계·허기만 (확장 2)
            if (!cat)
            {
                card.Add(PeopleUi.Bar("vital.Stress", "vital-stress", false, body.Stress, UiText.Vital(VitalType.Stress) + " " + body.Stress));
            }

            card.Add(PeopleUi.Bar("vital.Satiety", "vital-satiety", true, body.Satiety, UiText.Vital(VitalType.Satiety) + " " + UiText.Signed(body.Satiety)));
            if (!cat)
            {
                card.Add(PeopleUi.Bar("vital.Hydration", "vital-hydration", true, body.Hydration, UiText.Vital(VitalType.Hydration) + " " + UiText.Signed(body.Hydration)));
            }

            foreach (var flag in Flags(state, balance, id))
            {
                var label = new Label(flag.Text);
                label.AddToClassList("person-flag");
                label.AddToClassList(FlagClass(flag.Kind));
                SetFlagIcon(label, flag.Icon);
                card.Add(label);
            }

            foreach (var line in OutingFlags(state, id))
            {
                var label = new Label(line.Text);
                label.AddToClassList("person-outing");
                SetFlagIcon(label, line.Icon);
                card.Add(label);
            }

            // 동아리 (확장 7): 계획 중에 이번 주 같이 할 사람을 고른다 (다시 누르면 자동: 호감이 가장 높은 사람)
            if (id != GiveRules.TeacherId && _session.IsPlanning && ClubOpen(state) && ClubRules.CanJoin(state, id))
            {
                var picked = state.ClubPartner == id;
                var club = new Button(() =>
                {
                    state.ClubPartner = picked ? "" : id;
                    Changed?.Invoke();
                    if (Changed == null)
                    {
                        Refresh();
                    }
                }) { text = Loc.T(picked ? "people.club_picked" : "people.club_pick") };
                club.AddToClassList("person-stay");
                club.EnableInClassList("on", picked);
                card.Add(club);
            }

            // 질병 P3 격리: 앓는 동료를 따로 쉬게 한다 (옮음에서 빠지고 역할·함께한 시간이 없다). 끄기는 언제나
            if (id != GiveRules.TeacherId && _session.IsPlanning && state.Npcs.TryGetValue(id, out var sick)
                && (sick.Isolated || CompanionIllnessRules.IsIll(sick)))
            {
                var isolated = sick.Isolated;
                var rest = new Button(() =>
                {
                    _session.SetIsolated(id, !isolated);
                    Changed?.Invoke();
                    if (Changed == null)
                    {
                        Refresh();
                    }
                })
                {
                    text = Loc.T(isolated ? "people.isolate_off" : "people.isolate_on"),
                    tooltip = Loc.T("people.isolate_tip"),
                };
                rest.AddToClassList("person-stay");
                rest.EnableInClassList("on", isolated);
                card.Add(rest);
            }

            // 동료 탐험: 계획 중에만 붙잡을 수 있다 (한 주만, 2주 연속이면 답답해한다)
            if (id != GiveRules.TeacherId && _session.IsPlanning && OutingRules.WantsOut(state, _session.Definitions, id))
            {
                var npc = state.Npcs[id];
                var toggle = new Button(() =>
                {
                    npc.StayHome = !npc.StayHome;
                    Changed?.Invoke();
                    if (Changed == null)
                    {
                        Refresh();
                    }
                }) { text = Loc.T(npc.StayHome ? "people.outing_let_go" : "people.outing_stay") };
                toggle.AddToClassList("person-stay");
                toggle.EnableInClassList("on", npc.StayHome);
                StoryArt.SetIcon(toggle, StoryArt.Icon("ctl.stay_home"), 18f);
                card.Add(toggle);
            }

            return card;
        }

        /// <summary>동료 탐험 줄: 계획 중 예고(날짜 없이)·붙잡음, 실행 중 밖에 나가 있음.</summary>
        private IEnumerable<Flag> OutingFlags(GameState state, string id)
        {
            if (id == GiveRules.TeacherId || !state.Npcs.TryGetValue(id, out var npc))
            {
                yield break;
            }

            if (_session.IsPlanning)
            {
                var who = ApoGirl.Core.Text.KoreanJosa.Attach(PeopleUi.Name(id), "이/가");
                if (npc.StayHome && OutingRules.WantsOut(state, _session.Definitions, id))
                {
                    yield return new Flag(Loc.F("people.outing_held", who), "ctl.stay_home");
                    if (npc.StayStreak >= 1)
                    {
                        yield return Loc.T("people.outing_held_again");
                    }
                }
                else if (_outings.ContainsKey(id))
                {
                    yield return Loc.F("people.outing_forecast", who);
                }
            }
            else if (npc.Away)
            {
                yield return new Flag(Loc.T("people.outing_away"), "status.away");
            }
        }

        /// <summary>
        /// 인물 카드 아래 글줄의 종류 — 색을 나눈다 (2026-11-25 사용자 요청: 전부 붉으면 다 나쁜 소식처럼 읽힌다).
        /// Bad 몸·마음이 상함(부상·상처·감염·지침), Warn 손해가 나는 사정(정원 초과·방 없음), Info 지금 형편(거동·고양이),
        /// Trait 그 사람다움(좋아하는 활동·켜진 특기·적성·바람).
        /// </summary>
        private enum FlagKind
        {
            Bad,
            Warn,
            Info,
            Trait,
        }

        private static string FlagClass(FlagKind kind)
        {
            switch (kind)
            {
                case FlagKind.Bad: return "flag-bad";
                case FlagKind.Warn: return "flag-warn";
                case FlagKind.Info: return "flag-info";
                default: return "flag-trait";
            }
        }

        /// <summary>인물 카드 한 줄: 문구 + 종류 + (있으면) 아이콘 키. 문자열은 아이콘 없이 '상태' 줄로 바뀐다.</summary>
        private readonly struct Flag
        {
            public readonly string Text;
            public readonly string Icon;
            public readonly FlagKind Kind;

            public Flag(string text, string icon = null, FlagKind kind = FlagKind.Info)
            {
                Text = text;
                Icon = icon;
                Kind = kind;
            }

            public Flag(string text, FlagKind kind) : this(text, null, kind)
            {
            }

            public static implicit operator Flag(string text) => new Flag(text);
        }

        private static void SetFlagIcon(VisualElement label, string iconKey)
        {
            if (!string.IsNullOrEmpty(iconKey))
            {
                StoryArt.SetIcon(label, StoryArt.Icon(iconKey), 16f);
            }
        }

        /// <summary>동아리 행동이 하나라도 열렸는가.</summary>
        private bool ClubOpen(GameState state)
        {
            var db = _session.Definitions;
            return db.Actions.Any(a => a.IsClub && ApoGirl.Core.Planning.PlanEditing.IsUnlocked(state, db, a));
        }

        private static string RoleText(GameState state, string id)
        {
            if (id == GiveRules.TeacherId)
            {
                return Loc.T("people.teacher_role");
            }

            if (CatRules.IsCat(id))
            {
                return "";
            }

            var npc = state.Npcs[id];
            return string.IsNullOrEmpty(npc.Role) ? Loc.T("role.none") : Loc.T("role." + npc.Role);
        }

        private IEnumerable<Flag> Flags(GameState state, BalanceConfig balance, string id)
        {
            if (id == GiveRules.TeacherId)
            {
                yield return Loc.T("mobility." + Math.Min(state.Teacher.MobilityStage, 2));
                var stage = InfectionRules.TeacherStage(state, balance);
                if (stage > 0)
                {
                    yield return new Flag(Loc.T("teacher.stage." + Math.Min(stage, 4)), FlagKind.Bad);
                }

                var teacherIll = PeopleUi.IllnessLine(state, balance, id);
                if (teacherIll.Length > 0)
                {
                    yield return new Flag(teacherIll, IllnessText.IconKey(CompanionIllnessRules.Of(state, id)?.Id), FlagKind.Bad);
                }

                yield break;
            }

            if (CatRules.IsCat(id))
            {
                yield return Loc.T("people.cat_note");   // 확장 2: 무엇을 해 주는지 한 줄
                yield break;
            }

            var npc = state.Npcs[id];
            if (npc.InjuredWeeks > 0)
            {
                yield return new Flag(Loc.F("people.injured", npc.InjuredWeeks), "status.injured", FlagKind.Bad);
            }

            if (npc.MinorWoundWeeks > 0)
            {
                yield return new Flag(Loc.T("people.minor_wound"), "status.minor_wound", FlagKind.Bad);
            }

            // 질병 P3: 앓는 중 (n일째), 따로 쉬는 중
            var ill = PeopleUi.IllnessLine(state, balance, id);
            if (ill.Length > 0)
            {
                yield return new Flag(ill, IllnessText.IconKey(CompanionIllnessRules.Of(state, id)?.Id), FlagKind.Bad);
            }

            if (npc.Isolated)
            {
                yield return new Flag(Loc.T("people.isolated"), FlagKind.Info);
            }

            // 동아리 (확장 7): 한 번이라도 같이 해 봤으면 좋아하는 활동을 느낌 문구로
            var liked = ClubRules.LikedActivity(balance, id);
            if (liked.Length > 0 && npc.ClubCounts.Values.Sum() > 0)
            {
                yield return new Flag(Loc.T("people.club_likes." + liked), FlagKind.Trait);
            }

            // 특기 (기획 C.2 ②): 켜져 있을 때만 무엇을 해 주는지 (꺼진 특기는 적지 않는다, 사용자 결정 2026-11-25)
            if (SpecialRules.IsActive(state, balance, id))
            {
                yield return new Flag(Loc.F("people.special_on", Loc.T("special." + id + ".name"), Loc.T("special." + id + ".desc")),
                    "special." + id, FlagKind.Trait);
            }

            // 역할 재기획: 적성은 느낌 문구로만, 정원을 넘었거나 방이 아직 없으면 그 사실만
            var db = _session.Definitions;
            var role = RoleRules.Find(db, npc.Role);
            if (role != null && !npc.Isolated)
            {
                if (!RoleRules.IsActive(state, id, balance))
                {
                    yield return new Flag(Loc.T("people.role_overflow"), FlagKind.Warn);
                }
                else if (RoleRules.RoomScale(state, role, balance) <= 0f)
                {
                    yield return new Flag(Loc.T("people.role_no_room"), FlagKind.Warn);
                }
                else if (RoleRules.HasAptitude(balance, id, role.Id))
                {
                    yield return new Flag(Loc.T("people.aptitude." + id + "." + role.Id), FlagKind.Trait);
                }
            }

            // 적성: 맡길 수 있는 적성 역할이 있으면 그 느낌 문구(힌트), 적성 방이 하나도 없으면 방 이름 없이 바람만
            var openAptitude = TogetherRules.OpenAptitudeRole(state, db, id);
            if (openAptitude != null && (role == null || !RoleRules.HasAptitude(balance, id, role.Id)))
            {
                yield return new Flag(Loc.T("people.aptitude." + id + "." + openAptitude), FlagKind.Trait);
            }
            else if (TogetherRules.WishesForAptitudeRoom(state, db, id))
            {
                var wish = Loc.Lookup(Loc.UiTable, "people.wish." + id);
                if (!string.IsNullOrEmpty(wish))
                {
                    yield return new Flag(wish, FlagKind.Trait);
                }
            }

            if (GiveRules.IsStressed(npc, balance))
            {
                yield return new Flag(Loc.T("people.stressed"), FlagKind.Bad);
            }
        }
    }

    /// <summary>
    /// 3겹 이번 주 배분하기 (기획 D.3): "한 주 실행"을 누르면 스케줄이 흐르기 전에 이 화면이 먼저 뜬다.
    /// 사람마다 음식·마실 것·의약품·기호품을 고르고(종류별 주 1회), 확인하면 실제로 주고 실행으로 넘어간다.
    /// 고른 것은 확인 전까지 아무것도 쓰지 않는다 (취소하면 그대로).
    /// </summary>
    internal sealed class GiveSheetView
    {
        private static readonly GiveKind[] BasicKinds = { GiveKind.Food, GiveKind.Water };

        private readonly GameSession _session;
        private readonly VisualElement _sheet;
        private readonly Label _stock;
        private readonly VisualElement _diet;
        private readonly ScrollView _list;
        private readonly VisualElement _buttons;
        private readonly Label _title;
        private readonly Label _hint;

        // 확인 전까지 고른 것: (사람, 종류) → 기호품 ID (기본 셋은 빈 문자열)
        private readonly Dictionary<(string Id, GiveKind Kind), string> _picked = new Dictionary<(string, GiveKind), string>();
        private Action<List<(string Id, bool Liked)>> _onRun;
        private Action _onCancel;

        public GiveSheetView(VisualElement root, GameSession session)
        {
            _session = session;
            _sheet = root.Q("give-sheet");
            _stock = root.Q<Label>("give-stock");
            _diet = root.Q("give-diet");
            _list = root.Q<ScrollView>("give-list");
            _buttons = root.Q("give-buttons");
            _title = root.Q<Label>("give-title");
            _hint = root.Q<Label>("give-hint");
            _hint.text = Loc.T("give.hint");
        }

        public bool IsOpen => _sheet != null && !_sheet.ClassListContains("hidden");

        /// <summary>계획 보드의 식량·물 꼬리표에서: 식단만 고르고 계획으로 돌아간다 (실행하지 않는다).</summary>
        public void ShowDiet()
        {
            Show(null);
        }

        /// <summary>식단·배분 화면을 열고 true (창고에 갇힌 주는 false). onRun(받은 사람들)은 확인(또는 배분 없이 실행) 뒤에 부른다.</summary>
        public bool Show(Action<List<(string Id, bool Liked)>> onRun, Action onCancel = null)
        {
            if (_sheet == null || _session.IsConfinedWeek)
            {
                return false;
            }

            _onRun = onRun;
            _onCancel = onCancel;
            _picked.Clear();
            Build();
            _sheet.RemoveFromClassList("hidden");
            return true;
        }

        public void Hide()
        {
            _sheet?.AddToClassList("hidden");
            _onCancel?.Invoke();
            _onCancel = null;
        }

        private void Build()
        {
            var state = _session.State;
            var balance = _session.Definitions.Balance;
            _stock.text = Loc.F("give.stock",
                Remaining(ResourceType.Food, GiveKind.Food), Remaining(ResourceType.Water, GiveKind.Water), Remaining(ResourceType.Medicine, GiveKind.Medicine));

            BuildDiet(state, balance);
            _list.Clear();
            _buttons.Clear();
            var dietOnly = _onRun == null;
            _list.EnableInClassList("hidden", dietOnly);
            _sheet.EnableInClassList("diet-only", dietOnly);
            _hint.EnableInClassList("hidden", dietOnly);
            _title.text = Loc.T(dietOnly ? "give.title_diet" : "give.title");
            if (dietOnly)
            {
                AddButton(Loc.T("give.cancel"), Hide, "give-cancel");
                return;
            }

            var candidates = GiveRules.GiftCandidates(state, balance);
            var recipients = GiveRules.Recipients(state, balance);
            foreach (var id in recipients)
            {
                _list.Add(Row(state, balance, id, candidates));
            }

            if (recipients.Count == 0)
            {
                var empty = new Label(Loc.T("give.no_people"));
                empty.AddToClassList("give-empty");
                _list.Add(empty);
            }

            AddButton(Loc.T("give.cancel"), Hide, "give-cancel");
            AddButton(Loc.T("give.skip"), () => Confirm(false), "give-skip");
            var confirm = AddButton(Loc.F("give.confirm", _picked.Count), () => Confirm(true), "give-confirm");
            confirm.SetEnabled(_picked.Count > 0);
        }

        private static readonly DietLevel[] DietLevels = { DietLevel.Save, DietLevel.Care, DietLevel.Well };

        /// <summary>이번 주 식단 (식량·물 따로): 한 사람 하루 1·2·3개, 모자라면 못 지킨 날마다 모두 스트레스.</summary>
        private void BuildDiet(GameState state, BalanceConfig balance)
        {
            if (_diet == null)
            {
                return;
            }

            _diet.Clear();
            var title = new Label(Loc.F("give.diet.title", UpkeepRules.Headcount(state, balance)));
            title.AddToClassList("give-diet-title");
            _diet.Add(title);
            _diet.Add(DietRow(state, balance, ResourceType.Food, state.FoodDiet));
            _diet.Add(DietRow(state, balance, ResourceType.Water, state.WaterDiet));
            if (HeatingRules.IsWinter(state.Calendar.Week))
            {
                _diet.Add(HeatingRow(state, balance));
            }

            var note = new Label(Loc.F("give.diet.note", balance.FoodSatietyPerUnit, balance.WaterHydrationPerUnit, balance.SatietyDailyDrain,
                balance.DietShortStressMin, balance.DietShortStressMax));
            note.AddToClassList("give-diet-note");
            _diet.Add(note);

            // 질병 P3: 약 아끼기 — 밤 휴식이 주인공의 병에 약을 자동으로 쓰지 않는다 (동료 몫으로 남긴다)
            var save = new Button(() =>
            {
                _session.SetSaveMedicine(!state.SaveMedicine);
                Build();
            })
            {
                text = Loc.T(state.SaveMedicine ? "give.save_medicine.on" : "give.save_medicine.off"),
                tooltip = Loc.T("give.save_medicine.tip"),
            };
            save.AddToClassList("give-choice");
            save.AddToClassList("give-save-medicine");
            save.EnableInClassList("selected", state.SaveMedicine);
            StoryArt.SetIcon(save, StoryArt.Icon("res.Medicine"), 22f);
            _diet.Add(save);
        }

        private VisualElement DietRow(GameState state, BalanceConfig balance, ResourceType resource, DietLevel current)
        {
            var row = new VisualElement();
            row.AddToClassList("give-diet-row");
            var name = new Label(Loc.T("give.diet." + resource));
            name.AddToClassList("give-diet-name");
            StoryArt.SetIcon(name, StoryArt.Icon("res." + resource), 22f);
            row.Add(name);
            foreach (var level in DietLevels)
            {
                var chosen = level;
                var button = new Button(() =>
                {
                    _session.SetDiet(resource, chosen);
                    Build();
                })
                {
                    text = Loc.F("give.diet.choice", Loc.T("diet." + level), UpkeepRules.DietUnits(level, balance)),
                    tooltip = Loc.F("give.diet.tip." + resource, UpkeepRules.DietUnits(level, balance) * (resource == ResourceType.Food ? balance.FoodSatietyPerUnit : balance.WaterHydrationPerUnit)),
                };
                button.AddToClassList("give-choice");
                button.EnableInClassList("selected", level == current);
                row.Add(button);
            }

            var need = UpkeepRules.WeeklyNeed(state, balance, resource, current);
            var have = state.Base.GetResource(resource);
            var winter = resource == ResourceType.Food && CalendarRules.GetSeason(state.Calendar.Week) == Season.Winter && balance.WinterFoodMultiplier > 1f
                         && !HeatingRules.IsWarm(state, balance);   // 따뜻하게 지내면 겨울 배율 없음
            var info = new Label(Loc.F("give.diet.need", need, have) + (winter ? " " + Loc.F("give.diet.winter", balance.WinterFoodMultiplier.ToString("0.##")) : ""));
            info.AddToClassList("give-diet-need");
            info.EnableInClassList("short", have < need);
            row.Add(info);
            return row;
        }

        private static readonly HeatingLevel[] HeatingLevels = { HeatingLevel.Cold, HeatingLevel.Chilly, HeatingLevel.Warm };

        /// <summary>겨울 난방 (식단과 같은 모양): 춥게·쌀쌀하게·따뜻하게, 주의 첫 칸에 연료를 땐다 (HeatingRules).</summary>
        private VisualElement HeatingRow(GameState state, BalanceConfig balance)
        {
            var row = new VisualElement();
            row.AddToClassList("give-diet-row");
            var name = new Label(Loc.T("give.heating"));
            name.AddToClassList("give-diet-name");
            StoryArt.SetIcon(name, StoryArt.Icon("res." + ResourceType.Fuel), 22f);
            row.Add(name);
            foreach (var level in HeatingLevels)
            {
                var chosen = level;
                var button = new Button(() =>
                {
                    _session.SetHeating(chosen);
                    Build();
                })
                {
                    text = Loc.F("give.heating.choice", Loc.T("heating." + level), HeatingRules.Fuel(level, balance)),
                    tooltip = HeatingTip(level, balance),
                };
                button.AddToClassList("give-choice");
                button.EnableInClassList("selected", level == state.Heating);
                row.Add(button);
            }

            // 연료 안내: 쓸 양 / 가진 양, 모자라면 실제로 땔 단계
            var have = state.Base.GetResource(ResourceType.Fuel);
            var need = HeatingRules.Fuel(state.Heating, balance);
            var actual = HeatingRules.Current(state, balance) ?? state.Heating;
            var text = Loc.F("give.heating.need", need, have);
            if (actual != state.Heating)
            {
                text += " " + (actual == HeatingLevel.None ? Loc.T("give.heating.none") : Loc.F("give.heating.down", Loc.T("heating." + actual)));
            }

            var info = new Label(text);
            info.AddToClassList("give-diet-need");
            info.EnableInClassList("short", have < need);
            row.Add(info);
            return row;
        }

        private static string HeatingTip(HeatingLevel level, BalanceConfig balance)
        {
            switch (level)
            {
                case HeatingLevel.Cold: return Loc.F("give.heating.tip.Cold", Pct(balance.HeatingColdStress));
                case HeatingLevel.Chilly: return Loc.F("give.heating.tip.Chilly", Pct(balance.HeatingChillyStress));
                default: return Loc.F("give.heating.tip.Warm", balance.WinterFoodMultiplier.ToString("0.##"));
            }
        }

        private static int Pct(float ratio) => (int)Math.Round(ratio * 100f, MidpointRounding.AwayFromZero);

        private VisualElement Row(GameState state, BalanceConfig balance, string id, List<string> candidates)
        {
            var row = new VisualElement();
            row.AddToClassList("give-row");
            row.Add(PeopleUi.Badge(id, 56f));

            var info = new VisualElement();
            info.AddToClassList("give-info");
            var name = new Label(PeopleUi.Name(id));
            name.AddToClassList("person-name");
            info.Add(name);
            var bond = new Label(PeopleUi.BondPhrase(state, balance, id));
            bond.AddToClassList("person-bond");
            info.Add(bond);
            var body = GiveRules.Body(state, id) ?? new BodyState();
            var ill = PeopleUi.IllnessLine(state, balance, id);
            var condition = new Label(Loc.F("give.condition", body.Stress, UiText.Signed(body.Satiety), UiText.Signed(body.Hydration))
                                      + (id != GiveRules.TeacherId && state.Npcs[id].InjuredWeeks > 0 ? "  " + Loc.F("people.injured", state.Npcs[id].InjuredWeeks) : "")
                                      + (ill.Length > 0 ? "  " + ill : ""));
            condition.AddToClassList("give-condition");
            info.Add(condition);
            row.Add(info);

            var choices = new VisualElement();
            choices.AddToClassList("give-choices");
            var basics = new VisualElement();
            basics.AddToClassList("give-basics");
            foreach (var kind in BasicKinds)
            {
                basics.Add(Choice(id, kind, ""));
            }

            // 의약품 (질병 P3): 병과 다친 데가 다 있으면 어느 쪽에 쓸지 고른다. 병에는 병값만큼
            if (CompanionIllnessRules.IsIll(state, id) && GiveRules.HasWound(state, id))
            {
                basics.Add(Choice(id, GiveKind.Medicine, GiveRules.MedicineForInjury));
                basics.Add(Choice(id, GiveKind.Medicine, GiveRules.MedicineForIllness));
            }
            else
            {
                basics.Add(Choice(id, GiveKind.Medicine, ""));
            }

            choices.Add(basics);

            // 기호품: 창고에 있는 것 중 고른다. 그 사람이 좋아하는 것을 앞에 (♥)
            var gifts = new VisualElement();
            gifts.AddToClassList("give-gifts");
            var ordered = candidates.OrderByDescending(item => GiveRules.Likes(balance, id, item)).ThenBy(item => item, StringComparer.Ordinal).ToList();
            if (ordered.Count == 0)
            {
                var none = new Label(Loc.T("give.no_gifts"));
                none.AddToClassList("people-dim");
                gifts.Add(none);
            }

            foreach (var item in ordered)
            {
                gifts.Add(Choice(id, GiveKind.Gift, item));
            }

            choices.Add(gifts);
            row.Add(choices);
            return row;
        }

        private Button Choice(string id, GiveKind kind, string itemId)
        {
            var key = (id, kind);
            var selected = _picked.TryGetValue(key, out var pickedItem) && (kind == GiveKind.Food || kind == GiveKind.Water || pickedItem == itemId);
            var blocker = selected ? null : Blocker(id, kind, itemId);
            var liked = kind == GiveKind.Gift && GiveRules.Likes(_session.Definitions.Balance, id, itemId);
            var text = kind == GiveKind.Gift
                ? (liked ? "♥ " : "") + Loc.Item(itemId) + " " + Loc.F("give.have", ItemRemaining(itemId))
                : kind == GiveKind.Medicine ? MedicineText(id, itemId)
                : Loc.T("give.kind." + kind);
            var button = new Button(() =>
            {
                if (selected)
                {
                    _picked.Remove(key);
                }
                else
                {
                    _picked[key] = itemId; // 기호품은 한 사람에 하나: 다른 것을 고르면 바뀐다
                }

                Build();
            })
            {
                text = text,
                tooltip = blocker != null ? Loc.T(blocker)
                    : kind == GiveKind.Medicine && GiveRules.MedicineTreatsIllness(_session.State, id, itemId) ? Loc.T("give.kind.Medicine.ill_desc")
                    : Loc.T("give.kind." + kind + ".desc"),
            };
            button.AddToClassList("give-choice");
            button.EnableInClassList("selected", selected);
            button.EnableInClassList("liked", liked);
            StoryArt.SetIcon(button, kind == GiveKind.Gift ? StoryArt.ItemIcon(itemId) : StoryArt.Icon(KindIcon(kind)), 22f);
            button.SetEnabled(selected || blocker == null);
            return button;
        }

        /// <summary>의약품 칸 이름: 병에 쓰면 "약 · 병 (2개)", 고르는 칸이면 "약 · 부상".</summary>
        private string MedicineText(string id, string itemId)
        {
            var state = _session.State;
            if (!GiveRules.MedicineTreatsIllness(state, id, itemId))
            {
                return itemId == GiveRules.MedicineForInjury ? Loc.T("give.kind.Medicine.injury") : Loc.T("give.kind.Medicine");
            }

            return Loc.F("give.kind.Medicine.ill", GiveRules.MedicineCost(state, _session.Definitions.Balance, id, itemId));
        }

        private static string KindIcon(GiveKind kind) => kind == GiveKind.Food ? "res.Food" : kind == GiveKind.Water ? "res.Water" : "res.Medicine";

        /// <summary>세션의 막힘 이유 + 이미 고른 몫을 뺀 재고로 다시 본다.</summary>
        private string Blocker(string id, GiveKind kind, string itemId)
        {
            var blocker = _session.GiveBlocker(id, kind, kind == GiveKind.Gift || kind == GiveKind.Medicine ? itemId : null);
            if (blocker != null)
            {
                return blocker;
            }

            switch (kind)
            {
                case GiveKind.Food: return Remaining(ResourceType.Food, kind) > 0 ? null : "give.blocked.no_food";
                case GiveKind.Water: return Remaining(ResourceType.Water, kind) > 0 ? null : "give.blocked.no_water";
                case GiveKind.Medicine:
                    // 같은 사람의 다른 약 칸(부상 ↔ 병)을 고른 몫은 바꾸면 돌아오니 되돌려 센다
                    var own = _picked.TryGetValue((id, kind), out var ownItem) ? GiveRules.MedicineCost(_session.State, _session.Definitions.Balance, id, ownItem) : 0;
                    return Remaining(ResourceType.Medicine, kind) + own >= GiveRules.MedicineCost(_session.State, _session.Definitions.Balance, id, itemId)
                        ? null : "give.blocked.no_medicine";
                default: return ItemRemaining(itemId) > 0 ? null : "give.blocked.no_item";
            }
        }

        /// <summary>창고에서 이미 고른 몫을 뺀 수 (의약품은 병값만큼).</summary>
        private int Remaining(ResourceType resource, GiveKind kind)
        {
            var state = _session.State;
            var balance = _session.Definitions.Balance;
            var used = _picked.Where(p => p.Key.Kind == kind)
                .Sum(p => kind == GiveKind.Medicine ? GiveRules.MedicineCost(state, balance, p.Key.Id, p.Value) : 1);
            return state.Base.GetResource(resource) - used;
        }

        private int ItemRemaining(string itemId) =>
            LoadoutRules.CountInStorage(_session.State, itemId) - _picked.Count(p => p.Key.Kind == GiveKind.Gift && p.Value == itemId);

        private void Confirm(bool give)
        {
            var received = new List<(string Id, bool Liked)>();
            if (give)
            {
                foreach (var pair in _picked.OrderBy(p => p.Key.Id, StringComparer.Ordinal).ThenBy(p => p.Key.Kind))
                {
                    var itemId = pair.Key.Kind == GiveKind.Gift || pair.Key.Kind == GiveKind.Medicine ? pair.Value : null;
                    if (!_session.Give(pair.Key.Id, pair.Key.Kind, itemId, out var liked))
                    {
                        continue;
                    }

                    var index = received.FindIndex(r => r.Id == pair.Key.Id);
                    if (index < 0)
                    {
                        received.Add((pair.Key.Id, liked));
                    }
                    else if (liked)
                    {
                        received[index] = (pair.Key.Id, true);
                    }
                }
            }

            var onRun = _onRun;
            _onCancel = null;
            _onRun = null;
            _sheet.AddToClassList("hidden");
            onRun?.Invoke(received);
        }

        private Button AddButton(string text, Action onClick, string css)
        {
            var button = new Button(onClick) { text = text };
            button.AddToClassList("card-button");
            button.AddToClassList(css);
            _buttons.Add(button);
            return button;
        }
    }
}
