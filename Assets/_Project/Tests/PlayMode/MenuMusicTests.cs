using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The menus' sound (owner, 2026-12-11): one track that carries on, unbroken, from the title to the Hangar, and
    /// fades away in a level; and a click on the menu buttons.
    /// </summary>
    public class MenuMusicTests
    {
        [SetUp]
        public void FreshProfile() => Profile.Clear();

        [TearDown]
        public void Restore() => Profile.Clear();

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        [UnityTest]
        public IEnumerator TheMenuTrack_CarriesOnIntoTheHangar_AndFadesInALevel()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Title);
            yield return WaitUntil(() => MenuMusic.Current != null && MenuMusic.Current.Started, 10f);
            MenuMusic playing = MenuMusic.Current;
            Assert.IsNotNull(playing);
            Assert.IsTrue(playing.Started, "the track loaded and started");

            yield return SceneManager.LoadSceneAsync(GameScenes.Hangar);
            yield return null;
            Assert.AreSame(playing, MenuMusic.Current, "the same music carries on; the Hangar's copy stepped aside");
            Assert.AreEqual(1, Object.FindObjectsByType<MenuMusic>().Length);

            LevelProgress.Current = 0;
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            Assert.IsNull(MenuMusic.Current, "a level has no menu music");
            yield return WaitUntil(() => playing == null, 5f);
            Assert.IsTrue(playing == null, "it faded away and was removed");
        }

        [UnityTest]
        public IEnumerator TheTitleButtons_Click()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Title);
            foreach (Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
                Assert.IsTrue(button.TryGetComponent(out ClickSound _), button.name);
        }
    }
}
