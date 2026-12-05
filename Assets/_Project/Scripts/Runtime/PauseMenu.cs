using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game
{
    /// <summary>Esc, P or the gamepad Start button freezes the game.</summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Button pauseButton;
        [SerializeField] Button resumeButton;
        [SerializeField] Button restartButton;
        [SerializeField] Button menuButton;
        [SerializeField] Button quitButton;
        [SerializeField] LevelRestart restart;
        [SerializeField] LevelDirector director;
        [SerializeField] PlayerHealth player;

        InputAction _toggle;

        public bool IsPaused { get; private set; }

        void Awake()
        {
            _toggle = new InputAction("Pause", InputActionType.Button);
            _toggle.AddBinding("<Keyboard>/escape");
            _toggle.AddBinding("<Keyboard>/p");
            _toggle.AddBinding("<Gamepad>/start");
            _toggle.performed += _ => SetPaused(!IsPaused);

            pauseButton.onClick.AddListener(() => SetPaused(true));
            resumeButton.onClick.AddListener(() => SetPaused(false));
            restartButton.onClick.AddListener(restart.Restart);
            menuButton.onClick.AddListener(GameScenes.OpenTitle);
            quitButton.onClick.AddListener(restart.Quit);
            panel.SetActive(false);
        }

        void OnEnable() => _toggle.Enable();

        void OnDisable() => _toggle.Disable();

        void OnDestroy() => _toggle.Dispose();

        void OnApplicationFocus(bool focused)
        {
            // Not in the editor: it loses focus whenever another window is used.
            if (!focused && !Application.isEditor && !Application.runInBackground) SetPaused(true);
        }

        public void SetPaused(bool paused)
        {
            if (paused && (player.IsDead || director.IsComplete)) return;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            panel.SetActive(paused);
            pauseButton.gameObject.SetActive(!paused);
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(paused ? resumeButton.gameObject : null);
        }
    }
}
