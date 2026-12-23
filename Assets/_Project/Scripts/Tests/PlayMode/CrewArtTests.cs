using System;
using System.Collections.Generic;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Rules;
using ApoGirl.Core.Simulation;
using ApoGirl.Core.State;
using ApoGirl.Presentation.Art;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace ApoGirl.Tests.PlayMode
{
    /// <summary>인원에 맞춰 사람을 얹는 그림 (crew_scenes.json): 그림·자리가 다 있는지, 있는 사람만 얹히는지.</summary>
    public sealed class CrewArtTests
    {
        private static GameState NewState() => NewGameFactory.Create(new BalanceConfig(), 3);

        private static GameState Everyone()
        {
            var state = NewState();
            state.Flags.Add(InfectionRules.FlagTeacherCured);
            state.Flags.Add(BoardingRules.FlagJunJoins);
            foreach (var id in BoardingRules.CompanionIds)
            {
                state.Npcs[id] = new NpcState { Status = NpcStatus.Joined };
            }

            return state;
        }

        [Test]
        public void Table_PointsAtRealPictures_AndKnownPeople()
        {
            var known = new HashSet<string>(BoardingRules.CompanionIds) { BoardingRules.Teacher, BoardingRules.Friend, BoardingRules.Jun };
            Assert.AreEqual(6, CrewArt.Data.Scenes.Length);
            foreach (var scene in CrewArt.Data.Scenes)
            {
                var ground = StoryArt.Story(scene.Image);
                Assert.IsNotNull(ground, scene.Image);
                Assert.AreEqual((CrewArt.Data.Width, CrewArt.Data.Height), (ground.width, ground.height), scene.Image);
                Assert.IsTrue(Enum.TryParse<SceneCast>(scene.Cast, out _), scene.Image + " Cast " + scene.Cast);
                Assert.Greater(scene.Slots.Length, 0, scene.Image);
                foreach (var layer in scene.People.Concat(scene.Fixed))
                {
                    var path = CrewArt.PathOf(scene, layer);
                    var art = StoryArt.Story(path);
                    Assert.IsNotNull(art, path);
                    Assert.AreEqual((layer.W, layer.H), ((float)art.width, (float)art.height), path + " 크기가 표와 다르다");
                    Assert.IsTrue(art.width % 4 == 0 && art.height % 4 == 0, path + " 4의 배수가 아니면 빌드에서 압축되지 않는다");
                }

                foreach (var person in scene.People)
                {
                    Assert.IsTrue(known.Contains(person.Who), scene.Image + " " + person.Who);
                }
            }
        }

        [Test]
        public void Everyone_FitsInEveryScene()
        {
            // 헬기는 정원이 8이라 한 명을 남긴 판이 가장 많다
            var seated = Everyone();
            seated.Flags.Add(BoardingRules.FlagStaySenior);
            foreach (var scene in CrewArt.Data.Scenes)
            {
                Enum.TryParse(scene.Cast, out SceneCast cast);
                var state = cast == SceneCast.Boarding ? seated : Everyone();
                var here = SceneCastRules.Of(state, cast, scene.TeacherAbsentFlags).Where(id => scene.People.Any(p => p.Who == id)).ToList();
                Assert.AreEqual(here.Count, CrewArt.CastOf(scene, state).Count, scene.Image + " 자리가 모자라 빠지는 사람이 있다");
            }
        }

        [Test]
        public void EveryCompanion_HasALayer_WhereverTheyCanStand()
        {
            foreach (var scene in CrewArt.Data.Scenes)
            {
                foreach (var id in BoardingRules.CompanionIds.Append(BoardingRules.Teacher))
                {
                    Assert.IsTrue(scene.People.Any(p => p.Who == id), scene.Image + "에 " + id + " 겹이 없다");
                }
            }
        }

        [Test]
        public void Place_FillsFrontSlotsFirst_AndKeepsTheHeroIn()
        {
            var scene = Array.Find(CrewArt.Data.Scenes, s => s.Image == "Crew/rescue_roof");
            var state = NewState();
            Assert.AreEqual(0, CrewArt.CastOf(scene, state).Count);
            CollectionAssert.AreEqual(new[] { "Crew/rescue_roof/seojin" }, CrewArt.Place(scene, new List<string>()).Select(p => p.Path));

            state.Npcs[BoardingRules.Senior] = new NpcState { Status = NpcStatus.Joined };
            var cast = CrewArt.CastOf(scene, state);
            CollectionAssert.AreEqual(new[] { BoardingRules.Senior }, cast);
            var senior = CrewArt.Place(scene, cast).Single(p => p.Path.EndsWith("/senior"));
            var person = Array.Find(scene.People, p => p.Who == BoardingRules.Senior);
            Assert.AreEqual(scene.Slots[0].X, senior.Rect.x + (person.AnchorX - person.X) * scene.Slots[0].Scale, 0.01f, "혼자면 첫 자리에 선다");
        }

        [Test]
        public void Picture_ChangesWithTheCrew_AndIsReusedWhileItStaysTheSame()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore("그래픽 장치가 없다");
            }

            var state = NewState();
            var alone = StoryArt.EventImage("EVT_CAL_NEW_YEAR", state);
            Assert.IsNotNull(alone);
            Assert.AreNotSame(StoryArt.Story("Crew/new_year"), alone, "바탕이 아니라 합친 그림");
            Assert.AreSame(alone, StoryArt.EventImage("EVT_CAL_NEW_YEAR", state), "인원이 그대로면 다시 만들지 않는다");

            state.Npcs[BoardingRules.Nurse] = new NpcState { Status = NpcStatus.Joined };
            var two = StoryArt.EventImage("EVT_CAL_NEW_YEAR", state);
            Assert.AreNotSame(alone, two);
            StringAssert.Contains(BoardingRules.Nurse, two.name);
            Assert.AreEqual((1920, 1080), (two.width, two.height));
        }

        [Test]
        public void OrdinaryPictures_AreUntouched()
        {
            Assert.IsNull(CrewArt.For("Endings/ENDING_LONE", NewState()));
            Assert.IsNull(CrewArt.For("Crew/new_year", null), "상태를 모르면 바탕 그림");
            Assert.AreSame(StoryArt.Story("Endings/ENDING_LONE"), StoryArt.Story("Endings/ENDING_LONE", NewState()));
        }
    }
}
