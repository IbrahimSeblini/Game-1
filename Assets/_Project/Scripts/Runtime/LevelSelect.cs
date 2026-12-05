using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Numbered buttons, one per level; only levels already opened can be chosen,
    /// unless the catalog opens all levels. Then the last buttons start the developer boss tests (BOSS 1, BOSS 2...).
    /// Used in the pause menu and on the title screen.
    /// </summary>
    public class LevelSelect : MonoBehaviour
    {
        [SerializeField] Button buttonTemplate;
        [Tooltip("The levels offered on the title screen. In a level leave it empty and give the director.")]
        [SerializeField] LevelCatalog catalog;
        [Tooltip("In a level: marks the level being played.")]
        [SerializeField] LevelDirector director;
        [Tooltip("Button plate of the level being played.")]
        [SerializeField] Sprite currentSprite;
        [SerializeField] string bossTestLabel = "BOSS";
        [SerializeField] float bossTestFontSize = 24f;

        Button[] _buttons;

        LevelCatalog Catalog => catalog != null ? catalog : director != null ? director.Catalog : null;

        void Start()
        {
            LevelCatalog catalog = Catalog;
            int levels = catalog != null ? catalog.Count : 0;
            int count = levels + (catalog != null ? catalog.BossTestsOffered : 0);
            _buttons = new Button[count];
            // Remembered before the template (the first button) is marked, since the others are copied from it.
            Sprite plain = buttonTemplate.image.sprite;
            for (int i = 0; i < count; i++)
            {
                Button button = i == 0 ? buttonTemplate : Instantiate(buttonTemplate, buttonTemplate.transform.parent);
                bool bossTest = i >= levels;
                int boss = i - levels + 1;
                button.name = bossTest ? $"BossTest{boss}" : $"Level{i + 1}";
                var caption = button.GetComponentInChildren<TMP_Text>();
                caption.text = bossTest ? $"{bossTestLabel} {boss}" : (i + 1).ToString();
                if (bossTest) caption.fontSize = bossTestFontSize;
                int index = i;
                button.onClick.AddListener(() => GameScenes.PlayLevel(index));
                bool current = director != null && (bossTest ? director.Level == catalog.bossTests[boss - 1] : i == director.Index);
                button.image.sprite = current ? currentSprite : plain;
                _buttons[i] = button;
            }
            if (count == 0) buttonTemplate.gameObject.SetActive(false);
            Refresh();
        }

        // The pause panel is shown again after a level is won and opened.
        void OnEnable() => Refresh();

        void Refresh()
        {
            if (_buttons == null) return;
            bool allOpen = Catalog != null && Catalog.allLevelsOpen;
            for (int i = 0; i < _buttons.Length; i++) _buttons[i].interactable = allOpen || LevelProgress.IsUnlocked(i);
        }
    }
}
