using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The story films between sectors (owner, 2026-12-11): the first start of a new sector plays its chapter, with
    /// music; a key skips it into the level; played through, the boss blows up and the level follows; once seen, the
    /// sector starts straight away.
    /// </summary>
    public class InterludeTests
    {
        int _savedSeen;

        [SetUp]
        public void SaveStory()
        {
            _savedSeen = PlayerPrefs.GetInt(StoryProgress.SeenKey, -1);
            PlayerPrefs.DeleteKey(StoryProgress.SeenKey);
        }

        [TearDown]
        public void RestoreStory()
        {
            Time.timeScale = 1f;
            if (_savedSeen < 0) PlayerPrefs.DeleteKey(StoryProgress.SeenKey);
            else PlayerPrefs.SetInt(StoryProgress.SeenKey, _savedSeen);
        }

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        static bool InLevel(int index)
        {
            var director = Object.FindAnyObjectByType<LevelDirector>();
            return SceneManager.GetActiveScene().name == GameScenes.Level && director != null && director.Index == index;
        }

        [UnityTest]
        public IEnumerator ANewSector_PlaysItsFilmOnce_AndAKeySkipsIntoTheLevel()
        {
            GameScenes.PlayLevel(10);
            yield return WaitUntil(() => Object.FindAnyObjectByType<InterludeDirector>() != null, 10f);
            var film = Object.FindAnyObjectByType<InterludeDirector>();
            Assert.IsNotNull(film, "the film plays first");
            Assert.AreEqual(10, film.Chapter.level, "Ruvane's fall, into Sector 3");
            Assert.IsTrue(StoryProgress.Seen(10));
            Assert.IsFalse(StoryProgress.Seen(5), "only its own film is marked");
            yield return WaitUntil(() => film.Time > 1.2f, 5f);
            Assert.IsTrue(Object.FindAnyObjectByType<FilmMusic>().Started, "with its music");

            film.Skip();
            yield return WaitUntil(() => InLevel(10), 10f);
            Assert.IsTrue(InLevel(10), "skipped into level 11");

            var level = Object.FindAnyObjectByType<LevelDirector>();
            GameScenes.PlayLevel(10);
            yield return WaitUntil(() => Object.FindAnyObjectByType<LevelDirector>() != level, 10f);
            yield return null;
            Assert.IsTrue(InLevel(10), "seen once: straight into the level");
        }

        [UnityTest]
        public IEnumerator PlayedThrough_TheBossBlowsUp_AndTheLevelFollows()
        {
            LevelProgress.Current = 35;
            yield return SceneManager.LoadSceneAsync(GameScenes.Interlude);
            var film = Object.FindAnyObjectByType<InterludeDirector>();
            Assert.AreEqual(35, film.Chapter.level, "Minos's fall, into Planet Vega");
            var boss = GameObject.Find("FallenBoss").GetComponent<SpriteRenderer>();
            Assert.AreSame(film.Chapter.boss, boss.sprite);
            Time.timeScale = 4f;
            yield return WaitUntil(() => !boss.enabled, 10f);
            Assert.IsFalse(boss.enabled, "blown up");
            Assert.Greater(Object.FindAnyObjectByType<Shatter>().InFlight, 0, "into pieces");
            yield return WaitUntil(() => InLevel(35), 20f);
            Assert.IsTrue(InLevel(35), "then level 36");
        }
    }
}
