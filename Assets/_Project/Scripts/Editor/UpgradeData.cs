using System.Linq;
using UnityEditor;
using static Game.EditorTools.LevelBuilder;
using Upgrade = Game.UpgradeCatalog.Upgrade;
using Category = Game.UpgradeCatalog.Category;

namespace Game.EditorTools
{
    /// <summary>
    /// The hangar's upgrades and the gold rules. Every ship buys its own levels (owner, 2026-12-11): five tabs of five
    /// that every ship has, then one tab of five that only that ship has (larva2000's Disc Laser and discs, the Comet's
    /// dash...). Balancing data: existing assets keep hand-tuned values unless the "reset balance data" build is used;
    /// names, tabs and which ship an upgrade is for are refreshed on every build.
    /// Shared upgrades are tuned per ship (<see cref="ShipTuning"/>).
    /// Prices: a first clear of Sector 1 pays about 13,000 gold, enough for most first levels; one ship's shared tabs
    /// cost about 160,000 and its own tab about 40,000, meant to last the whole game (later sectors pay more per kill).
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
            Upgrade[] all = Upgrades();
            Upgrade[] missing = all.Where(u => catalog.upgrades.All(have => have.stat != u.stat)).ToArray();
            if (missing.Length > 0) catalog.upgrades = catalog.upgrades.Concat(missing).ToArray();
            // Names, tabs and ships come from here every time; only the values and prices are the asset's own.
            foreach (Upgrade have in catalog.upgrades)
            {
                Upgrade made = all.First(u => u.stat == have.stat);
                have.category = made.category; have.ship = made.ship; have.squad = made.squad; have.title = made.title;
                have.description = made.description; have.effect = made.effect;
                // Ship tunings join like new upgrades; once there, they are the asset's own like the values.
                if (have.variants == null || have.variants.Length == 0) have.variants = made.variants;
            }
            // Cards follow this file's order, so a newly added unlock shows first in its tab.
            catalog.upgrades = catalog.upgrades
                .OrderBy(h => System.Array.FindIndex(all, u => u.stat == h.stat)).ToArray();
            // The tab icons are interface art, rebuilt every time, so the tabs are always reassigned.
            catalog.categories = new[]
            {
                Tab(UpgradeCategory.Weapon, "Weapon", "Your ship's guns: everything it fires.", kit.IconPower),
                Tab(UpgradeCategory.Hull, "Hull", "Armour and repairs: stay in the fight.", kit.IconHealth),
                Tab(UpgradeCategory.Systems, "Systems", "Engines, item magnet, start-up and salvage.", kit.IconHero),
                Tab(UpgradeCategory.StarLance, "Star Lance", "The lightning column from the horns.", kit.IconLance),
                Tab(UpgradeCategory.Wingmen, "Wingmen", "Your wingman squad: choose it, then upgrade it.", kit.IconWing),
                // Each ship's own tab.
                Tab(UpgradeCategory.DiscLaser, "larva2000", "The Disc Laser, the crescents and the tail missiles.",
                    kit.IconLaser, Profile.HeroShip),
                Tab(UpgradeCategory.RedComet, "Red Comet", "The Afterburner Dash and the needles.",
                    FleetArt.Part("icon_dash"), Comet),
                Tab(UpgradeCategory.ThunderHog, "Thunder Hog", "The Shockwave Slam and the pellets.",
                    FleetArt.Part("icon_slam"), Hog),
                Tab(UpgradeCategory.IronAnvil, "Iron Anvil", "The Charge Cannon and Overcharge.",
                    FleetArt.Part("icon_surge"), Anvil),
                Tab(UpgradeCategory.Hive, "Hive", "The drones and the Swarm.", FleetArt.Part("icon_swarm"), Hive),
                Tab(UpgradeCategory.RubyPrism, "Ruby Prism", "The crystals and the Prism Burst.",
                    FleetArt.Part("icon_burst"), Prism)
            };
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        // The Fleet's plane ids (FleetData).
        const string Comet = "comet", Hog = "hog", Anvil = "anvil", Hive = "hive", Prism = "prism";

        static Category Tab(UpgradeCategory category, string title, string tagline, UnityEngine.Sprite icon,
            string ship = "") => new() { category = category, title = title, tagline = tagline, icon = icon, ship = ship };

        static Upgrade U(UpgradeStat stat, UpgradeCategory category, string title, string description, string effect,
            float[] values, int[] costs, string ship = "") => new()
        {
            stat = stat, category = category, title = title, description = description, effect = effect,
            values = values, costs = costs, ship = ship
        };

        // The wingman squads' ids (SquadKits).
        const string EscortSquad = "escort", Gunships = "gunships", Shields = "shields", Bombers = "bombers";

        /// <summary>A wingman squad's own upgrade (owner, 2026-12-11: fitted to what the squad does).</summary>
        static Upgrade W(UpgradeStat stat, string squad, string title, string description, string effect,
            float[] values, int[] costs)
        {
            Upgrade u = U(stat, UpgradeCategory.Wingmen, title, description, effect, values, costs);
            u.squad = squad;
            return u;
        }

        // Each ship's own upgrades: a cheap first level (a taste of the tab), then dearer ones.
        static readonly int[] Three = { 300, 2000, 6000 }, ThreeCheap = { 200, 1500, 4500 }, Two = { 1500, 7000 };

        /// <summary>
        /// Shared upgrades tuned to each ship's design (owner, 2026-12-11). larva2000 is the all-rounder and keeps the
        /// standard values. The Red Comet (fragile, fast) gets little hull but more damage, crits and speed; the
        /// Thunder Hog (slow tank) a much bigger hull and weaker thrusters; the
        /// Iron Anvil (slow boss killer) more armour and recovery, weaker thrusters and less damage; the Hive (carrier)
        /// stronger wingmen and less armour; the Ruby Prism (catches shots) more shields and recovery, less armour.
        /// AdaptiveDifficulty still raises a level for a ship stronger than it was built for.
        /// </summary>
        static readonly (UpgradeStat stat, string ship, float[] values, int[] costs)[] ShipTuning =
        {
            (UpgradeStat.BeamDamage, Comet, new[] { 0.2f, 0.4f, 0.65f, 0.95f, 1.3f }, new[] { 300, 800, 1800, 4000, 8000 }),
            (UpgradeStat.CriticalShots, Comet, new[] { 0.08f, 0.16f, 0.24f, 0.32f }, new[] { 500, 1500, 3500, 7000 }),
            (UpgradeStat.Thrusters, Comet, new[] { 0.1f, 0.2f, 0.3f }, new[] { 300, 900, 2500 }),
            (UpgradeStat.Armour, Comet, new[] { 1f }, new[] { 600 }),
            (UpgradeStat.Shield, Comet, new[] { 1f }, new[] { 1200 }),
            (UpgradeStat.LastStand, Comet, new[] { 1f }, new[] { 2500 }),
            (UpgradeStat.SelfRepair, Comet, new[] { 60f, 45f }, new[] { 1000, 3000 }),

            (UpgradeStat.Armour, Hog, new[] { 1f, 2f, 3f, 4f, 5f }, new[] { 600, 2000, 6000, 9000, 14000 }),
            (UpgradeStat.Shield, Hog, new[] { 1f, 2f, 3f, 4f }, new[] { 1200, 4000, 9000, 14000 }),
            (UpgradeStat.LastStand, Hog, new[] { 1f, 2f, 3f }, new[] { 2500, 8000, 15000 }),
            (UpgradeStat.SelfRepair, Hog, new[] { 40f, 30f, 20f }, new[] { 1000, 3000, 7000 }),
            (UpgradeStat.Thrusters, Hog, new[] { 0.04f, 0.08f, 0.12f }, new[] { 300, 900, 2500 }),

            (UpgradeStat.Armour, Anvil, new[] { 1f, 2f, 3f, 4f }, new[] { 600, 2000, 6000, 10000 }),
            (UpgradeStat.ShockAbsorbers, Anvil, new[] { 0.4f, 0.8f, 1.2f }, new[] { 400, 1200, 3000 }),
            (UpgradeStat.Thrusters, Anvil, new[] { 0.04f, 0.08f, 0.12f }, new[] { 300, 900, 2500 }),
            (UpgradeStat.BeamDamage, Anvil, new[] { 0.12f, 0.24f, 0.4f, 0.6f, 0.8f }, new[] { 300, 800, 1800, 4000, 8000 }),

            (UpgradeStat.WingmanGuns, Hive, new[] { 0.4f, 0.8f, 1.3f }, new[] { 500, 1500, 4000 }),
            (UpgradeStat.WingmanArmour, Hive, new[] { 1f, 2f, 3f }, new[] { 1500, 5000, 10000 }),
            (UpgradeStat.WingmanFireRate, Hive, new[] { 0.3f, 0.6f, 1f }, new[] { 500, 1500, 4000 }),
            (UpgradeStat.RecallBeacon, Hive, new[] { 30f, 18f }, new[] { 2000, 6000 }),
            // The Hive's wingman bent reaches every squad's own upgrades.
            (UpgradeStat.GunshipShells, Hive, new[] { 0.4f, 0.8f, 1.3f }, new[] { 600, 1800, 4500 }),
            (UpgradeStat.GunshipBurst, Hive, new[] { 0.25f, 0.5f, 0.75f }, new[] { 600, 1800, 4500 }),
            (UpgradeStat.ShieldArcs, Hive, new[] { 3f, 5f, 8f }, new[] { 600, 1800, 4500 }),
            (UpgradeStat.ShieldRecharge, Hive, new[] { 6.5f, 5f, 4f }, new[] { 600, 1800, 4500 }),
            (UpgradeStat.BomberWarheads, Hive, new[] { 0.4f, 0.8f, 1.3f }, new[] { 600, 1800, 4500 }),
            (UpgradeStat.BomberTurnaround, Hive, new[] { 4.5f, 3.5f, 2.5f }, new[] { 600, 1800, 4500 }),
            (UpgradeStat.Armour, Hive, new[] { 1f, 2f }, new[] { 600, 2000 }),

            (UpgradeStat.Shield, Prism, new[] { 1f, 2f, 3f, 4f }, new[] { 1200, 4000, 9000, 14000 }),
            (UpgradeStat.ShockAbsorbers, Prism, new[] { 0.4f, 0.8f, 1.2f }, new[] { 400, 1200, 3000 }),
            (UpgradeStat.Armour, Prism, new[] { 1f, 2f }, new[] { 600, 2000 }),
        };

        static Upgrade[] Upgrades()
        {
            Upgrade[] all = Listed();
            foreach (Upgrade u in all)
                u.variants = ShipTuning.Where(t => t.stat == u.stat)
                    .Select(t => new UpgradeCatalog.Variant { ship = t.ship, values = t.values, costs = t.costs }).ToArray();
            return all;
        }

        static Upgrade[] Listed()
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

                // Star Lance (owner 2026-12-12: the Lance itself is bought first; until then it never charges)
                U(UpgradeStat.LanceUnlock, lance, "Star Lance", "Unlocks the lightning column from the horns.",
                    "unlocked", new[] { 1f }, new[] { 1500 }),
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
                // The escort's own two (guns, rapid); armour, flying start and recall are every squad's.
                W(UpgradeStat.WingmanGuns, EscortSquad, "Wingman guns", "The escort fighters hit harder.",
                    "+{0:0%} damage", new[] { 0.3f, 0.6f, 1f }, new[] { 500, 1500, 4000 }),
                U(UpgradeStat.WingmanArmour, wing, "Wingman armour", "Wingmen stay through hits on your ship.",
                    "armour {0:0}", new[] { 1f, 2f }, new[] { 1500, 5000 }),
                U(UpgradeStat.Escort, wing, "Flying start", "Every level starts with your squad.", "on",
                    new[] { 1f }, new[] { 3000 }),
                U(UpgradeStat.RecallBeacon, wing, "Recall beacon", "Lost wingmen fly back in after a while.",
                    "back in {0:0} s", new[] { 40f, 25f }, new[] { 2000, 6000 }),
                W(UpgradeStat.WingmanFireRate, EscortSquad, "Rapid wingmen", "The escort fighters fire faster.",
                    "+{0:0%} fire rate", new[] { 0.25f, 0.5f, 0.8f }, new[] { 500, 1500, 4000 }),
                // Each squad's own: what it does, done better. Gunships stay slow (their weight is the point).
                W(UpgradeStat.GunshipShells, Gunships, "Heavy shells", "More damage to the enemy hit and the burst.",
                    "+{0:0%} damage", new[] { 0.3f, 0.6f, 1f }, new[] { 600, 1800, 4500 }),
                W(UpgradeStat.GunshipBurst, Gunships, "Wide burst", "Shells burst over a wider area.",
                    "+{0:0%} burst size", new[] { 0.2f, 0.4f, 0.6f }, new[] { 600, 1800, 4500 }),
                W(UpgradeStat.ShieldArcs, Shields, "Thick arcs", "Each arc blocks more shots before it breaks.",
                    "+{0:0} shots", new[] { 2f, 4f, 6f }, new[] { 600, 1800, 4500 }),
                W(UpgradeStat.ShieldRecharge, Shields, "Quick recharge", "A broken arc comes back sooner.",
                    "back in {0:0.#} s", new[] { 7f, 6f, 5f }, new[] { 600, 1800, 4500 }),
                W(UpgradeStat.BomberWarheads, Bombers, "Big warheads", "Bombers explode harder.",
                    "+{0:0%} damage", new[] { 0.3f, 0.6f, 1f }, new[] { 600, 1800, 4500 }),
                W(UpgradeStat.BomberTurnaround, Bombers, "Quick turnaround", "A new bomber flies in sooner.",
                    "back in {0:0.#} s", new[] { 5f, 4f, 3f }, new[] { 600, 1800, 4500 }),

                // ---- larva2000's own (owner: the laser's 120 s cooldown, three upgrades of 10 s each)
                // Owner 2026-12-12: the Disc Laser itself is bought first.
                U(UpgradeStat.DiscLaserUnlock, UpgradeCategory.DiscLaser, "Disc Laser",
                    "Unlocks the two blue beams from the discs.", "unlocked", new[] { 1f }, new[] { 2500 },
                    Profile.HeroShip),
                U(UpgradeStat.LaserCooldown, UpgradeCategory.DiscLaser, "Quick cooling",
                    "The Disc Laser is ready again sooner.", "-{0:0} s cooldown", new[] { 10f, 20f, 30f },
                    new[] { 1000, 3000, 7000 }, Profile.HeroShip),
                U(UpgradeStat.LaserDuration, UpgradeCategory.DiscLaser, "Long burn", "The Disc Laser fires for longer.",
                    "+{0:0.0} s", new[] { 0.5f, 1f, 1.5f }, Three, Profile.HeroShip),
                U(UpgradeStat.LaserPower, UpgradeCategory.DiscLaser, "Hot beams", "The Disc Laser hits harder.",
                    "+{0:0%} damage", new[] { 0.3f, 0.6f, 1f }, Three, Profile.HeroShip),
                U(UpgradeStat.CrescentPower, UpgradeCategory.DiscLaser, "Sharp crescents",
                    "The crescents from the discs hit harder.", "+{0:0%} damage", new[] { 0.25f, 0.5f, 1f },
                    ThreeCheap, Profile.HeroShip),
                U(UpgradeStat.MissileRate, UpgradeCategory.DiscLaser, "Missile rack",
                    "The tail wing fires its missiles more often.", "+{0:0%} rate", new[] { 0.25f, 0.5f, 0.8f },
                    ThreeCheap, Profile.HeroShip),

                // ---- Red Comet's own: dash more often, further, harder; needles through more enemies
                U(UpgradeStat.DashCooldown, UpgradeCategory.RedComet, "Quick burner", "Dash again sooner.",
                    "-{0:0.0} s cooldown", new[] { 0.5f, 1f, 1.5f }, Three, Comet),
                U(UpgradeStat.DashPower, UpgradeCategory.RedComet, "Hot trail",
                    "The dash burns what it crosses harder.", "+{0:0%} damage", new[] { 0.5f, 1f, 2f }, ThreeCheap,
                    Comet),
                U(UpgradeStat.DashReach, UpgradeCategory.RedComet, "Long dash", "Each dash goes further.",
                    "+{0:0} m", new[] { 1f, 2f, 3f }, ThreeCheap, Comet),
                U(UpgradeStat.NeedlePierce, UpgradeCategory.RedComet, "Needle pierce",
                    "Each needle goes through more enemies.", "+{0:0} enemies", new[] { 1f, 2f }, Two, Comet),
                U(UpgradeStat.Slipstream, UpgradeCategory.RedComet, "Slipstream",
                    "The guns fire faster for 2 s after a dash.", "+{0:0%} fire rate", new[] { 0.3f, 0.6f, 1f },
                    Three, Comet),

                // ---- Thunder Hog's own: a bigger, harder, quicker slam; longer reach; safety after a slam
                U(UpgradeStat.SlamRadius, UpgradeCategory.ThunderHog, "Wide slam", "A bigger shock ring.",
                    "+{0:0.##} m", new[] { 0.75f, 1.5f, 2.5f }, Three, Hog),
                U(UpgradeStat.SlamPower, UpgradeCategory.ThunderHog, "Heavy slam", "The shock ring hits harder.",
                    "+{0:0%} damage", new[] { 0.5f, 1f, 1.5f }, ThreeCheap, Hog),
                U(UpgradeStat.SlamCooldown, UpgradeCategory.ThunderHog, "Quick slam", "Slam again sooner.",
                    "-{0:0} s cooldown", new[] { 2f, 4f, 6f }, Three, Hog),
                U(UpgradeStat.PelletReach, UpgradeCategory.ThunderHog, "Long barrels", "The pellets fly further.",
                    "+{0:0} m reach", new[] { 1f, 2f, 3f }, ThreeCheap, Hog),
                U(UpgradeStat.SlamGuard, UpgradeCategory.ThunderHog, "Iron hide",
                    "Nothing can hit you for a moment after a slam.", "{0:0.0} s", new[] { 0.5f, 1f, 1.5f },
                    new[] { 500, 3000, 7000 }, Hog),

                // ---- Iron Anvil's own: faster, heavier slugs; a longer, more frequent Overcharge; a second barrel
                U(UpgradeStat.CannonCharge, UpgradeCategory.IronAnvil, "Fast capacitors", "The cannon charges faster.",
                    "-{0:0%} charge time", new[] { 0.1f, 0.2f, 0.3f }, Three, Anvil),
                U(UpgradeStat.SlugPower, UpgradeCategory.IronAnvil, "Heavy slugs", "The slugs hit harder.",
                    "+{0:0%} damage", new[] { 0.2f, 0.4f, 0.6f }, ThreeCheap, Anvil),
                U(UpgradeStat.OverchargeTime, UpgradeCategory.IronAnvil, "Long overcharge",
                    "Overcharge lasts longer.", "+{0:0.0} s", new[] { 0.5f, 1f, 1.5f }, Three, Anvil),
                U(UpgradeStat.OverchargeCooldown, UpgradeCategory.IronAnvil, "Quick overcharge",
                    "Overcharge is ready again sooner.", "-{0:0} s cooldown", new[] { 2f, 4f, 6f }, Three, Anvil),
                U(UpgradeStat.TwinBarrel, UpgradeCategory.IronAnvil, "Twin barrel",
                    "Two slugs side by side, each a little lighter.", "on", new[] { 1f }, new[] { 8000 }, Anvil),

                // ---- Hive's own: more, stronger, quicker drones; a bigger, more frequent Swarm
                U(UpgradeStat.DroneCount, UpgradeCategory.Hive, "Bigger hive", "More drones fly with you.",
                    "+{0:0} drones", new[] { 1f, 2f }, Two, Hive),
                U(UpgradeStat.DronePower, UpgradeCategory.Hive, "Stingers", "The drones strike harder.",
                    "+{0:0%} damage", new[] { 0.3f, 0.6f, 1f }, ThreeCheap, Hive),
                U(UpgradeStat.DroneSpeed, UpgradeCategory.Hive, "Quick wings",
                    "The drones fly faster and rest less.", "+{0:0%} speed", new[] { 0.2f, 0.4f, 0.6f }, ThreeCheap,
                    Hive),
                U(UpgradeStat.SwarmSize, UpgradeCategory.Hive, "Bigger swarm", "More mini-drones in each Swarm.",
                    "+{0:0} drones", new[] { 4f, 8f, 12f }, Three, Hive),
                U(UpgradeStat.SwarmCooldown, UpgradeCategory.Hive, "Quick swarm", "The Swarm is ready again sooner.",
                    "-{0:0} s cooldown", new[] { 3f, 6f, 9f }, Three, Hive),

                // ---- Ruby Prism's own: more, wider crystals; harder, quicker bursts
                U(UpgradeStat.CrystalCount, UpgradeCategory.RubyPrism, "More crystals",
                    "More crystals circle the ship.", "+{0:0} crystals", new[] { 1f, 2f }, Two, Prism),
                U(UpgradeStat.CrystalReach, UpgradeCategory.RubyPrism, "Wide facets",
                    "The crystals catch shots from further.", "+{0:0%} reach", new[] { 0.25f, 0.5f, 0.8f },
                    ThreeCheap, Prism),
                U(UpgradeStat.BurstPower, UpgradeCategory.RubyPrism, "Sharp shards", "Burst shards hit harder.",
                    "+{0:0%} damage", new[] { 0.5f, 1f, 1.5f }, ThreeCheap, Prism),
                U(UpgradeStat.QuickFocus, UpgradeCategory.RubyPrism, "Quick focus",
                    "Fewer caught shots are needed to burst.", "-{0:0} needed", new[] { 2f, 4f },
                    new[] { 1000, 4500 }, Prism),
                U(UpgradeStat.BurstCooldown, UpgradeCategory.RubyPrism, "Quick burst",
                    "The Prism Burst is ready again sooner.", "-{0:0} s cooldown", new[] { 2f, 4f },
                    new[] { 300, 2400 }, Prism)
            };
        }
    }
}
