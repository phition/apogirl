using System;
using System.Collections.Generic;

namespace ApoGirl.Core.Definitions
{
    /// <summary>
    /// 상태 변화 묶음. 행동 결과, 이벤트 선택지(M3), 탐험 결과 반영에 공통으로 쓴다.
    /// </summary>
    [Serializable]
    public sealed class GameEffect
    {
        /// <summary>얕은 사본 (숫자만 바꿔 쓸 때, 목록은 원본과 같이 쓴다).</summary>
        public GameEffect Clone() => (GameEffect)MemberwiseClone();

        public List<StatAmount> Stats = new List<StatAmount>();
        public List<VitalAmount> Vitals = new List<VitalAmount>();
        public List<ResourceAmount> Resources = new List<ResourceAmount>();
        public List<HiddenAmount> Hidden = new List<HiddenAmount>();

        /// <summary>수면 부채 변화량 (+ 증가 / − 상환).</summary>
        public int SleepDebt;

        /// <summary>양심의 무게 변화량.</summary>
        public int Conscience;

        public List<string> SetFlags = new List<string>();
        public List<string> ClearFlags = new List<string>();
        public List<string> AddClues = new List<string>();
        public List<TagAmount> EndingTags = new List<TagAmount>();

        /// <summary>NPC 관계 변화 (NPC_TEACHER는 윤 선생님 호감).</summary>
        public List<NpcChange> Npcs = new List<NpcChange>();

        /// <summary>창고에 넣을 아이템.</summary>
        public List<ItemGrant> Items = new List<ItemGrant>();

        // ── M4 ──
        public int Defense;
        public int Threat;
        public List<FacilityChange> Facilities = new List<FacilityChange>();
        public List<string> AddTraits = new List<string>();
        public List<ProficiencySet> Proficiencies = new List<ProficiencySet>();

        /// <summary>선생님 이동 단계를 최소 이 값으로 (0 = 변화 없음, 1 = 목발 …).</summary>
        public int TeacherMobility;

        public bool RestorePower;

        /// <summary>부상 중이면 의약품을 써서 치유한다 (응급처치 수업 성공 등, 의약품이 없으면 그대로).</summary>
        public bool TreatInjury;

        /// <summary>
        /// 앓는 병을 의약품으로 고친다 (치료 행동 ACT_TREAT_ILLNESS): "Cure" 낫게 / "CureCheap" 낫게 하고 의학 숙련이 높으면 약 1 덜 /
        /// "Ease" 약은 쓰고 한 단계만 내린다. 빈 칸이면 안 함. 약이 모자라면 그대로 (IllnessRules.Treat).
        /// </summary>
        public string TreatIllness = "";

        /// <summary>
        /// 장면이 병을 확정한다 (질병 P4, EVT_A3_FLU): 주인공이 이 병에 걸린다 — 다른 병을 앓고 있었으면 그것은 내려놓고, 면역도 보지 않는다.
        /// StartIllnessSevere면 심함으로, IllnessCompanions만큼 합류 동료(앓지 않는 사람, 호감 높은 차례)도 같이. 빈 칸이면 안 함.
        /// </summary>
        public string StartIllness = "";
        public bool StartIllnessSevere;
        public int IllnessCompanions;

        /// <summary>약을 나눠 먹는다: 주인공부터, 그다음 먼저 앓은 동료부터 약이 닿는 데까지 병을 고친다 (IllnessRules.TreatAll).</summary>
        public bool TreatIllnessAll;

        /// <summary>앓는 동료를 모두 따로 쉬게 한다 (격리, CompanionIllnessRules.SetIsolated).</summary>
        public bool IsolateIll;

        /// <summary>앓는 사람 모두(주인공·동료·선생님)의 남은 날을 이만큼 줄인다 (간호, 0 = 안 함). IllnessRules.Shorten.</summary>
        public int IllnessDaysShorten;

        /// <summary>요리를 만든다 (0 = 안 함, 1 = 숙련에 맞는 요리, 2 = 한 단계 위). CookingRules.</summary>
        public int CookDish;

        /// <summary>정수: 모아 둔 빗물(RawWater)을 최대 이만큼 식수로 바꾼다 (비율 PurifyRate, 나머지는 버려진다).</summary>
        public int PurifyWater;
        public float PurifyRate = 1f;

        /// <summary>0보다 크면 이 세기의 밤 습격을 즉시 판정한다 (이벤트 효과 전용).</summary>
        public int RaidStrength;

        // ── M6 ──

        /// <summary>선생님 재감염 발병 (문서 7.2). 한 번 켜지면 되돌릴 수 없다.</summary>
        public bool TeacherReinfect;

        /// <summary>선생님 감염 진행도 변화 (돌봄 −, 악화 +). 재감염 전에는 무시.</summary>
        public int TeacherInfection;

        /// <summary>폭행 트라우마 회복을 앞당기는 주 수 (선생님과의 대화·마음 돌보기).</summary>
        public int TraumaCare;

        /// <summary>함정 설치 개수 (상한 MaxTraps).</summary>
        public int Traps;

        /// <summary>낮 침입 대응 (Fight / Hide / Yield). 거점이 IntrusionRules로 판정한다.</summary>
        public string IntrusionResponse = "";

        // ── 2~4막 보강 ──

        /// <summary>세력 평판 변화·알게 됨.</summary>
        public List<FactionChange> Factions = new List<FactionChange>();

        /// <summary>다른 효과를 이 효과에 더한다 (목록은 이어 붙이고, 수치는 더하고, 단계·세기는 큰 쪽).</summary>
        public GameEffect MergeFrom(GameEffect other)
        {
            if (other == null)
            {
                return this;
            }

            Stats.AddRange(other.Stats);
            Vitals.AddRange(other.Vitals);
            Resources.AddRange(other.Resources);
            Hidden.AddRange(other.Hidden);
            SleepDebt += other.SleepDebt;
            Conscience += other.Conscience;
            SetFlags.AddRange(other.SetFlags);
            ClearFlags.AddRange(other.ClearFlags);
            AddClues.AddRange(other.AddClues);
            EndingTags.AddRange(other.EndingTags);
            Npcs.AddRange(other.Npcs);
            Items.AddRange(other.Items);
            Defense += other.Defense;
            Threat += other.Threat;
            Facilities.AddRange(other.Facilities);
            AddTraits.AddRange(other.AddTraits);
            Proficiencies.AddRange(other.Proficiencies);
            TeacherMobility = Math.Max(TeacherMobility, other.TeacherMobility);
            RestorePower |= other.RestorePower;
            RaidStrength = Math.Max(RaidStrength, other.RaidStrength);
            TeacherReinfect |= other.TeacherReinfect;
            TeacherInfection += other.TeacherInfection;
            TraumaCare += other.TraumaCare;
            Traps += other.Traps;
            Factions.AddRange(other.Factions);
            if (!string.IsNullOrEmpty(other.IntrusionResponse)) IntrusionResponse = other.IntrusionResponse;
            if (!string.IsNullOrEmpty(other.TreatIllness)) TreatIllness = other.TreatIllness;
            if (!string.IsNullOrEmpty(other.StartIllness)) StartIllness = other.StartIllness;
            StartIllnessSevere |= other.StartIllnessSevere;
            IllnessCompanions = Math.Max(IllnessCompanions, other.IllnessCompanions);
            TreatIllnessAll |= other.TreatIllnessAll;
            IsolateIll |= other.IsolateIll;
            IllnessDaysShorten += other.IllnessDaysShorten;
            return this;
        }
    }
}
