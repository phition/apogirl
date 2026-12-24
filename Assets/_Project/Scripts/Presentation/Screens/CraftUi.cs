using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Rules;
using ApoGirl.Presentation.Text;
using ApoGirl.Systems.Session;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>제작 문구 (Docs/CRAFTING_PROPOSAL.md 2.2절): 카드의 재료·칸 줄, 다음 단계, 결과 한 줄, 결산 일기.</summary>
    internal static class CraftUi
    {
        /// <summary>설계도 한 줄: 재료(자원·앞 단계 물건) · 칸 수 · 지금 못 하는 까닭 (카드 목록은 PlanText.CardCost).</summary>
        public static string CardLine(ActionDef action, ActionPreview preview, GameSession session)
        {
            var parts = new List<string>();
            var materials = preview.Costs.Where(c => c.Amount > 0).Select(c => UiText.Resource(c.Resource) + " " + c.Amount)
                .Concat(action.Craft.ItemCosts.Select(c => Loc.Item(c.ItemId) + " " + c.Count))
                .ToList();
            if (materials.Count > 0)
            {
                parts.Add(string.Join(" · ", materials));
            }

            if (action.Craft.Work >= 2)
            {
                parts.Add(Loc.T("craft.work." + action.Craft.Work));
            }

            var block = Block(action, preview, session);
            if (block.Length > 0)
            {
                parts.Add(block);
            }

            return string.Join("  ·  ", parts);
        }

        /// <summary>지금 못 만드는 까닭 (자원 부족은 재료 줄이 말한다, 없으면 "").</summary>
        public static string Block(ActionDef action, ActionPreview preview, GameSession session)
        {
            switch (preview.CraftBlock)
            {
                case CraftBlock.Items:
                    var missing = action.Craft.ItemCosts.FirstOrDefault(c => LoadoutRules.CountInStorage(session.State, c.ItemId) < c.Count);
                    return missing == null ? "" : Loc.F("craft.block.Items", Loc.Josa(Loc.Item(missing.ItemId), "이/가"));
                case CraftBlock.MaxOwned:
                    return Loc.F("craft.block.MaxOwned", LoadoutRules.CountInStorage(session.State, action.Craft.Product));
                case CraftBlock.NothingToMaintain:
                    return Loc.T("craft.block.NothingToMaintain");
                default:
                    return "";
            }
        }

        /// <summary>카드 아래 흐리게: 아직 열리지 않은 다음 단계 (없거나 이미 열렸으면 null).</summary>
        public static string NextLine(ActionDef action, GameSession session)
        {
            var next = action.Craft.Next;
            if (string.IsNullOrEmpty(next) || !session.Definitions.TryGetAction(next, out var nextAction) || session.IsUnlocked(nextAction))
            {
                return null;
            }

            return Loc.F("craft.next", Loc.Action(next));
        }

        /// <summary>
        /// 계획 칸 설명의 "효과:" 한 줄 (사용자 요청 2026-12-02): 만든 물건의 성능(가방 칸·타격·피해 감소·내구·빛·허수아비)이나
        /// 설비가 하는 일(정수·식량·습격 세기·작업대·전력)을 정의와 BalanceConfig에서 읽어 쓴다. 제작이 아니거나 말할 것이 없으면 null.
        /// </summary>
        public static string EffectLine(ActionDef action, GameSession session)
        {
            if (action?.Craft == null || action.Craft.Work <= 0)
            {
                return null;
            }

            var db = session.Definitions;
            var balance = db.Balance;
            var parts = new List<string>();
            var craft = action.Craft;
            if (craft.MaintainWeapon)
            {
                parts.Add(Loc.F("craft.effect.maintain", Pct(balance.WeaponMaintainRestore)));
            }

            if (!string.IsNullOrEmpty(craft.Product) && db.TryGetItem(craft.Product, out var item))
            {
                var stats = ItemEffect(item);
                if (craft.Count > 1)
                {
                    stats = Loc.F("craft.effect.count", craft.Count) + (stats.Length > 0 ? " · " + stats : "");
                }

                if (stats.Length > 0)
                {
                    parts.Add(stats);
                }
            }

            foreach (var flag in craft.SetFlags ?? new List<string>())
            {
                var text = FlagEffect(flag, balance);
                if (!string.IsNullOrEmpty(text))
                {
                    parts.Add(text);
                }

                // 전기 기기 (자동 정수기·스프링클러): 켜 두는 데 드는 전력
                var appliance = balance.Appliances?.FirstOrDefault(a => a.Flag == flag);
                if (appliance != null)
                {
                    parts.Add(Loc.F("craft.effect.power", appliance.Power));
                }
            }

            return parts.Count == 0 ? null : Loc.F("craft.effect", string.Join(" · ", parts));
        }

        private static string ItemEffect(ItemDef item)
        {
            var parts = new List<string>();
            switch (item.Slot)
            {
                case EquipSlot.Backpack:
                    parts.Add(Loc.F("craft.effect.bag", item.GridWidth, item.GridHeight));
                    break;
                case EquipSlot.Weapon:
                    parts.Add(Loc.F("craft.effect.weapon", item.WeaponPower, item.MaxDurability));
                    break;
                case EquipSlot.Armor:
                    parts.Add(Loc.F("craft.effect.armor", Pct(item.DamageReduction), item.MaxDurability));
                    break;
                case EquipSlot.Tool:
                    parts.Add(UiText.ToolKinds(item));
                    if (item.Wears)
                    {
                        parts.Add(Loc.F("craft.effect.wear", item.MaxDurability));
                    }

                    break;
            }

            if (item.IsDecoy)
            {
                parts.Add(Loc.F("craft.effect.decoy", Math.Round(item.Decoy.Seconds), Math.Round(item.Decoy.Radius)));
                if (item.Decoy.Delay > 0f)
                {
                    parts.Add(Loc.F("craft.effect.decoy_delay", Math.Round(item.Decoy.Delay)));
                }
            }

            if (item.MoveSpeedMultiplier < 0.995f)
            {
                parts.Add(Loc.F("craft.effect.slow", Pct(1f - item.MoveSpeedMultiplier)));
            }

            if (item.NoiseMultiplier > 1.005f)
            {
                parts.Add(Loc.F("craft.effect.noisy", Pct(item.NoiseMultiplier - 1f)));
            }

            return string.Join(" · ", parts.Where(p => !string.IsNullOrEmpty(p)));
        }

        /// <summary>설비 깃발이 하는 일. 문구 craft.effect.{깃발}, 수치는 BalanceConfig. 모르는 깃발이면 문구만 (없으면 null).</summary>
        internal static string FlagEffect(string flag, BalanceConfig b)
        {
            var key = "craft.effect." + flag;
            switch (flag)
            {
                case "WORKBENCH_2":
                    return Loc.F(key, Pct(b.WorkshopCheckBonus));
                case "SAND_FILTER":
                    return Loc.F(key, b.SandFilterWeeklyRaw, Pct(b.SandFilterRate), Pct(b.SandFilterFailRate));
                case "BOIL_STATION":
                    return Loc.F(key, b.BoilStationPurify, b.BoilStationFuel, Pct(b.BoilStationCheckBonus));
                case "AUTO_PURIFIER":
                    return Loc.F(key, b.AutoPurifyDaily, Pct(b.AutoPurifyRate));
                case "ROOF_GARDEN":
                    return Loc.F(key, b.RoofGardenFood);
                case "GREENHOUSE":
                    return Loc.F(key, b.GreenhouseFood, Pct(b.GreenhouseWinterRatio));
                case "SPRINKLER":
                    return Loc.F(key, b.SprinklerRawWaterDaily, b.SprinklerYieldMultiplier.ToString("0.#"));
                case "SCARECROW_UP":
                    return Loc.F(key, b.ScarecrowRaidRelief, b.ScarecrowDurability);
                case "SCARECROW_BELL":
                    return Loc.F(key, b.ScarecrowBellRaidRelief, b.ScarecrowBellDurability, Pct(1f - b.ScarecrowBellBreachFoodScale));
                default:
                    return Loc.Lookup(Loc.UiTable, key);
            }
        }

        private static int Pct(float ratio) => (int)Math.Round(ratio * 100f);

        /// <summary>계획 칸의 제작 레시피: 착수 칸이면 그 행동, "제작 중" 칸이면 앞쪽 착수 칸의 행동. 아니면 null.</summary>
        public static ActionDef RecipeAt(GameSession session, int slot)
        {
            var slots = session.State.Plan.Slots;
            for (var i = slot; i >= 0 && i < slots.Count; i--)
            {
                var id = slots[i].ActionId;
                if (string.IsNullOrEmpty(id) || !session.Definitions.TryGetAction(id, out var action))
                {
                    return null;
                }

                if (action.IsCraft)
                {
                    return action;
                }

                if (!slots[i].CraftLocked)
                {
                    return null;
                }
            }

            return null;
        }

        /// <summary>만든 것의 이름: 물건이면 아이템, 손질이면 그 무기, 설비면 행동 짧은 이름.</summary>
        private static string Thing(CraftOutcome craft)
        {
            if (!string.IsNullOrEmpty(craft.ProductId)) return Loc.Item(craft.ProductId);
            if (!string.IsNullOrEmpty(craft.WeaponId)) return Loc.Item(craft.WeaponId);
            return Loc.Action(craft.RecipeId, "short");
        }

        /// <summary>실행 중 결과 한 줄에 붙일 말 (없으면 빈 문자열).</summary>
        public static string TickerLine(CraftOutcome craft)
        {
            if (craft == null || craft.Step == CraftStep.None)
            {
                return "";
            }

            return Special(craft, "result.craft.done.") ?? Loc.F("result.craft." + craft.Step, Thing(craft), craft.Remaining);
        }

        /// <summary>레시피 전용 완성 문구 (예: 작업대를 놓았다). 완성·잘 만듦에만, 없으면 null.</summary>
        private static string Special(CraftOutcome craft, string prefix)
        {
            if (craft.Step != CraftStep.Done && craft.Step != CraftStep.Fine)
            {
                return null;
            }

            return Loc.Lookup(Loc.UiTable, prefix + craft.RecipeId);
        }

        /// <summary>결산 일기 한 줄: 완성·잘 만듦·실패만 (착수·제작 중은 남기지 않는다). 없으면 null.</summary>
        public static string SettleLine(CraftOutcome craft)
        {
            if (craft == null)
            {
                return null;
            }

            var special = Special(craft, "settle.craft_done.");
            if (special != null)
            {
                return special;
            }

            switch (craft.Step)
            {
                case CraftStep.Done:
                case CraftStep.Maintained:
                    return Loc.F("settle.craft_done", Loc.Josa(Thing(craft), "을/를"));
                case CraftStep.Fine:
                    return Loc.F("settle.craft_fine", Loc.Josa(Thing(craft), "을/를"));
                case CraftStep.Failed:
                    return Loc.F("settle.craft_failed", Thing(craft));
                default:
                    return null;
            }
        }
    }
}
