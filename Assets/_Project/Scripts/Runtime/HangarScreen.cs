using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    /// <summary>The hangar: a tab per kind of upgrade, a card per upgrade of the tab, and the ways back to the game.</summary>
    public class HangarScreen : MonoBehaviour
    {
        [SerializeField] UpgradeCatalog catalog;
        [SerializeField] LevelCatalog levels;
        [Tooltip("One per category of the catalog, in its order.")]
        [SerializeField] Button[] tabs;
        [SerializeField] Sprite tabSprite;
        [SerializeField] Sprite currentTabSprite;
        [SerializeField] TMP_Text categoryTitle;
        [SerializeField] TMP_Text categoryTagline;
        [SerializeField] UpgradeCard[] cards;
        [SerializeField] Button playButton;
        [SerializeField] TMP_Text playHint;
        [SerializeField] Button menuButton;

        /// <summary>The tab shown, from 0.</summary>
        public int Tab { get; private set; } = -1;

        /// <summary>The level Play starts, from 0.</summary>
        public int ContinueIndex => LevelProgress.ContinueIndex(levels);

        void Awake()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                int tab = i;
                tabs[i].onClick.AddListener(() => Select(tab));
            }
            playButton.onClick.AddListener(() => GameScenes.PlayLevel(ContinueIndex));
            menuButton.onClick.AddListener(GameScenes.OpenTitle);
            playHint.text = $"LEVEL {ContinueIndex + 1}";
        }

        void OnEnable() => Profile.Changed += Refresh;

        void OnDisable() => Profile.Changed -= Refresh;

        // So the keyboard and a gamepad work without touching the mouse.
        void Start()
        {
            Select(0);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tabs[0].gameObject);
        }

        public void Select(int tab)
        {
            Tab = Mathf.Clamp(tab, 0, catalog.categories.Length - 1);
            UpgradeCatalog.Category category = catalog.categories[Tab];
            for (int i = 0; i < tabs.Length; i++) tabs[i].image.sprite = i == Tab ? currentTabSprite : tabSprite;
            categoryTitle.text = category.title.ToUpperInvariant();
            categoryTagline.text = category.tagline;

            int shown = 0;
            foreach (UpgradeCatalog.Upgrade upgrade in catalog.upgrades)
                if (upgrade.category == category.category && shown < cards.Length) cards[shown++].Show(upgrade);
            for (int i = 0; i < cards.Length; i++) cards[i].gameObject.SetActive(i < shown);
        }

        void Refresh()
        {
            foreach (UpgradeCard card in cards)
                if (card.gameObject.activeSelf) card.Refresh();
        }
    }
}
