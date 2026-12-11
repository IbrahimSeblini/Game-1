using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The hangar: the ship flown, with arrows to switch to another ship owned; a tab per kind of upgrade (five every
    /// ship has, then the ship's own); a card per upgrade of the tab; and the ways back to the game. Every ship buys
    /// its own upgrade levels (owner, 2026-12-11).
    /// </summary>
    public class HangarScreen : MonoBehaviour
    {
        [SerializeField] UpgradeCatalog catalog;
        [SerializeField] LevelCatalog levels;
        [SerializeField] PlaneCatalog planes;
        [Tooltip("As many as one ship's tabs: the shared ones, then its own.")]
        [SerializeField] Button[] tabs;
        [SerializeField] Sprite tabSprite;
        [SerializeField] Sprite currentTabSprite;
        [SerializeField] TMP_Text categoryTitle;
        [SerializeField] TMP_Text categoryTagline;
        [SerializeField] UpgradeCard[] cards;
        [Tooltip("Shown on the Wingmen tab in place of its title and tagline.")]
        [SerializeField] SquadPanel squadPanel;
        [SerializeField] Button playButton;
        [SerializeField] TMP_Text playHint;
        [SerializeField] Button menuButton;
        [Header("The ship")]
        [SerializeField] UiFrameLoop shipPicture;
        [SerializeField] TMP_Text shipName;
        [SerializeField] Button previousShip;
        [SerializeField] Button nextShip;

        List<UpgradeCatalog.Category> _tabs = new();

        /// <summary>The tab shown, from 0.</summary>
        public int Tab { get; private set; } = -1;
        /// <summary>The tabs of the ship shown, in order.</summary>
        public IReadOnlyList<UpgradeCatalog.Category> Tabs => _tabs;
        public Button NextShipButton => nextShip;
        public UpgradeCatalog Catalog => catalog;
        public SquadPanel Squads => squadPanel;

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
            if (squadPanel != null) squadPanel.ShownChanged += () => Select(Tab);
            previousShip.onClick.AddListener(() => SwitchShip(-1));
            nextShip.onClick.AddListener(() => SwitchShip(1));
            playHint.text = $"LEVEL {ContinueIndex + 1}";
        }

        void OnEnable() => Profile.Changed += Refresh;

        void OnDisable() => Profile.Changed -= Refresh;

        // So the keyboard and a gamepad work without touching the mouse.
        void Start()
        {
            ShowShip();
            Select(0);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tabs[0].gameObject);
        }

        /// <summary>The owned ships, in the Fleet's order.</summary>
        List<PlaneDefinition> Owned()
        {
            var owned = new List<PlaneDefinition>();
            foreach (PlaneDefinition plane in planes.planes)
                if (Profile.OwnsPlane(plane)) owned.Add(plane);
            return owned;
        }

        /// <summary>Flies the next (or previous) ship owned, and shows its upgrades.</summary>
        public void SwitchShip(int step)
        {
            List<PlaneDefinition> owned = Owned();
            int at = owned.IndexOf(planes.Find(Profile.SelectedPlane));
            PlaneDefinition next = owned[((at + step) % owned.Count + owned.Count) % owned.Count];
            if (Profile.SelectPlane(next)) Profile.Save();
            ShowShip();
            Select(Tab);
        }

        void ShowShip()
        {
            PlaneDefinition plane = planes.Find(Profile.SelectedPlane);
            shipPicture.Play(plane.level);
            shipName.text = plane.title.ToUpperInvariant();
            bool several = Owned().Count > 1;
            previousShip.gameObject.SetActive(several);
            nextShip.gameObject.SetActive(several);
            _tabs = catalog.TabsFor(Profile.FlownShip);
            for (int i = 0; i < tabs.Length; i++)
            {
                bool used = i < _tabs.Count;
                tabs[i].gameObject.SetActive(used);
                if (used) tabs[i].transform.Find("Icon").GetComponent<Image>().sprite = _tabs[i].icon;
            }
        }

        public void Select(int tab)
        {
            Tab = Mathf.Clamp(tab, 0, _tabs.Count - 1);
            UpgradeCatalog.Category category = _tabs[Tab];
            for (int i = 0; i < tabs.Length; i++) tabs[i].image.sprite = i == Tab ? currentTabSprite : tabSprite;
            categoryTitle.text = category.title.ToUpperInvariant();
            categoryTagline.text = category.tagline;
            bool squads = category.category == UpgradeCategory.Wingmen && squadPanel != null;
            categoryTitle.gameObject.SetActive(!squads);
            categoryTagline.gameObject.SetActive(!squads);
            if (squadPanel != null) squadPanel.gameObject.SetActive(squads);

            int shown = 0;
            foreach (UpgradeCatalog.Upgrade upgrade in Shown(category))
                if (shown < cards.Length)
                {
                    cards[shown].Locked = Locked(upgrade);
                    cards[shown++].Show(upgrade);
                }
            for (int i = 0; i < cards.Length; i++) cards[i].gameObject.SetActive(i < shown);
        }

        /// <summary>
        /// The upgrades on a tab for the ship flown; on the Wingmen tab, the squad shown in the panel's own first, then
        /// those every squad shares.
        /// </summary>
        public List<UpgradeCatalog.Upgrade> Shown(UpgradeCatalog.Category category)
        {
            string ship = Profile.FlownShip;
            string squad = category.category == UpgradeCategory.Wingmen && squadPanel != null
                ? squadPanel.ShownSquad.id
                : null;
            var own = new List<UpgradeCatalog.Upgrade>();
            var shared = new List<UpgradeCatalog.Upgrade>();
            foreach (UpgradeCatalog.Upgrade upgrade in catalog.upgrades)
            {
                if (upgrade.category != category.category || !upgrade.IsFor(ship)) continue;
                if (string.IsNullOrEmpty(upgrade.squad)) shared.Add(upgrade);
                else if (squad == null || upgrade.squad == squad) own.Add(upgrade);
            }
            own.AddRange(shared);
            return own;
        }

        /// <summary>A squad's own upgrades are bought once the squad is.</summary>
        bool Locked(UpgradeCatalog.Upgrade upgrade) =>
            !string.IsNullOrEmpty(upgrade.squad) && squadPanel != null && !squadPanel.ShownOwned;

        void Refresh()
        {
            foreach (UpgradeCard card in cards)
                // Before the first tab is shown a card has no upgrade yet.
                if (card.gameObject.activeSelf && card.Upgrade != null)
                {
                    // Buying the squad in the panel opens its upgrades.
                    card.Locked = Locked(card.Upgrade);
                    card.Refresh();
                }
        }
    }
}
