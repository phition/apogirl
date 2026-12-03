using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Systems.Save;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 동료·선생님의 병 (Docs/PROPOSAL_ILLNESS.md 6절, P3): 고양이는 앓지 않음, 옮음(외출·격리 제외, 간호 반), 간호 첫날 −1,
    /// 몸살은 외출 다음 아침만, 역할 반·외출 쉼·격리, 배분 화면 약(병값·부상과 고르기), 약 아끼기, 오래 앓으면 호감, 선생님, 세이브 v20.
    /// </summary>
    public sealed class CompanionIllnessTests
    {
        private const string Flu = "FLU";
        private const string Ache = "ACHE";
        private const string FoodPoison = "FOOD_POISON";
        private const string A = "NPC_DOHYEON";
        private const string B = "NPC_BYSTANDER";
        private const string Nurse = "NPC_NURSE";

        private static GameState Make(BalanceConfig balance, int week = 20)
        {
            var state = NewGameFactory.Create(balance, 3);
            state.Calendar.Week = week;
            state.Calendar.Day = 1;
            state.Difficulty = "";
            state.Base.Weather = WeatherType.Clear;
            state.Player.Vitals.Cleanliness = balance.VitalMax;
            state.Player.Vitals.Fatigue = 0;
            state.Events.Records[balance.OpeningEventId] = new EventRecord { Count = 1, LastWeek = 1 };
            state.Npcs[A] = new NpcState { Status = NpcStatus.Joined, Affinity = 30 };
            state.Npcs[B] = new NpcState { Status = NpcStatus.Joined, Affinity = 30 };
            return state;
        }

        private static IllnessDef Def(BalanceConfig balance, string id) => IllnessRules.Find(balance, id);

        [Test]
        public void Cat_NeverFallsIll()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 48);
            state.Npcs["NPC_CAT"] = new NpcState { Status = NpcStatus.Joined };
            Assert.IsFalse(CompanionIllnessRules.People(state, balance).Contains("NPC_CAT"));
            Assert.IsFalse(CompanionIllnessRules.Start(state, balance, "NPC_CAT", Flu));
            Assert.IsNull(CompanionIllnessRules.Of(state, "NPC_CAT"));
            Assert.IsTrue(CompanionIllnessRules.Start(state, balance, A, Flu));
            Assert.AreEqual(0f, CompanionIllnessRules.Chance(state, balance, Def(balance, Flu), "NPC_CAT"));
        }

        [Test]
        public void FluSpreads_PerSickPerson_ExceptAwayAndIsolated_NurseHalves()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 20);   // 독감 철이 아니어도 옮는다
            var flu = Def(balance, Flu);
            Assert.AreEqual(0f, IllnessRules.Chance(state, balance, flu));

            CompanionIllnessRules.Start(state, balance, A, Flu);
            Assert.AreEqual(flu.SpreadPerPerson, IllnessRules.Chance(state, balance, flu), 1e-5f, "앓는 사람 하나");
            Assert.AreEqual(flu.SpreadPerPerson, CompanionIllnessRules.Chance(state, balance, flu, B), 1e-5f, "동료에게도");
            Assert.AreEqual(0f, CompanionIllnessRules.Chance(state, balance, flu, A), "자기 자신은 세지 않는다 (앓는 중엔 굴리지도 않는다)");

            CompanionIllnessRules.Start(state, balance, GiveRules.TeacherId, Flu);
            Assert.AreEqual(flu.SpreadPerPerson * 2, IllnessRules.Chance(state, balance, flu), 1e-5f, "둘이면 둘만큼");

            state.Npcs[A].Away = true;
            Assert.AreEqual(flu.SpreadPerPerson, IllnessRules.Chance(state, balance, flu), 1e-5f, "외출 중인 사람은 세지 않는다");
            state.Npcs[A].Away = false;
            Assert.IsTrue(CompanionIllnessRules.SetIsolated(state, A, true));
            Assert.AreEqual(flu.SpreadPerPerson, IllnessRules.Chance(state, balance, flu), 1e-5f, "따로 쉬는 사람도");

            state.Npcs[Nurse] = new NpcState { Status = NpcStatus.Joined, Role = balance.IllNurseRoleId };
            Assert.IsTrue(CompanionIllnessRules.NurseActive(state, balance));
            Assert.AreEqual(flu.SpreadPerPerson * balance.IllNurseSpreadMultiplier, IllnessRules.Chance(state, balance, flu), 1e-5f, "간호가 있으면 반");

            CompanionIllnessRules.Start(state, balance, Nurse, FoodPoison);
            Assert.IsFalse(CompanionIllnessRules.NurseActive(state, balance), "간호하는 사람이 앓으면 효과 없음");
        }

        [Test]
        public void Isolation_OnlyWhileIll_EndsOnRecovery_AndStopsRoleAndOuting()
        {
            var balance = new BalanceConfig();
            var state = Make(balance);
            var npc = state.Npcs[A];
            npc.Role = balance.GuardRoleId;
            Assert.IsFalse(CompanionIllnessRules.SetIsolated(state, A, true), "앓지 않으면 따로 쉬게 할 수 없다");
            Assert.IsTrue(OutingRules.CanGoOut(npc, A, balance));

            CompanionIllnessRules.Start(state, balance, A, Flu);
            Assert.IsFalse(OutingRules.CanGoOut(npc, A, balance), "앓는 동료는 외출을 쉰다");
            Assert.IsTrue(RoleRules.IsActive(state, A, balance), "앓아도 역할은 한다 (효과 반)");
            Assert.IsTrue(CompanionIllnessRules.SetIsolated(state, A, true));
            Assert.IsFalse(RoleRules.IsActive(state, A, balance), "따로 쉬면 역할이 없다");

            CompanionIllnessRules.Clear(state, balance, A, immune: true);
            Assert.IsFalse(npc.Isolated, "나으면 돌아온다");
            Assert.IsTrue(RoleRules.IsActive(state, A, balance));
        }

        [Test]
        public void IllCompanion_RoleEffectHalved_OnceEvenIfStressed()
        {
            var extras = new DefinitionExtras
            {
                Roles = { new RoleDef { Id = "HOUSE", Modifiers = { new TraitModifier { Kind = TraitModifierKind.FoodSaving, Value = 1 } } } },
            };
            var db = new InMemoryDefinitionDatabase(new BalanceConfig(), TestContent.CreateActions(), new[] { TestContent.CreateModel() },
                TestContent.CreateItems(), new[] { TestContent.CreateLootTable() }, new[] { TestContent.CreateLocation() }, extras: extras);
            var balance = db.Balance;
            var state = TestContent.NewGame(db);
            state.Npcs[A] = new NpcState { Status = NpcStatus.Joined, Role = "", Affinity = 30 };
            var none = TraitRules.Sum(state, db, TraitModifierKind.FoodSaving);   // 역할 밖에서 오는 몫
            state.Npcs[A].Role = "HOUSE";
            var healthy = TraitRules.Sum(state, db, TraitModifierKind.FoodSaving) - none;
            Assert.Greater(healthy, 0f);
            CompanionIllnessRules.Start(state, balance, A, Flu);
            var ill = TraitRules.Sum(state, db, TraitModifierKind.FoodSaving) - none;
            Assert.AreEqual(healthy * balance.CompanionStressedRoleMultiplier, ill, 1e-4f);
            state.Npcs[A].Body.Stress = balance.VitalMax;
            Assert.AreEqual(ill, TraitRules.Sum(state, db, TraitModifierKind.FoodSaving) - none, 1e-4f, "스트레스와 겹쳐도 반 한 번");
            CompanionIllnessRules.SetIsolated(state, A, true);
            Assert.AreEqual(0f, TraitRules.Sum(state, db, TraitModifierKind.FoodSaving) - none, 1e-4f, "따로 쉬면 역할 효과가 없다");
        }

        [Test]
        public void Nurse_ShortensFirstMorning_ForPlayerToo()
        {
            var balance = new BalanceConfig();
            var plain = Make(balance);
            IllnessRules.Start(plain, balance, Flu, new StateDelta());
            IllnessRules.Morning(plain, balance, new StateDelta(), new FixedRandom(0.99));

            var nursed = Make(balance);
            nursed.Npcs[Nurse] = new NpcState { Status = NpcStatus.Joined, Role = balance.IllNurseRoleId };
            IllnessRules.Start(nursed, balance, Flu, new StateDelta());
            IllnessRules.Morning(nursed, balance, new StateDelta(), new FixedRandom(0.99));
            Assert.AreEqual(plain.Player.Illness.DaysLeft - balance.IllNurseDays, nursed.Player.Illness.DaysLeft, "간호: 첫 아침에 하루 더");
        }

        [Test]
        public void Ache_OnlyTheMorningAfterAnOuting_DoubleWhenStressed()
        {
            var balance = new BalanceConfig();
            var state = Make(balance);
            var ache = Def(balance, Ache);
            Assert.AreEqual(0f, CompanionIllnessRules.Chance(state, balance, ache, A), "동료에게는 피로가 없다");

            CompanionIllnessRules.OnOutingReturn(state, A);
            Assert.AreEqual(balance.IllCompanionAcheBase, CompanionIllnessRules.Chance(state, balance, ache, A), 1e-5f);
            state.Npcs[A].Body.Stress = balance.IllCompanionAcheStressAt;
            Assert.AreEqual(balance.IllCompanionAcheBase * balance.IllCompanionAcheStressMultiplier, CompanionIllnessRules.Chance(state, balance, ache, A), 1e-5f);

            CompanionIllnessRules.Morning(state, TestContent.CreateDatabase(), new StateDelta());
            Assert.IsFalse(CompanionIllnessRules.Of(state, A).Strained, "그 아침 한 번만");
        }

        [Test]
        public void CompanionMorning_StartsWithoutOmen_ThenRecovers_WithDailyStress()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Make(balance);
            CompanionIllnessRules.Start(state, balance, A, FoodPoison);
            Assert.AreEqual(balance.IllCompanionDailyStress, CompanionIllnessRules.DailyStress(state, balance, A));
            Assert.AreEqual(0, CompanionIllnessRules.DailyStress(state, balance, B));

            var recovered = false;
            for (var day = 0; day < 20 && !recovered; day++)
            {
                state.Calendar.Day = day % 7 + 1;
                var reports = CompanionIllnessRules.Morning(state, db, new StateDelta());
                recovered = reports.Any(r => r.Id == A && r.Report.Recovered == FoodPoison);
                Assert.IsTrue(reports.All(r => r.Report.Omen.Length == 0), "동료에게는 조짐이 없다");
            }

            Assert.IsTrue(recovered, "약 없이도 끝은 난다");
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, A));
            Assert.AreEqual(0f, CompanionIllnessRules.Chance(state, balance, Def(balance, FoodPoison), A), "나은 뒤 면역");
        }

        [Test]
        public void Give_MedicineCuresIllness_AtIllnessPrice_OrInjuryWhenChosen()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 48);
            state.Base.SetResource(ResourceType.Medicine, 3);
            CompanionIllnessRules.Start(state, balance, A, Flu);
            Assert.AreEqual(Def(balance, Flu).MedicineMild, GiveRules.MedicineCost(state, balance, A, null));
            Assert.IsTrue(GiveRules.Give(state, balance, A, GiveKind.Medicine, null, new StateDelta(), out _));
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, A));
            Assert.AreEqual(3 - Def(balance, Flu).MedicineMild, state.Base.GetResource(ResourceType.Medicine));
            Assert.AreEqual(30 + balance.GiveAffinityMedicineInjured, state.Npcs[A].Affinity);

            // 병과 부상을 다 가진 동료: 고른 쪽에만
            state.Base.SetResource(ResourceType.Medicine, 3);
            CompanionIllnessRules.Start(state, balance, B, FoodPoison);
            state.Npcs[B].InjuredWeeks = 2;
            Assert.IsFalse(GiveRules.MedicineTreatsIllness(state, B, null), "고르지 않으면 다친 데");
            Assert.IsTrue(GiveRules.Give(state, balance, B, GiveKind.Medicine, GiveRules.MedicineForInjury, new StateDelta(), out _));
            Assert.IsTrue(CompanionIllnessRules.IsIll(state, B));
            Assert.AreEqual(2 - balance.GiveMedicineInjuryWeeks, state.Npcs[B].InjuredWeeks);

            state.Calendar.Week++;
            state.Base.SetResource(ResourceType.Medicine, 0);
            Assert.AreEqual("give.blocked.no_medicine", GiveRules.Blocker(state, balance, B, GiveKind.Medicine, GiveRules.MedicineForIllness));
            state.Base.SetResource(ResourceType.Medicine, 1);
            Assert.IsTrue(GiveRules.Give(state, balance, B, GiveKind.Medicine, GiveRules.MedicineForIllness, new StateDelta(), out _));
            Assert.IsFalse(CompanionIllnessRules.IsIll(state, B));
        }

        [Test]
        public void SaveMedicine_NightRestLeavesIllnessAlone_ButInjuryStillTreated()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var rest = db.GetAction(TestContent.RestNight);
            var state = Make(balance);
            state.SaveMedicine = true;
            state.Flags.Add(balance.InjuredFlag);
            IllnessRules.Start(state, balance, FoodPoison, new StateDelta());
            state.Base.Resources[ResourceType.Medicine] = 5;
            ActionResolver.Resolve(state, rest, db, new FixedRandom(0.5), new StateDelta());
            Assert.IsFalse(InjuryRules.IsInjured(state, balance), "다친 데는 그대로 고친다");
            Assert.IsTrue(IllnessRules.IsIll(state), "병에는 약을 쓰지 않는다");

            state.SaveMedicine = false;
            ActionResolver.Resolve(state, rest, db, new FixedRandom(0.5), new StateDelta());
            Assert.IsFalse(IllnessRules.IsIll(state));
        }

        [Test]
        public void LongIllnessWithoutMedicine_LowersAffinity_UnlessGiven()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Make(balance);
            state.Base.SetResource(ResourceType.Medicine, 2);
            CompanionIllnessRules.Start(state, balance, A, Flu);
            CompanionIllnessRules.Of(state, A).DaysIll = balance.IllUntreatedDays;
            CompanionIllnessRules.ApplyWeekly(state, db, new StateDelta());
            Assert.AreEqual(30, state.Npcs[A].Affinity, "아직 3일을 넘지 않았다");

            CompanionIllnessRules.Of(state, A).DaysIll = balance.IllUntreatedDays + 1;
            CompanionIllnessRules.ApplyWeekly(state, db, new StateDelta());
            Assert.AreEqual(30 - balance.IllUntreatedAffinity, state.Npcs[A].Affinity);

            GiveRules.Log(state, A)["kind:" + GiveKind.Medicine] = state.Calendar.Week;
            CompanionIllnessRules.ApplyWeekly(state, db, new StateDelta());
            Assert.AreEqual(30 - balance.IllUntreatedAffinity, state.Npcs[A].Affinity, "이번 주에 약을 받았으면 그대로");
        }

        [Test]
        public void Teacher_IllWeakensMentor_AndFluAddsToInfection()
        {
            var db = TestContent.CreateDatabase();
            var balance = db.Balance;
            var state = Make(balance, 48);
            Assert.AreEqual(0, CompanionIllnessRules.MentorStageBonus(state, balance));
            CompanionIllnessRules.Start(state, balance, GiveRules.TeacherId, Flu);
            Assert.AreEqual(balance.IllTeacherMentorStages, CompanionIllnessRules.MentorStageBonus(state, balance));
            Assert.AreEqual(Def(balance, Flu).TeacherInfectionWeekly, CompanionIllnessRules.TeacherInfectionBonus(state, balance));

            state.Teacher.Reinfected = true;
            state.Teacher.Alive = true;
            state.Teacher.InfectionProgress = 10;
            InfectionRules.WeeklyTeacher(state, db);
            var withFlu = state.Teacher.InfectionProgress - 10;
            CompanionIllnessRules.Clear(state, balance, GiveRules.TeacherId, immune: false);
            state.Teacher.InfectionProgress = 10;
            InfectionRules.WeeklyTeacher(state, db);
            var without = state.Teacher.InfectionProgress - 10;
            Assert.Greater(withFlu, without, "그 몸에 독감까지 얹히면 병세가 빨리 간다");
        }

        [Test]
        public void SaveV20_KeepsCompanionIllness_Isolation_AndSaveMedicine()
        {
            var balance = new BalanceConfig();
            var state = Make(balance, 48);
            CompanionIllnessRules.Start(state, balance, A, Flu, severe: true);
            CompanionIllnessRules.SetIsolated(state, A, true);
            CompanionIllnessRules.Start(state, balance, GiveRules.TeacherId, FoodPoison);
            state.SaveMedicine = true;

            var serializer = new GameStateSerializer();
            var restored = serializer.Deserialize(serializer.Serialize(state));
            Assert.AreEqual(GameState.CurrentSaveVersion, restored.SaveVersion);
            Assert.AreEqual(Flu, restored.Npcs[A].Body.Illness.Id);
            Assert.AreEqual(IllnessStage.Severe, restored.Npcs[A].Body.Illness.Stage);
            Assert.IsTrue(restored.Npcs[A].Isolated);
            Assert.AreEqual(FoodPoison, restored.Teacher.Body.Illness.Id);
            Assert.IsTrue(restored.SaveMedicine);

            // v19 세이브: 새 칸이 없어도 앓지 않는 상태로 읽힌다
            var json = Newtonsoft.Json.Linq.JObject.Parse(serializer.Serialize(Make(balance)));
            json["SaveVersion"] = 19;
            json.Remove("SaveMedicine");
            foreach (var npc in json["Npcs"].Children<Newtonsoft.Json.Linq.JProperty>())
            {
                ((Newtonsoft.Json.Linq.JObject)npc.Value["Body"]).Remove("Illness");
                ((Newtonsoft.Json.Linq.JObject)npc.Value).Remove("Isolated");
            }

            var old = serializer.Deserialize(json.ToString());
            Assert.IsFalse(CompanionIllnessRules.IsIll(old, A));
            Assert.IsFalse(old.SaveMedicine);
            Assert.IsFalse(old.Npcs[A].Isolated);
        }
    }
}
