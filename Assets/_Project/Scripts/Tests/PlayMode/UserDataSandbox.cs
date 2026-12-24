using System;
using System.IO;
using ApoGirl.Systems.Save;
using NUnit.Framework;
using UnityEngine;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>
    /// PlayMode 시험 전체에 한 번: 사용자 파일을 프로젝트의 Temp 아래 임시 폴더에 쓰게 한다.
    /// 이것이 없으면 Boot 씬을 띄우는 시험이 사용자의 자동 저장(auto.json)을 시험 판으로 덮는다.
    /// </summary>
    [SetUpFixture]
    public sealed class UserDataSandbox
    {
        private string _directory;

        [OneTimeSetUp]
        public void Redirect()
        {
            _directory = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Temp", "PlayModeUserData", Guid.NewGuid().ToString("N")));
            Directory.CreateDirectory(_directory);
            UserDataRoot.Redirect(_directory);
        }

        /// <summary>폴더만 치운다. 플레이가 끝나는 동안 뭔가 더 쓰더라도 사용자 폴더로 가지 않게, 돌려 둔 것은 그대로 둔다 (다음 플레이가 시작될 때 풀린다).</summary>
        [OneTimeTearDown]
        public void CleanUp()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }
    }
}
