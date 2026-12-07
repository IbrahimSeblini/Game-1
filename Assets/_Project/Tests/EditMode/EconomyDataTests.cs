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
        static readonly UpgradeStat[] Waits = { UpgradeStat.SelfRepair, UpgradeStat.RecallBeacon };

        [Test]
        public void Catalog_HasTwentyFiveUpgrades_FivePerTab_OnePerStat()
        {
            UpgradeCatalog catalog = Catalog;
            Assert.AreEqual(25, catalog.upgrades.Length);
            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(UpgradeStat)), catalog.upgrades.Select(u => u.stat));
            Assert.AreEqual(5, catalog.categories.Length);
            foreach (UpgradeCatalog.Category tab in catalog.categories)
            {
                Assert.IsNotNull(tab.icon, tab.title);
                Assert.AreEqual(5, catalog.upgrades.Count(u => u.category == tab.category), tab.title);
            }
        }

        [Test]
        public void EveryLevel_CostsMoreAndDoesMore_AndReads()
        {
            foreach (UpgradeCatalog.Upgrade upgrade in Catalog.upgrades)
            {
                string name = upgrade.title;
                Assert.Greater(upgrade.MaxLevel, 0, name);
                Assert.AreEqual(upgrade.values.Length, upgrade.costs.Length, name);
                Assert.IsNotEmpty(upgrade.description, name);
                bool lowerIsBetter = Waits.Contains(upgrade.stat);
                for (int level = 1; level <= upgrade.MaxLevel; level++)
                {
                    Assert.Greater(upgrade.ValueAt(level), 0f, name);
                    string text = upgrade.Describe(level);
                    Assert.IsFalse(text.Contains("{"), $"{name}: {text}");
                    if (level == 1) continue;
                    Assert.Greater(upgrade.costs[level - 1], upgrade.costs[level - 2], name);
                    if (lowerIsBetter) Assert.Less(upgrade.ValueAt(level), upgrade.ValueAt(level - 1), name);
                    else Assert.Greater(upgrade.ValueAt(level), upgrade.ValueAt(level - 1), name);
                }
            }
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
            UpgradeCatalog catalog = Catalog;
            int firstLevels = catalog.upgrades.Sum(u => u.costs[0]);
            int everything = catalog.upgrades.Sum(u => u.costs.Sum());
            Debug.Log($"Sector 1 first clear (every enemy destroyed): {firstClear} gold. " +
                      $"All first levels: {firstLevels}. Everything: {everything}.");

            Assert.Greater(firstClear, firstLevels / 2, "a first clear must buy at least half of the first levels");
            Assert.Less(firstClear, everything / 6, "upgrades must last well past Sector 1");
        }
    }
}
