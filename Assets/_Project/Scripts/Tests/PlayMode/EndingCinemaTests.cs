using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Endings;
using ApoGirl.Core.State;
using ApoGirl.Presentation.App;
using ApoGirl.Presentation.Art;
using ApoGirl.Presentation.Dialogue;
using ApoGirl.Presentation.Screens;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>엔딩 컷씬: 설정 파일이 가리키는 그림이 있는지, 끝까지 넘어가는지, 제목이 이야기 뒤에 나오는지.</summary>
    public sealed class EndingCinemaTests
    {
        [System.Serializable]
        private sealed class Row
        {
            public string Id = "";
            public string Prefix = "";
            public string Image = "";
            public float ScaleFrom;
            public float ScaleTo;
            public float XFrom;
            public float XTo;
            public float YFrom;
            public float YTo;
        }

        [System.Serializable]
        private sealed class File
        {
            public string RescueScene = "";
            public Row[] Pieces = new Row[0];
            public Row[] Images = new Row[0];
            public Row[] Shots = new Row[0];
        }

        [Test]
        public void Config_PointsAtRealPictures_AndTheCameraStaysInsideThem()
        {
            var file = JsonUtility.FromJson<File>(Resources.Load<TextAsset>("Art/ending_cinema").text);
            Assert.IsNotNull(StoryArt.Story(file.RescueScene), file.RescueScene);
            Assert.Greater(file.Pieces.Length, 0);
            foreach (var row in file.Pieces.Concat(file.Images))
            {
                Assert.IsNotNull(StoryArt.Story(row.Image), row.Id + row.Prefix + " → " + row.Image);
            }

            foreach (var shot in file.Shots)
            {
                // 그림이 화면보다 큰 만큼만 움직인다 (넘으면 가장자리가 드러난다)
                Assert.LessOrEqual(Mathf.Max(Mathf.Abs(shot.XFrom), Mathf.Abs(shot.YFrom)), (shot.ScaleFrom - 1f) * 50f + 0.001f);
                Assert.LessOrEqual(Mathf.Max(Mathf.Abs(shot.XTo), Mathf.Abs(shot.YTo)), (shot.ScaleTo - 1f) * 50f + 0.001f);
            }
        }

        [UnityTest]
        [Timeout(240000)]
        public IEnumerator Rescue_PlaysThreeActs_ThenTitle_ThenRecord()
        {
            yield return OpenHub();
            var session = GameApp.Session;
            session.State.Status = GameStatus.Rescued;
            session.State.Npcs["NPC_DOHYEON"] = new NpcState { Status = NpcStatus.Joined };
            var result = EndingResolver.Resolve(session.State, session.Definitions);
            Assert.AreEqual(3, result.Acts.Count);

            var seen = new List<string>();
            yield return Play(result, seen);
            Assert.AreEqual(3, seen.Count(s => s == "ending-act-name"), "막 이름 셋");
            Assert.AreEqual(1, seen.Count(s => s == "ending-title"));
            Assert.Greater(seen.IndexOf("ending-title"), seen.LastIndexOf("ending-line-center"), "엔딩 제목은 맺는 글 뒤에");
            Assert.Greater(seen.IndexOf("ending-epilogue-line"), seen.IndexOf("ending-title"), "명단은 제목 뒤에");
            Assert.AreEqual("ending-record-title", seen.Last());
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator Bad_HasNoActs_AndNamesItselfAtTheEnd()
        {
            yield return OpenHub();
            var session = GameApp.Session;
            session.State.Status = GameStatus.GameOver;
            var result = EndingResolver.Resolve(session.State, session.Definitions);
            Assert.IsTrue(result.IsBad);

            var seen = new List<string>();
            yield return Play(result, seen);
            CollectionAssert.DoesNotContain(seen, "ending-act-name");
            Assert.AreEqual("ending-line", seen.First());
            Assert.AreEqual("ending-record-title", seen.Last());
            Assert.AreEqual("ending-title", seen[seen.Count - 2]);
        }

        [UnityTest]
        [Timeout(240000)]
        public IEnumerator RescueScene_CoversTheHub_AndHandsOverToTheEnding()
        {
            yield return OpenHub();
            GameApp.Session.State.Status = GameStatus.Rescued;
            var hub = Object.FindAnyObjectByType<HubScreen>();
            var root = hub.GetComponent<UIDocument>().rootVisualElement;
            typeof(HubScreen).GetMethod("ShowEnd", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hub, new object[] { true });
            yield return null;
            Assert.IsNotNull(root.Q("rescue-scene"), "장면 그림이 허브를 덮는다");

            var dialogue = (DialogueView)typeof(HubScreen).GetField("_dialogueView", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hub);
            var options = root.Q("dialogue-options");
            for (var guard = 0; guard < 20000 && root.Q("ending-view") == null; guard++)
            {
                Assert.IsNotNull(root.Q("rescue-scene"), "엔딩이 열릴 때까지 허브가 비치지 않는다");
                var button = options.Query<Button>().First();
                if (button != null)
                {
                    using (var submit = NavigationSubmitEvent.GetPooled())
                    {
                        submit.target = button;
                        button.SendEvent(submit);
                    }
                }
                else
                {
                    dialogue.Advance();
                }

                yield return null;
            }

            Assert.IsNotNull(root.Q("ending-view"));
            Assert.IsNull(root.Q("rescue-scene"));
        }

        /// <summary>계속 눌러 끝까지 넘기며, 새로 나온 글의 모양 이름을 차례로 모은다.</summary>
        private static IEnumerator Play(EndingResult result, List<string> seen)
        {
            var root = Object.FindAnyObjectByType<HubScreen>().GetComponent<UIDocument>().rootVisualElement;
            var view = new EndingView(root, GameApp.Session.State, result, true, () => { });
            var known = new HashSet<Label>();
            var classes = new[] { "ending-act-name", "ending-line", "ending-line-center", "ending-title", "ending-epilogue-line", "ending-record-title" };
            for (var guard = 0; guard < 20000; guard++)
            {
                foreach (var name in classes)
                {
                    foreach (var label in root.Query<Label>(className: name).ToList())
                    {
                        if (known.Add(label)) seen.Add(name);
                    }
                }

                if (view.RecordShown) break;
                view.Advance();
                yield return null;
            }

            Assert.IsTrue(view.RecordShown, "기록 화면까지 넘어간다");
            root.Q("ending-view").RemoveFromHierarchy();
        }

        private static IEnumerator OpenHub()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
            yield return WaitScene(GameApp.TitleScene);
            HubScreen.AutoPlayOpening = false;
            GameApp.Session.NewGame(4242);
            GameApp.GoTo(GameApp.HubScene);
            yield return WaitScene(GameApp.HubScene);
            yield return null;
            yield return null;
        }

        private static IEnumerator WaitScene(string name)
        {
            for (var i = 0; i < 600 && SceneManager.GetActiveScene().name != name; i++) yield return null;
        }
    }
}
