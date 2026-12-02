using System.IO;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Events;
using ApoGirl.Core.Planning;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Systems.Content;
using NUnit.Framework;
using UnityEngine;

namespace ApoGirl.Tests.EditMode
{
    /// <summary>
    /// 방송 콘솔 (사용자 결정 2026-12-03): 전력 복구 뒤에 놓이는 전기 기기. 켜져 있어야 무전 청취를 하고 DJ 이벤트에서 응답할 수 있다.
    /// 정전·고장·전력 부족이면 응답 선택지가 막히고, 응답만 있는 이벤트에는 "듣기만 한다"가 나온다. 방송 송출 카드는 없앴다.
    /// </summary>
    public sealed class ConsoleTests
    {
        private static InMemoryDefinitionDatabase ContentDb()
        {
            var root = Path.GetDirectoryName(Application.dataPath) ?? "";
            var content = ContentJson.LoadFolder(Path.Combine(root, ContentJson.ContentFolder));
            return new InMemoryDefinitionDatabase(
                new BalanceConfig(), content.Actions, content.ExpeditionModels, content.Items, content.LootTables,
                null, content.Enemies, content.Events, content.Npcs,
                new DefinitionExtras
                {
                    Traits = content.Traits, Facilities = content.Facilities, Lines = content.Lines, Prologue = content.Prologue ?? new PrologueDef(),
                    Endings = content.Endings, Roles = content.Roles, StartBonuses = content.StartBonuses, Factions = content.Factions,
                });
        }

        /// <summary>전력을 되살린 판 (자전거 발전기 용량 3, 방송실 열림).</summary>
        private static GameState PoweredState(IDefinitionDatabase db, int capacity = 3)
        {
            var state = NewGameFactory.Create(db.Balance, 1);
            state.Calendar.Week = 30;
            FactionRules.EnsureInitialized(state, db);
            state.Flags.Add("POWER_RESTORED");
            state.Base.PowerRestored = true;
            state.Base.Resources[ResourceType.Power] = capacity;
            state.Base.Facilities["BROADCAST"] = 1;
            return state;
        }

        [Test]
        public void Console_IsInstalledWithPower_AndOffInBlackout()
        {
            var db = ContentDb();
            var state = NewGameFactory.Create(db.Balance, 1);
            Assert.IsFalse(PowerRules.IsPowered(state, db.Balance, "CONSOLE"), "전력 복구 전");

            state = PoweredState(db);
            Assert.IsTrue(PowerRules.IsPowered(state, db.Balance, "CONSOLE"), "전력 복구와 함께 놓인다 (DJ와 이어지기 전에도)");

            state.Flags.Add(PowerRules.FlagBroken);
            Assert.IsFalse(PowerRules.IsPowered(state, db.Balance, "CONSOLE"), "발전기 고장 = 정전");
        }

        [Test]
        public void ShippedRadio_NeedsConsoleOn_AndBroadcastCardsAreGone()
        {
            var db = ContentDb();
            Assert.IsFalse(db.Actions.Any(a => a.Id.StartsWith("ACT_BROADCAST_")), "방송 송출 카드는 없앴다");
            Assert.IsFalse(db.Events.Any(e => e.Id.StartsWith("EVT_BROADCAST_")), "방송 송출 이벤트도 없앴다");

            var radio = db.GetAction("ACT_SCOUT_RADIO");
            Assert.AreEqual("CONSOLE", radio.RequiresAppliance);
            var state = PoweredState(db);
            Assert.IsTrue(PlanEditing.IsUnlocked(state, db, radio));

            state.Base.Resources[ResourceType.Power] = 2;
            state.Flags.Add("SEARCHED_HOMEEC");   // 냉장고 1이 먼저 켜지면 콘솔(2)이 들어갈 자리가 없다
            Assert.IsFalse(PowerRules.Allows(state, db.Balance, radio), "콘솔이 꺼져 있으면 무전을 못 듣는다");

            state.Base.Resources[ResourceType.Power] = 3;
            Assert.IsTrue(PowerRules.Allows(state, db.Balance, radio));
            state.Flags.Add(PowerRules.FlagBroken);
            Assert.IsFalse(PowerRules.Allows(state, db.Balance, radio), "정전");
        }

        [Test]
        public void DjReplies_AreDisabledWithoutConsole_ListeningStaysOpen()
        {
            var db = ContentDb();
            var state = PoweredState(db);
            var context = EventContext.FromCalendar(state);
            var opening = db.Events.First(e => e.Id == "EVT_A3_OPENING");

            var on = EventResolver.Choices(state, opening, context, db.Balance);
            Assert.IsTrue(on.First(c => c.Id == "ANSWER").Enabled, "콘솔이 켜져 있으면 대답한다");

            state.Flags.Add(PowerRules.FlagBroken);
            var off = EventResolver.Choices(state, opening, context, db.Balance);
            var answer = off.First(c => c.Id == "ANSWER");
            Assert.IsFalse(answer.Enabled, "정전이면 대답하지 못한다");
            Assert.IsTrue(answer.ApplianceOff, "까닭은 기기");
            Assert.IsTrue(off.First(c => c.Id == "LISTEN_ONLY").Enabled, "듣기만은 늘 된다");
        }

        [Test]
        public void UbcCall_ShowsListenOnly_OnlyWhenConsoleIsOff()
        {
            var db = ContentDb();
            var state = PoweredState(db);
            var context = EventContext.FromCalendar(state);
            var call = db.Events.First(e => e.Id == "EVT_A3_UBC_CALL");

            var on = EventResolver.Choices(state, call, context, db.Balance);
            Assert.IsFalse(on.Any(c => c.Id == "NO_POWER"), "콘솔이 켜져 있으면 숨는다");
            Assert.IsTrue(on.Where(c => c.Id != "OFFER_HELP").All(c => c.Enabled));

            state.Flags.Add(PowerRules.FlagBroken);
            var off = EventResolver.Choices(state, call, context, db.Balance);
            Assert.IsTrue(off.Where(c => c.Id != "NO_POWER").All(c => !c.Enabled), "통화의 선택지는 모두 응답");
            Assert.IsTrue(off.First(c => c.Id == "NO_POWER").Enabled, "막히지 않게 듣기만 한다");
        }

        [Test]
        public void EveryEventWithOnlyReplies_HasAWayOut()
        {
            // 응답 선택지가 모두 막혀도 이벤트가 끝날 수 있어야 한다: 기기가 필요 없는 선택지가 하나는 있다
            var db = ContentDb();
            foreach (var ev in db.Events.Where(e => e.Choices.Any(c => !string.IsNullOrEmpty(c.RequiresAppliance))))
            {
                Assert.IsTrue(ev.Choices.Any(c => string.IsNullOrEmpty(c.RequiresAppliance)), ev.Id);
            }
        }
    }
}
