using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Shown when the level is won: next level, hangar, play again, main menu or quit. After the last level: the
    /// sector is cleared.
    /// </summary>
    public class LevelCompleteScreen : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text heading;
        [SerializeField] Button nextButton;
        [SerializeField] Button hangarButton;
        [SerializeField] Button replayButton;
        [SerializeField] Button menuButton;
        [SerializeField] Button quitButton;
        [SerializeField] LevelDirector director;
        [SerializeField] LevelRestart restart;
        [SerializeField] string lastLevelHeading = "SECTOR CLEARED!";

        void Awake()
        {
            nextButton.onClick.AddListener(() => restart.PlayLevel(director.Index + 1));
            hangarButton.onClick.AddListener(GameScenes.OpenHangar);
            replayButton.onClick.AddListener(restart.Restart);
            menuButton.onClick.AddListener(GameScenes.OpenTitle);
            quitButton.onClick.AddListener(restart.Quit);
            panel.SetActive(false);
        }

        void OnEnable() => director.Completed += Show;
        void OnDisable() => director.Completed -= Show;

        void Show()
        {
            // After the final boss the ending film plays instead (FinalVictory).
            if (director.IsFinale) return;
            bool more = director.HasNextLevel;
            heading.text = more ? $"{director.Level.title} COMPLETE" : lastLevelHeading;
            nextButton.gameObject.SetActive(more);
            panel.SetActive(true);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(more ? nextButton.gameObject : replayButton.gameObject);
        }
    }
}
