using System.Collections.Generic;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Rules
{
    /// <summary>여럿이 나오는 그림에 누가 서는가.</summary>
    public enum SceneCast
    {
        /// <summary>그때 거점에 있는 사람 (선생님 + 합류한 동료, 외출·격리 중이면 뺀다).</summary>
        Base,

        /// <summary>구조의 날 옥상에 모인 사람 (정원 때문에 남는 사람도 배웅하러 나와 있다).</summary>
        Gathered,

        /// <summary>헬기에 탄 사람.</summary>
        Boarding,
    }

    /// <summary>
    /// 인원에 맞춰 사람을 얹는 그림(Resources/Art/crew_scenes.json)의 출연자. 주인공은 늘 그려져 있어 목록에 넣지 않는다.
    /// ID는 BoardingRules의 것(FRIEND·NPC_*·JUN).
    /// </summary>
    public static class SceneCastRules
    {
        /// <param name="teacherAbsentFlags">하나라도 켜져 있으면 선생님이 그 자리에 없다 (방송실 문 너머·누워 계심 — 장면마다 다르다). Base에서만 본다.</param>
        public static List<string> Of(GameState state, SceneCast cast, IEnumerable<string> teacherAbsentFlags = null)
        {
            if (cast != SceneCast.Base)
            {
                var rescued = cast == SceneCast.Boarding ? BoardingRules.Boarding(state) : BoardingRules.Candidates(state);
                rescued.Remove(BoardingRules.Player);
                return rescued;
            }

            var list = new List<string>();
            if (!AnyFlag(state, teacherAbsentFlags))
            {
                list.Add(BoardingRules.Teacher);
            }

            foreach (var id in BoardingRules.CompanionIds)
            {
                if (state.Npcs.TryGetValue(id, out var npc) && npc.Status == NpcStatus.Joined && !npc.Away && !npc.Isolated)
                {
                    list.Add(id);
                }
            }

            return list;
        }

        private static bool AnyFlag(GameState state, IEnumerable<string> flags)
        {
            if (flags != null)
            {
                foreach (var flag in flags)
                {
                    if (state.Flags.Contains(flag))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
