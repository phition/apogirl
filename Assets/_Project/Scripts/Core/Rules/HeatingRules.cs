using System;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Rules
{
    /// <summary>
    /// 겨울 난방 (사용자 결정 2026-12-06). 겨울(40~52주)에는 배분 화면에서 식단처럼 난방을 고르고(<see cref="GameState.Heating"/>),
    /// 주의 첫 칸(1일 낮, 아침 식사 전)에 연료를 쓴다 — 춥게·쌀쌀하게·따뜻하게 (BalanceConfig HeatingColdFuel·ChillyFuel·WarmFuel).
    /// 연료가 모자라면 낼 수 있는 단계로 내려가고, 춥게도 못 내면 난방 없음(스트레스 NoHeatStress·그 주 독감 배율).
    /// 따뜻하게 지낸 주에는 겨울 식량 배율과 비닐하우스 겨울 감소가 없다. 춥게·쌀쌀하게(난방 없음 포함)는 그 주 행동·탐험 스트레스가 더 오른다.
    /// </summary>
    public static class HeatingRules
    {
        public static bool IsWinter(int week) => CalendarRules.GetSeason(week) == Season.Winter;

        /// <summary>그 단계의 한 주 연료 (None = 0).</summary>
        public static int Fuel(HeatingLevel level, BalanceConfig balance)
        {
            switch (level)
            {
                case HeatingLevel.Cold: return Math.Max(0, balance.HeatingColdFuel);
                case HeatingLevel.Chilly: return Math.Max(0, balance.HeatingChillyFuel);
                case HeatingLevel.Warm: return Math.Max(0, balance.HeatingWarmFuel);
                default: return 0;
            }
        }

        /// <summary>고른 단계를 연료 fuel로 낼 수 있는 만큼 내린 단계 (춥게도 못 내면 None).</summary>
        public static HeatingLevel Affordable(HeatingLevel chosen, int fuel, BalanceConfig balance)
        {
            for (var level = chosen; level > HeatingLevel.None; level--)
            {
                if (Fuel(level, balance) <= fuel)
                {
                    return level;
                }
            }

            return HeatingLevel.None;
        }

        /// <summary>
        /// 지금 주의 난방: 첫 칸에 이미 땠으면 그 단계, 아직이면(계획 중) 고른 것과 창고 연료로 내다본 단계. 겨울이 아니면 null.
        /// </summary>
        public static HeatingLevel? Current(GameState state, BalanceConfig balance)
        {
            if (state?.Base == null || !IsWinter(state.Calendar.Week))
            {
                return null;
            }

            return state.Base.HeatedWeek == state.Calendar.Week
                ? state.Base.Heated
                : Affordable(state.Heating, state.Base.GetResource(ResourceType.Fuel), balance);
        }

        /// <summary>
        /// 재고에 맞춘 난방 (봇·헤드리스 점검용): 남은 겨울 주(이번 주 포함)를 모두 그 단계로 버틸 수 있는 가장 따뜻한 단계, 없으면 춥게.
        /// 겨울이 아니면 지금 고른 값 그대로.
        /// </summary>
        public static HeatingLevel Suggest(GameState state, BalanceConfig balance)
        {
            var week = state.Calendar.Week;
            if (!IsWinter(week))
            {
                return state.Heating;
            }

            var weeksLeft = Math.Max(1, CalendarState.TotalWeeks - week + 1);
            var fuel = state.Base.GetResource(ResourceType.Fuel);
            for (var level = HeatingLevel.Warm; level > HeatingLevel.Cold; level--)
            {
                if (Fuel(level, balance) * weeksLeft <= fuel)
                {
                    return level;
                }
            }

            return HeatingLevel.Cold;
        }

        /// <summary>따뜻하게 지내는 겨울 주인가 (겨울 식량 배율·비닐하우스 겨울 감소가 없다).</summary>
        public static bool IsWarm(GameState state, BalanceConfig balance) => Current(state, balance) == HeatingLevel.Warm;

        /// <summary>그 주 행동·탐험 스트레스 보정 (StressRules.Bonus에 더한다): 춥게·난방 없음 HeatingColdStress, 쌀쌀하게 HeatingChillyStress.</summary>
        public static float StressBonus(GameState state, BalanceConfig balance)
        {
            switch (Current(state, balance))
            {
                case HeatingLevel.None:
                case HeatingLevel.Cold:
                    return Math.Max(0f, balance.HeatingColdStress);
                case HeatingLevel.Chilly:
                    return Math.Max(0f, balance.HeatingChillyStress);
                default:
                    return 0f;
            }
        }

        /// <summary>
        /// 주의 첫 칸(1일 낮, 아침 식사 전): 겨울이면 고른 난방만큼 연료를 쓴다. 땐 단계를 돌려준다 (겨울이 아니거나 이미 땠으면 null).
        /// </summary>
        public static HeatingLevel? ApplyWeekStart(GameState state, BalanceConfig balance, StateDelta delta)
        {
            var week = state.Calendar.Week;
            if (state.Base.HeatedWeek == week)
            {
                return null;
            }

            state.Base.LastNoHeat = false;
            if (!IsWinter(week))
            {
                return null;
            }

            var level = Affordable(state.Heating, state.Base.GetResource(ResourceType.Fuel), balance);
            var fuel = Fuel(level, balance);
            if (fuel > 0)
            {
                EffectApplier.ChangeResource(state, ResourceType.Fuel, -fuel, delta);
            }

            if (level == HeatingLevel.None)
            {
                EffectApplier.ChangeVital(state, VitalType.Stress, balance.NoHeatStress, balance, delta);
                state.Base.LastNoHeat = true;   // 그 주 독감 배율 (IllnessRules)
            }

            state.Base.Heated = level;
            state.Base.HeatedWeek = week;
            return level;
        }
    }
}
