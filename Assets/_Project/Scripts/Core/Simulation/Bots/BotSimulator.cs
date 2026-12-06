using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Endings;
using ApoGirl.Core.Events;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Random;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;

namespace ApoGirl.Core.Simulation.Bots
{
    /// <summary>주간 정산 직후의 상태 한 줄.</summary>
    public sealed class BotWeekSample
    {
        public int Week;
        public int Food;
        public int Water;
        public int RawWater;
        public int Cleanliness;
        public int Injured;
        public int Medicine;
        public int Fuel;
        public int Materials;
        public int Hp;
        public int Stress;

        /// <summary>주 중 스트레스 (칸마다 잰 값): 주 시작, 가장 높았던 값, 칸 뒤 평균, 오른 합, 내린 합 (주간 정산 포함).</summary>
        public int StressStart;
        public int StressPeak;
        public int StressMean;
        public int StressUp;
        public int StressDown;

        public int Fatigue;
        public int Infection;
        public int SleepDebt;
        public int TeacherInfection;
        public int Threat;
        public int Defense;

        /// <summary>동료 (주간 정산 직후): 합류 수, 부상 중, 가벼운 상처, 적성 역할을 맡아 효과가 있는 수.</summary>
        public int Companions;
        public int CompanionsInjured;
        public int CompanionsMinor;
        public int CompanionsOnAptitude;

        /// <summary>제작 P7: 정수 설비 단계 (0 없음, 1 모래 필터, 2 끓임 정수대, 3 자동 정수기), 교문 허수아비가 서 있었다.</summary>
        public int PurifierTier;
        public bool Scarecrow;

        /// <summary>서사 보강 9번 (이벤트 빈도): 이 주에 뜬 이벤트 수(이어지는 이벤트·주 시작·주간 정산 포함), 이벤트가 하나라도 뜬 칸 수,
        /// 한 주 14칸 안에서 이벤트가 연달아 뜬 가장 긴 칸 수, 칸 밖(주 시작·주간 정산)에서 뜬 수.</summary>
        public int Events;
        public int EventSlots;
        public int EventStreak;
        public int EventsOutsideSlots;
    }

    /// <summary>동료 탐험 한 번 (역할 재기획 P5 진단).</summary>
    public sealed class BotOutingSample
    {
        public int Week;
        public string NpcId = "";
        public int Resources;
        public bool Item;
        public OutingWound Wound;
    }

    /// <summary>탐험 한 번.</summary>
    public sealed class BotExpeditionSample
    {
        public int Week;
        public string ActionId = "";
        public string LocationId = "";
        public bool Night;
        public ExtractStatus Status;
        public int Food;
        public int Water;
        public int Medicine;
        public int Materials;
        public int Items;
        public bool Bitten;

        /// <summary>적대적 생존자에게 붙잡힌 결과.</summary>
        public HostileOutcome Hostile;
    }

    /// <summary>한 판의 결과.</summary>
    public sealed class BotRunResult
    {
        public string StrategyId = "";
        public int Seed;
        public BloodType BloodType;
        public string Personality = "";

        public GameStatus Status;
        public int EndWeek;
        public string EndCause = "";
        public string EndingId = "";
        public EndingCategory? EndingCategory;

        /// <summary>세 막 엔딩: 구조 장면(막 Ⅰ)·회고 축(막 Ⅱ)의 조각 ID. EndingId는 대표 엔딩(막 Ⅲ, 배드는 그 엔딩).</summary>
        public string RescueId = "";
        public string ReflectionId = "";

        public int Raids;
        public int RaidsRepelled;
        public int Intrusions;
        public int IntrusionsLost;
        public int Companions;
        public int Events;

        // 선생님·완치 갈래 (M7-0)
        public bool TeacherReinfected;
        public bool TeacherAlive;
        public bool TeacherBloodKnown;
        public bool NeededBloodPack;
        public bool GotBloodPack;
        public bool CureAttempted;
        public bool TeacherCured;
        public string FinalChoice = "";

        /// <summary>기획 A: 끝났을 때 가진 CD 수.</summary>
        public int Cds;

        /// <summary>확장 2: 끝났을 때 고양이가 눌러앉아 있었다.</summary>
        public bool Cat;

        /// <summary>확장 7: 동아리를 한 횟수(동료 모두 합), 본 동아리 개인 장면 수.</summary>
        public int ClubSessions;
        public int ClubScenes;

        /// <summary>M7-2 진단: 판이 끝났을 때 조건을 만족한 (배드 제외) 엔딩.</summary>
        public readonly List<string> EligibleEndings = new List<string>();

        /// <summary>엔딩 P6: 배드를 뺀 모든 엔딩 조각 (ID, 막) — 봇 판에서 한 번도 조건을 채우지 못한 조각을 보고서가 찾는다.</summary>
        public readonly List<(string Id, EndingAct Act)> EndingCatalog = new List<(string Id, EndingAct Act)>();

        /// <summary>엔딩 P6: 끝났을 때의 1년의 기록 (ValueKind.Record의 이름 → 값). 일찍 끝난 판은 그때까지의 값이다.</summary>
        public readonly Dictionary<string, int> Records = new Dictionary<string, int>();

        /// <summary>M7-2 진단: 끝났을 때 수치 ("Stat.Intellect", "Prof.Medicine", "Hidden.Humanity", "Companions", "DiaryCount", "Clues.CURE_" …).</summary>
        public readonly Dictionary<string, int> FinalValues = new Dictionary<string, int>();

        /// <summary>M7-2 진단: 끝났을 때 켜져 있던 갈래 플래그 (BotSimulator.TrackedFlags 중).</summary>
        public readonly HashSet<string> TrackedFlags = new HashSet<string>();

        /// <summary>진단: 끝났을 때의 이벤트 기록 (이벤트 ID → 본 횟수, 마지막으로 본 주). 1회성 이벤트면 그 주가 발생 주.</summary>
        public readonly Dictionary<string, (int Count, int LastWeek)> EventRecords = new Dictionary<string, (int Count, int LastWeek)>();

        /// <summary>서사 보강 9번: 본 이벤트의 종류 (이벤트 ID → EventKind 이름).</summary>
        public readonly Dictionary<string, string> EventKinds = new Dictionary<string, string>();

        public readonly List<BotWeekSample> Weeks = new List<BotWeekSample>();

        /// <summary>칸 종류별 스트레스 변화 (칸 전후 차이, 그 칸 시작의 식사·저녁 허기도 들어간다): 종류 → (합, 칸 수).</summary>
        public readonly Dictionary<string, (int Sum, int Count)> StressBySlot = new Dictionary<string, (int Sum, int Count)>();
        public readonly List<BotExpeditionSample> Expeditions = new List<BotExpeditionSample>();
        public readonly List<BotOutingSample> Outings = new List<BotOutingSample>();

        /// <summary>제작 P7: 레시피별 처음 완성한 주, 완성 횟수 (손질 포함).</summary>
        public readonly Dictionary<string, int> CraftFirstWeek = new Dictionary<string, int>();
        public readonly Dictionary<string, int> CraftCounts = new Dictionary<string, int>();
        public int Crafts;

        /// <summary>질병 P5: 병 기록 (BotIllness.Track).</summary>
        public readonly BotIllnessStats Illness = new BotIllnessStats();

        /// <summary>질병 P5: 이 판 전략의 약 쓰기 (BotStrategyDef.TreatIllness).</summary>
        public string TreatIllness = BotIllness.Always;

        public bool Survived => Status == GameStatus.Rescued;
    }

    /// <summary>한 판을 프롤로그부터 구조(또는 사망)까지 화면 없이 돌린다.</summary>
    public static class BotSimulator
    {
        /// <summary>엔딩 판정에 쓰는 마지막 선택 플래그 (보고서 표시용).</summary>
        public static readonly string[] FinalChoiceFlags =
        {
            "TEACHER_LAST_LESSON", "TEACHER_ISOLATED", "TEACHER_EXPOSED", "CHOSE_TO_STAY", "TEACHER_LEFT_BEHIND",
        };

        /// <summary>보고서의 갈래 깔때기에 쓰는 플래그.</summary>
        public static readonly string[] TrackedFlagIds =
        {
            "RINGLEADER_MET", "BULLY_FORGAVE", "BULLY_SEPARATED", "BULLY_RESCUED",
            "RESEARCH_DATA", "CURE_ROUTE", "CARE_ROUTE", "DISTANCE_ROUTE", "CURE_HINTED", "TEACHER_BLOOD_KNOWN", "NEED_BLOOD_PACK", "BLOOD_PACK",
            "CURE_ATTEMPTED", "TEACHER_CURED", "FINAL_CHOICE", "NIGHT_RUNS", "POWER_RESTORED",
        };

        /// <summary>끝났을 때 기록할 수치 (이름, 종류, 키).</summary>
        public static IEnumerable<(string Name, ValueKind Kind, string Key)> TrackedValues()
        {
            foreach (StatType stat in Enum.GetValues(typeof(StatType))) yield return ("Stat." + stat, ValueKind.Stat, stat.ToString());
            foreach (ProficiencyType prof in Enum.GetValues(typeof(ProficiencyType))) yield return ("Prof." + prof, ValueKind.Proficiency, prof.ToString());
            foreach (HiddenType hidden in Enum.GetValues(typeof(HiddenType))) yield return ("Hidden." + hidden, ValueKind.Hidden, hidden.ToString());
            yield return ("StatMin", ValueKind.StatMin, "");
            yield return ("StatSpread", ValueKind.StatSpread, "");
            yield return ("Companions", ValueKind.Companions, "");
            yield return ("DiaryCount", ValueKind.DiaryCount, "");
            yield return ("TeacherAffinity", ValueKind.TeacherAffinity, "");
            yield return ("Clues.CURE_", ValueKind.ClueCount, "CURE_");
            yield return ("Clues.TRUTH_", ValueKind.ClueCount, "TRUTH_");
            yield return ("Tag.TAG_TEACHING", ValueKind.EndingTag, "TAG_TEACHING");
        }

        public static BotRunResult Run(IDefinitionDatabase db, BotConfigDef config, BotStrategyDef strategy, int seed)
        {
            // 봇의 판단 난수는 게임 난수와 따로 둔다 (같은 시드면 전략끼리 세계가 같게 시작)
            var botRandom = new SeededRandom(SeededRandom.CreateState(unchecked(seed * 7919 + StableHash(strategy.Id))));
            var profile = new ProfileState();
            var prologue = PrologueRules.BuildEffect(db.Extras.Prologue ?? new PrologueDef(), PickPrologue(db.Extras.Prologue, config, botRandom), profile);

            var state = NewGameFactory.Create(db.Balance, seed, profile);
            state.Difficulty = string.IsNullOrEmpty(config.Difficulty) ? Rules.DifficultyRules.Standard : config.Difficulty;
            EffectApplier.Apply(state, prologue, db.Balance, new StateDelta());
            TutorialWeekRules.Apply(state, db);

            var result = new BotRunResult
            {
                StrategyId = strategy.Id, Seed = seed, BloodType = profile.BloodType, Personality = profile.PersonalityType,
                TreatIllness = BotIllness.ModeOf(strategy),
            };

            var expeditions = new HeadlessExpeditionRunner(db, new BotEncounterChooser(strategy.EncounterFirstChoiceWeight));
            var chooser = new BotEventChooser(config.CommonChoiceBias.Concat(strategy.ChoiceBias), botRandom);
            var runner = new WeekRunner(state, db, new SeededRandom(state.Rng), expeditions, chooser) { AutoIntel = true };
            runner.SlotResolved += outcome =>
            {
                Record(result, outcome);
                BotIllness.Track(result.Illness, outcome, state, db.Balance);
            };

            var intro = db.Balance.IntroEventId;
            if (!string.IsNullOrEmpty(intro) && db.TryGetEvent(intro, out _))
            {
                runner.ForceEvent(intro);
            }

            while (state.Status == GameStatus.Playing && state.Calendar.Week <= config.MaxWeeks)
            {
                // 1주차는 창고·탈출로 모두 잠겨 있다 (잠긴 칸은 전략이 건드리지 않음)
                BotTrader.Trade(state, db);
                BotRoles.Assign(state, db, config);
                if (strategy.TeacherPlan && TeacherPlanner.Available(state, db.Balance))
                {
                    TeacherPlanner.Recommend(state, db);
                }
                else
                {
                    BotPlanner.Plan(state, db, config, strategy, botRandom);
                    BotIllness.Plan(state, db, config, strategy, botRandom);
                }

                ChooseDiet(state, db, strategy);
                result.Illness.MedicineGiven += BotIllness.Care(state, db, strategy);   // 배분 화면: 약 아끼기·앓는 동료에게 약

                var shownAtStart = EventsShown(state);
                runner.PrepareWeek();
                var stress = new StressTrack(state.Player.Vitals.Stress);
                var events = new EventTrack();
                while (!runner.IsWeekComplete && !runner.IsGameOver)
                {
                    var night = state.Calendar.Phase == DayPhase.Night;
                    BotLoadout.Choose(state, db, strategy, night);
                    if (strategy.UseDecoyAtNight)
                    {
                        BotCraft.ChooseCarry(state, db, night);
                    }

                    var kind = SlotKind(state, db);
                    var before = state.Player.Vitals.Stress;
                    var shownBefore = EventsShown(state);
                    runner.ExecuteNextSlot();
                    events.Slot(EventsShown(state) - shownBefore);
                    stress.Step(state.Player.Vitals.Stress, true);
                    result.StressBySlot.TryGetValue(kind, out var sum);
                    result.StressBySlot[kind] = (sum.Sum + state.Player.Vitals.Stress - before, sum.Count + 1);
                }

                if (runner.IsGameOver)
                {
                    break;
                }

                var week = state.Calendar.Week;
                runner.FinishWeek();
                stress.Step(state.Player.Vitals.Stress, false);
                var sample = Sample(state, week, db);
                stress.Fill(sample);
                sample.Events = EventsShown(state) - shownAtStart;
                sample.EventSlots = events.Slots;
                sample.EventStreak = events.Longest;
                sample.EventsOutsideSlots = sample.Events - events.InSlots;
                result.Weeks.Add(sample);
            }

            Finish(result, state, db);
            return result;
        }

        /// <summary>주간 식단 (배분 화면에서 사람이 고르는 것): 고정이거나 재고에 맞춰 고른다 (UpkeepRules.SuggestDiet).</summary>
        private static void ChooseDiet(GameState state, IDefinitionDatabase db, BotStrategyDef strategy)
        {
            if (Enum.TryParse<DietLevel>(strategy.Diet ?? "", out var fixedLevel) && Enum.IsDefined(typeof(DietLevel), fixedLevel))
            {
                state.FoodDiet = state.WaterDiet = fixedLevel;
                return;
            }

            // 겨울 난방: 남은 겨울을 버틸 만큼만 따뜻하게 (식단보다 먼저 — 따뜻하면 겨울 식량 배율이 빠진다)
            state.Heating = HeatingRules.Suggest(state, db.Balance);
            state.FoodDiet = UpkeepRules.SuggestDiet(state, db.Balance, ResourceType.Food);
            state.WaterDiet = UpkeepRules.SuggestDiet(state, db.Balance, ResourceType.Water);
        }

        private static void Record(BotRunResult result, SlotOutcome outcome)
        {
            if (outcome.Craft != null && outcome.Craft.Finished)
            {
                result.Crafts++;
                result.CraftCounts.TryGetValue(outcome.Craft.RecipeId, out var made);
                result.CraftCounts[outcome.Craft.RecipeId] = made + 1;
                if (!result.CraftFirstWeek.ContainsKey(outcome.Craft.RecipeId))
                {
                    result.CraftFirstWeek[outcome.Craft.RecipeId] = outcome.Week;
                }
            }

            foreach (var back in outcome.OutingReturns ?? new List<OutingReturn>())
            {
                result.Outings.Add(new BotOutingSample
                {
                    Week = outcome.Week, NpcId = back.NpcId, Resources = back.Resources.Sum(r => r.Amount),
                    Item = !string.IsNullOrEmpty(back.ItemId), Wound = back.Wound,
                });
            }

            var expedition = outcome.Expedition;
            var request = outcome.ExpeditionRequest;
            if (expedition == null || request == null)
            {
                return;
            }

            int Loot(ResourceType type) => expedition.ResourceLoot.Where(r => r.Resource == type).Sum(r => r.Amount);
            result.Expeditions.Add(new BotExpeditionSample
            {
                Week = outcome.Week,
                ActionId = outcome.ActionId,
                LocationId = request.LocationId,
                Night = request.TimeOfDay == ExpeditionTime.Night,
                Status = expedition.Status,
                Food = Loot(ResourceType.Food),
                Water = Loot(ResourceType.Water),
                Medicine = Loot(ResourceType.Medicine),
                Materials = Loot(ResourceType.Materials),
                Items = expedition.Loot.Sum(i => i.Count),
                Bitten = outcome.Bite != null,
                Hostile = expedition.Hostile,
            });
        }

        /// <summary>지금 칸의 종류 (스트레스 칸별 집계): 탐험 낮·밤, 강제 휴식, 휴식 낮·밤, 그 밖은 행동 분류.</summary>
        private static string SlotKind(GameState state, IDefinitionDatabase db)
        {
            var calendar = state.Calendar;
            var slot = state.Plan.Slots[CalendarRules.SlotIndex(calendar.Day, calendar.Phase)];
            if (string.IsNullOrEmpty(slot.ActionId) || !db.TryGetAction(slot.ActionId, out var action))
            {
                return "빈 칸";
            }

            var night = calendar.Phase == DayPhase.Night;
            if (action.IsExpedition) return night ? "탐험 밤" : "탐험 낮";
            if (action.IsRest) return slot.ForcedRest ? "강제 휴식" : night ? "휴식 밤" : "휴식 낮";
            return action.Category.ToString();
        }

        /// <summary>지금까지 뜬 이벤트 수 (같은 이벤트를 여러 번 보면 그만큼).</summary>
        private static int EventsShown(GameState state) => state.Events.Records.Values.Sum(r => r.Count);

        /// <summary>한 주 이벤트 흐름 (서사 보강 9번): 칸마다 뜬 수를 받아 이벤트 칸 수·가장 긴 연속을 센다.</summary>
        private sealed class EventTrack
        {
            private int _run;
            public int Slots;
            public int Longest;
            public int InSlots;

            public void Slot(int shown)
            {
                InSlots += Math.Max(0, shown);
                if (shown > 0)
                {
                    Slots++;
                    _run++;
                    Longest = Math.Max(Longest, _run);
                }
                else
                {
                    _run = 0;
                }
            }
        }

        /// <summary>한 주 스트레스 흐름: 칸마다 값을 받아 최고·평균·오르내림을 센다.</summary>
        private sealed class StressTrack
        {
            private readonly int _start;
            private int _last;
            private int _peak;
            private int _sum;
            private int _count;
            private int _up;
            private int _down;

            public StressTrack(int start)
            {
                _start = start;
                _last = start;
                _peak = start;
            }

            public void Step(int value, bool slot)
            {
                var d = value - _last;
                if (d > 0) _up += d; else _down -= d;
                _last = value;
                _peak = Math.Max(_peak, value);
                if (slot)
                {
                    _sum += value;
                    _count++;
                }
            }

            public void Fill(BotWeekSample sample)
            {
                sample.StressStart = _start;
                sample.StressPeak = _peak;
                sample.StressMean = _count == 0 ? _start : (int)Math.Round(_sum / (double)_count);
                sample.StressUp = _up;
                sample.StressDown = _down;
            }
        }

        private static BotWeekSample Sample(GameState state, int week, IDefinitionDatabase db)
        {
            var b = state.Base;
            var v = state.Player.Vitals;
            var joined = state.Npcs.Where(n => n.Value.Status == NpcStatus.Joined).ToList();
            return new BotWeekSample
            {
                Companions = joined.Count,
                CompanionsInjured = joined.Count(n => n.Value.InjuredWeeks > 0),
                CompanionsMinor = joined.Count(n => n.Value.MinorWoundWeeks > 0),
                CompanionsOnAptitude = joined.Count(n => RoleRules.HasAptitude(db.Balance, n.Key, n.Value.Role) && RoleRules.IsActive(state, n.Key, db.Balance)),
                PurifierTier = state.Flags.Contains(PurifyRules.FlagAutoPurifier) ? 3
                    : state.Flags.Contains(PurifyRules.FlagBoilStation) ? 2
                    : state.Flags.Contains(PurifyRules.FlagSandFilter) ? 1 : 0,
                Scarecrow = ScarecrowRules.IsStanding(state),
                Week = week,
                Food = b.GetResource(ResourceType.Food),
                Water = b.GetResource(ResourceType.Water),
                RawWater = b.GetResource(ResourceType.RawWater),
                Cleanliness = v.Cleanliness,
                Injured = state.Flags.Contains("INJURED") ? 1 : 0,
                Medicine = b.GetResource(ResourceType.Medicine),
                Fuel = b.GetResource(ResourceType.Fuel),
                Materials = b.GetResource(ResourceType.Materials),
                Hp = v.Hp,
                Stress = v.Stress,
                Fatigue = v.Fatigue,
                Infection = v.Infection,
                SleepDebt = state.Player.SleepDebt,
                TeacherInfection = state.Teacher.InfectionProgress,
                Threat = b.Threat,
                Defense = b.Defense,
            };
        }

        private static void Finish(BotRunResult result, GameState state, IDefinitionDatabase db)
        {
            var ending = EndingResolver.Resolve(state, db);
            result.Status = state.Status;
            result.EndWeek = state.Calendar.Week;
            result.EndCause = state.EndCause ?? "";
            result.EndingId = ending.Ending?.Id ?? "";
            result.EndingCategory = ending.Ending?.Category;
            result.RescueId = ending.PieceId(EndingAct.Rescue);
            result.ReflectionId = ending.PieceId(EndingAct.Reflection);
            result.Raids = state.Exploration.Raids;
            result.RaidsRepelled = state.Exploration.RaidsRepelled;
            result.Intrusions = state.Exploration.Intrusions;
            result.IntrusionsLost = state.Exploration.IntrusionsLost;
            result.Companions = state.Npcs.Count(n => n.Value.Status == NpcStatus.Joined && !CatRules.IsCat(n.Key));
            result.Cat = CatRules.IsHome(state);
            result.Events = state.Events.Records.Count;
            foreach (var record in state.Events.Records)
            {
                result.EventRecords[record.Key] = (record.Value.Count, record.Value.LastWeek);
                result.EventKinds[record.Key] = db.TryGetEvent(record.Key, out var def) ? def.Kind.ToString() : "?";
            }

            var flags = state.Flags;
            result.TeacherReinfected = state.Teacher.Reinfected;
            result.TeacherAlive = state.Teacher.Alive;
            result.TeacherBloodKnown = flags.Contains("TEACHER_BLOOD_KNOWN");
            result.NeededBloodPack = flags.Contains("NEED_BLOOD_PACK");
            result.GotBloodPack = flags.Contains("BLOOD_PACK") || flags.Contains("ENC_BLOOD_FRIDGE_TAKE");
            result.CureAttempted = flags.Contains("CURE_ATTEMPTED");
            result.TeacherCured = flags.Contains(InfectionRules.FlagTeacherCured);
            result.FinalChoice = string.Join("+", FinalChoiceFlags.Where(flags.Contains));
            result.Cds = CdRules.Count(state);
            result.Illness.Medicine = state.Records.MedicineOnIllness;
            result.ClubSessions = state.Npcs.Values.Sum(n => n.ClubCounts.Values.Sum());
            result.ClubScenes = state.Flags.Count(f => f.StartsWith("CLUB_BOND_", StringComparison.Ordinal));

            var context = EventContext.FromCalendar(state);
            foreach (var candidate in db.Extras.Endings.Where(e => e.Category != Definitions.EndingCategory.Bad))
            {
                result.EndingCatalog.Add((candidate.Id, candidate.Act));
                // '또는' 조건(AltConditions)도 조건을 채운 것으로 센다
                if (ConditionEvaluator.IsMet(state, candidate.Condition, context, db.Balance)
                    || candidate.AltConditions.Any(alt => ConditionEvaluator.IsMet(state, alt, context, db.Balance)))
                {
                    result.EligibleEndings.Add(candidate.Id);
                }
            }

            foreach (var key in ConditionEvaluator.RecordKeys)
            {
                result.Records[key] = ConditionEvaluator.ValueOf(state, ValueKind.Record, key);
            }

            foreach (var (name, kind, key) in TrackedValues())
            {
                try
                {
                    result.FinalValues[name] = ConditionEvaluator.ValueOf(state, kind, key);
                }
                catch (ArgumentException)
                {
                    // 지원하지 않는 키는 건너뛴다
                }
            }

            foreach (var flag in TrackedFlagIds.Where(flags.Contains))
            {
                result.TrackedFlags.Add(flag);
            }
        }

        /// <summary>프롤로그 선택: 묶음 문항은 묶음마다 하나, 나머지 문항은 선택지 하나를 무작위로.</summary>
        public static List<(string Question, string Option)> PickPrologue(PrologueDef prologue, BotConfigDef config, IRandomService random)
        {
            var picks = new List<(string, string)>();
            if (prologue == null)
            {
                return picks;
            }

            foreach (var question in prologue.Questions)
            {
                var group = config.PrologueGroups.FirstOrDefault(g => g.QuestionId == question.Id);
                if (group != null)
                {
                    foreach (var set in group.Sets.Where(s => s.Count > 0))
                    {
                        picks.Add((question.Id, set[random.Range(0, set.Count - 1)]));
                    }
                }
                else if (question.Options.Count > 0)
                {
                    picks.Add((question.Id, question.Options[random.Range(0, question.Options.Count - 1)].Id));
                }
            }

            return picks;
        }

        /// <summary>실행마다 같은 값 (string.GetHashCode는 실행마다 달라질 수 있다).</summary>
        public static int StableHash(string text)
        {
            unchecked
            {
                var hash = 17;
                foreach (var c in text ?? "")
                {
                    hash = hash * 31 + c;
                }

                return hash;
            }
        }
    }
}
