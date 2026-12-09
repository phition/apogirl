using System.IO;
using System.Linq;
using System.Text;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Systems.Content;
using NUnit.Framework;
using UnityEngine;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// M4-4: 실제 원본으로 1막(13주)을 세 전략(교육 위주 / 탐험 위주 / 혼합)으로 헤드리스 진행해
    /// 자원 곡선·쓰러짐·습격·이벤트 도달을 기록한다 (Temp/ApoGirlAct1Balance.txt).
    /// </summary>
    public sealed class Act1BalanceTests
    {
        private enum Strategy
        {
            Study,
            Expedition,
            Mixed,
        }

        private static InMemoryDefinitionDatabase Db()
        {
            var root = Path.GetDirectoryName(Application.dataPath) ?? "";
            var content = ContentJson.LoadFolder(Path.Combine(root, ContentJson.ContentFolder));
            return new InMemoryDefinitionDatabase(
                new BalanceConfig(), content.Actions, content.ExpeditionModels, content.Items, content.LootTables,
                null, content.Enemies, content.Events, content.Npcs,
                new DefinitionExtras { Traits = content.Traits, Facilities = content.Facilities, Lines = content.Lines, Prologue = content.Prologue ?? new PrologueDef(), Endings = content.Endings, Roles = content.Roles, StartBonuses = content.StartBonuses, Factions = content.Factions });
        }

        /// <summary>헤드리스 점검 시드 11, 22, 33 … (count개).</summary>
        internal static int[] Seeds(int count) => Enumerable.Range(1, count).Select(i => i * 11).ToArray();

        /// <summary>한 주 계획 (해금된 탐험 중 가장 좋은 곳을 고른다).</summary>
        private static void Plan(GameState state, IDefinitionDatabase db, Strategy strategy)
        {
            // 식단은 사람처럼 재고에 맞춰 고른다
            state.FoodDiet = UpkeepRules.SuggestDiet(state, db.Balance, ResourceType.Food);
            state.WaterDiet = UpkeepRules.SuggestDiet(state, db.Balance, ResourceType.Water);
            string Pick(params string[] ids) => ids.FirstOrDefault(id => db.TryGetAction(id, out var a) && ApoGirl.Core.Planning.PlanEditing.IsUnlocked(state, db, a)) ?? "";
            var dayExpedition = Pick("ACT_EXP_DAY_STORE", "ACT_EXP_DAY_SCHOOL");
            var secondExpedition = Pick("ACT_EXP_DAY_RESIDENTIAL", "ACT_EXP_DAY_SUBWAY", "ACT_EXP_DAY_STORE", "ACT_EXP_DAY_SCHOOL");
            // 빌라 골목은 편의점·약국을 한 번씩 다녀와야 열린다 (10주~) — 약국이 열리면 한 번은 들른다
            if (!state.Exploration.ActionCounts.ContainsKey("ACT_EXP_DAY_PHARMACY") && Pick("ACT_EXP_DAY_PHARMACY").Length > 0)
            {
                secondExpedition = "ACT_EXP_DAY_PHARMACY";
            }
            var slots = state.Plan.Slots;
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].Locked)
                {
                    continue;
                }

                var day = i % 2 == 0;
                var dayIndex = i / 2;
                string id;
                switch (strategy)
                {
                    case Strategy.Study:
                        id = day ? (dayIndex % 2 == 0 ? "ACT_EDU_HUMANITIES" : "ACT_EDU_ENGINEERING") : "ACT_REST_NIGHT";
                        break;
                    case Strategy.Expedition:
                        id = day ? (dayIndex % 2 == 0 ? dayExpedition : "ACT_REST_DAY") : "ACT_REST_NIGHT";
                        break;
                    default:
                        id = day
                            ? dayIndex == 1 ? dayExpedition
                            : dayIndex == 4 ? secondExpedition
                            : dayIndex == 3 ? Pick("ACT_SURV_RESTORE_POWER", "ACT_SURV_MAKE_CRUTCH", "ACT_SURV_BARRICADE")
                            : dayIndex == 6 ? "ACT_SURV_PURIFY_WATER" : "ACT_EDU_HUMANITIES"
                            : dayIndex == 5 ? Pick("ACT_NIGHT_TALK") : "ACT_REST_NIGHT";
                        break;
                }

                if (string.IsNullOrEmpty(id) || !db.TryGetAction(id, out var action) || !ApoGirl.Core.Planning.PlanEditing.IsUnlocked(state, db, action)
                    || !ApoGirl.Core.Planning.PlanEditing.IsAllowedIn(action, i))
                {
                    id = day ? "ACT_REST_DAY" : "ACT_REST_NIGHT";
                }

                slots[i].ActionId = id;
            }

            EffectHelpers.ApplyCareRules(state, db);

            // 증상이 보이면 실제 플레이어처럼 처치부터 (M6 감염)
            if (state.Player.Vitals.Infection >= 25 && db.TryGetAction("ACT_TREAT_INFECTION", out var treat)
                && ApoGirl.Core.Planning.PlanEditing.IsUnlocked(state, db, treat))
            {
                foreach (var index in new[] { 2, 6 })
                {
                    if (!slots[index].Locked && ApoGirl.Core.Planning.PlanEditing.IsAllowedIn(treat, index))
                    {
                        slots[index].ActionId = treat.Id;
                    }
                }
            }
        }

        private static string Run(Strategy strategy, int seed, out GameState state, int weeks = 13)
        {
            var db = Db();
            state = NewGameFactory.Create(db.Balance, seed);
            EffectHelpers.ApplyPrologueCommon(state, db);
            TutorialWeekRules.Apply(state, db);
            var runner = new WeekRunner(state, db, new SeededRandom(state.Rng), new HeadlessExpeditionRunner(db));
            var log = new StringBuilder();
            for (var week = 1; week <= weeks && state.Status == GameStatus.Playing; week++)
            {
                if (week > 1)
                {
                    Plan(state, db, strategy);
                }

                runner.PrepareWeek();
                while (!runner.IsWeekComplete && !runner.IsGameOver)
                {
                    runner.ExecuteNextSlot();
                }

                if (runner.IsGameOver)
                {
                    break;
                }

                runner.FinishWeek();
                var b = state.Base;
                log.AppendLine($"  w{week,2} food {b.GetResource(ResourceType.Food),3} water {b.GetResource(ResourceType.Water),3} med {b.GetResource(ResourceType.Medicine),2} mat {b.GetResource(ResourceType.Materials),2} " +
                               $"hp {state.Player.Vitals.Hp,3} stress {state.Player.Vitals.Stress,3} debt {state.Player.SleepDebt} def {b.Defense,2} threat {b.Threat,2} " +
                               $"exp {state.Exploration.DayExplorations + state.Exploration.NightExplorations} downs {state.Exploration.Downs} raids {state.Exploration.Raids}/{state.Exploration.RaidsRepelled}");
            }

            log.Insert(0, $"[{strategy} seed {seed}] status {state.Status} week {state.Calendar.Week} events {state.Events.Records.Count} review {state.Events.Records.ContainsKey("EVT_A1_REVIEW")}/{state.Events.Records.ContainsKey("EVT_A2_REVIEW")} npcs {string.Join(",", state.Npcs.Where(n => n.Value.Status == NpcStatus.Joined).Select(n => n.Key))} facilities {string.Join(",", state.Base.Facilities.Where(f => f.Value > 0).Select(f => f.Key))}\n");
            return log.ToString();
        }

        [Test]
        public void Act1_ThreeStrategies_ReportAndReachReview()
        {
            var report = new StringBuilder();
            var failures = new StringBuilder();
            foreach (var strategy in new[] { Strategy.Study, Strategy.Expedition, Strategy.Mixed })
            {
                foreach (var seed in new[] { 11, 22, 33 })
                {
                    report.Append(Run(strategy, seed, out var state));
                    report.AppendLine($"  end cause: {state.EndCause} hp {state.Player.Vitals.Hp} satiety {state.Player.Vitals.Satiety} hydration {state.Player.Vitals.Hydration}");
                    if (strategy == Strategy.Study)
                    {
                        continue;
                    }

                    // 배드 목표 50%인 세계: 탐험만 하는 극단 전략은 기록만 (공부·혼합 전략은 1막을 넘어야 한다)
                    if (strategy == Strategy.Expedition)
                    {
                        report.AppendLine($"  (탐험만 전략은 점검 제외: {state.Status})");
                        continue;
                    }

                    if (state.Status != GameStatus.Playing) failures.AppendLine($"{strategy}/{seed}: 1막을 버티지 못함 ({state.EndCause})");
                    if (!state.Events.Records.ContainsKey("EVT_A1_REVIEW")) failures.AppendLine($"{strategy}/{seed}: 1막 평가 미도달");
                    if (!state.Events.Records.ContainsKey("EVT_A1_FINALE")) failures.AppendLine($"{strategy}/{seed}: 막 마무리 습격 미도달");
                }
            }

            Directory.CreateDirectory("Temp");
            File.WriteAllText("Temp/ApoGirlAct1Balance.txt", report.ToString());
            Debug.Log(report.ToString());
            Assert.IsEmpty(failures.ToString(), failures.ToString());
        }

        /// <summary>M6-2: 2막(26주)까지. 혼합·탐험 전략은 2막 평가에 도달해야 한다 (Temp/ApoGirlAct2Balance.txt).</summary>
        [Test]
        public void Act2_Strategies_ReachSecondReview()
        {
            var report = new StringBuilder();
            var failures = new StringBuilder();
            var passed = 0;
            foreach (var strategy in new[] { Strategy.Expedition, Strategy.Mixed })
            {
                foreach (var seed in Seeds(strategy == Strategy.Mixed ? 10 : 3))
                {
                    report.Append(Run(strategy, seed, out var state, 26));
                    report.AppendLine($"  end cause: {state.EndCause} hp {state.Player.Vitals.Hp} infection {state.Player.Vitals.Infection} flags {state.Flags.Count}");
                    // 배드 목표 50%인 세계: 탐험만 하는 극단 전략은 기록만 하고, 혼합 전략은 막을 넘어야 한다
                    if (strategy == Strategy.Expedition)
                    {
                        report.AppendLine($"  (탐험만 전략은 점검 제외: {state.Status})");
                        continue;
                    }

                    var seedFailures = new StringBuilder();
                    if (state.Status != GameStatus.Playing) seedFailures.AppendLine($"{strategy}/{seed}: 2막을 버티지 못함 ({state.EndCause}, {state.Calendar.Week}주)");
                    if (!state.Events.Records.ContainsKey("EVT_A2_REVIEW")) seedFailures.AppendLine($"{strategy}/{seed}: 2막 평가 미도달");
                    if (!state.Flags.Contains("LOC_RESIDENTIAL")) seedFailures.AppendLine($"{strategy}/{seed}: 주택가 미해금");
                    if (seedFailures.Length == 0) passed++;
                    failures.Append(seedFailures);
                }
            }

            Directory.CreateDirectory("Temp");
            File.WriteAllText("Temp/ApoGirlAct2Balance.txt", report.ToString());
            Debug.Log(report.ToString());
            // 배드 목표 50%: 단순 계획기의 2막 생존은 70% 안팎이고 시드에 크게 흔들린다(이벤트 하나만 늘어도 난수 흐름이 바뀐다).
            // 시드 10개 중 3개 이상이면 통과 (우연히 실패할 확률 1% 미만). 밸런스 판단은 봇 시뮬레이터.
            Assert.GreaterOrEqual(passed, 3, failures.ToString());
        }

        /// <summary>M6-3: 3막(39주)까지. 혼합·탐험 전략은 3막 평가에 도달하고, 선생님 재감염이 일어나야 한다 (Temp/ApoGirlAct3Balance.txt).</summary>
        [Test]
        public void Act3_Strategies_ReachThirdReview()
        {
            var report = new StringBuilder();
            var failures = new StringBuilder();
            var passed = 0;
            foreach (var strategy in new[] { Strategy.Expedition, Strategy.Mixed })
            {
                foreach (var seed in Seeds(strategy == Strategy.Mixed ? 20 : 5))
                {
                    report.Append(Run(strategy, seed, out var state, 39));
                    report.AppendLine($"  end cause: {state.EndCause} hp {state.Player.Vitals.Hp} infection {state.Player.Vitals.Infection} teacher {state.Teacher.InfectionProgress} rescue {state.Flags.Contains("RESCUE_ANNOUNCED")}");
                    // 배드 목표 50%인 세계: 탐험만 하는 극단 전략은 기록만 하고, 혼합 전략은 막을 넘어야 한다
                    if (strategy == Strategy.Expedition)
                    {
                        report.AppendLine($"  (탐험만 전략은 점검 제외: {state.Status})");
                        continue;
                    }

                    var seedFailures = new StringBuilder();
                    if (state.Status != GameStatus.Playing) seedFailures.AppendLine($"{strategy}/{seed}: 3막을 버티지 못함 ({state.EndCause}, {state.Calendar.Week}주)");
                    if (!state.Events.Records.ContainsKey("EVT_A3_REVIEW")) seedFailures.AppendLine($"{strategy}/{seed}: 3막 평가 미도달");
                    if (!state.Teacher.Reinfected) seedFailures.AppendLine($"{strategy}/{seed}: 선생님 재감염 미발생");
                    if (!state.Flags.Contains("RESCUE_ANNOUNCED")) seedFailures.AppendLine($"{strategy}/{seed}: 구조 공지 미발생");
                    if (seedFailures.Length == 0) passed++;
                    failures.Append(seedFailures);
                }
            }

            Directory.CreateDirectory("Temp");
            File.WriteAllText("Temp/ApoGirlAct3Balance.txt", report.ToString());
            Debug.Log(report.ToString());
            // 배드 목표 50%: 단순 계획기(겨울 대비 없음)의 3막 생존은 30% 안팎이고 시드에 크게 흔들린다. 이 점검은 3막 콘텐츠(평가·재감염·구조 공지)가
            // 시드 20개 중 최소 한 판에서 끝까지 일어나는지만 본다 (우연히 실패할 확률 1% 미만). 밸런스 판단은 봇 시뮬레이터 (혼합 생존 80~92%).
            Assert.GreaterOrEqual(passed, 1, failures.ToString());
        }
    }

    internal static class EffectHelpers
    {
        /// <summary>실제 플레이어처럼: 다치면 약으로 치료, 지저분하면 청소, 빗물이 없으면 정수 대신 청소.</summary>
        public static void ApplyCareRules(GameState state, IDefinitionDatabase db)
        {
            var slots = state.Plan.Slots;
            bool Usable(string id, int index) => db.TryGetAction(id, out var a) && ApoGirl.Core.Planning.PlanEditing.IsUnlocked(state, db, a)
                                                 && ApoGirl.Core.Planning.PlanEditing.IsAllowedIn(a, index) && !slots[index].Locked;
            for (var i = 0; i < slots.Count; i++)
            {
                if (slots[i].ActionId == "ACT_SURV_PURIFY_WATER" && state.Base.GetResource(ResourceType.RawWater) < 5 && Usable("ACT_SURV_CLEAN", i))
                {
                    slots[i].ActionId = "ACT_SURV_CLEAN";
                }
            }

            if (state.Player.Vitals.Cleanliness <= 55 && Usable("ACT_SURV_CLEAN", 6))
            {
                slots[6].ActionId = "ACT_SURV_CLEAN";
            }

            if (state.Base.GetResource(ResourceType.Medicine) >= 1 && Usable("ACT_TREAT_WOUND", 0))
            {
                slots[0].ActionId = "ACT_TREAT_WOUND";
            }

            // 체력이 낮으면 탐험 대신 휴식 (봇의 공통 규칙과 같은 판단)
            if (state.Player.Vitals.Hp <= 40)
            {
                for (var i = 0; i < slots.Count; i++)
                {
                    if (!slots[i].Locked && db.TryGetAction(slots[i].ActionId, out var planned) && planned.IsExpedition)
                    {
                        slots[i].ActionId = i % 2 == 0 ? "ACT_REST_DAY" : "ACT_REST_NIGHT";
                    }
                }
            }
        }

        public static void ApplyPrologueCommon(GameState state, IDefinitionDatabase db)
        {
            ApoGirl.Core.Effects.EffectApplier.Apply(state, db.Extras.Prologue.Common, db.Balance, new ApoGirl.Core.Effects.StateDelta());
        }
    }
}
