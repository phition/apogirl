using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Systems.Content;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 정보 (사용자 결정 2026-11-29): 지역별 서류를 들고 오면 한 통에 쌓이고, 출정 준비에서 미리 걸면
    /// 그 탐험에서 들고 온 자원의 변환 비율이 오른다 (1개당 +10%, 한 번에 3개까지, 쓰러져도 돌려받지 않는다).
    /// </summary>
    public sealed class IntelTests
    {
        private const string Sheet = "ITEM_INTEL_T";

        private static InMemoryDefinitionDatabase Db(System.Action<BalanceConfig> tweak = null, bool sheetInLoot = true)
        {
            var balance = new BalanceConfig();
            tweak?.Invoke(balance);
            var items = TestContent.CreateItems().Concat(new[]
            {
                new ItemDef { Id = Sheet, Width = 2, ResourceYield = { new ResourceAmount(ResourceType.Intel, 1) } },
            });
            var table = TestContent.CreateLootTable();
            if (sheetInLoot)
            {
                table.Entries.Add(new LootEntry(Sheet, 1));
            }

            return new InMemoryDefinitionDatabase(balance, TestContent.CreateActions(), new[] { TestContent.CreateModel() }, items, new[] { table },
                new[] { TestContent.CreateLocation() });
        }

        private static GameState StateWithIntel(InMemoryDefinitionDatabase db, int intel)
        {
            var state = TestContent.NewGame(db, 11);
            EffectApplier.ChangeResource(state, ResourceType.Intel, intel - state.Base.GetResource(ResourceType.Intel), new StateDelta());
            return state;
        }

        /// <summary>출정 준비를 거치는 진행: 요청이 나온 뒤 정보를 걸고, 결과를 넣는다.</summary>
        private static SlotOutcome Run(InMemoryDefinitionDatabase db, GameState state, int wager, ExpeditionResult result)
        {
            var runner = new WeekRunner(state, db, new SeededRandom(state.Rng), new StubExpeditionRunner()) { DeferExpeditions = true };
            state.Plan.Slots[0].ActionId = TestContent.DayExpedition;
            runner.PrepareWeek();
            var waiting = runner.ExecuteNextSlot();
            Assert.IsTrue(waiting.AwaitingExpedition);
            waiting.ExpeditionRequest.IntelSpent = wager;
            return runner.CompleteExpedition(result);
        }

        [Test]
        public void Rules_MultiplierClampAndRounding()
        {
            var balance = new BalanceConfig();
            Assert.AreEqual(3, balance.IntelSpendMax);
            Assert.AreEqual(1f, IntelRules.Multiplier(0, balance), 1e-6f);
            Assert.AreEqual(1.3f, IntelRules.Multiplier(3, balance), 1e-6f, "1개당 +10%");

            Assert.AreEqual(13, IntelRules.Boosted(ResourceType.Food, 10, 3, balance));
            Assert.AreEqual(6, IntelRules.Boosted(ResourceType.Materials, 5, 1, balance), "5 × 1.1 = 5.5 → 반올림 6");
            Assert.AreEqual(4, IntelRules.Boosted(ResourceType.Water, 4, 1, balance), "4 × 1.1 = 4.4 → 4 (작은 양은 한 개로는 안 는다)");
            Assert.AreEqual(5, IntelRules.Boosted(ResourceType.Intel, 5, 3, balance), "정보로 정보를 불리지 않는다");
            Assert.AreEqual(5, IntelRules.Boosted(ResourceType.Power, 5, 3, balance), "목록에 없는 자원은 그대로");
            Assert.AreEqual(5, IntelRules.Boosted(ResourceType.Food, 5, 0, balance));
            foreach (var resource in new[] { ResourceType.Food, ResourceType.Water, ResourceType.RawWater, ResourceType.Medicine, ResourceType.Materials, ResourceType.Fuel, ResourceType.Battery })
            {
                Assert.IsTrue(IntelRules.Boosts(resource, balance), resource.ToString());
            }

            var db = Db();
            var state = StateWithIntel(db, 2);
            Assert.AreEqual(2, IntelRules.MaxSpend(state, db.Balance), "가진 만큼까지");
            Assert.AreEqual(2, IntelRules.Clamp(state, db.Balance, 9));
            Assert.AreEqual(0, IntelRules.Clamp(state, db.Balance, -1));
            Assert.AreEqual(3, IntelRules.MaxSpend(StateWithIntel(db, 8), db.Balance), "한 번에 3개까지");
        }

        [Test]
        public void Wager_IsPaidOnReturn_AndRaisesWhatWasCarriedBack()
        {
            var db = Db();
            var state = StateWithIntel(db, 5);
            var materials = state.Base.GetResource(ResourceType.Materials);
            var outcome = Run(db, state, 2, new ExpeditionResult
            {
                Status = ExtractStatus.Extracted,
                ResourceLoot = { new ResourceAmount(ResourceType.Materials, 10), new ResourceAmount(ResourceType.Intel, 1) },
            });

            Assert.AreEqual(2, outcome.IntelSpent);
            Assert.AreEqual(5 - 2 + 1, state.Base.GetResource(ResourceType.Intel), "건 2개를 내고, 이번에 주운 1개는 그대로 더해진다");
            Assert.AreEqual(materials + 12, state.Base.GetResource(ResourceType.Materials), "자재 10 × 1.2 = 12");
            Assert.AreEqual(2, outcome.IntelBonus[ResourceType.Materials], "덕분에 더 챙긴 양");
            Assert.IsFalse(outcome.IntelBonus.ContainsKey(ResourceType.Intel));
        }

        [Test]
        public void NoWager_ChangesNothing_AndTooBigAWagerPaysOnlyWhatIsHeld()
        {
            var db = Db();
            var plain = StateWithIntel(db, 5);
            var before = plain.Base.GetResource(ResourceType.Materials);
            var none = Run(db, plain, 0, new ExpeditionResult { Status = ExtractStatus.Extracted, ResourceLoot = { new ResourceAmount(ResourceType.Materials, 10) } });
            Assert.AreEqual(0, none.IntelSpent);
            Assert.AreEqual(5, plain.Base.GetResource(ResourceType.Intel));
            Assert.AreEqual(before + 10, plain.Base.GetResource(ResourceType.Materials));
            Assert.AreEqual(0, none.IntelBonus.Count);

            var poor = StateWithIntel(db, 1);
            var greedy = Run(db, poor, 3, new ExpeditionResult { Status = ExtractStatus.Extracted, ResourceLoot = { new ResourceAmount(ResourceType.Materials, 10) } });
            Assert.AreEqual(1, greedy.IntelSpent, "가진 것보다 많이 걸 수 없다");
            Assert.AreEqual(0, poor.Base.GetResource(ResourceType.Intel));
            Assert.AreEqual(1, greedy.IntelBonus[ResourceType.Materials], "10 × 1.1 = 11");
        }

        [Test]
        public void GoingDown_LosesTheWager()
        {
            var db = Db();
            var state = StateWithIntel(db, 4);
            var outcome = Run(db, state, 3, new ExpeditionResult { Status = ExtractStatus.Down });
            Assert.AreEqual(3, outcome.IntelSpent);
            Assert.AreEqual(1, state.Base.GetResource(ResourceType.Intel), "쓰러져 빈손이어도 건 정보는 돌아오지 않는다");
            Assert.AreEqual(0, outcome.IntelBonus.Count);
        }

        [Test]
        public void AutoIntel_WagersTheCapWhenThereIsNoPrepScreen()
        {
            var db = Db();
            var state = StateWithIntel(db, 5);
            var seen = -1;
            var stub = new StubExpeditionRunner
            {
                Handler = request =>
                {
                    seen = request.IntelSpent;
                    return new ExpeditionResult { Status = ExtractStatus.Extracted, ResourceLoot = { new ResourceAmount(ResourceType.Materials, 10) } };
                },
            };
            var runner = new WeekRunner(state, db, new SeededRandom(state.Rng), stub) { AutoIntel = true };
            state.Plan.Slots[0].ActionId = TestContent.DayExpedition;
            runner.PrepareWeek();
            var outcome = runner.ExecuteNextSlot();
            Assert.AreEqual(3, seen, "봇: 가진 정보를 상한까지 건다");
            Assert.AreEqual(3, outcome.IntelSpent);
            Assert.AreEqual(2, state.Base.GetResource(ResourceType.Intel));
            Assert.AreEqual(3, outcome.IntelBonus[ResourceType.Materials], "10 × 1.3 = 13");
        }

        [Test]
        public void Headless_BringsIntelOnlyWhereTheRegionHasPapers_WithoutDisturbingOtherRolls()
        {
            string Describe(ExpeditionResult r) =>
                r.Status + "|" + string.Join(",", r.ResourceLoot.Where(l => l.Resource != ResourceType.Intel).Select(l => l.Resource + ":" + l.Amount)) + "|" + r.StressDelta;

            ExpeditionResult Go(InMemoryDefinitionDatabase db, int seed) =>
                new HeadlessExpeditionRunner(db).Run(ExpeditionRequestFactory.Create(TestContent.NewGame(db, 7), db.GetAction(TestContent.DayExpedition), seed, false, db));

            var always = Db(b => b.HeadlessIntelChance = 1f);
            var never = Db(b => b.HeadlessIntelChance = 0f);
            var normal = Db();
            var noPapers = Db(b => b.HeadlessIntelChance = 1f, sheetInLoot: false);
            var found = 0;
            var extracted = 0;
            for (var seed = 1; seed <= 300; seed++)
            {
                var a = Go(always, seed);
                var n = Go(never, seed);
                Assert.AreEqual(Describe(n), Describe(a), "정보를 줍는 굴림은 따로 — 다른 결과는 그대로 (seed " + seed + ")");
                Assert.AreEqual(0, n.ResourceLoot.Count(l => l.Resource == ResourceType.Intel));
                Assert.AreEqual(0, Go(noPapers, seed).ResourceLoot.Count(l => l.Resource == ResourceType.Intel), "서류가 없는 지역에서는 정보가 나오지 않는다");
                if (a.Status == ExtractStatus.Extracted)
                {
                    extracted++;
                    Assert.AreEqual(1, a.ResourceLoot.Where(l => l.Resource == ResourceType.Intel).Sum(l => l.Amount));
                }
                else
                {
                    Assert.AreEqual(0, a.ResourceLoot.Count, "쓰러진 판은 빈손");
                }

                found += Go(normal, seed).ResourceLoot.Where(l => l.Resource == ResourceType.Intel).Sum(l => l.Amount);
            }

            Assert.Greater(found, 0);
            Assert.Less(found, extracted, "기본 확률(25%)에서는 가끔만");
        }

        [Test]
        public void ShippedContent_EveryRegionHasItsOwnPapers_AndAmmoIsNotLootedAnywhere()
        {
            var content = ContentJson.LoadFolder(ContentPipelineTests.ProjectPath(ContentJson.ContentFolder));
            var intelItems = content.Items.Where(IntelRules.YieldsIntel).Select(i => i.Id).ToList();
            CollectionAssert.IsSubsetOf(new[]
            {
                "ITEM_TEXTBOOK", "ITEM_INTEL_STORE", "ITEM_INTEL_PHARMACY", "ITEM_INTEL_HOUSE", "ITEM_INTEL_POLICE", "ITEM_INTEL_SUBWAY", "ITEM_INTEL_MART", "ITEM_INTEL_WATER",
            }, intelItems);

            var byTable = new Dictionary<string, List<string>>();
            foreach (var table in content.LootTables)
            {
                byTable[table.Id] = table.Entries.Select(e => e.ItemId).Where(intelItems.Contains).ToList();
            }

            // 지역마다 그 지역의 서류가 적어도 한 표에 있다 (표 이름 머리글 = 지역)
            foreach (var (prefix, item) in new[]
                     {
                         ("LOOT_SCHOOL_", "ITEM_TEXTBOOK"), ("LOOT_STORE_", "ITEM_INTEL_STORE"), ("LOOT_PHARMACY_", "ITEM_INTEL_PHARMACY"), ("LOOT_HOUSE_", "ITEM_INTEL_HOUSE"),
                         ("LOOT_POLICE_", "ITEM_INTEL_POLICE"), ("LOOT_SUBWAY_", "ITEM_INTEL_SUBWAY"), ("LOOT_MART_", "ITEM_INTEL_MART"), ("LOOT_WATER_", "ITEM_INTEL_WATER"),
                     })
            {
                Assert.IsTrue(byTable.Any(t => t.Key.StartsWith(prefix) && t.Value.Contains(item)), prefix + " 지역의 전리품 표에 " + item);
            }

            Assert.IsFalse(content.Items.Any(i => i.ResourceYield.Any(y => y.Resource == ResourceType.Ammo)), "탄약이 되는 물건은 없다");
            Assert.IsFalse(content.ExpeditionModels.Any(m => m.Day.Resources.Concat(m.Night.Resources).Any(r => r.Resource == ResourceType.Ammo)), "자동 탐험 수확에도 탄약은 없다");
        }
    }
}
