using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;

namespace ApoGirl.Presentation.Text
{
    /// <summary>
    /// 병의 화면 글 (Docs/PROPOSAL_ILLNESS.md 7절, P2): 결과 한 줄·하루 보고·결산 문단·미니 상태·계획 예보.
    /// 병에는 '감염'이라는 말을 쓰지 않는다 (물림·상처 감염과 헷갈린다).
    /// </summary>
    public static class IllnessText
    {
        public static string Name(string id) => Loc.T("illness." + id);

        /// <summary>단계 이름 ("Mild"·"Severe").</summary>
        public static string Stage(string stage) => Loc.T("illness.stage." + stage);

        /// <summary>한 아침의 병 소식 (낮 칸 결과에만 있다).</summary>
        public static List<string> MorningLines(IllnessMorning morning)
        {
            var lines = new List<string>();
            if (morning == null)
            {
                return lines;
            }

            if (!string.IsNullOrEmpty(morning.Avoided)) lines.Add(Loc.T("illness.avoided." + morning.Avoided));
            if (!string.IsNullOrEmpty(morning.Omen)) lines.Add(Loc.T("illness.omen." + morning.Omen));
            if (!string.IsNullOrEmpty(morning.Onset)) lines.Add(Loc.T("illness.onset." + morning.Onset));
            if (morning.Worsened && !string.IsNullOrEmpty(morning.Ongoing)) lines.Add(Loc.T("illness.worse." + morning.Ongoing));
            if (morning.Eased && !string.IsNullOrEmpty(morning.Ongoing)) lines.Add(Loc.F("illness.eased", Name(morning.Ongoing)));
            if (!string.IsNullOrEmpty(morning.Recovered)) lines.Add(Loc.T("illness.recovered." + morning.Recovered));
            return lines;
        }

        /// <summary>약으로 고치거나 내린 병, 약이 모자라 못 고친 병 (밤 휴식·치료 행동). state는 그 칸 뒤의 상태.</summary>
        public static List<string> TreatLines(StateDelta delta, GameState state)
        {
            var lines = new List<string>();
            if (delta == null)
            {
                return lines;
            }

            if (!string.IsNullOrEmpty(delta.IllnessTreated))
            {
                var still = state?.Player?.Illness != null && state.Player.Illness.Id == delta.IllnessTreated;
                lines.Add(still ? Loc.F("illness.eased_medicine", Name(delta.IllnessTreated)) : Loc.T("illness.treated." + delta.IllnessTreated));
            }
            else if (delta.IllnessMedicineShort > 0 && IllnessRules.IsIll(state))
            {
                lines.Add(Loc.F("illness.medicine_short", Name(state.Player.Illness.Id), delta.IllnessMedicineShort));
            }

            return lines;
        }

        /// <summary>한 칸의 병 줄 전부 (아침 소식 + 약).</summary>
        public static List<string> SlotLines(SlotOutcome outcome, GameState state)
        {
            var lines = MorningLines(outcome?.Illness);
            lines.AddRange(TreatLines(outcome?.Delta, state));
            return lines;
        }

        /// <summary>미니 상태판·생활기록부의 한 줄: 앓는 병(단계·며칠째) 또는 조짐. 없으면 "". severe는 붉게, 아니면 주의 색.</summary>
        public static string Flag(GameState state, out bool severe)
        {
            severe = false;
            var illness = state?.Player?.Illness;
            if (IllnessRules.IsIll(state))
            {
                severe = illness.Stage == IllnessStage.Severe;
                return Loc.F("illness.flag", Name(illness.Id), Stage(illness.Stage.ToString()), illness.DaysIll + 1);
            }

            return string.IsNullOrEmpty(illness?.Pending) ? "" : Loc.T("illness.omen_flag." + illness.Pending);
        }

        /// <summary>
        /// 계획 예보 한 줄 (위험 3단계, 확률 숫자는 쓰지 않는다). 선생님을 만났으면 선생님 말로. 괜찮으면 "".
        /// </summary>
        public static string Forecast(GameState state, BalanceConfig balance, bool teacher, out bool danger)
        {
            danger = false;
            var risk = IllnessRules.Risk(state, balance);
            if (risk.Ill || risk.Omen)
            {
                // 앓는 중·조짐은 미니 상태판과 거점 상황판이 알린다
                return "";
            }

            if (risk.Level == IllnessRiskLevel.Low || string.IsNullOrEmpty(risk.IllnessId))
            {
                return "";
            }

            danger = risk.Level == IllnessRiskLevel.Danger;
            var level = risk.Level.ToString().ToLowerInvariant();
            return teacher
                ? Loc.T("illness.forecast." + level + "." + risk.IllnessId)
                : Loc.F("illness.forecast_plain", Loc.T("illness.risk." + level), Name(risk.IllnessId));
        }

        /// <summary>주간 결산 '몸과 마음' 문단: 이번 주 앓은 날 (병마다 한 줄).</summary>
        public static List<string> WeekLines(WeekSummary summary)
        {
            var days = new Dictionary<string, int>();
            foreach (var slot in summary?.Slots ?? Enumerable.Empty<SlotOutcome>())
            {
                var morning = slot.Illness;
                if (morning == null)
                {
                    continue;
                }

                // 그날 아침에 걸렸거나, 앓는 채로 하루를 났다 (그 아침에 나았으면 세지 않는다)
                var id = !string.IsNullOrEmpty(morning.Onset) ? morning.Onset
                    : !string.IsNullOrEmpty(morning.Ongoing) && string.IsNullOrEmpty(morning.Recovered) ? morning.Ongoing
                    : "";
                if (id.Length > 0)
                {
                    days.TryGetValue(id, out var count);
                    days[id] = count + 1;
                }
            }

            return days.Select(p => Loc.F("illness.week." + p.Key, p.Value)).ToList();
        }
    }
}
