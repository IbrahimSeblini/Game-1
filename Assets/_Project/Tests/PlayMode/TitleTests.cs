using System.Collections;
using System.Linq;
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
            yield return OpenCampaign();
            yield return Press("Level2", GameScenes.Level);
            Assert.AreEqual(1, LevelPlayed);
        }

        static IEnumerator OpenCampaign()
        {
            GameObject.Find("Campaign").GetComponent<Button>().onClick.Invoke();
            yield return null; // the level buttons are made on the window's first frame
        }

        static Button[] LevelButtons() => GameObject.Find("CampaignPanel").GetComponentsInChildren<Button>()
            .Where(b => b.name.StartsWith("Level")).ToArray();

        [UnityTest]
        public IEnumerator Campaign_ShowsTheFortyLevels_AndBackClosesIt()
        {
            yield return Open(GameScenes.Title);
            var campaign = Object.FindAnyObjectByType<CampaignPanel>();
            Assert.IsFalse(campaign.IsOpen, "the levels wait behind the Campaign button");
            yield return OpenCampaign();
            Assert.IsTrue(campaign.IsOpen);
            Assert.AreEqual(40, LevelButtons().Length);
            Assert.IsTrue(LevelButtons().All(b => b.interactable), "developer mode: every level open (owner)");
            GameObject.Find("Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(campaign.IsOpen);
        }

        [UnityTest]
        public IEnumerator Campaign_GreysOutLevelsNotWonYet_OutsideDeveloperMode()
        {
            yield return Open(GameScenes.Title);
            LevelCatalog catalog = Object.FindAnyObjectByType<TitleScreen>().Catalog;
            bool allOpen = catalog.allLevelsOpen;
            catalog.allLevelsOpen = false;
            try
            {
                LevelProgress.Unlock(2); // level 1 won: levels 1 and 2 open
                yield return OpenCampaign();
                Assert.AreEqual(Enumerable.Range(0, 40).Select(i => i < 2).ToArray(),
                    LevelButtons().Select(b => b.interactable).ToArray());
                Assert.AreEqual("Win a level to open the next one.",
                    GameObject.Find("CampaignPanel/Note").GetComponent<TMPro.TMP_Text>().text);
            }
            finally
            {
                catalog.allLevelsOpen = allOpen; // the catalog is a project asset: put it back
            }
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
