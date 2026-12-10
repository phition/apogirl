using ApoGirl.Exploration.Runtime;
using NUnit.Framework;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>
    /// 좀비 겉모습 섞기 (exploration_art.json ZombieLooks): 교실동의 배회 좀비 일부가 교복 남학생 그림을 쓴다.
    /// 종류(소리·능력치)는 그대로이고 그림 접두어만 바뀐다. 다른 지역·다른 종류는 원래 그림.
    /// </summary>
    public sealed class ZombieLookTests
    {
        private static readonly string[] Poses = { "idle_", "walk_", "chase_", "hit_", "pushed_", "stun_", "dormant_", "sleep_", "down_" };

        [Test]
        public void School_Wanderer_MixesStudentLook_ByRoll()
        {
            Assert.AreEqual("student", ExplorationArt.ZombieLook("wanderer", "LOC_SCHOOL_INTERIOR", 0.0), "굴린 값이 확률 안이면 교복 남학생");
            Assert.AreEqual("wanderer", ExplorationArt.ZombieLook("wanderer", "LOC_SCHOOL_INTERIOR", 0.99), "확률 밖이면 원래 그림 — 섞여 나온다");
        }

        [Test]
        public void OtherPlacesAndKinds_KeepTheirOwnLook()
        {
            Assert.AreEqual("wanderer", ExplorationArt.ZombieLook("wanderer", "LOC_STORE", 0.0), "교실동 밖에는 교복 좀비가 없다");
            Assert.AreEqual("listener", ExplorationArt.ZombieLook("listener", "LOC_SCHOOL_INTERIOR", 0.0));
            Assert.AreEqual("watcher", ExplorationArt.ZombieLook("watcher", "LOC_SCHOOL_INTERIOR", 0.0));
        }

        [Test]
        public void StudentLook_HasEveryPoseTheWandererHas()
        {
            // 동작 프레임 수는 파일 수로 센다 — 묶음이 하나라도 빠지면 그 동작에서 그림이 사라진다
            foreach (var pose in Poses)
            {
                var expected = ExplorationArt.FrameCount("zombie_wanderer_" + pose, 0);
                Assert.Greater(expected, 0, pose);
                Assert.AreEqual(expected, ExplorationArt.FrameCount("zombie_student_" + pose, 0), pose);
            }
        }
    }
}
