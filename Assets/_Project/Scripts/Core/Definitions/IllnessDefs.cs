using System;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Definitions
{
    /// <summary>
    /// 병 하나 (Docs/PROPOSAL_ILLNESS.md 3·4·5절). 표는 BalanceConfig.Illnesses.
    /// 하루 확률 = min(MaxChance, 기본(계절 + 피로) × 날씨 × 재해 × (1 + DirtWeight × 더러움) × 기타 배율 × 난이도).
    /// 배율 칸이 1이면 효과 없음, 문턱 칸이 0이면 쓰지 않는다.
    /// </summary>
    [Serializable]
    public sealed class IllnessDef
    {
        public string Id = "";

        /// <summary>
        /// 옮음 (질병 P3, 6.2절): 거점에서 이 병을 앓는 사람(외출·격리 제외) 한 명마다 모두의 이 병 하루 확률에 더한다. 0이면 옮지 않는다.
        /// 간호 역할이 차 있으면 BalanceConfig.IllNurseSpreadMultiplier만큼.
        /// </summary>
        public float SpreadPerPerson;

        /// <summary>재감염된 윤 선생님이 이 병을 앓는 채로 주를 넘기면 병세(물림 감염 진행)에 더하는 값 (6.3절).</summary>
        public int TeacherInfectionWeekly;

        // ── 걸리는 확률 ──

        /// <summary>철마다 하루 기본 확률 (먼저 맞는 구간 하나). 어느 구간에도 들지 않으면 OffSeasonBase.</summary>
        public IllnessSeasonDef[] Seasons = Array.Empty<IllnessSeasonDef>();
        public float OffSeasonBase;

        /// <summary>피로로 생기는 기본 확률 (FatigueFrom 이상일 때 FatigueBase + (피로 − FatigueFrom) × FatiguePerPoint). FatigueFrom 0이면 쓰지 않는다.</summary>
        public int FatigueFrom;
        public float FatigueBase;
        public float FatiguePerPoint;

        /// <summary>이번 주 날씨 배율 (맑음은 1).</summary>
        public float RainMultiplier = 1f;
        public float HeatMultiplier = 1f;
        public float ColdMultiplier = 1f;

        /// <summary>계절 재해 기간 배율 (DisasterDef.Id).</summary>
        public IllnessDisasterDef[] Disasters = Array.Empty<IllnessDisasterDef>();

        /// <summary>더러움(1 − 청결/100)에 곱하는 무게: × (1 + DirtWeight × 더러움).</summary>
        public float DirtWeight;

        /// <summary>하루 확률 상한.</summary>
        public float MaxChance = 0.2f;

        /// <summary>피로가 이 이상이면 배율 (0 = 안 씀).</summary>
        public int HighFatigueAt;
        public float HighFatigueMultiplier = 1f;

        /// <summary>수면 부채가 이 단계 이상이면 배율 (0 = 안 씀).</summary>
        public int SleepDebtStage;
        public float SleepDebtMultiplier = 1f;

        /// <summary>지난밤에 쉬었으면, 지난 칸이 탐험이었으면.</summary>
        public float RestedMultiplier = 1f;
        public float ExpeditionMultiplier = 1f;

        /// <summary>지난 주간 정산에 식량이 상했으면, 겨울 난방 연료가 모자랐으면.</summary>
        public float SpoiledMultiplier = 1f;
        public float NoHeatMultiplier = 1f;

        /// <summary>이 전기 기기(BalanceConfig.Appliances)가 켜져 있으면 배율 (냉장고).</summary>
        public string ApplianceId = "";
        public float ApplianceMultiplier = 1f;

        /// <summary>이 숙련 단계마다 확률을 이 비율만큼 줄인다 (요리).</summary>
        public ProficiencyType ReduceProficiency;
        public float ReducePerLevel;

        /// <summary>식단 '잘 먹는다'면 배율 (먹는 양이 많다).</summary>
        public float WellDietMultiplier = 1f;

        // ── 진행 ──

        /// <summary>가벼움이 저절로 낫기까지의 날. 지난밤에 쉬었으면 하루(RestExtraDays) 더 줄어든다.</summary>
        public int Days = 3;
        public int RestExtraDays = 1;

        /// <summary>가벼움 → 심함 하루 확률 (무리한 날 × IllnessRules 무리 배율, 더러움 무게도 곱한다), 심해지면 늘어나는 날.</summary>
        public float WorsenChance;
        public float StrainedWorsenMultiplier = 2f;
        public int SevereExtraDays = 2;

        /// <summary>약값 (가벼움·심함). 0이면 쉬기만 해도 (밤 휴식) 낫는다.</summary>
        public int MedicineMild = 1;
        public int MedicineSevere = 2;

        /// <summary>나은 뒤 다시 걸리지 않는 주 (0 = 면역 없음).</summary>
        public int ImmuneWeeks;

        // ── 앓는 동안 ──

        /// <summary>행동 판정 확률에서 빼는 값.</summary>
        public float CheckPenaltyMild;
        public float CheckPenaltySevere;

        /// <summary>탐험 최대 스태미너 감소 비율 (P4 탐험에서 쓴다).</summary>
        public float StaminaPenaltyMild;
        public float StaminaPenaltySevere;

        /// <summary>아침 식사로 차는 포만·수분 배율 (주인공만, 식중독 0.5).</summary>
        public float MealFactor = 1f;

        /// <summary>앓는 아침마다 수분 변화 (식중독 −10).</summary>
        public int DailyHydration;

        /// <summary>피로가 드는 행동마다 더 드는 피로.</summary>
        public int ExtraFatigue;

        /// <summary>휴식의 피로 회복 배율 (몸살 0.5).</summary>
        public float FatigueRecoveryFactor = 1f;

        /// <summary>심함인 아침마다 잃는 체력 (IllnessHpFloor 밑으로는 깎지 않는다).</summary>
        public int SevereDailyHp;

        // ── 탐험 중 (질병 P4, 4.2절) ──

        /// <summary>탐험 스태미너 회복 배율 (몸살 0.7).</summary>
        public float StaminaRegenFactor = 1f;

        /// <summary>기침 (독감): 평균 간격(초, 0 = 없음)과 소음 반경. 심함이면 간격 × BalanceConfig.IllSevereSymptomIntervalFactor.</summary>
        public float CoughInterval;
        public float CoughNoise;

        /// <summary>배를 움켜쥐고 멈춤 (식중독): 평균 간격(초, 0 = 없음)과 멈추는 시간.</summary>
        public float CrampInterval;
        public float CrampSeconds = 1f;

        // ── 민간요법 (질병 P4, 5.3절 — 약 없이 기간만 줄인다) ──

        /// <summary>끓임 정수대가 있으면 앓는 동안 한 번 끓인 소금물로 줄이는 날 (식중독, 0 = 듣지 않음).</summary>
        public int SaltWaterDays;

        /// <summary>앓는 동안 요리 수업에서 죽을 쑤면 줄이는 날 (식중독·독감, 0 = 듣지 않음).</summary>
        public int PorridgeDays;

        /// <summary>이불·난로(연료)를 땐 주의 심해질 확률 배율 (독감·몸살 0.5, 1 = 듣지 않음).</summary>
        public float WarmWorsenMultiplier = 1f;

        // ── 장면 (질병 P4, 7절) ──

        /// <summary>이 병에 처음 걸린 날 켜는 깃발 (장면 EVT_WX_COLD_ILLNESS가 읽고 지운다). 비면 없음.</summary>
        public string FirstOnsetFlag = "";

        /// <summary>그 주 소금에 절인 식량을 먹으면(BalanceConfig.IllSaltedFlag) 확률 배율 (식중독 2).</summary>
        public float SaltedMultiplier = 1f;
    }

    /// <summary>철 구간 하나 (주차, 양 끝 포함)의 하루 기본 확률.</summary>
    [Serializable]
    public sealed class IllnessSeasonDef
    {
        public int FromWeek;
        public int ToWeek;
        public float Base;
    }

    /// <summary>계절 재해 기간 배율.</summary>
    [Serializable]
    public sealed class IllnessDisasterDef
    {
        public string DisasterId = "";
        public float Multiplier = 1f;
    }
}
