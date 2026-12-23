using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>인원에 맞춘 그림의 출연자: 거점에 있는 사람 · 옥상에 모인 사람 · 헬기에 탄 사람.</summary>
    public sealed class SceneCastTests
    {
        private static GameState NewState() => NewGameFactory.Create(new BalanceConfig(), 3);

        private static NpcState Joined() => new NpcState { Status = NpcStatus.Joined };

        [Test]
        public void Base_IsTeacherAndJoinedCompanionsWhoAreHome()
        {
            var state = NewState();
            CollectionAssert.AreEqual(new[] { BoardingRules.Teacher }, SceneCastRules.Of(state, SceneCast.Base));

            state.Npcs[BoardingRules.Nurse] = Joined();
            state.Npcs[BoardingRules.Dohyeon] = Joined();
            state.Npcs[BoardingRules.Dohyeon].Away = true;
            state.Npcs[BoardingRules.Bystander] = Joined();
            state.Npcs[BoardingRules.Bystander].Isolated = true;
            state.Npcs[BoardingRules.Ringleader] = new NpcState { Status = NpcStatus.Left };
            state.Npcs[BoardingRules.Senior] = new NpcState { Status = NpcStatus.Met };
            CollectionAssert.AreEqual(new[] { BoardingRules.Teacher, BoardingRules.Nurse }, SceneCastRules.Of(state, SceneCast.Base),
                "외출·격리·떠남·아직 합류 전은 뺀다");
        }

        [Test]
        public void Base_DropsTheTeacher_WhenAnyAbsentFlagIsUp()
        {
            var state = NewState();
            var flags = new[] { "TEACHER_APART", "TEACHER_BEDRIDDEN" };
            CollectionAssert.Contains(SceneCastRules.Of(state, SceneCast.Base, flags), BoardingRules.Teacher);
            state.Flags.Add("TEACHER_BEDRIDDEN");
            CollectionAssert.DoesNotContain(SceneCastRules.Of(state, SceneCast.Base, flags), BoardingRules.Teacher);
        }

        [Test]
        public void Rescue_GatheredKeepsTheOnesWhoStay_BoardingDoesNot()
        {
            var state = NewState();
            state.Flags.Add(InfectionRules.FlagTeacherCured);
            state.Flags.Add(BoardingRules.FlagJunJoins);
            foreach (var id in BoardingRules.CompanionIds)
            {
                state.Npcs[id] = Joined();
            }

            state.Flags.Add(BoardingRules.FlagStayTeachers);
            var gathered = SceneCastRules.Of(state, SceneCast.Gathered);
            var boarding = SceneCastRules.Of(state, SceneCast.Boarding);
            CollectionAssert.DoesNotContain(gathered, BoardingRules.Player, "주인공은 늘 그려져 있다");
            Assert.AreEqual(8, gathered.Count);
            CollectionAssert.AreEquivalent(new[] { BoardingRules.Teacher, BoardingRules.Nurse }, gathered.Except(boarding));
        }

        [Test]
        public void Rescue_LeavesTheUncuredTeacherOut()
        {
            var state = NewState();
            CollectionAssert.AreEqual(new[] { BoardingRules.Friend }, SceneCastRules.Of(state, SceneCast.Boarding));
        }
    }
}
