using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The first screen: Play carries on at the latest level opened, the hangar sells upgrades, the level row picks a
    /// level, or quit. Test launches ("-level", "-perftest") go straight into the game.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] LevelCatalog catalog;
        [SerializeField] Button playButton;
        [SerializeField] TMP_Text playHint;
        [SerializeField] Button hangarButton;
        [SerializeField] Button quitButton;

        static bool _launched;

        /// <summary>The level Play starts, from 0.</summary>
        public int ContinueIndex => LevelProgress.ContinueIndex(catalog);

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
            hangarButton.onClick.AddListener(GameScenes.OpenHangar);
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
