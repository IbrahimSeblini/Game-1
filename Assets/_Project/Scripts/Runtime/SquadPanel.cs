using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The hangar's Wingmen tab header: one squad at a time, with arrows to the others, and the button that buys it or
    /// makes it the one the Wingmen item calls in.
    /// </summary>
    public class SquadPanel : MonoBehaviour
    {
        [SerializeField] SquadCatalog catalog;
        [SerializeField] Image picture;
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text description;
        [SerializeField] TMP_Text status;
        [SerializeField] Button actionButton;
        [SerializeField] TMP_Text actionCaption;
        [SerializeField] GameObject actionCoin;
        [SerializeField] Button previous;
        [SerializeField] Button next;
        [SerializeField] Color affordable = new(0.95f, 0.95f, 0.94f);
        [SerializeField] Color tooDear = new(0.55f, 0.58f, 0.7f);
        [SerializeField] Color chosen = new(0.98f, 0.79f, 0.22f);
        [SerializeField] Color lockedTint = new(0.35f, 0.38f, 0.5f);

        Vector2 _captionPosition;

        /// <summary>The squad shown, from 0.</summary>
        public int Shown { get; private set; }
        public SquadDefinition ShownSquad => catalog.squads[Shown];
        public Button ActionButton => actionButton;
        public SquadCatalog Catalog => catalog;
        /// <summary>The squad shown is owned (its own upgrades can be bought).</summary>
        public bool ShownOwned => Profile.OwnsSquad(ShownSquad);

        /// <summary>Another squad is shown (the hangar shows its upgrades).</summary>
        public event System.Action ShownChanged;

        void Awake()
        {
            actionButton.onClick.AddListener(Act);
            previous.onClick.AddListener(() => Step(-1));
            next.onClick.AddListener(() => Step(1));
            _captionPosition = actionCaption.rectTransform.anchoredPosition;
        }

        void OnEnable()
        {
            Shown = Mathf.Max(0, catalog.IndexOf(catalog.Find(Profile.SelectedSquad)));
            Profile.Changed += Refresh;
            Refresh();
        }

        void OnDisable() => Profile.Changed -= Refresh;

        public void Step(int step)
        {
            int n = catalog.squads.Length;
            Shown = ((Shown + step) % n + n) % n;
            Refresh();
            ShownChanged?.Invoke();
        }

        void Refresh()
        {
            SquadDefinition squad = ShownSquad;
            bool owned = Profile.OwnsSquad(squad);
            bool flying = owned && catalog.Find(Profile.SelectedSquad) == squad;
            picture.sprite = squad.picture;
            picture.color = owned ? Color.white : lockedTint;
            title.text = squad.title.ToUpperInvariant();
            description.text = squad.description;
            if (!owned)
            {
                bool canPay = Profile.Gold >= squad.price;
                actionCaption.text = GoldLabel.Format(squad.price);
                actionCaption.color = canPay ? affordable : tooDear;
                actionButton.interactable = canPay;
                status.text = "BUY WITH GOLD";
            }
            else
            {
                actionCaption.text = flying ? "CHOSEN" : "CHOOSE";
                actionCaption.color = flying ? chosen : affordable;
                actionButton.interactable = !flying;
                status.text = flying ? "YOUR SQUAD" : "OWNED";
            }
            actionCoin.SetActive(!owned);
            // Without the coin the caption sits in the middle.
            actionCaption.rectTransform.anchoredPosition = owned ? new Vector2(0f, _captionPosition.y) : _captionPosition;
        }

        /// <summary>Buys the squad shown, or chooses it when it is owned already.</summary>
        public void Act()
        {
            SquadDefinition squad = ShownSquad;
            bool changed = Profile.OwnsSquad(squad) ? Profile.SelectSquad(squad) : Profile.BuySquad(squad);
            if (changed) Profile.Save();
            Refresh();
        }
    }
}
