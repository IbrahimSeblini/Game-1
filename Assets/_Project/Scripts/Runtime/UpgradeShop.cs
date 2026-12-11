namespace Game
{
    /// <summary>
    /// The hangar's rules: an upgrade is bought one level at a time, with gold from the profile, for the ship flown
    /// (each ship has its own levels; a ship's own upgrades can't be bought for another).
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
    }
}
