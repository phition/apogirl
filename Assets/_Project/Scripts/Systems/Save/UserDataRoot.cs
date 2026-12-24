using System;
using UnityEngine;

namespace ApoGirl.Systems.Save
{
    /// <summary>
    /// 사용자 파일(세이브·갤러리·음악실·PC통신·플레이 기록·밸런스 내보내기)이 놓이는 뿌리 폴더.
    /// 게임에서는 언제나 Application.persistentDataPath다. PlayMode 시험만 임시 폴더로 돌려,
    /// 시험 판이 사용자의 실제 세이브를 덮지 않게 한다. 사용자 파일을 쓰는 코드는 persistentDataPath 대신 이것을 쓴다.
    /// </summary>
    public static class UserDataRoot
    {
        private static string _redirected;

        /// <summary>지금 쓰는 뿌리 폴더.</summary>
        public static string Current => _redirected ?? Application.persistentDataPath;

        /// <summary>시험용 폴더로 돌려져 있는가 (이때는 온라인 게시판에도 접속하지 않는다 — 시험마다 익명 계정이 새로 생기지 않게).</summary>
        public static bool IsRedirected => _redirected != null;

        /// <summary>시험 전용: 이번 플레이가 끝날 때까지 다른 폴더를 쓴다.</summary>
        public static void Redirect(string directory)
        {
            if (string.IsNullOrEmpty(directory)) throw new ArgumentException("폴더가 비었다", nameof(directory));
            _redirected = directory;
        }

        // 도메인 리로드를 끈 상태에서도, 시험 뒤에 게임을 켜면 원래 폴더로 돌아온다
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _redirected = null;
        }
    }
}
