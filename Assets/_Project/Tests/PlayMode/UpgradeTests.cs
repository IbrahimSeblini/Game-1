using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Tests.PlayMode
{
    /// <summary>Upgrades bought in the hangar reach the ship, and each one works in a level.</summary>
    public class UpgradeTests
    {
        GameObject _ship;
        PlayerHealth _health;
        LevelDirector _director;

        [SetUp]
        public void FreshProfile()
        {
            Profile.Clear();
            LevelProgress.Current = 0;
        }

        [TearDown]
        public void Restore()
        {
            Profile.Clear();
            Time.timeScale = 1f;
        }

        IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            yield return null; // every Start has run
            _health = Object.FindAnyObjectByType<PlayerHealth>();
            _ship = _health.gameObject;
            _director = Object.FindAnyObjectByType<LevelDirector>();
            // The tests place what they need; the timeline must not add enemies.
            _director.enabled = false;
        }

        T Part<T>() where T : Component => _ship.GetComponent<T>();

        static IEnumerator WaitUntil(Func<bool> done, float seconds)
        {
            float deadline = Time.time + seconds;
            while (!done() && Time.time < deadline) yield return null;
        }

        [UnityTest]
        public IEnumerator NothingBought_TheShipIsStandard()
        {
            yield return LoadLevel();
            Assert.AreEqual(5, _health.Max);
            Assert.AreEqual(5, Part<PowerLevel>().Max);
            Assert.AreEqual(1, Part<PowerLevel>().Current);
            Assert.AreEqual(1f, Part<PlayerWeapon>().DamageScale);
            Assert.AreEqual(0f, Part<PlayerWeapon>().CriticalChance);
            Assert.AreEqual(0f, Part<SpecialMeter>().Charge);
            Assert.IsFalse(Part<Wingmen>().Active);
        }

        [UnityTest]
        public IEnumerator EveryUpgradeAtTheTop_ReachesTheShip()
        {
            // Any level past the top counts as the top.
            foreach (UpgradeStat stat in Enum.GetValues(typeof(UpgradeStat))) Profile.SetLevel(stat, 99);
            yield return LoadLevel();
            UpgradeCatalog catalog = Part<ShipUpgrades>().Catalog;
            float Top(UpgradeStat stat) => catalog.Find(stat).values.Last();

            Assert.AreEqual(5 + Top(UpgradeStat.Armour), _health.Max);
            Assert.AreEqual(_health.Max, _health.Current, "armour comes with full health");
            Assert.AreEqual(Top(UpgradeStat.LastStand), _health.LastStands);
            Assert.AreEqual(1.2f + Top(UpgradeStat.ShockAbsorbers), _health.RecoveryTime, 0.001f);
            Assert.AreEqual(Top(UpgradeStat.SelfRepair), Part<HullRepair>().Interval);
            Assert.AreEqual(Top(UpgradeStat.Shield), _health.Shields);
            Assert.AreEqual(Top(UpgradeStat.PowerGuard), Part<PowerLevel>().Guards);
            Assert.AreEqual(Top(UpgradeStat.FieldRepairs), Part<PickupCollector>().Repairs);

            var weapon = Part<PlayerWeapon>();
            Assert.AreEqual(1f + Top(UpgradeStat.BeamDamage), weapon.DamageScale, 0.001f);
            Assert.AreEqual(1f + Top(UpgradeStat.FireRate), weapon.FireRateScale, 0.001f);
            Assert.AreEqual(Top(UpgradeStat.CriticalShots), weapon.CriticalChance, 0.001f);
            var power = Part<PowerLevel>();
            Assert.AreEqual(7, power.Max);
            Assert.AreEqual(Top(UpgradeStat.HotStart), power.Current);

            Assert.AreEqual(1f + Top(UpgradeStat.Thrusters), Part<PlayerMovement>().SpeedScale, 0.001f);
            Assert.AreEqual(Top(UpgradeStat.ItemMagnet), Part<ItemMagnet>().Radius, 0.001f);
            Assert.AreEqual(1f + Top(UpgradeStat.Salvage), Object.FindAnyObjectByType<LevelGold>().Multiplier, 0.001f);

            Assert.AreEqual(Top(UpgradeStat.LanceCharge), Part<SpecialMeter>().KillCut, 0.001f);
            var meter = Part<SpecialMeter>();
            Assert.AreEqual(Mathf.RoundToInt(meter.BaseKills * 0.85f), meter.KillsNeeded, "5% fewer per Capacitor level");
            Assert.AreEqual(Top(UpgradeStat.LaserCooldown), Part<DiscLaser>().CooldownCut, 0.001f);
            Assert.AreEqual(90f, Part<DiscLaser>().Cooldown, 0.001f, "owner: 120 s, 10 s less per upgrade");
            Assert.AreEqual(Top(UpgradeStat.PreCharge), Part<SpecialMeter>().Charge, 0.001f);
            Assert.AreEqual(1.6f + Top(UpgradeStat.LanceDuration), Part<StarLance>().Duration, 0.001f);
            Assert.AreEqual(1f + Top(UpgradeStat.LanceVoltage), Part<StarLance>().DamageScale, 0.001f);
            Assert.AreEqual(1f + Top(UpgradeStat.LanceWidth), Part<StarLance>().WidthScale, 0.001f);

            var wingmen = Part<Wingmen>();
            Assert.IsTrue(wingmen.Active, "Escort: the level starts with wingmen");
            Assert.AreEqual(Top(UpgradeStat.WingmanArmour), wingmen.Armour);
            Assert.AreEqual(1f + Top(UpgradeStat.WingmanGuns), wingmen.DamageScale, 0.001f);
            Assert.AreEqual(1f + Top(UpgradeStat.WingmanFireRate), wingmen.FireRateScale, 0.001f);
            Assert.AreEqual(Top(UpgradeStat.RecallBeacon), Part<WingmanRecall>().Delay);

            // The gauges make room for the extra pips.
            var health = GameObject.Find("Health").GetComponent<PipRow>();
            var powerPips = GameObject.Find("Power").GetComponent<PipRow>();
            Assert.AreEqual(_health.Max, health.Count);
            Assert.AreEqual(7, powerPips.Count);
            var healthPlate = (RectTransform)GameObject.Find("HealthPlate").transform;
            Assert.Greater(healthPlate.sizeDelta.x, 236f, "the health plate widens for 8 pips");
        }

        [UnityTest]
        public IEnumerator UpgradedShip_MeetsTougherEnemies()
        {
            yield return LoadLevel();
            var spawner = Object.FindAnyObjectByType<EnemySpawner>();
            float designed = _director.Level.difficulty.health;
            Assert.AreEqual(designed, spawner.Difficulty.health, 0.001f, "standard ship: as designed");

            foreach (UpgradeStat stat in Enum.GetValues(typeof(UpgradeStat))) Profile.SetLevel(stat, 99);
            yield return LoadLevel();
            spawner = Object.FindAnyObjectByType<EnemySpawner>();
            Assert.Greater(spawner.Difficulty.health, designed);
        }

        [UnityTest]
        public IEnumerator Overdrive_LetsPowerClimbPastFive()
        {
            yield return LoadLevel();
            var power = Part<PowerLevel>();
            power.ExtraLevels = 2;
            for (int i = 0; i < 10; i++) power.Raise();
            Assert.AreEqual(7, power.Current);
        }

        [UnityTest]
        public IEnumerator CriticalShots_HitTwiceAsHard_AndLookDifferent()
        {
            yield return LoadLevel();
            var weapon = Part<PlayerWeapon>();
            weapon.CriticalChance = 1f;
            yield return new WaitForSeconds(0.3f);
            Bullet[] shots = Object.FindObjectsByType<Bullet>().Where(b => !b.Hostile && b.Critical).ToArray();
            Assert.IsNotEmpty(shots);
            Assert.AreEqual(weapon.Config.damage * weapon.Config.criticalMultiplier, shots[0].Damage, 0.001f);
            Assert.AreEqual("bullet_player_crit", shots[0].GetComponent<SpriteRenderer>().sprite.name);

            // Back to normal shots: the pooled bullets get their normal look back.
            weapon.CriticalChance = 0f;
            yield return new WaitForSeconds(0.3f);
            Bullet normal = Object.FindObjectsByType<Bullet>().First(b => !b.Hostile && !b.Critical);
            Assert.AreEqual("bullet_player", normal.GetComponent<SpriteRenderer>().sprite.name);
        }

        [UnityTest]
        public IEnumerator LastStand_TurnsOneDeadlyHitIntoANearMiss()
        {
            yield return LoadLevel();
            _health.LastStands = 1;
            bool rescued = false;
            _health.Rescued += () => rescued = true;
            _health.TakeDamage(99);
            Assert.IsFalse(_health.IsDead);
            Assert.AreEqual(1, _health.Current);
            Assert.IsTrue(rescued);

            yield return WaitUntil(() => !_health.IsRecovering, 3f);
            _health.TakeDamage(99);
            Assert.IsTrue(_health.IsDead, "only one per level");
        }

        [UnityTest]
        public IEnumerator EnergyShield_TakesWholeHits_ThenTheHullDoes()
        {
            yield return LoadLevel();
            var power = Part<PowerLevel>();
            power.Raise();
            _health.Shields = 2;
            int blocked = 0;
            _health.Blocked += () => blocked++;
            var rings = _ship.GetComponentInChildren<ShieldBubble>().GetComponentsInChildren<SpriteRenderer>()
                .Where(r => r.name.StartsWith("Ring")).ToArray();
            yield return null;
            Assert.AreEqual(2, rings.Count(r => r.enabled), "one ring per shield");

            _health.TakeDamage(3);
            Assert.AreEqual(_health.Max, _health.Current, "no health lost");
            Assert.AreEqual(2, power.Current, "no power lost");
            Assert.AreEqual(1, _health.Shields);
            Assert.AreEqual(1, blocked);
            Assert.IsTrue(_health.IsRecovering, "a short safe time after the shield takes a hit");
            yield return null;
            Assert.AreEqual(1, rings.Count(r => r.enabled));

            yield return WaitUntil(() => !_health.IsRecovering, 3f);
            _health.TakeDamage(1);
            yield return WaitUntil(() => !_health.IsRecovering, 3f);
            Assert.AreEqual(0, _health.Shields);
            Assert.AreEqual(_health.Max, _health.Current, "the second shield took the second hit");
            yield return null;
            Assert.AreEqual(0, rings.Count(r => r.enabled), "no shield left, no ring");

            _health.TakeDamage(1);
            Assert.AreEqual(_health.Max - 1, _health.Current, "then the hull takes hits again");
        }

        [UnityTest]
        public IEnumerator PowerGuard_KeepsThePowerThroughAHit()
        {
            yield return LoadLevel();
            var power = Part<PowerLevel>();
            power.Raise();
            power.Raise();
            power.Guards = 1;
            _health.TakeDamage(1);
            Assert.AreEqual(3, power.Current, "the guard holds");
            Assert.AreEqual(_health.Max - 1, _health.Current, "the hull still takes the hit");

            yield return WaitUntil(() => !_health.IsRecovering, 3f);
            _health.TakeDamage(1);
            Assert.AreEqual(2, power.Current, "the guard is spent");
        }

        [UnityTest]
        public IEnumerator FieldRepairs_SpareItemsMendTheHull()
        {
            yield return LoadLevel();
            var collector = Part<PickupCollector>();
            var meter = Part<SpecialMeter>();
            collector.Repairs = 1;
            _health.TakeDamage(2);
            Part<Wingmen>().Summon(); // after the hit, which would send them away

            collector.Collect(PickupKind.Wingmen); // spare: wingmen already fly
            Assert.AreEqual(_health.Max - 1, _health.Current, "a spare item mends 1 health");
            Assert.AreEqual(0f, meter.Charge, "instead of charging the Star Lance");
            Assert.AreEqual(0, collector.Repairs);

            collector.Collect(PickupKind.Wingmen);
            Assert.AreEqual(_health.Max - 1, _health.Current, "repairs spent");
            Assert.Greater(meter.Charge, 0f, "spare items charge the Lance again");
        }

        [UnityTest]
        public IEnumerator WideStrike_WidensTheColumnAndWhatItHits()
        {
            yield return LoadLevel();
            var lance = Part<StarLance>();
            lance.WidthScale = 1.8f;
            Assert.AreEqual(lance.Config.width * 1.8f, lance.Width, 0.001f);
            Part<SpecialMeter>().Add(1f);
            Assert.IsTrue(lance.Activate());
            Assert.AreEqual(1.8f, _ship.transform.Find("StarLance").localScale.x, 0.001f, "the lightning looks wider");
        }

        [UnityTest]
        public IEnumerator WingmanRapidFire_FiresMoreShots()
        {
            yield return LoadLevel();
            var wingmen = Part<Wingmen>();
            Part<PlayerWeapon>().enabled = false;
            int Shots() => Object.FindObjectsByType<Bullet>().Count(b => !b.Hostile && b.gameObject.activeSelf);

            wingmen.Summon();
            yield return new WaitForSeconds(1f);
            int normal = Shots();
            wingmen.Dismiss();
            yield return WaitUntil(() => Shots() == 0, 3f);

            wingmen.FireRateScale = 2f;
            wingmen.Summon();
            yield return new WaitForSeconds(1f);
            Assert.Greater(Shots(), normal, "twice the rate, more shots in the air");
        }

        [UnityTest]
        public IEnumerator SelfRepair_GivesHealthBackAfterAWhileUnhurt()
        {
            yield return LoadLevel();
            var repair = Part<HullRepair>();
            repair.Interval = 0.4f;
            _health.TakeDamage(2);
            Assert.AreEqual(_health.Max - 2, _health.Current);
            yield return WaitUntil(() => _health.Current == _health.Max, 2f);
            Assert.AreEqual(_health.Max, _health.Current);
        }

        [UnityTest]
        public IEnumerator WingmanArmour_KeepsThemThroughAHit()
        {
            yield return LoadLevel();
            var wingmen = Part<Wingmen>();
            wingmen.Armour = 1;
            wingmen.Summon();
            _health.TakeDamage(1);
            Assert.IsTrue(wingmen.Active, "the armour holds");

            yield return WaitUntil(() => !_health.IsRecovering, 3f);
            _health.TakeDamage(1);
            Assert.IsFalse(wingmen.Active, "the armour is spent");
        }

        [UnityTest]
        public IEnumerator RecallBeacon_BringsLostWingmenBack()
        {
            yield return LoadLevel();
            var wingmen = Part<Wingmen>();
            Part<WingmanRecall>().Delay = 0.3f;
            wingmen.Summon();
            _health.TakeDamage(1);
            Assert.IsFalse(wingmen.Active);
            yield return WaitUntil(() => wingmen.Active, 2f);
            Assert.IsTrue(wingmen.Active);
        }

        [UnityTest]
        public IEnumerator ItemMagnet_PullsItemsIn()
        {
            yield return LoadLevel();
            Pickup prefab = _director.Level.waves.First(w => w.reward != null && w.reward.Kind == PickupKind.Power).reward;
            var power = Part<PowerLevel>();
            Part<ItemMagnet>().Radius = 6f;
            // Off to the side and above: without the magnet it would drift past.
            Pickup item = Object.Instantiate(prefab, _ship.transform.position + new Vector3(3.5f, 3.5f, 0f),
                Quaternion.identity);
            item.Drop(p => p.gameObject.SetActive(false));
            yield return WaitUntil(() => power.Current == 2, 1.5f);
            Assert.AreEqual(2, power.Current);
        }
    }
}
