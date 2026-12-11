using System.Linq;
using UnityEditor;
using static Game.EditorTools.LevelBuilder;
using Upgrade = Game.UpgradeCatalog.Upgrade;
using Category = Game.UpgradeCatalog.Category;

namespace Game.EditorTools
{
    /// <summary>
    /// The hangar's 26 upgrades, five per tab plus the Disc Laser's one (the hero only; ally ships come later) and the
    /// gold rules. Balancing data: existing
    /// assets keep hand-tuned values unless the "reset balance data" build is used.
    /// Prices: a first clear of Sector 1 pays about 13,000 gold, enough for most first levels; everything costs about
    /// 160,000, meant to last the whole game (later sectors pay more per kill).
    /// </summary>
    internal static class UpgradeData
    {
        public static BalanceConfig Balance() => Data<BalanceConfig>("Balance", _ => { });

        public static EconomyConfig Economy() => Data<EconomyConfig>("Economy", c =>
        {
            c.replayWinShare = 0.25f;
            c.developerGold = 1000;
        });

        public static UpgradeCatalog Catalog(UiArt.Kit kit)
        {
            var catalog = Data<UpgradeCatalog>("Upgrades", c => c.upgrades = Upgrades());
            // Upgrades added since the asset was made join it; the existing ones keep their tuned values.
            Upgrade[] missing = Upgrades().Where(u => catalog.upgrades.All(have => have.stat != u.stat)).ToArray();
            if (missing.Length > 0) catalog.upgrades = catalog.upgrades.Concat(missing).ToArray();
            // The tab icons are interface art, rebuilt every time, so the tabs are always reassigned.
            catalog.categories = new[]
            {
                Tab(UpgradeCategory.Weapon, "Weapon", "The Falcon Beam: larva2000's main guns.", kit.IconPower),
                Tab(UpgradeCategory.Hull, "Hull", "Armour and repairs: stay in the fight.", kit.IconHealth),
                Tab(UpgradeCategory.Systems, "Systems", "Engines, item magnet, start-up and salvage.", kit.IconHero),
                Tab(UpgradeCategory.StarLance, "Star Lance", "The lightning column from the horns.", kit.IconLance),
                Tab(UpgradeCategory.Wingmen, "Wingmen", "The two escort craft that fly beside you.", kit.IconWing),
                Tab(UpgradeCategory.DiscLaser, "Disc Laser", "The twin beams from the side discs.", kit.IconLaser)
            };
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        static Category Tab(UpgradeCategory category, string title, string tagline, UnityEngine.Sprite icon) =>
            new() { category = category, title = title, tagline = tagline, icon = icon };

        static Upgrade U(UpgradeStat stat, UpgradeCategory category, string title, string description, string effect,
            float[] values, int[] costs) => new()
        {
            stat = stat, category = category, title = title, description = description, effect = effect,
            values = values, costs = costs
        };

        static Upgrade[] Upgrades()
        {
            const UpgradeCategory weapon = UpgradeCategory.Weapon, hull = UpgradeCategory.Hull,
                systems = UpgradeCategory.Systems, lance = UpgradeCategory.StarLance, wing = UpgradeCategory.Wingmen;
            return new[]
            {
                // Weapon
                U(UpgradeStat.BeamDamage, weapon, "Beam power", "Every bullet hits harder.", "+{0:0%} damage",
                    new[] { 0.15f, 0.3f, 0.5f, 0.75f, 1f }, new[] { 300, 800, 1800, 4000, 8000 }),
                U(UpgradeStat.FireRate, weapon, "Rapid fire", "The guns fire faster.", "+{0:0%} fire rate",
                    new[] { 0.1f, 0.2f, 0.3f, 0.45f, 0.6f }, new[] { 300, 800, 1800, 4000, 8000 }),
                U(UpgradeStat.CriticalShots, weapon, "Critical shots", "Some shots glow white and hit twice as hard.",
                    "{0:0%} of shots", new[] { 0.05f, 0.1f, 0.15f, 0.2f }, new[] { 500, 1500, 3500, 7000 }),
                U(UpgradeStat.Overdrive, weapon, "Overdrive", "Power items push the guns past level 5.",
                    "top power +{0:0}", new[] { 1f, 2f }, new[] { 3000, 9000 }),
                U(UpgradeStat.PowerGuard, weapon, "Power guard", "Some hits don't cost the guns any power.",
                    "{0:0} per level", new[] { 1f, 2f, 3f }, new[] { 1500, 4500, 10000 }),

                // Hull
                U(UpgradeStat.Armour, hull, "Armour plating", "More health points.", "+{0:0} health",
                    new[] { 1f, 2f, 3f }, new[] { 600, 2000, 6000 }),
                U(UpgradeStat.ShockAbsorbers, hull, "Shock absorbers", "Longer safe blinking after a hit.",
                    "+{0:0.0} s", new[] { 0.3f, 0.6f, 0.9f }, new[] { 400, 1200, 3000 }),
                U(UpgradeStat.SelfRepair, hull, "Self-repair", "Regain 1 health when not hit for a while.",
                    "every {0:0} s", new[] { 45f, 35f, 25f }, new[] { 1000, 3000, 7000 }),
                U(UpgradeStat.LastStand, hull, "Last stand", "Survive a deadly hit with 1 health left.",
                    "{0:0} per level", new[] { 1f, 2f }, new[] { 2500, 8000 }),
                U(UpgradeStat.Shield, hull, "Energy shield", "Blocks whole hits: no health or power lost.",
                    "{0:0} per level", new[] { 1f, 2f, 3f }, new[] { 1200, 4000, 9000 }),

                // Systems
                U(UpgradeStat.Thrusters, systems, "Thrusters", "Fly a little faster (keys and gamepad).",
                    "+{0:0%} speed", new[] { 0.06f, 0.12f, 0.18f }, new[] { 300, 900, 2500 }),
                U(UpgradeStat.ItemMagnet, systems, "Item magnet", "Power and wingmen items fly to you.",
                    "reach {0:0.#} m", new[] { 2.5f, 4f, 6f }, new[] { 400, 1200, 3000 }),
                U(UpgradeStat.HotStart, systems, "Hot start", "Start every level with more power.", "power {0:0}",
                    new[] { 2f, 3f }, new[] { 1500, 5000 }),
                U(UpgradeStat.Salvage, systems, "Salvage", "More gold from enemies and wins.", "+{0:0%} gold",
                    new[] { 0.1f, 0.2f, 0.35f }, new[] { 800, 2500, 6000 }),
                U(UpgradeStat.FieldRepairs, systems, "Field repairs", "Spare items mend 1 health when hurt.",
                    "{0:0} per level", new[] { 2f, 4f, 6f }, new[] { 1000, 3000, 7000 }),

                // Star Lance
                U(UpgradeStat.LanceCharge, lance, "Capacitor", "Fewer kills charge the Star Lance.",
                    "-{0:0%} kills needed", new[] { 0.05f, 0.1f, 0.15f }, new[] { 500, 1500, 4000 }),
                U(UpgradeStat.LanceDuration, lance, "Long strike", "The lightning and its shield last longer.",
                    "+{0:0.0} s", new[] { 0.4f, 0.8f, 1.2f }, new[] { 600, 1800, 4500 }),
                U(UpgradeStat.LanceVoltage, lance, "High voltage", "The lightning hits harder.", "+{0:0%} damage",
                    new[] { 0.3f, 0.6f, 1f }, new[] { 500, 1500, 4000 }),
                U(UpgradeStat.PreCharge, lance, "Pre-charge", "Start every level with the Lance charged.",
                    "{0:0%} charged", new[] { 0.5f, 1f }, new[] { 1200, 4000 }),
                U(UpgradeStat.LanceWidth, lance, "Wide strike", "A wider lightning column.", "+{0:0%} width",
                    new[] { 0.25f, 0.5f, 0.8f }, new[] { 600, 1800, 4500 }),

                // Wingmen
                U(UpgradeStat.WingmanGuns, wing, "Wingman guns", "Wingmen hit harder.", "+{0:0%} damage",
                    new[] { 0.3f, 0.6f, 1f }, new[] { 500, 1500, 4000 }),
                U(UpgradeStat.WingmanArmour, wing, "Wingman armour", "Wingmen stay through hits on your ship.",
                    "armour {0:0}", new[] { 1f, 2f }, new[] { 1500, 5000 }),
                U(UpgradeStat.Escort, wing, "Escort", "Every level starts with your wingmen.", "on",
                    new[] { 1f }, new[] { 3000 }),
                U(UpgradeStat.RecallBeacon, wing, "Recall beacon", "Lost wingmen fly back in after a while.",
                    "back in {0:0} s", new[] { 40f, 25f }, new[] { 2000, 6000 }),
                U(UpgradeStat.WingmanFireRate, wing, "Rapid wingmen", "Wingmen fire faster.", "+{0:0%} fire rate",
                    new[] { 0.25f, 0.5f, 0.8f }, new[] { 500, 1500, 4000 }),
                // Disc Laser (owner: 120 s cooldown, three upgrades of 10 s each)
                U(UpgradeStat.LaserCooldown, UpgradeCategory.DiscLaser, "Quick cooling",
                    "The Disc Laser is ready again sooner.", "-{0:0} s cooldown", new[] { 10f, 20f, 30f },
                    new[] { 1000, 3000, 7000 })
            };
        }
    }
}
