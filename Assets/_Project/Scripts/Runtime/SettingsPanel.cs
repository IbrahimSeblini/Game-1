using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>Opens and closes the Settings window; it also closes when the menu it was opened from does.</summary>
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Button openButton;
        [SerializeField] Button backButton;
        [Tooltip("The menu it opens from (the pause menu). Optional: when that closes, so does this.")]
        [SerializeField] GameObject owner;

        void Awake()
        {
            openButton.onClick.AddListener(() => panel.SetActive(true));
            backButton.onClick.AddListener(() => panel.SetActive(false));
            panel.SetActive(false);
        }

        void Update()
        {
            if (owner != null && panel.activeSelf && !owner.activeInHierarchy) panel.SetActive(false);
        }
    }
}
