using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The first screen: Play carries on at the latest level opened, the level row picks one, or quit. Test launches
    /// ("-level", "-perftest") go straight into the game.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] LevelCatalog catalog;
        [SerializeField] Button playButton;
        [SerializeField] Text playHint;
        [SerializeField] Button quitButton;

        static bool _launched;

        /// <summary>The level Play starts, from 0.</summary>
        public int ContinueIndex => Mathf.Min(LevelProgress.Unlocked, catalog.Count) - 1;

        void Awake()
        {
            Time.timeScale = 1f;
            bool first = !_launched;
            _launched = true;
            // Only at start-up: "Main menu" must still work in a game launched for testing.
            if (first && StartsInLevel(Environment.GetCommandLineArgs()))
            {
                SceneManager.LoadScene(GameScenes.Level);
                return;
            }
            playHint.text = $"LEVEL {ContinueIndex + 1}";
            playButton.onClick.AddListener(() => GameScenes.PlayLevel(ContinueIndex));
            quitButton.onClick.AddListener(Application.Quit);
        }

        // So the keyboard and a gamepad work without touching the mouse.
        void Start()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }

        public static bool StartsInLevel(string[] args) =>
            Array.IndexOf(args, "-level") >= 0 || Array.IndexOf(args, "-perftest") >= 0;
    }
}
