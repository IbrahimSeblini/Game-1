using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests.PlayMode
{
    /// <summary>The title screen and the way into and out of the levels.</summary>
    public class TitleTests
    {
        int _savedUnlocked;

        [SetUp]
        public void Save()
        {
            _savedUnlocked = PlayerPrefs.GetInt(LevelProgress.UnlockedKey, 1);
            PlayerPrefs.DeleteKey(LevelProgress.UnlockedKey);
            LevelProgress.Current = 0;
        }

        [TearDown]
        public void Restore()
        {
            Time.timeScale = 1f;
            LevelProgress.Current = 0;
            PlayerPrefs.SetInt(LevelProgress.UnlockedKey, _savedUnlocked);
        }

        static IEnumerator Open(string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);
            yield return null; // let every Start run
        }

        /// <summary>Presses a button and waits for the scene it leads to.</summary>
        static IEnumerator Press(string button, string scene)
        {
            GameObject.Find(button).GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
        }

        static int LevelPlayed => Object.FindAnyObjectByType<LevelDirector>().Index;

        [UnityTest]
        public IEnumerator Play_CarriesOnAtTheLatestOpenedLevel()
        {
            LevelProgress.Unlock(3);
            yield return Open(GameScenes.Title);
            Assert.AreEqual(2, Object.FindAnyObjectByType<TitleScreen>().ContinueIndex);
            yield return Press("Play", GameScenes.Level);
            Assert.AreEqual(2, LevelPlayed);
        }

        [UnityTest]
        public IEnumerator HangarButton_OpensTheHangar_AndItsPlayButtonCarriesOn()
        {
            LevelProgress.Unlock(2);
            yield return Open(GameScenes.Title);
            yield return Press("Hangar", GameScenes.Hangar);
            yield return null;
            yield return Press("Play", GameScenes.Level);
            Assert.AreEqual(1, LevelPlayed);
        }

        [UnityTest]
        public IEnumerator LevelButton_StartsThatLevel()
        {
            yield return Open(GameScenes.Title);
            yield return Press("Level2", GameScenes.Level);
            Assert.AreEqual(1, LevelPlayed);
        }

        [UnityTest]
        public IEnumerator PauseMenu_MainMenu_ReturnsToTheTitle_AndTimeRuns()
        {
            yield return Open(GameScenes.Level);
            Object.FindAnyObjectByType<PauseMenu>().SetPaused(true);
            yield return Press("Main menu", GameScenes.Title);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void TestLaunches_SkipTheTitle()
        {
            Assert.IsTrue(TitleScreen.StartsInLevel(new[] { "Game.exe", "-level", "boss" }));
            Assert.IsTrue(TitleScreen.StartsInLevel(new[] { "Game.exe", "-perftest", "25" }));
            Assert.IsFalse(TitleScreen.StartsInLevel(new[] { "Game.exe" }));
        }
    }
}
