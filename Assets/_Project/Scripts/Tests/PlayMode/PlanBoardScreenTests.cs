using System.Collections;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Planning;
using ApoGirl.Core.State;
using ApoGirl.Presentation.App;
using ApoGirl.Presentation.Screens;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>계획 보드 화면 (Docs/PLAN_BOARD_REVIEW.md P0~P3): 요일 줄, 고정된 설명 칸, 살필 것, 카드를 들었을 때 칸 밝히기.</summary>
    public sealed class PlanBoardScreenTests
    {
        private VisualElement _root;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            HubScreen.AutoPlayOpening = true;
            yield return null;
        }

        private IEnumerator OpenBoard()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            yield return WaitForScene(GameApp.TitleScene);
            HubScreen.AutoPlayOpening = false;
            var session = GameApp.Session;
            session.NewGame(77);
            var state = session.State;
            state.Calendar.Week = 8;
            state.Flags.Add("LOC_SCHOOL_DAY");
            state.Flags.Add("NIGHT_RUNS");
            foreach (var slot in state.Plan.Slots)
            {
                slot.Locked = false;
                slot.ForcedRest = false;
                slot.ActionId = "";
            }

            state.Base.SetResource(ResourceType.Food, 0);
            state.Base.SetResource(ResourceType.Water, 0);
            state.Base.SetResource(ResourceType.Materials, 3);
            state.Player.Vitals.Hp = 20;
            GameApp.GoTo(GameApp.HubScene);
            yield return WaitForScene(GameApp.HubScene);
            for (var i = 0; i < 5; i++) yield return null;
            _root = Object.FindAnyObjectByType<HubScreen>().GetComponent<UIDocument>().rootVisualElement;
            Assert.IsTrue(session.IsPlanning, "계획 단계");
            Submit(_root.Q<Button>("plan-open-button"));
            yield return new WaitForSecondsRealtime(0.5f);
        }

        [UnityTest]
        public IEnumerator Board_ShowsWeekdays_Alerts_AndKeepsMemoHeight()
        {
            yield return OpenBoard();
            foreach (var head in _root.Query(className: "planner-day").ToList())
            {
                Assert.Greater(head.layout.height, 15f, "요일 이름이 보인다: " + ((Label)head).text);
                Assert.Greater(head.parent.layout.height, 15f, "요일 줄 높이");
            }

            var alerts = _root.Q("board-alerts").Query<Button>().ToList();
            Assert.IsTrue(alerts.Any(a => a.name == "alert-low_hp"), string.Join(",", alerts.Select(a => a.name)));
            Assert.IsTrue(alerts.Any(a => a.name == "alert-food_short"));
            Assert.AreEqual(1, _root.Query(className: "day-mark").Where(m => m.ClassListContains("food") && !m.ClassListContains("hidden")).ToList().Count, "식량이 바닥나는 날 하나");

            GameApp.Session.Recommend(true);
            yield return new WaitForSecondsRealtime(0.5f);
            var memo = _root.Q("teacher-memo");
            var detail = _root.Q("slot-detail");
            var side = _root.Q("plan-side");
            Assert.LessOrEqual(_root.Q("plan-buttons").worldBound.yMax, side.worldBound.yMax + 1f, "옆판 아래 단추가 판 밖으로 밀리지 않는다");
            var before = (memo.layout.height, detail.layout.height);
            foreach (var cell in _root.Query(className: "slot").ToList())
            {
                Enter(cell);
                yield return null;
                yield return null;
                Assert.AreEqual(before.Item1, memo.layout.height, 0.5f, "메모 높이");
                Assert.AreEqual(before.Item2, detail.layout.height, 0.5f, "설명 칸 높이");
                Leave(cell);
            }
        }

        [UnityTest]
        public IEnumerator HeldCard_LightsSlots_ExplainsPlacing_AndRightClickDropsIt()
        {
            yield return OpenBoard();
            var session = GameApp.Session;
            Submit(_root.Q<Button>("tab-Daily"));
            yield return null;
            Submit(_root.Q<Button>("card-" + session.Definitions.Balance.NightRestActionId));
            yield return null;

            var cells = _root.Query(className: "slot").ToList();   // 화면 차례: 낮 7칸, 밤 7칸
            Assert.IsTrue(cells.Take(7).All(c => c.ClassListContains("drop-bad") && !c.ClassListContains("drop-ok")), "밤 휴식은 낮 칸에 못 놓는다");
            Assert.IsTrue(cells.Skip(7).All(c => c.ClassListContains("drop-ok")), "밤 칸은 밝다");
            var hint = _root.Q<Label>("board-hint");
            Assert.IsTrue(hint.ClassListContains("holding"));

            var detail = _root.Q<Label>("slot-detail");
            Enter(cells[0]);
            StringAssert.Contains(ApoGirl.Presentation.Text.Loc.T("plan.edit_wrong_slot"), detail.text);
            Leave(cells[0]);
            Enter(cells[7]);
            var placing = detail.text;
            Assert.IsEmpty(session.State.Plan.Slots[1].ActionId, "올려 보기만 했다");
            StringAssert.Contains(ApoGirl.Presentation.Text.Loc.Action(session.Definitions.Balance.NightRestActionId), placing);
            Leave(cells[7]);

            // 우클릭: 칸을 비우지 않고 카드만 내려놓는다
            session.SetSlot(1, session.Definitions.Balance.NightRestActionId);
            yield return null;
            RightDown(cells[7]);
            yield return null;
            Assert.AreEqual(session.Definitions.Balance.NightRestActionId, session.State.Plan.Slots[1].ActionId);
            Assert.IsFalse(hint.ClassListContains("holding"));
            Assert.IsFalse(cells.Any(c => c.ClassListContains("drop-ok") || c.ClassListContains("drop-bad")));

            // 빈손의 우클릭은 예전처럼 비운다
            RightDown(cells[7]);
            yield return null;
            Assert.IsEmpty(session.State.Plan.Slots[1].ActionId);
        }

        [UnityTest]
        public IEnumerator DietTag_OpensDietOnly_WithoutRunningTheWeek()
        {
            yield return OpenBoard();
            Submit(_root.Q<Button>("alert-food_short"));
            yield return null;
            var sheet = _root.Q("give-sheet");
            Assert.IsFalse(sheet.ClassListContains("hidden"));
            Assert.AreEqual(1, _root.Q("give-buttons").childCount, "돌아가기만");
            Submit(_root.Q("give-buttons").Q<Button>());
            yield return null;
            Assert.IsTrue(sheet.ClassListContains("hidden"));
            Assert.IsTrue(GameApp.Session.IsPlanning);
        }

        private static void Submit(Button button)
        {
            Assert.IsNotNull(button);
            using (var e = NavigationSubmitEvent.GetPooled())
            {
                e.target = button;
                button.SendEvent(e);
            }
        }

        private static void Enter(VisualElement cell)
        {
            using (var e = PointerEnterEvent.GetPooled(new Event { type = EventType.MouseMove, mousePosition = cell.worldBound.center }))
            {
                e.target = cell;
                cell.SendEvent(e);
            }
        }

        private static void Leave(VisualElement cell)
        {
            using (var e = PointerLeaveEvent.GetPooled(new Event { type = EventType.MouseMove, mousePosition = Vector2.zero }))
            {
                e.target = cell;
                cell.SendEvent(e);
            }
        }

        private static void RightDown(VisualElement cell)
        {
            using (var e = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, button = 1, mousePosition = cell.worldBound.center }))
            {
                e.target = cell;
                cell.SendEvent(e);
            }
        }

        private static IEnumerator WaitForScene(string name)
        {
            for (var i = 0; i < 600 && SceneManager.GetActiveScene().name != name; i++) yield return null;
            Assert.AreEqual(name, SceneManager.GetActiveScene().name);
        }
    }
}
