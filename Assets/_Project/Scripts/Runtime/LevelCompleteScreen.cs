using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    public class LevelCompleteScreen : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Button replayButton;
        [SerializeField] Button quitButton;
        [SerializeField] LevelDirector director;
        [SerializeField] LevelRestart restart;

        void Awake()
        {
            replayButton.onClick.AddListener(restart.Restart);
            quitButton.onClick.AddListener(restart.Quit);
            panel.SetActive(false);
        }

        void OnEnable() => director.Completed += Show;

        void OnDisable() => director.Completed -= Show;

        void Show()
        {
            panel.SetActive(true);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(replayButton.gameObject);
        }
    }
}
