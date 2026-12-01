using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Rules
{
    /// <summary>
    /// 출석부의 이름 하나 (기획 PROPOSAL_NARRATIVE_FILL 7절, 그릇 원칙: 대화창 없이 결과 카드 한 줄).
    /// 1막 출석부 장면에서 이름을 함께 읽은 판(선택 기록 <see cref="BalanceConfig.RollNameNeedChoice"/>)에서,
    /// 2막 이후 정해 둔 지역에서 무사히 돌아오면 한 번 가방 밑바닥에서 1학년 4반 17번의 이름표가 나온다.
    /// 물건은 생기지 않는다(이야기 물건). 깃발 <see cref="BalanceConfig.RollNameFlag"/>과 인간성 +만 남는다.
    /// 4막 출석 장면이 이 깃발을 읽는다.
    /// </summary>
    public static class RollNameRules
    {
        /// <summary>이번 귀환에서 이름표가 나왔으면 true (깃발·인간성 반영).</summary>
        public static bool OnExpedition(GameState state, BalanceConfig balance, string locationId, ExpeditionResult result, StateDelta delta)
        {
            if (state == null || balance == null || result == null || result.Status != ExtractStatus.Extracted)
            {
                return false;
            }

            if (state.Calendar.Week < balance.RollNameWeekMin
                || string.IsNullOrEmpty(balance.RollNameFlag) || state.Flags.Contains(balance.RollNameFlag)
                || !string.IsNullOrEmpty(balance.RollNameNeedChoice) && !state.Events.ChoiceLog.Contains(balance.RollNameNeedChoice)
                || balance.RollNameLocations == null || !balance.RollNameLocations.Contains(locationId ?? ""))
            {
                return false;
            }

            if (state.Flags.Add(balance.RollNameFlag))
            {
                delta?.FlagsSet.Add(balance.RollNameFlag);
            }

            if (balance.RollNameHumanity != 0)
            {
                EffectApplier.ChangeHidden(state, HiddenType.Humanity, balance.RollNameHumanity, balance, delta ?? new StateDelta());
            }

            return true;
        }
    }
}
