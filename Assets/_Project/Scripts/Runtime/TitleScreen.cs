using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The first screen: Play carries on at the latest level opened, Campaign shows every level (see
    /// <see cref="CampaignPanel"/>), the hangar sells upgrades, the Fleet sells planes, or quit. Test launches ("-level", "-perftest") go straight into the game, "-ending" to the ending film.
    /// </summary>
    public class TitleScreen : MonoBehaviour
    {
        [SerializeField] LevelCatalog catalog;
        [SerializeField] Button playButton;
        [SerializeField] TMP_Text playHint;
        [SerializeField] Button hangarButton;
        [SerializeField] Button fleetButton;
        [SerializeField] Button quitButton;

        static bool _launched;

        public LevelCatalog Catalog => catalog;

        /// <summary>The level Play starts, from 0.</summary>
        public int ContinueIndex => LevelProgress.ContinueIndex(catalog);

        void Awake()
        {
            Time.timeScale = 1f;
            bool first = !_launched;
            _launched = true;
            // Only at start-up: "Main menu" must still work in a game launched for testing.
            string[] args = Environment.GetCommandLineArgs();
            if (first && Array.IndexOf(args, "-ending") >= 0)
            {
                SceneManager.LoadScene(GameScenes.Ending);
                return;
            }
            if (first && StartsInLevel(args))
            {
                SceneManager.LoadScene(GameScenes.Level);
                return;
            }
            playHint.text = $"LEVEL {ContinueIndex + 1}";
            playButton.onClick.AddListener(() => GameScenes.PlayLevel(ContinueIndex));
            hangarButton.onClick.AddListener(GameScenes.OpenHangar);
            fleetButton.onClick.AddListener(GameScenes.OpenFleet);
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
