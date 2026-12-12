using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The upgrade catalog and the gold the levels pay.</summary>
    public class EconomyDataTests
    {
        static T Data<T>(string name) where T : UnityEngine.Object =>
            AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");

        static UpgradeCatalog Catalog => Data<UpgradeCatalog>("Upgrades");

        // Upgrades whose value is a waiting time: lower is better.
        static readonly UpgradeStat[] Waits =
        {
            UpgradeStat.SelfRepair, UpgradeStat.RecallBeacon, UpgradeStat.ShieldRecharge, UpgradeStat.BomberTurnaround
        };

        static readonly string[] Squads = { "escort", "gunships", "shields", "bombers" };

        [Test]
        public void Catalog_FiveSharedTabsOfFive_ThenEachShipsOwnTabOfFive_OnePerStat()
        {
            UpgradeCatalog catalog = Catalog;
            // Five shared tabs of five (the Wingmen tab: three every squad shares, two per squad), six ships' own,
            // plus the Star Lance and Disc Laser unlocks (owner 2026-12-12) as a sixth card in their tabs.
            Assert.AreEqual(25 + 3 * 2 + 6 * 5 + 2, catalog.upgrades.Length);
            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(UpgradeStat)), catalog.upgrades.Select(u => u.stat));
            CollectionAssert.AreEqual(Enum.GetValues(typeof(UpgradeCategory)), catalog.categories.Select(t => t.category));
            foreach (UpgradeCatalog.Category tab in catalog.categories)
            {
                Assert.IsNotNull(tab.icon, tab.title);
                UpgradeCatalog.Upgrade[] inTab = catalog.upgrades.Where(u => u.category == tab.category).ToArray();
                if (tab.category == UpgradeCategory.Wingmen)
                    foreach (string squad in Squads)
                    {
                        UpgradeCatalog.Upgrade[] shown = inTab.Where(u => u.IsForSquad(squad)).ToArray();
                        Assert.AreEqual(5, shown.Length, squad);
                        Assert.AreEqual(2, shown.Count(u => u.squad == squad), $"{squad}: two of its own");
                    }
                else
                {
                    bool unlockTab = tab.category is UpgradeCategory.StarLance or UpgradeCategory.DiscLaser;
                    Assert.AreEqual(unlockTab ? 6 : 5, inTab.Length, tab.title);
                    if (unlockTab) Assert.AreEqual("unlocked", inTab[0].effect, $"{tab.title}: the unlock comes first");
                    Assert.IsTrue(inTab.All(u => string.IsNullOrEmpty(u.squad)), tab.title);
                }
                Assert.IsTrue(inTab.All(u => u.ship == tab.ship), $"{tab.title}: its upgrades are for its ships");
            }
            string[] ships = { "larva2000", "comet", "hog", "anvil", "hive", "prism" };
            foreach (string ship in ships)
            {
                Assert.AreEqual(6, catalog.TabsFor(ship).Count, ship);
                Assert.AreEqual(ship, catalog.TabsFor(ship)[5].ship, $"{ship}'s own tab comes last");
            }
        }

        [Test]
        public void StarLance_ComesOnceOrTwice_InMidAndLateLevels()
        {
            // Owner: 1 to 2 Lances in mid to late levels. Killing every wave enemy (bosses add more) gives this many.
            var lance = Data<SpecialConfig>("StarLance");
            LevelCatalog levels = Data<LevelCatalog>("Levels");
            for (int i = 10; i < levels.Count; i++)
            {
                LevelDefinition level = levels.levels[i];
                float lances = (float)level.EnemyCount / SpecialMeter.KillsFor(lance, level);
                Assert.That(lances, Is.InRange(1f, 2f), $"level {i + 1}: {lances:0.00} Lances");
            }
        }

        [Test]
        public void Capacitor_And_QuickCooling_FollowTheOwnersSteps()
        {
            UpgradeCatalog.Upgrade capacitor = Catalog.upgrades.Single(u => u.stat == UpgradeStat.LanceCharge);
            CollectionAssert.AreEqual(new[] { 0.05f, 0.1f, 0.15f }, capacitor.values, "5% fewer kills per level");
            Assert.AreEqual(120f, Data<DiscLaserConfig>("HeroDiscLaser").cooldown);
            UpgradeCatalog.Upgrade cooling = Catalog.upgrades.Single(u => u.stat == UpgradeStat.LaserCooldown);
            CollectionAssert.AreEqual(new[] { 10f, 20f, 30f }, cooling.values, "10 s less per level, three levels");
        }

        [Test]
        public void EveryLevel_CostsMoreAndDoesMore_AndReads()
        {
            foreach (UpgradeCatalog.Upgrade upgrade in Catalog.upgrades)
            {
                Assert.IsNotEmpty(upgrade.description, upgrade.title);
                bool lowerIsBetter = Waits.Contains(upgrade.stat);
                // The standard values, then each ship's own (ShipTuning).
                foreach (string ship in new[] { "" }.Concat(upgrade.variants.Select(v => v.ship)))
                {
                    string name = $"{upgrade.title} ({ship})";
                    Assert.Greater(upgrade.MaxLevelFor(ship), 0, name);
                    Assert.AreEqual(upgrade.ValuesFor(ship).Length, upgrade.CostsFor(ship).Length, name);
                    int[] costs = upgrade.CostsFor(ship);
                    for (int level = 1; level <= upgrade.MaxLevelFor(ship); level++)
                    {
                        Assert.Greater(upgrade.ValueAt(ship, level), 0f, name);
                        string text = upgrade.Describe(ship, level);
                        Assert.IsFalse(text.Contains("{"), $"{name}: {text}");
                        if (level == 1) continue;
                        Assert.Greater(costs[level - 1], costs[level - 2], name);
                        if (lowerIsBetter) Assert.Less(upgrade.ValueAt(ship, level), upgrade.ValueAt(ship, level - 1), name);
                        else Assert.Greater(upgrade.ValueAt(ship, level), upgrade.ValueAt(ship, level - 1), name);
                    }
                }
            }
        }

        [Test]
        public void SharedUpgrades_FitEachShipsDesign()
        {
            // Owner, 2026-12-11: the fragile Comet gets little hull but more damage and speed; the tank more hull.
            float Top(UpgradeStat stat, string ship)
            {
                UpgradeCatalog.Upgrade u = Catalog.Find(stat);
                return u.ValueAt(ship, u.MaxLevelFor(ship));
            }
            const string hero = Profile.HeroShip;
            Assert.Less(Top(UpgradeStat.Armour, "comet"), Top(UpgradeStat.Armour, hero));
            Assert.Less(Top(UpgradeStat.Shield, "comet"), Top(UpgradeStat.Shield, hero));
            Assert.Greater(Top(UpgradeStat.BeamDamage, "comet"), Top(UpgradeStat.BeamDamage, hero));
            Assert.Greater(Top(UpgradeStat.Thrusters, "comet"), Top(UpgradeStat.Thrusters, hero));
            Assert.Greater(Top(UpgradeStat.Armour, "hog"), Top(UpgradeStat.Armour, hero));
            Assert.Less(Top(UpgradeStat.Thrusters, "hog"), Top(UpgradeStat.Thrusters, hero));
            Assert.Less(Top(UpgradeStat.BeamDamage, "anvil"), Top(UpgradeStat.BeamDamage, hero));
            Assert.Greater(Top(UpgradeStat.WingmanGuns, "hive"), Top(UpgradeStat.WingmanGuns, hero));
            Assert.Greater(Top(UpgradeStat.GunshipShells, "hive"), Top(UpgradeStat.GunshipShells, hero));
            Assert.Greater(Top(UpgradeStat.ShieldArcs, "hive"), Top(UpgradeStat.ShieldArcs, hero));
            Assert.Less(Top(UpgradeStat.BomberTurnaround, "hive"), Top(UpgradeStat.BomberTurnaround, hero));
            Assert.Greater(Top(UpgradeStat.Shield, "prism"), Top(UpgradeStat.Shield, hero));
            Assert.IsTrue(Catalog.upgrades.All(u => u.variants.All(v => v.ship != hero)), "larva2000 is the standard");
        }

        [Test]
        public void EachLevel_PaysMoreThanTheOneBefore_AndTheBossTestPaysNothing()
        {
            LevelCatalog levels = Data<LevelCatalog>("Levels");
            for (int i = 1; i < levels.Count; i++)
            {
                Assert.Greater(levels.levels[i].goldScale, levels.levels[i - 1].goldScale, levels.levels[i].title);
                Assert.Greater(levels.levels[i].winGold, levels.levels[i - 1].winGold, levels.levels[i].title);
            }
            Assert.IsNotEmpty(levels.bossTests);
            foreach (LevelDefinition test in levels.bossTests)
            {
                Assert.AreEqual(0f, test.goldScale, test.title);
                Assert.AreEqual(0, test.winGold, test.title);
            }
        }

        [Test]
        public void EveryEnemy_PaysGold()
        {
            foreach (string name in new[]
                     {
                         "EnemyScout", "EnemyDiver", "EnemyGunship", "EnemyRaider", "EnemyOrb", "BossGraxHorn", "EnemyRockBig",
                         "EnemyMite", "EnemyDriller", "EnemySower", "EnemyPincer", "EnemyWarden", "EnemyTumbler", "EnemyLancer",
                         "BossSkarvo", "BossSkarvoHead"
                     })
                Assert.Greater(Data<EnemyConfig>(name).gold, 0, name);
        }

        /// <summary>
        /// A first clear of Sector 1 buys most first levels, while everything costs many times more, so upgrades last
        /// for the whole game.
        /// </summary>
        [Test]
        public void FirstClearOfSectorOne_BuysTheBasics_ButFarFromEverything()
        {
            LevelCatalog levels = Data<LevelCatalog>("Levels");
            int firstClear = 0;
            foreach (LevelDefinition level in levels.levels.Take(5))
            {
                int kills = level.waves.Sum(w => w.count * w.enemy.Config.gold);
                firstClear += Mathf.RoundToInt(kills * level.goldScale) + level.winGold;
            }
            // One ship's upgrades (each ship buys its own): larva2000's, the ship a new player flies, with the escort
            // (the other squads' own upgrades come with buying them).
            UpgradeCatalog.Upgrade[] ship = Catalog.upgrades
                .Where(u => u.IsFor(Profile.HeroShip) && u.IsForSquad("escort")).ToArray();
            int firstLevels = ship.Sum(u => u.costs[0]);
            int everything = ship.Sum(u => u.costs.Sum());
            Debug.Log($"Sector 1 first clear (every enemy destroyed): {firstClear} gold. " +
                      $"All first levels: {firstLevels}. Everything: {everything}.");

            Assert.Greater(firstClear, firstLevels / 2, "a first clear must buy at least half of the first levels");
            Assert.Less(firstClear, everything / 6, "upgrades must last well past Sector 1");
        }
    }
}
