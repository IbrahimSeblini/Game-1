using UnityEngine;

namespace Game
{
    /// <summary>
    /// The hangar's rules: an upgrade is bought one level at a time, with gold from the profile, for the ship flown
    /// (each ship has its own levels; a ship's own upgrades can't be bought for another). The last level bought can be
    /// refunded for a share of its price (EconomyConfig.refundShare), one level at a time.
    /// </summary>
    public static class UpgradeShop
    {
        public static int LevelOf(UpgradeCatalog.Upgrade upgrade) => Profile.LevelOf(upgrade.stat);

        public static bool IsMaxed(UpgradeCatalog.Upgrade upgrade) =>
            LevelOf(upgrade) >= upgrade.MaxLevelFor(Profile.FlownShip);

        /// <summary>Gold for the next level; 0 when the upgrade is complete.</summary>
        public static int PriceOf(UpgradeCatalog.Upgrade upgrade) =>
            upgrade.CostAfter(Profile.FlownShip, LevelOf(upgrade));

        public static bool CanBuy(UpgradeCatalog.Upgrade upgrade) =>
            upgrade.IsFor(Profile.FlownShip) && !IsMaxed(upgrade) && Profile.Gold >= PriceOf(upgrade);

        /// <summary>Buys the next level and saves. Returns false, changing nothing, when it can't be bought.</summary>
        public static bool Buy(UpgradeCatalog.Upgrade upgrade)
        {
            if (!CanBuy(upgrade)) return false;
            int level = LevelOf(upgrade);
            Profile.Spend(PriceOf(upgrade));
            Profile.SetLevel(upgrade.stat, level + 1);
            Profile.Save();
            return true;
        }

        public static bool CanRefund(UpgradeCatalog.Upgrade upgrade) =>
            upgrade.IsFor(Profile.FlownShip) && LevelOf(upgrade) > 0;

        /// <summary>Gold paid back for the last level bought: <paramref name="share"/> of its price; 0 when none.</summary>
        public static int RefundOf(UpgradeCatalog.Upgrade upgrade, float share)
        {
            int level = LevelOf(upgrade);
            return level > 0 ? Mathf.FloorToInt(upgrade.CostAfter(Profile.FlownShip, level - 1) * share) : 0;
        }

        /// <summary>
        /// Takes back the last level bought, pays back <paramref name="share"/> of its price and saves. Returns false,
        /// changing nothing, when there is nothing to refund.
        /// </summary>
        public static bool Refund(UpgradeCatalog.Upgrade upgrade, float share)
        {
            if (!CanRefund(upgrade)) return false;
            int gold = RefundOf(upgrade, share);
            Profile.SetLevel(upgrade.stat, LevelOf(upgrade) - 1);
            Profile.AddGold(gold);
            Profile.Save();
            return true;
        }
    }
}
