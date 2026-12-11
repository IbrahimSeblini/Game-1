using System;

namespace Game
{
    /// <summary>How strong the bought upgrades make the ship: firepower and toughness, 1 = the standard ship.</summary>
    public static class ShipStrength
    {
        public static float Offence(UpgradeCatalog catalog, Func<UpgradeStat, int> levelOf, BalanceConfig balance,
            float criticalMultiplier, string ship = "")
        {
            float Value(UpgradeStat stat) => catalog.Value(stat, levelOf(stat), ship);

            float guns = (1f + Value(UpgradeStat.BeamDamage)) * (1f + Value(UpgradeStat.FireRate)) *
                         (1f + Value(UpgradeStat.CriticalShots) * (criticalMultiplier - 1f));
            float hotStart = Math.Max(0f, Value(UpgradeStat.HotStart) - 1f);
            float extras = Value(UpgradeStat.Overdrive) * balance.overdriveWeight +
                           hotStart * balance.hotStartWeight +
                           (Value(UpgradeStat.Escort) > 0f ? balance.escortWeight : 0f) +
                           (Value(UpgradeStat.LanceVoltage) + Value(UpgradeStat.LanceCharge) +
                            Value(UpgradeStat.LanceWidth)) * balance.lanceWeight;
            return guns * (1f + extras);
        }

        public static float Defence(UpgradeCatalog catalog, Func<UpgradeStat, int> levelOf, BalanceConfig balance,
            int baseHealth, string ship = "")
        {
            float Value(UpgradeStat stat) => catalog.Value(stat, levelOf(stat), ship);

            float points = baseHealth + Value(UpgradeStat.Armour) + Value(UpgradeStat.LastStand) +
                           Value(UpgradeStat.Shield) * balance.shieldPoints +
                           Value(UpgradeStat.FieldRepairs) * balance.fieldRepairPoints +
                           (Value(UpgradeStat.SelfRepair) > 0f ? balance.selfRepairPoints : 0f) +
                           Value(UpgradeStat.ShockAbsorbers) * balance.recoveryPointsPerSecond;
            return points / Math.Max(1, baseHealth);
        }

        /// <summary>The level's difficulty for a ship of this strength. Never easier than the level was designed.</summary>
        public static LevelDefinition.Difficulty Scale(LevelDefinition.Difficulty difficulty, BalanceConfig balance,
            float offence, float defence, float expectedOffence, float expectedDefence)
        {
            float extraOffence = Math.Max(0f, offence / Math.Max(0.1f, expectedOffence) - 1f);
            float extraDefence = Math.Max(0f, defence / Math.Max(0.1f, expectedDefence) - 1f);
            difficulty.health *= Math.Min(balance.maxHealthBoost, 1f + extraOffence * balance.healthShare);
            difficulty.fireRate *= Math.Min(balance.maxFireRateBoost, 1f + extraDefence * balance.fireRateShare);
            return difficulty;
        }
    }
}
