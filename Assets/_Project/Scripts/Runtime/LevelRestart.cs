using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    /// <summary>Reloads the level shortly after the player dies, or on request.</summary>
    public class LevelRestart : MonoBehaviour
    {
        [SerializeField] LevelConfig config;
        [SerializeField] PlayerHealth player;

        void Awake() => Time.timeScale = 1f;

        void OnEnable() => player.Died += OnDied;

        void OnDisable() => player.Died -= OnDied;

        void OnDied() => StartCoroutine(RestartAfterDelay());

        IEnumerator RestartAfterDelay()
        {
            yield return new WaitForSeconds(config.restartDelay);
            Restart();
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>Loads level <paramref name="index"/> (from 0) of the catalog.</summary>
        public void PlayLevel(int index)
        {
            LevelProgress.Current = index;
            Restart();
        }

        public void Quit() => Application.Quit();
    }
}
