using System.Collections.Generic;
using System.Linq;
using System.Text;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;

namespace ApoGirl.Presentation.Text
{
    /// <summary>화면 표시용 문자열 조합.</summary>
    public static class UiText
    {
        public static string Stat(StatType type) => Loc.T("stat." + type);

        public static string Resource(ResourceType type) => Loc.T("res." + type);

        public static string Vital(VitalType type) => Loc.T("vital." + type);

        public static string Proficiency(ProficiencyType type) => Loc.T("prof." + type);

        public static string Season(Season season) => Loc.T("season." + season);

        public static string Phase(DayPhase phase) => Loc.T("phase." + phase);

        public static string Result(CheckResult result) => Loc.T("result." + result);

        public static string Signed(int value) => value > 0 ? "+" + value : value.ToString();

        /// <summary>도구가 하는 일: "손전등 · 쇠지렛대" (빛이 더 멀리 닿으면 "멀리 비춤"을 붙인다).</summary>
        /// <summary>장비의 남은 내구·전력 문구 ("내구 7/12" 또는 "전력 40%"). 내구가 없는 장비는 "".</summary>
        public static string Durability(ItemDef item, int left)
        {
            if (item == null || item.MaxDurability <= 0)
            {
                return "";
            }

            return item.UsesPower
                ? Loc.F("equip.power", (int)System.Math.Round(System.Math.Max(0, left) * 100.0 / item.MaxDurability))
                : Loc.F("equip.durability", System.Math.Max(0, left), item.MaxDurability);
        }

        public static string ToolKinds(ItemDef item)
        {
            if (item == null)
            {
                return "";
            }

            var kinds = new List<string>();
            if (item.Tool != ToolKind.None) kinds.Add(Loc.T("tool." + item.Tool));
            if (item.ExtraTools != null)
            {
                kinds.AddRange(item.ExtraTools.Where(k => k != ToolKind.None && k != item.Tool).Select(k => Loc.T("tool." + k)));
            }

            if (item.Does(ToolKind.Flashlight) && item.LightRange > 1.01f)
            {
                kinds.Add(Loc.T("tool.far_light"));
            }

            return kinds.Count == 0 ? Loc.T("tool.None") : string.Join(" · ", kinds);
        }

        /// <summary>칸 이름: "목요일 낮" (보드 머리줄과 같은 요일).</summary>
        public static string SlotLabel(int slotIndex, BalanceConfig balance)
        {
            return Loc.F("warn.slot", Loc.T("weekday." + CalendarRules.Weekday(CalendarRules.DayOf(slotIndex), balance)), Phase(CalendarRules.PhaseOf(slotIndex)));
        }

        public static string Warning(PlanWarning warning, BalanceConfig balance)
        {
            var key = "warn." + warning.Type;
            if (warning.Type == PlanWarningType.HighIntensityWeek && warning.ManyExpeditions)
            {
                key += ".many";
            }

            if (warning.SlotIndex < 0)
            {
                return Loc.T(key);
            }

            return warning.Type == PlanWarningType.NotEnoughResources
                ? Loc.F(key, SlotLabel(warning.SlotIndex, balance), Screens.PlanText.Short(warning.Supply))
                : Loc.F(key, SlotLabel(warning.SlotIndex, balance));
        }

        /// <summary>변화량을 줄 단위 문자열로. 변화가 없으면 빈 목록.</summary>
        public static List<string> DeltaLines(StateDelta delta)
        {
            var lines = new List<string>();
            AppendGroup(lines, delta.Stats, Stat);
            AppendGroup(lines, delta.Resources, Resource);
            AppendGroup(lines, delta.Vitals, Vital);
            if (delta.SleepDebt != 0)
            {
                lines.Add(Loc.F("result.sleep_debt", Signed(delta.SleepDebt)));
            }

            if (delta.Conscience != 0)
            {
                lines.Add(Loc.F("result.conscience", Signed(delta.Conscience)));
            }

            foreach (var level in delta.ProficiencyLevelUps)
            {
                lines.Add(Loc.F("result.levelup", Proficiency(level)));
            }

            // M3: 관계·아이템 (숨김 수치는 보여주지 않는다, 문서 5.3)
            // 호감은 수치 대신 느낌으로 (기획 D.1): 가까워졌다 / 서먹해졌다
            var closer = delta.NpcAffinity.Where(p => p.Value > 0).Select(p => Loc.T("npc." + p.Key)).ToList();
            var colder = delta.NpcAffinity.Where(p => p.Value < 0).Select(p => Loc.T("npc." + p.Key)).ToList();
            if (closer.Count > 0) lines.Add(Loc.F("result.affinity_up", string.Join(", ", closer)));
            if (colder.Count > 0) lines.Add(Loc.F("result.affinity_down", string.Join(", ", colder)));
            foreach (var change in delta.NpcStatusChanges)
            {
                var parts = change.Split(':');
                if (parts.Length == 2)
                {
                    lines.Add(Loc.F("result.npc_status", Loc.T("npc." + parts[0]), Loc.T("npc.status." + parts[1])));
                }
            }

            if (delta.Defense != 0) lines.Add(Loc.F("result.defense", Signed(delta.Defense)));
            if (delta.Threat != 0) lines.Add(Loc.F("result.threat", Signed(delta.Threat)));
            foreach (var facility in delta.FacilitiesOpened)
            {
                lines.Add(Loc.F("result.facility_opened", Loc.T("facility." + facility)));
            }

            if (delta.PowerRestored) lines.Add(Loc.T("result.power_restored"));
            foreach (var dish in delta.DishesCooked) lines.Add(Loc.F("result.dish", Loc.T("dish." + dish)));
            foreach (var faction in delta.FactionsRevealed) lines.Add(Loc.F("result.faction_known", Loc.T("faction." + faction + ".name")));
            AppendGroup(lines, delta.FactionStanding, id => Loc.F("result.faction", Loc.T("faction." + id + ".name")));
            foreach (var flag in delta.FlagsCleared)
            {
                // 지워진 플래그 중 알려 줄 것 (예: 부상 치유)
                var text = Loc.Lookup(Loc.UiTable, "flag_cleared." + flag);
                if (!string.IsNullOrEmpty(text)) lines.Add(text);
            }
            if (delta.ItemsLost.Count > 0)
            {
                lines.Add(Loc.F("result.items_lost", string.Join("  ", delta.ItemsLost.Select(i => Loc.Item(i.ItemId) + " ×" + i.Count))));
            }

            if (delta.ItemsGained.Count > 0)
            {
                lines.Add(Loc.F("result.items", string.Join("  ", delta.ItemsGained.Select(i => Loc.Item(i.ItemId) + " ×" + i.Count))));
            }

            return lines;
        }

        private static void AppendGroup<TKey>(List<string> lines, Dictionary<TKey, int> values, System.Func<TKey, string> name)
        {
            var builder = new StringBuilder();
            foreach (var pair in values)
            {
                if (pair.Value == 0)
                {
                    continue;
                }

                if (builder.Length > 0)
                {
                    builder.Append("  ");
                }

                builder.Append(name(pair.Key)).Append(' ').Append(Signed(pair.Value));
            }

            if (builder.Length > 0)
            {
                lines.Add(builder.ToString());
            }
        }
    }
}
