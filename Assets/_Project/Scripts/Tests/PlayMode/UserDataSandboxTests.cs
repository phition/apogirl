using System.Collections;
using System.IO;
using ApoGirl.Presentation.App;
using ApoGirl.Presentation.Screens;
using ApoGirl.Systems.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>시험이 사용자의 실제 세이브 폴더와 온라인 계정을 건드리지 않는지.</summary>
    public sealed class UserDataSandboxTests
    {
        [UnityTest]
        public IEnumerator BootSession_SavesIntoSandbox_NotUserFolder()
        {
            Assert.IsTrue(UserDataRoot.IsRedirected, "시험 중에는 임시 폴더를 써야 함");
            Assert.AreNotEqual(Path.GetFullPath(Application.persistentDataPath), Path.GetFullPath(UserDataRoot.Current));

            SceneManager.LoadScene("Boot");
            for (var i = 0; i < 300 && SceneManager.GetActiveScene().name != GameApp.TitleScene; i++)
            {
                yield return null;
            }

            Assert.IsNotNull(GameApp.Session, "Boot가 세션을 만들어야 함");

            // 파일이 실제로 임시 폴더에 생기는지: 앞 시험이 남긴 것을 지우고 저장해 본다
            var auto = Path.Combine(UserDataRoot.Current, "Saves", SaveService.AutoSlot + ".json");
            if (File.Exists(auto))
            {
                File.Delete(auto);
            }

            GameApp.Session.NewGame(20261224);
            GameApp.Session.Save(SaveService.AutoSlot);
            Assert.IsTrue(File.Exists(auto), "자동 저장은 임시 폴더에: " + auto);
        }

        [Test]
        public void OnlineBoard_StaysOffline()
        {
            Assert.IsFalse(new BbsOnline().Available, "시험 중에는 온라인 게시판에 접속하지 않아야 함");
        }
    }
}
