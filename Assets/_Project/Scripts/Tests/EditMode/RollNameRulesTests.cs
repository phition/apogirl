using ApoGirl.Core.Definitions;
using ApoGirl.Core.Effects;
using ApoGirl.Core.Expedition;
using ApoGirl.Core.Rules;
using ApoGirl.Core.State;
using NUnit.Framework;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>출석부의 이름 (RollNameRules, 기획 PROPOSAL_NARRATIVE_FILL 7절): 결과 카드 한 줄로 한 번만.</summary>
    public sealed class RollNameRulesTests
    {
        private static GameState State(int week, bool readTogether)
        {
            var state = new GameState();
            state.Calendar.Week = week;
            if (readTogether)
            {
                state.Events.ChoiceLog.Add(new BalanceConfig().RollNameNeedChoice);
            }

            return state;
        }

        [Test]
        public void FoundOnce_AfterReadingTogether_InAct2_FromListedLocation()
        {
            var balance = new BalanceConfig();
            var state = State(balance.RollNameWeekMin, true);
            var before = state.Player.Hidden.Humanity;
            var result = new ExpeditionResult { Status = ExtractStatus.Extracted };

            Assert.IsTrue(RollNameRules.OnExpedition(state, balance, balance.RollNameLocations[0], result, new StateDelta()));
            Assert.IsTrue(state.Flags.Contains(balance.RollNameFlag));
            Assert.AreEqual(before + balance.RollNameHumanity, state.Player.Hidden.Humanity);

            // 두 번째는 없다
            Assert.IsFalse(RollNameRules.OnExpedition(state, balance, balance.RollNameLocations[0], result, new StateDelta()));
        }

        [Test]
        public void NotFound_WithoutChoice_TooEarly_OtherPlace_OrDown()
        {
            var balance = new BalanceConfig();
            var ok = new ExpeditionResult { Status = ExtractStatus.Extracted };
            var place = balance.RollNameLocations[0];

            Assert.IsFalse(RollNameRules.OnExpedition(State(balance.RollNameWeekMin, false), balance, place, ok, new StateDelta()));
            Assert.IsFalse(RollNameRules.OnExpedition(State(balance.RollNameWeekMin - 1, true), balance, place, ok, new StateDelta()));
            Assert.IsFalse(RollNameRules.OnExpedition(State(balance.RollNameWeekMin, true), balance, "LOC_SCHOOL_DAY", ok, new StateDelta()));
            Assert.IsFalse(RollNameRules.OnExpedition(State(balance.RollNameWeekMin, true), balance, place,
                new ExpeditionResult { Status = ExtractStatus.Down }, new StateDelta()));
        }
    }
}
