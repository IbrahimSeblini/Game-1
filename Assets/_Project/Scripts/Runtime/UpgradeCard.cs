using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// One upgrade in the hangar: name, what it does, its level now and next, the button that buys it, and under it the
    /// button that refunds the last level bought for part of its price (a second press within a few seconds confirms).
    /// </summary>
    public class UpgradeCard : MonoBehaviour
    {
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text description;
        [SerializeField] TMP_Text effect;
        [SerializeField] PipRow levels;
        [SerializeField] Button buyButton;
        [SerializeField] TMP_Text price;
        [SerializeField] GameObject priceCoin;
        [SerializeField] Button refundButton;
        [SerializeField] TMP_Text refundLabel;
        [SerializeField] EconomyConfig economy;
        [Tooltip("The refund button's words; {0} is the gold paid back.")]
        [SerializeField] string refundText = "REFUND +{0}";
        [SerializeField] string confirmText = "SURE? +{0}";
        [SerializeField] string notBought = "none";
        [SerializeField] string maxed = "MAX";
        [SerializeField] Color nextColor = new(0.98f, 0.79f, 0.22f);
        [Tooltip("Price colours: can buy, too dear, and the upgrade complete.")]
        [SerializeField] Color affordable = new(0.95f, 0.95f, 0.94f);
        [SerializeField] Color tooDear = new(0.55f, 0.58f, 0.7f);
        [SerializeField] Color complete = new(0.98f, 0.79f, 0.22f);
        [Tooltip("Letters of the effect line that fit before the button at full size (the font is monospaced); a longer " +
                 "line is drawn smaller to fit.")]
        [SerializeField] int effectFit = 40;

        UpgradeCatalog.Upgrade _upgrade;
        Vector2 _pricePosition;
        float _effectSize;
        float _confirmUntil = -1f;

        public UpgradeCatalog.Upgrade Upgrade => _upgrade;
        public Button BuyButton => buyButton;
        public Button RefundButton => refundButton;
        /// <summary>The refund button was pressed once and waits for the second press.</summary>
        public bool Confirming => Time.unscaledTime < _confirmUntil;
        /// <summary>Shown but not for sale yet (a squad's own upgrade before the squad is bought).</summary>
        public bool Locked { get; set; }

        void Awake()
        {
            buyButton.onClick.AddListener(Buy);
            refundButton.onClick.AddListener(Refund);
            _pricePosition = price.rectTransform.anchoredPosition;
            _effectSize = effect.fontSize;
        }

        void Update()
        {
            // The wait for the second press ran out: back to the plain refund button.
            if (_confirmUntil >= 0f && !Confirming)
            {
                _confirmUntil = -1f;
                Refresh();
            }
        }

        public void Show(UpgradeCatalog.Upgrade upgrade)
        {
            _upgrade = upgrade;
            _confirmUntil = -1f;
            title.text = upgrade.title.ToUpperInvariant();
            description.text = upgrade.description;
            levels.Build(upgrade.MaxLevelFor(Profile.FlownShip));
            Refresh();
        }

        public void Refresh()
        {
            if (_upgrade == null) return;
            int level = UpgradeShop.LevelOf(_upgrade);
            string ship = Profile.FlownShip;
            bool done = level >= _upgrade.MaxLevelFor(ship);
            bool canBuy = UpgradeShop.CanBuy(_upgrade);
            levels.Show(level);
            string now = level > 0 ? _upgrade.Describe(ship, level) : notBought;
            string next = done ? "" : $"      Next {_upgrade.Describe(ship, level + 1)}";
            effect.text = done
                ? $"Now {now}"
                : $"Now {now}<color=#{ColorUtility.ToHtmlStringRGB(nextColor)}>{next}</color>";
            int letters = 4 + now.Length + next.Length;
            effect.fontSize = letters > effectFit ? _effectSize * effectFit / letters : _effectSize;
            price.text = done ? maxed : GoldLabel.Format(UpgradeShop.PriceOf(_upgrade));
            price.color = done ? complete : canBuy ? affordable : tooDear;
            // Without the coin, MAX sits in the middle.
            price.rectTransform.anchoredPosition = done ? new Vector2(0f, _pricePosition.y) : _pricePosition;
            priceCoin.SetActive(!done);
            buyButton.interactable = canBuy && !Locked;

            bool refundable = UpgradeShop.CanRefund(_upgrade) && !Locked;
            refundButton.gameObject.SetActive(refundable);
            if (refundable)
                refundLabel.text = string.Format(Confirming ? confirmText : refundText,
                    GoldLabel.Format(UpgradeShop.RefundOf(_upgrade, economy.refundShare)));
        }

        // The profile announces the change, and the hangar refreshes every card.
        void Buy()
        {
            _confirmUntil = -1f;
            UpgradeShop.Buy(_upgrade);
        }

        void Refund()
        {
            if (Confirming)
            {
                _confirmUntil = -1f;
                UpgradeShop.Refund(_upgrade, economy.refundShare);
                return;
            }
            _confirmUntil = Time.unscaledTime + economy.refundConfirmTime;
            Refresh();
        }
    }
}
