using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The title screen's Campaign window: the 40 levels, each opened by winning the one before (greyed out until then)
    /// unless the catalog opens them all (developer mode). Back, Esc or the gamepad's B closes it.
    /// </summary>
    public class CampaignPanel : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Button openButton;
        [SerializeField] Button backButton;
        [SerializeField] LevelCatalog catalog;
        [Tooltip("The line under the levels, saying how they open.")]
        [SerializeField] TMP_Text note;
        [SerializeField] string lockedNote = "Win a level to open the next one.";
        [SerializeField] string allOpenNote = "Developer mode: every level is open.";

        InputAction _back;

        public bool IsOpen => panel.activeSelf;

        void Awake()
        {
            _back = new InputAction("CampaignBack", InputActionType.Button);
            _back.AddBinding("<Keyboard>/escape");
            _back.AddBinding("<Gamepad>/buttonEast");
            openButton.onClick.AddListener(() => Show(true));
            backButton.onClick.AddListener(() => Show(false));
            panel.SetActive(false);
        }

        void OnEnable() => _back.Enable();
        void OnDisable() => _back.Disable();
        void OnDestroy() => _back.Dispose();

        void Update()
        {
            if (IsOpen && _back.WasPressedThisFrame()) Show(false);
        }

        public void Show(bool open)
        {
            panel.SetActive(open);
            if (open) note.text = catalog.allLevelsOpen ? allOpenNote : lockedNote;
            // So the keyboard and a gamepad carry on: level 1 (always open) inside, the Campaign button outside.
            if (EventSystem.current == null) return;
            GameObject selected = open
                ? panel.GetComponentInChildren<GridLayoutGroup>().GetComponentInChildren<Button>().gameObject
                : openButton.gameObject;
            EventSystem.current.SetSelectedGameObject(selected);
        }
    }
}
