using System;
using NUnit.Framework;
using UnityEditor;

namespace Game.Tests
{
    /// <summary>Hybrid difficulty: upgrades beyond what a level was built for make enemies tougher, by part.</summary>
    public class BalanceTests
    {
        static T Data<T>(string name) where T : UnityEngine.Object =>
            AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");

        static (float offence, float defence) Strength(Func<UpgradeStat, int> levelOf)
        {
            var upgrades = Data<UpgradeCatalog>("Upgrades");
            var balance = Data<BalanceConfig>("Balance");
            return (ShipStrength.Offence(upgrades, levelOf, balance, Data<WeaponConfig>("PlayerWeapon").criticalMultiplier),
                ShipStrength.Defence(upgrades, levelOf, balance, Data<PlayerConfig>("Player").maxHealth));
        }

        static LevelDefinition.Difficulty Scaled(LevelDefinition level, (float offence, float defence) ship) =>
            ShipStrength.Scale(level.difficulty, Data<BalanceConfig>("Balance"), ship.offence, ship.defence,
                level.expectedOffence, level.expectedDefence);

        [Test]
        public void NoUpgrades_PlaysEveryLevelAsDesigned()
        {
            var ship = Strength(_ => 0);
            Assert.AreEqual(1f, ship.offence, 0.001f);
            Assert.AreEqual(1f, ship.defence, 0.001f);
            foreach (LevelDefinition level in Data<LevelCatalog>("Levels").levels)
            {
                LevelDefinition.Difficulty played = Scaled(level, ship);
                Assert.AreEqual(level.difficulty.health, played.health, 0.001f, level.name);
                Assert.AreEqual(level.difficulty.fireRate, played.fireRate, 0.001f, level.name);
            }
        }

        [Test]
        public void MaxedShip_MeetsTougherEnemies_ButGrowsFasterThanThey()
        {
            var ship = Strength(_ => 99);
            var balance = Data<BalanceConfig>("Balance");
            foreach (LevelDefinition level in Data<LevelCatalog>("Levels").levels)
            {
                LevelDefinition.Difficulty played = Scaled(level, ship);
                Assert.Greater(played.health, level.difficulty.health, level.name);
                Assert.LessOrEqual(played.health, level.difficulty.health * balance.maxHealthBoost + 0.001f);
                Assert.LessOrEqual(played.fireRate, level.difficulty.fireRate * balance.maxFireRateBoost + 0.001f);
                // Upgrades must stay worth buying: firepower grows more than enemy health.
                Assert.Greater(ship.offence, played.health / level.difficulty.health, level.name);
            }
        }

        [Test]
        public void EachLevel_ExpectsAtLeastAsMuchShipAsTheOneBefore()
        {
            LevelDefinition[] levels = Data<LevelCatalog>("Levels").levels;
            for (int i = 1; i < levels.Length; i++)
            {
                Assert.GreaterOrEqual(levels[i].expectedOffence, levels[i - 1].expectedOffence);
                Assert.GreaterOrEqual(levels[i].expectedDefence, levels[i - 1].expectedDefence);
            }
        }
    }
}
