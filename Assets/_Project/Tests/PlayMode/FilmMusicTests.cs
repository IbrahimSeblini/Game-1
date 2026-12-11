using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The ending's music fades into the black and stops as THE END comes up (owner, 2026-12-12).</summary>
    public class FilmMusicTests
    {
        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        [UnityTest]
        public IEnumerator TheEndingsMusic_StopsAsTheEndComesUp()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Ending);
            var film = Object.FindAnyObjectByType<EndingDirector>();
            var music = Object.FindAnyObjectByType<FilmMusic>();
            yield return WaitUntil(() => film.Time > 3f, 6f); // the first heading comes at 2.2 s
            Assert.IsTrue(music.Playing, "the film has its music");
            Assert.AreEqual("VEGA HAS FALLEN",
                GameObject.Find("HeadingCaption").GetComponentInChildren<TMPro.TMP_Text>().text, "the boss is Vega");

            film.Skip();
            yield return WaitUntil(() => film.AtEnd, 5f);
            Assert.IsTrue(film.AtEnd);
            Assert.IsFalse(music.Playing, "silent under THE END");
        }
    }
}
