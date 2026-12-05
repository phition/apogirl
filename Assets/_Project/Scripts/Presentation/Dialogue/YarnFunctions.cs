using System;
using System.Collections.Generic;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Events;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using ApoGirl.Core.Text;
using ApoGirl.Presentation.App;
using ApoGirl.Presentation.Text;
using Yarn.Unity;

namespace ApoGirl.Presentation.Dialogue
{
    /// <summary>
    /// Yarn 스크립트에서 쓰는 함수. [YarnFunction]은 Yarn 프로젝트가 컴파일할 때 함수 선언(타입)으로 쓰이고,
    /// 실행은 <see cref="EventDialoguePlayer"/>가 <see cref="Invoke"/>로 직접 호출한다.
    /// 예: <c>{josa(name(), "이/가")} 고개를 끄덕였다.</c>
    /// </summary>
    public static class YarnFunctions
    {
        private static readonly Dictionary<string, Func<IConvertible[], IConvertible>> Table =
            new Dictionary<string, Func<IConvertible[], IConvertible>>
            {
                ["name"] = _ => Name(),
                ["given"] = _ => Given(),
                ["friend"] = _ => Friend(),
                ["josa"] = p => Josa(Str(p, 0), Str(p, 1)),
                ["flag"] = p => Flag(Str(p, 0)),
                ["stat"] = p => (float)Stat(Str(p, 0)),
                ["resource"] = p => (float)Resource(Str(p, 0)),
                ["affinity"] = p => (float)Affinity(Str(p, 0)),
                ["week"] = _ => (float)Week(),
                ["seen"] = p => (float)Seen(Str(p, 0)),
                ["joined"] = p => Joined(Str(p, 0)),
                ["faction"] = p => (float)Faction(Str(p, 0)),
                ["faction_known"] = p => FactionKnown(Str(p, 0)),
                ["hidden"] = p => (float)Hidden(Str(p, 0)),
                ["succeeded"] = _ => Succeeded(),
                ["great_success"] = _ => GreatSuccess(),
                ["trait"] = p => Trait(Str(p, 0)),
                ["profile"] = p => Profile_(Str(p, 0)),
                ["hope_held"] = _ => HopeHeld(),
                ["exam_score"] = _ => (float)ExamScore(),
                ["illness"] = _ => Illness(),
                ["ill"] = p => Ill(Str(p, 0)),
                ["ill_cost"] = _ => (float)IllCost(),
                ["powered"] = p => Powered(Str(p, 0)),
                ["clue"] = p => Clue(Str(p, 0)),
            };

        private static GameState State => GameApp.Session?.State;

        /// <summary>프롤로그 중에는 아직 게임 상태가 없어서, 입력 중인 프로필·친구를 대신 쓴다.</summary>
        public static ProfileState PreviewProfile { get; set; }
        public static FriendState PreviewFriend { get; set; }

        private static ProfileState Profile => PreviewProfile ?? State?.Player.Profile;
        private static FriendState FriendInfo => PreviewFriend ?? State?.Friend;

        public static bool Has(string name) => Table.ContainsKey(name ?? "");

        public static IConvertible Invoke(string name, IConvertible[] parameters)
        {
            if (!Table.TryGetValue(name ?? "", out var function))
            {
                throw new InvalidOperationException("알 수 없는 Yarn 함수: " + name);
            }

            return function(parameters ?? Array.Empty<IConvertible>());
        }

        /// <summary>주인공 이름 (기본 한서진, D23).</summary>
        [YarnFunction("name")]
        public static string Name() => string.IsNullOrEmpty(Profile?.Name) ? "한서진" : Profile.Name;

        /// <summary>부르는 이름: 별명 → 없으면 성을 뺀 이름 (세 글자 이름일 때). 예: 한서진 → 서진.</summary>
        [YarnFunction("given")]
        public static string Given()
        {
            var profile = Profile;
            if (profile != null && !string.IsNullOrEmpty(profile.Nickname)) return profile.Nickname;
            var name = Name();
            return name.Length == 3 ? name.Substring(1) : name;
        }

        /// <summary>친구 호칭 (D19: 연락처 이름 → 없으면 기본 이름).</summary>
        [YarnFunction("friend")]
        public static string Friend()
        {
            var friend = FriendInfo;
            if (friend != null && !string.IsNullOrEmpty(friend.CallName)) return friend.CallName;
            if (friend != null && !string.IsNullOrEmpty(friend.ContactName)) return friend.ContactName;
            return Loc.T("npc.friend_default");
        }

        /// <summary>단어 + 조사. pair 예: "이/가", "은/는", "을/를", "과/와", "아/야", "으로/로".</summary>
        [YarnFunction("josa")]
        public static string Josa(string word, string pair) => KoreanJosa.Attach(word, pair);

        [YarnFunction("flag")]
        public static bool Flag(string id) => State != null && State.Flags.Contains(id);

        /// <summary>능력치 값 (StatType 이름).</summary>
        [YarnFunction("stat")]
        public static int Stat(string key) => State == null ? 0 : ConditionEvaluator.ValueOf(State, ValueKind.Stat, key);

        [YarnFunction("resource")]
        public static int Resource(string key) => State == null ? 0 : ConditionEvaluator.ValueOf(State, ValueKind.Resource, key);

        /// <summary>NPC 호감 (NPC_TEACHER = 윤 선생님).</summary>
        [YarnFunction("affinity")]
        public static int Affinity(string npcId) => State == null ? 0 : ConditionEvaluator.ValueOf(State, ValueKind.NpcAffinity, npcId);

        /// <summary>숨김 수치 (Hope, Isolation, SelfAwareness, TraumaRecovery, Humanity). 평가·후일담 분기용.</summary>
        [YarnFunction("hidden")]
        public static int Hidden(string key) => State == null ? 0 : ConditionEvaluator.ValueOf(State, ValueKind.Hidden, key);

        [YarnFunction("week")]
        public static int Week() => State?.Calendar.Week ?? 1;

        /// <summary>이 이벤트를 몇 번째 보는가 (지금 보는 것 포함). 반복되는 무작위 이벤트의 문장 변형에 쓴다.</summary>
        [YarnFunction("seen")]
        public static int Seen(string eventId) =>
            State != null && State.Events.Records.TryGetValue(eventId, out var record) ? record.Count : 0;

        /// <summary>이 NPC가 거점에 합류해 있는지 (소풍·수학여행에 같이 가는 동료 대사).</summary>
        [YarnFunction("joined")]
        public static bool Joined(string npcId) =>
            State != null && State.Npcs.TryGetValue(npcId ?? "", out var npc) && npc.Status == NpcStatus.Joined;

        /// <summary>세력 평판 (−100~+100). 단계 경계는 −60/−20/30/60 (FactionRules).</summary>
        [YarnFunction("faction")]
        public static int Faction(string factionId) =>
            State != null && State.Factions.TryGetValue(factionId ?? "", out var faction) ? faction.Standing : 0;

        /// <summary>이 세력을 알게 됐는지.</summary>
        [YarnFunction("faction_known")]
        public static bool FactionKnown(string factionId) =>
            State != null && State.Factions.TryGetValue(factionId ?? "", out var faction) && faction.Known;

        /// <summary>방금 고른 선택지의 판정이 실패가 아니었는지.</summary>
        [YarnFunction("succeeded")]
        public static bool Succeeded() => EventDialoguePlayer.LastChoiceResult == null || EventDialoguePlayer.LastChoiceResult.Result != CheckResult.Failure;

        [YarnFunction("great_success")]
        public static bool GreatSuccess() => EventDialoguePlayer.LastChoiceResult?.Result == CheckResult.GreatSuccess;

        /// <summary>주인공에게 이 특성이 있는지 (성격 PT_*, 동아리 TRAIT_*). 프롤로그의 메아리.</summary>
        [YarnFunction("trait")]
        public static bool Trait(string traitId) => State != null && State.Player.Traits.Contains(traitId ?? "");

        /// <summary>프롤로그 프로필 칸: "grade"(TOP·MIDDLE·LOW·UNKNOWN), "subject"(KOREAN…NONE), "club"(TRACK…HOME), "blood", "personality".</summary>
        [YarnFunction("profile")]
        public static string Profile_(string field)
        {
            var profile = Profile;
            if (profile == null)
            {
                return "";
            }

            switch ((field ?? "").ToLowerInvariant())
            {
                case "grade": return profile.GradeBandId ?? "";
                case "subject": return profile.FavoriteSubjectId ?? "";
                case "club": return profile.ClubId ?? "";
                case "blood": return profile.BloodType.ToString();
                case "personality": return profile.PersonalityType ?? "";
                default: return "";
            }
        }

        /// <summary>방금 고른 설득이 희망 덕에 통했는지 (위기 이탈, 프롤로그의 메아리 G).</summary>
        [YarnFunction("hope_held")]
        public static bool HopeHeld() => !string.IsNullOrEmpty(EventDialoguePlayer.LastChoiceResult?.HopeHeldNpcId);

        /// <summary>방금 본 수능날 모의고사 점수 (0~100). 시험 화면을 거치지 않았으면 -1 (자동 진행 등).</summary>
        [YarnFunction("exam_score")]
        public static float ExamScore() => Screens.MockExamView.LastScore;

        /// <summary>주인공이 앓는 병 ID (FOOD_POISON·FLU·ACHE), 앓지 않으면 "". 질병 P4 — 장면 대사가 병에 따라 갈린다.</summary>
        [YarnFunction("illness")]
        public static string Illness() => State != null && IllnessRules.IsIll(State) ? State.Player.Illness.Id : "";

        /// <summary>이 동료·선생님이 앓고 있는지.</summary>
        [YarnFunction("ill")]
        public static bool Ill(string npcId) => State != null && CompanionIllnessRules.IsIll(State, npcId ?? "");

        /// <summary>주인공의 병을 지금 약으로 고치는 값 (박 선생님 특기 반영, 몸살 가벼움은 0). 앓지 않으면 0.</summary>
        [YarnFunction("ill_cost")]
        public static int IllCost()
        {
            var balance = GameApp.Session?.Definitions?.Balance;
            return State != null && balance != null ? IllnessRules.MedicineCost(State, balance) : 0;
        }

        /// <summary>이 전기 기기가 지금 켜져 있는지 (예: powered("CONSOLE") — 방송 콘솔이 꺼진 밤에는 듣기만 한다).</summary>
        [YarnFunction("powered")]
        public static bool Powered(string applianceId)
        {
            var balance = GameApp.Session?.Definitions?.Balance;
            return State != null && balance != null && PowerRules.IsPowered(State, balance, applianceId ?? "");
        }

        /// <summary>이 단서를 가지고 있는지 (깃발이 아니라 단서 ID — 예: clue("TRUTH_SCIENCE_NOTE")).</summary>
        [YarnFunction("clue")]
        public static bool Clue(string clueId) => State != null && State.Clues.Contains(clueId ?? "");

        private static string Str(IConvertible[] parameters, int index)
        {
            // Yarn은 인자를 Yarn.Value(IConvertible)로 넘긴다: ToString()은 "[Value: …]"라서 IFormatProvider 버전을 쓴다
            return parameters.Length > index && parameters[index] != null
                ? parameters[index].ToString(System.Globalization.CultureInfo.InvariantCulture)
                : "";
        }
    }
}
