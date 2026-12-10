using ApoGirl.Core.Expedition;
using ApoGirl.Core.Simulation;

namespace ApoGirl.Core.Rules
{
    /// <summary>하루 보고에서 칸마다 찍는 도장의 갈래.</summary>
    public enum StampKind
    {
        /// <summary>도장을 찍지 않는다 (제작 착수·제작 중처럼 아직 결과가 없는 칸 — 글로 둔다).</summary>
        None,
        Success,

        /// <summary>대성공.</summary>
        Great,
        Fail,

        /// <summary>탐험에서 다쳐서 돌아왔다.</summary>
        Injured,
    }

    /// <summary>
    /// 하루 보고 도장 (사용자 결정 2026-12-09): 성공·실패를 글 대신 도장으로 보여 준다.
    /// 탐험은 규칙이 다르다 — 다치지 않고 돌아왔을 때만 성공, 다쳐서 돌아왔으면 부상,
    /// 좀비에게 쓰러졌거나 생존자에게 붙잡혔으면 실패. 헤드리스(자동) 탐험도 같은 결과 계약을 읽으므로 같은 규칙이다.
    /// </summary>
    public static class StampRules
    {
        /// <summary>그 칸에 찍을 도장.</summary>
        public static StampKind For(SlotOutcome outcome)
        {
            if (outcome == null || string.IsNullOrEmpty(outcome.ActionId))
            {
                return StampKind.None;
            }

            if (outcome.Expedition != null)
            {
                return ForExpedition(outcome.Expedition, outcome.WoundInfection > 0, outcome.Bite != null);
            }

            if (outcome.Craft != null && outcome.Craft.Step != CraftStep.None)
            {
                return ForCraft(outcome.Craft.Step);
            }

            return ForCheck(outcome.Result);
        }

        /// <summary>
        /// 탐험 칸. 실패가 부상보다 먼저다 (쓰러지면 늘 크게 다친다).
        /// </summary>
        /// <param name="newlyInjured">이 칸에서 새로 부상 상태가 되었다 (SlotOutcome.WoundInfection &gt; 0).</param>
        /// <param name="bitten">이 탐험에서 물렸다 (SlotOutcome.Bite).</param>
        public static StampKind ForExpedition(ExpeditionResult result, bool newlyInjured, bool bitten)
        {
            if (result == null)
            {
                return StampKind.None;
            }

            // 좀비에게 쓰러졌다 · 생존자에게 붙잡혔다 (으름장으로 쫓겨난 것도 '걸린' 것이다)
            if (result.Status == ExtractStatus.Down || result.Hostile != HostileOutcome.None)
            {
                return StampKind.Fail;
            }

            if (newlyInjured || bitten || result.Injuries != InjuryFlags.None)
            {
                return StampKind.Injured;
            }

            // 늦게 돌아온 것(Stranded)도 다치지 않았으면 무사 귀환으로 친다
            return StampKind.Success;
        }

        /// <summary>판정이 있는 보통 칸.</summary>
        public static StampKind ForCheck(CheckResult result)
        {
            switch (result)
            {
                case CheckResult.GreatSuccess:
                    return StampKind.Great;
                case CheckResult.Failure:
                    return StampKind.Fail;
                default:
                    return StampKind.Success;
            }
        }

        /// <summary>제작 칸: 끝난 칸만 도장을 찍는다 (착수·제작 중은 아직 결과가 없다).</summary>
        public static StampKind ForCraft(CraftStep step)
        {
            switch (step)
            {
                case CraftStep.Done:
                case CraftStep.Maintained:
                    return StampKind.Success;
                case CraftStep.Fine:
                    return StampKind.Great;
                case CraftStep.Failed:
                case CraftStep.NoMaterials:
                    return StampKind.Fail;
                default:
                    return StampKind.None;
            }
        }
    }
}
