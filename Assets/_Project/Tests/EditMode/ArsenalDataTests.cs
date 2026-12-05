using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class ArsenalDataTests
    {
        static T Data<T>(string name) where T : Object => AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");

        [Test]
        public void Weapon_HasFivePowerLevels_PlusTwoForOverdrive_EachAtLeastAsStrongAsTheLast()
        {
            WeaponConfig weapon = Data<WeaponConfig>("PlayerWeapon");
            Assert.AreEqual(5, weapon.standardLevels);
            Assert.AreEqual(7, weapon.MaxLevel);
            for (int i = 1; i < weapon.stages.Length; i++)
                Assert.GreaterOrEqual(weapon.stages[i].barrels.Length, weapon.stages[i - 1].barrels.Length);
        }

        [Test]
        public void Weapon_PatternsAreSymmetric()
        {
            foreach (WeaponConfig.Stage stage in Data<WeaponConfig>("PlayerWeapon").stages)
            {
                Assert.AreEqual(0f, stage.barrels.Sum(b => b.offset.x), 0.001f);
                Assert.AreEqual(0f, stage.barrels.Sum(b => b.angle), 0.001f);
            }
        }

        [Test]
        public void Direction_TurnsRightForPositiveAngles()
        {
            Assert.That(Vector2.Distance(WeaponConfig.Direction(0f), Vector2.up), Is.LessThan(0.001f));
            Assert.Greater(WeaponConfig.Direction(10f).x, 0f);
            Assert.Less(WeaponConfig.Direction(-10f).x, 0f);
        }

        [Test]
        public void Level1_OffersPowerAndWingmen()
        {
            LevelDefinition.Wave[] waves = Data<LevelDefinition>("Level01").waves;
            int power = waves.Count(w => w.reward != null && w.reward.Kind == PickupKind.Power);
            int wingmen = waves.Count(w => w.reward != null && w.reward.Kind == PickupKind.Wingmen);
            // Enough power items to reach the top level even after a few hits.
            Assert.GreaterOrEqual(power, Data<WeaponConfig>("PlayerWeapon").standardLevels + 2);
            Assert.GreaterOrEqual(wingmen, 2);
        }

        [Test]
        public void EveryEnemy_ChargesTheStarLance()
        {
            foreach (string name in new[] { "EnemyScout", "EnemyDiver", "EnemyGunship" })
                Assert.Greater(Data<EnemyConfig>(name).specialCharge, 0f, name);
        }
    }
}
