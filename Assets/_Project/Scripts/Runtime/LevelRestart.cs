using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    /// <summary>Reloads the level shortly after the player dies.</summary>
    public class LevelRestart : MonoBehaviour
    {
        [SerializeField] LevelConfig config;
        [SerializeField] PlayerHealth player;

        void Awake() => Application.targetFrameRate = config.targetFrameRate;

        void OnEnable() => player.Died += OnDied;

        void OnDisable() => player.Died -= OnDied;

        void OnDied() => StartCoroutine(Restart());

        IEnumerator Restart()
        {
            yield return new WaitForSeconds(config.restartDelay);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
