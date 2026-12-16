using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Owner 2026-12-12: bought Lance and Disc Laser, Lance item drops, +1 gold a kill, Sector 1 doubled.</summary>
    public class UnlockDataTests
    {
        static T Data<T>(string name) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");

        [Test]
        public void LanceAndDiscLaser_AreOneLevelUnlocks_InTheShop()
        {
            var catalog = Data<UpgradeCatalog>("Upgrades");
            var lance = catalog.upgrades.Single(u => u.stat == UpgradeStat.LanceUnlock);
            var laser = catalog.upgrades.Single(u => u.stat == UpgradeStat.DiscLaserUnlock);
            Assert.AreEqual(UpgradeCategory.StarLance, lance.category);
            Assert.AreEqual(UpgradeCategory.DiscLaser, laser.category);
            Assert.AreEqual(Profile.HeroShip, laser.ship);
            Assert.AreEqual(1, lance.MaxLevelFor(Profile.HeroShip));
            Assert.AreEqual(1, laser.MaxLevelFor(Profile.HeroShip));
            Assert.Greater(lance.CostsFor(Profile.HeroShip)[0], 0);
            Assert.Greater(laser.CostsFor(Profile.HeroShip)[0], 0);
        }

        [Test]
        public void LanceItem_DropsFromThreePercentOfKills()
        {
            Assert.AreEqual(0.03f, Data<PickupConfig>("Pickups").lanceDropChance, 1e-4f);
        }

        [Test]
        public void PowerItem_DropsFromThreePercentOfKills()
        {
            Assert.AreEqual(0.03f, Data<PickupConfig>("Pickups").powerDropChance, 1e-4f);
            Assert.AreEqual(0.03f, Data<PickupConfig>("Pickups").wingmenDropChance, 1e-4f, "wingmen items too");
        }

        [Test]
        public void SectorOne_EnemiesKeepTheirBaseHitPoints()
        {
            for (int i = 1; i <= 5; i++)
                Assert.AreEqual(1f, Data<LevelDefinition>($"Level0{i}").enemyToughness, 1e-4f, $"Level0{i}");
            Assert.AreEqual(1f, Data<LevelDefinition>("Level06").enemyToughness, 1e-4f);
        }

        [Test]
        public void EveryKill_PaysOneGoldMore()
        {
            Assert.AreEqual(1f, Data<EconomyConfig>("Economy").killGoldBonus, 1e-4f);
        }

        [Test]
        public void LevelOne_HasFourTimesItsEnemies_LaterLevelsAFewMore()
        {
            // Owner 2026-12-16: Level 1 +100% on top of its +100%; the rest a decreasing share more (AgentScripts/Difficulty.cs).
            Assert.AreEqual(3f, Data<LevelDefinition>("Level01").extraEnemies, 1e-4f);
            for (int i = 2; i <= 40; i++)
            {
                float extra = Data<LevelDefinition>($"Level{i:00}").extraEnemies;
                Assert.That(extra, Is.InRange(0.5f, 3f), $"Level{i:00}");
            }
        }
    }
}
