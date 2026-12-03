using System.Collections.Generic;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Effects
{
    /// <summary>실제로 적용된 변화량 기록 (범위 제한 후 값). 결과 연출·주간 요약 카드용.</summary>
    public sealed class StateDelta
    {
        public readonly Dictionary<StatType, int> Stats = new Dictionary<StatType, int>();
        public readonly Dictionary<VitalType, int> Vitals = new Dictionary<VitalType, int>();
        public readonly Dictionary<ResourceType, int> Resources = new Dictionary<ResourceType, int>();
        public readonly Dictionary<HiddenType, int> Hidden = new Dictionary<HiddenType, int>();
        public readonly List<ProficiencyType> ProficiencyLevelUps = new List<ProficiencyType>();
        public readonly List<string> FlagsSet = new List<string>();
        public readonly List<string> FlagsCleared = new List<string>();
        public readonly List<string> CluesAdded = new List<string>();
        public readonly Dictionary<string, int> NpcAffinity = new Dictionary<string, int>();

        /// <summary>"NPC_ID:Status" 형식.</summary>
        public readonly List<string> NpcStatusChanges = new List<string>();
        public readonly List<ItemStack> ItemsGained = new List<ItemStack>();

        // ── M4 ──
        public readonly List<string> FacilitiesOpened = new List<string>();
        public readonly List<ItemStack> ItemsLost = new List<ItemStack>();

        /// <summary>이번에 만들어 먹은 요리 (DishDef.Id).</summary>
        public readonly List<string> DishesCooked = new List<string>();

        /// <summary>세력 평판 변화 (세력 ID → 양), 새로 알게 된 세력, 단계가 바뀐 세력 ("ID:Tier").</summary>
        public readonly Dictionary<string, int> FactionStanding = new Dictionary<string, int>();
        public readonly List<string> FactionsRevealed = new List<string>();
        public readonly List<string> FactionTierChanges = new List<string>();
        public int Defense;
        public int Threat;
        public bool PowerRestored;
        public int SleepDebt;
        public int Conscience;

        /// <summary>약(또는 쉬기)으로 고치거나 내린 병 ID, 약이 모자라 못 고쳤을 때 모자란 수 (IllnessRules.Treat).</summary>
        public string IllnessTreated = "";
        public int IllnessMedicineShort;

        /// <summary>이번에 쓴 민간요법 (질병 P4: SALT_WATER·PORRIDGE·WARM) — 결과 한 줄.</summary>
        public readonly List<string> IllnessRemedies = new List<string>();

        public void AddStat(StatType type, int amount) => Add(Stats, type, amount);

        public void AddVital(VitalType type, int amount) => Add(Vitals, type, amount);

        public void AddResource(ResourceType type, int amount) => Add(Resources, type, amount);

        public void AddHidden(HiddenType type, int amount) => Add(Hidden, type, amount);

        public void AddNpcAffinity(string npcId, int amount) => Add(NpcAffinity, npcId, amount);

        public void AddFactionStanding(string factionId, int amount) => Add(FactionStanding, factionId, amount);

        public int StatChange(StatType type) => Stats.TryGetValue(type, out var v) ? v : 0;

        public int VitalChange(VitalType type) => Vitals.TryGetValue(type, out var v) ? v : 0;

        public int ResourceChange(ResourceType type) => Resources.TryGetValue(type, out var v) ? v : 0;

        /// <summary>다른 기록을 이 기록에 더한다 (주간 합계용).</summary>
        public void Merge(StateDelta other)
        {
            foreach (var pair in other.Stats) AddStat(pair.Key, pair.Value);
            foreach (var pair in other.Vitals) AddVital(pair.Key, pair.Value);
            foreach (var pair in other.Resources) AddResource(pair.Key, pair.Value);
            foreach (var pair in other.Hidden) AddHidden(pair.Key, pair.Value);
            ProficiencyLevelUps.AddRange(other.ProficiencyLevelUps);
            FlagsSet.AddRange(other.FlagsSet);
            FlagsCleared.AddRange(other.FlagsCleared);
            CluesAdded.AddRange(other.CluesAdded);
            foreach (var pair in other.NpcAffinity) AddNpcAffinity(pair.Key, pair.Value);
            NpcStatusChanges.AddRange(other.NpcStatusChanges);
            ItemsGained.AddRange(other.ItemsGained);
            FacilitiesOpened.AddRange(other.FacilitiesOpened);
            ItemsLost.AddRange(other.ItemsLost);
            DishesCooked.AddRange(other.DishesCooked);
            foreach (var pair in other.FactionStanding) AddFactionStanding(pair.Key, pair.Value);
            FactionsRevealed.AddRange(other.FactionsRevealed);
            FactionTierChanges.AddRange(other.FactionTierChanges);
            Defense += other.Defense;
            Threat += other.Threat;
            PowerRestored |= other.PowerRestored;
            SleepDebt += other.SleepDebt;
            Conscience += other.Conscience;
            if (!string.IsNullOrEmpty(other.IllnessTreated)) IllnessTreated = other.IllnessTreated;
            IllnessMedicineShort = System.Math.Max(IllnessMedicineShort, other.IllnessMedicineShort);
            IllnessRemedies.AddRange(other.IllnessRemedies);
        }

        private static void Add<TKey>(Dictionary<TKey, int> map, TKey key, int amount)
        {
            if (amount == 0)
            {
                return;
            }

            map.TryGetValue(key, out var current);
            map[key] = current + amount;
        }
    }
}
