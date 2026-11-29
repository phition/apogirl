using System;
using System.Collections.Generic;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Rules
{
    /// <summary>
    /// 정보 (사용자 결정 2026-11-29): 탐험에서 그 지역의 서류(발주서·순찰 일지·교과서 …)를 들고 오면 정보가 한 통에 쌓인다.
    /// 출정 준비에서 정보를 미리 걸면(한 번에 IntelSpendMax개까지), 그 탐험에서 들고 온 자원이 더 많이 쓸모 있게 바뀐다 —
    /// 자원 종류별 합계 × (1 + 쓴 개수 × IntelYieldPerPoint), 반올림. 정보 자신과 IntelBoostResources에 없는 자원은 그대로.
    /// 상자 속 물건은 건드리지 않는다 (뒤진 상자 기록과 어긋나지 않게). 쓰러져 빈손으로 와도 쓴 정보는 돌아오지 않는다.
    /// </summary>
    public static class IntelRules
    {
        /// <summary>지금 가진 정보.</summary>
        public static int Held(GameState state) => state.Base.GetResource(ResourceType.Intel);

        /// <summary>이번 출정에 걸 수 있는 가장 많은 개수 (상한과 가진 양 가운데 작은 쪽).</summary>
        public static int MaxSpend(GameState state, BalanceConfig balance) => Math.Max(0, Math.Min(balance.IntelSpendMax, Held(state)));

        /// <summary>걸겠다는 개수를 걸 수 있는 범위로 맞춘다.</summary>
        public static int Clamp(GameState state, BalanceConfig balance, int wanted) => Math.Max(0, Math.Min(wanted, MaxSpend(state, balance)));

        /// <summary>쓴 개수에 따른 변환 배율.</summary>
        public static float Multiplier(int spent, BalanceConfig balance) => 1f + Math.Max(0, spent) * Math.Max(0f, balance.IntelYieldPerPoint);

        /// <summary>정보로 더 챙길 수 있는 자원인가.</summary>
        public static bool Boosts(ResourceType resource, BalanceConfig balance)
        {
            if (resource == ResourceType.Intel || balance.IntelBoostResources == null)
            {
                return false;
            }

            return Array.IndexOf(balance.IntelBoostResources, resource) >= 0;
        }

        /// <summary>한 자원의 합계에 배율을 곱한 양 (반올림). 덧붙는 양은 Boosted − amount.</summary>
        public static int Boosted(ResourceType resource, int amount, int spent, BalanceConfig balance)
        {
            if (amount <= 0 || spent <= 0 || !Boosts(resource, balance))
            {
                return amount;
            }

            return (int)Math.Round(amount * Multiplier(spent, balance), MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 귀환(또는 쓰러짐) 처리의 첫머리: 걸어 둔 정보를 낸다. 실제로 낸 개수를 돌려준다
        /// (그사이 정보가 줄었으면 가진 만큼만). 이번 탐험에서 새로 주운 정보는 이 뒤에 더해지므로 쓰이지 않는다.
        /// </summary>
        public static int Pay(GameState state, BalanceConfig balance, int wanted, StateDelta delta)
        {
            var spent = Clamp(state, balance, wanted);
            if (spent > 0)
            {
                EffectApplier.ChangeResource(state, ResourceType.Intel, -spent, delta);
            }

            return spent;
        }

        /// <summary>물건이 정보가 되는가 (지역별 서류).</summary>
        public static bool YieldsIntel(ItemDef item)
        {
            if (item?.ResourceYield == null)
            {
                return false;
            }

            foreach (var amount in item.ResourceYield)
            {
                if (amount.Resource == ResourceType.Intel && amount.Amount > 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
