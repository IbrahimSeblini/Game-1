using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The Fleet (owner, 2026-12-11): one plane at a time with its ship, pilot, how it fights, its bars and its
    /// special; buy it with gold, then choose it to fly it in every level. A row of small ships jumps to any plane.
    /// </summary>
    public class FleetScreen : MonoBehaviour
    {
        [SerializeField] PlaneCatalog catalog;
        [SerializeField] UiFrameLoop preview;
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text pilot;
        [SerializeField] TMP_Text style;
        [SerializeField] PipRow speedBar;
        [SerializeField] PipRow armourBar;
        [SerializeField] PipRow firepowerBar;
        [SerializeField] Image specialIcon;
        [SerializeField] TMP_Text specialName;
        [SerializeField] TMP_Text specialText;
        [SerializeField] Button previousButton;
        [SerializeField] Button nextButton;
        [SerializeField] Button actionButton;
        [SerializeField] TMP_Text actionCaption;
        [SerializeField] GameObject actionCoin;
        [SerializeField] TMP_Text status;
        [Tooltip("One per plane of the catalog, in its order.")]
        [SerializeField] Button[] thumbs;
        [SerializeField] Sprite thumbSprite;
        [SerializeField] Sprite currentThumbSprite;
        [SerializeField] Button menuButton;
        [SerializeField] Button hangarButton;
        [SerializeField] Color lockedTint = new(0.35f, 0.35f, 0.45f, 1f);
        [SerializeField] Color affordable = new(0.95f, 0.95f, 0.94f);
        [SerializeField] Color tooDear = new(0.55f, 0.58f, 0.7f);
        [SerializeField] Color gold = new(0.98f, 0.79f, 0.22f);
        [SerializeField] int barPips = 5;

        public PlaneCatalog Catalog => catalog;
        /// <summary>The plane shown, from 0.</summary>
        public int Shown { get; private set; }
        public PlaneDefinition ShownPlane => catalog.planes[Shown];
        public Button ActionButton => actionButton;

        void Awake()
        {
            previousButton.onClick.AddListener(() => Show(Shown - 1));
            nextButton.onClick.AddListener(() => Show(Shown + 1));
            actionButton.onClick.AddListener(Act);
            menuButton.onClick.AddListener(GameScenes.OpenTitle);
            hangarButton.onClick.AddListener(GameScenes.OpenHangar);
            for (int i = 0; i < thumbs.Length; i++)
            {
                int index = i;
                thumbs[i].onClick.AddListener(() => Show(index));
            }
            foreach (PipRow bar in new[] { speedBar, armourBar, firepowerBar }) bar.Build(barPips);
        }

        void OnEnable() => Profile.Changed += Refresh;

        void OnDisable() => Profile.Changed -= Refresh;

        void Start()
        {
            Show(catalog.IndexOf(catalog.Find(Profile.SelectedPlane)));
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(actionButton.gameObject);
        }

        /// <summary>Shows plane <paramref name="index"/> (wrapping round).</summary>
        public void Show(int index)
        {
            int count = catalog.planes.Length;
            Shown = ((index % count) + count) % count;
            PlaneDefinition plane = ShownPlane;
            preview.Play(plane.level);
            title.text = plane.title.ToUpperInvariant();
            pilot.text = string.IsNullOrEmpty(plane.pilot) ? "The hero machine" : "Pilot: " + plane.pilot;
            style.text = plane.style;
            speedBar.Show(plane.speedBar);
            armourBar.Show(plane.armourBar);
            firepowerBar.Show(plane.firepowerBar);
            specialIcon.sprite = plane.specialIcon;
            specialName.text = plane.specialName.ToUpperInvariant();
            specialText.text = plane.specialText;
            Refresh();
        }

        void Refresh()
        {
            PlaneDefinition plane = ShownPlane;
            bool owned = Profile.OwnsPlane(plane);
            bool flown = catalog.Find(Profile.SelectedPlane) == plane;
            actionCoin.SetActive(!owned);
            if (!owned)
            {
                bool canPay = Profile.Gold >= plane.price;
                actionCaption.text = GoldLabel.Format(plane.price);
                actionCaption.color = canPay ? affordable : tooDear;
                actionButton.interactable = canPay;
                status.text = "BUY WITH GOLD";
            }
            else
            {
                actionCaption.text = flown ? "FLYING" : "FLY THIS";
                actionCaption.color = flown ? gold : affordable;
                actionButton.interactable = !flown;
                status.text = flown ? "YOUR SHIP" : "OWNED";
            }
            // Without the coin the caption sits in the middle.
            actionCaption.rectTransform.anchoredPosition = new Vector2(owned ? 0f : 18f, 0f);

            for (int i = 0; i < thumbs.Length; i++)
            {
                thumbs[i].image.sprite = i == Shown ? currentThumbSprite : thumbSprite;
                var ship = thumbs[i].transform.GetChild(0).GetComponent<Image>();
                ship.color = Profile.OwnsPlane(catalog.planes[i]) ? Color.white : lockedTint;
            }
        }

        /// <summary>Buys the plane shown, or flies it when it is owned already.</summary>
        public void Act()
        {
            PlaneDefinition plane = ShownPlane;
            bool changed = Profile.OwnsPlane(plane) ? Profile.SelectPlane(plane) : Profile.BuyPlane(plane);
            if (changed) Profile.Save();
            Refresh();
        }
    }
}
