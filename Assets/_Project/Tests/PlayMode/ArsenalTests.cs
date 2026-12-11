using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Power items, wave rewards, wingmen and the Star Lance.</summary>
    public class ArsenalTests
    {
        PlayerHealth _player;
        PowerLevel _power;
        PickupCollector _collector;
        Wingmen _wingmen;
        SpecialMeter _meter;
        StarLance _lance;
        EnemySpawner _spawner;
        LevelDirector _director;

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync("Level");
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _power = _player.GetComponent<PowerLevel>();
            _collector = _player.GetComponent<PickupCollector>();
            _wingmen = _player.GetComponent<Wingmen>();
            _meter = _player.GetComponent<SpecialMeter>();
            _lance = _player.GetComponent<StarLance>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _director.enabled = false;
        }

        Enemy Prefab(string name) => _director.Level.waves.First(w => w.enemy.name == name).enemy;

        Pickup Item(PickupKind kind) => _director.Level.waves.First(w => w.reward != null && w.reward.Kind == kind).reward;

        static int Count<T>(System.Func<T, bool> where) where T : Component => Object.FindObjectsByType<T>().Count(where);

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        [UnityTest]
        public IEnumerator PowerItem_AddsBulletsToEachVolley()
        {
            var weapon = _player.GetComponent<PlayerWeapon>();
            int volley = 0;
            float muzzle = _player.transform.position.y + weapon.Config.muzzleOffset;
            weapon.Fired += () => volley = Count<Bullet>(b => !b.Hostile && Mathf.Abs(b.transform.position.y - muzzle) < 0.4f);

            yield return WaitUntil(() => volley > 0, 1f);
            Assert.AreEqual(weapon.Config.stages[0].barrels.Length, volley);

            _collector.Collect(PickupKind.Power);
            Assert.AreEqual(2, _power.Current);
            volley = 0;
            yield return WaitUntil(() => volley > 0, 1f);
            Assert.AreEqual(weapon.Config.stages[1].barrels.Length, volley);
        }

        [UnityTest]
        public IEnumerator Hit_LowersPowerByOne_AndSendsTheWingmenAway()
        {
            _collector.Collect(PickupKind.Power);
            _collector.Collect(PickupKind.Power);
            _collector.Collect(PickupKind.Wingmen);
            Assert.AreEqual(3, _power.Current);
            Assert.IsTrue(_wingmen.Active);

            _player.TakeDamage(1);
            yield return null;
            Assert.AreEqual(2, _power.Current);
            Assert.IsFalse(_wingmen.Active);
            Assert.AreEqual(0, Count<Wingman>(w => w.gameObject.activeInHierarchy));
        }

        [UnityTest]
        public IEnumerator Item_IsAnnouncedOnScreen()
        {
            var callout = GameObject.Find("Callout");
            _collector.Collect(PickupKind.Power);
            yield return null;
            yield return null;
            Assert.AreEqual("POWER UP!", callout.GetComponentInChildren<TMPro.TMP_Text>().text);
            Assert.Greater(callout.GetComponent<CanvasGroup>().alpha, 0.5f);
        }

        [UnityTest]
        public IEnumerator UnusableItem_ChargesTheStarLanceInstead()
        {
            for (int i = 1; i < _power.Max; i++) _collector.Collect(PickupKind.Power);
            Assert.IsTrue(_power.IsMax);
            _collector.Collect(PickupKind.Power);
            yield return null;
            Assert.Greater(_meter.Charge, 0f);
        }

        [UnityTest]
        public IEnumerator Item_IsCollectedByFlyingOverIt()
        {
            _player.Invulnerable = true;
            Pickup item = Object.Instantiate(Item(PickupKind.Power), _player.transform.position + Vector3.up * 1.5f,
                Quaternion.identity);
            item.Drop(null);
            yield return WaitUntil(() => _power.Current > 1, 3f);
            Assert.AreEqual(2, _power.Current);
        }

        /// <summary>Plays one item wave, all destroyed or one escaped, with the ship at <paramref name="power"/>.</summary>
        IEnumerator PlayWave(int count, bool killAll, int power = 3)
        {
            while (_power.Current < power && _power.Raise()) { }
            _player.Invulnerable = true;
            _player.GetComponent<PlayerWeapon>().enabled = false;
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.waves = new[]
            {
                new LevelDefinition.Wave
                {
                    time = 0.1f, enemy = Prefab("EnemyScout"), count = count, interval = 0.05f, x = -0.3f, xStep = 0.3f,
                    reward = Item(PickupKind.Power)
                }
            };
            _director.Load(level);
            _director.enabled = true;
            yield return WaitUntil(() => _spawner.Alive.Count == count, 2f);
            Assert.AreEqual(count, _spawner.Alive.Count);

            Enemy[] wave = _spawner.Alive.ToArray();
            for (int i = 0; i < wave.Length; i++)
            {
                if (killAll || i > 0) wave[i].TakeDamage(999, wave[i].transform.position);
                else wave[i].Despawn(); // flies off screen
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator WaveDestroyedCompletely_DropsItsReward()
        {
            yield return PlayWave(3, true);
            Assert.AreEqual(1, Count<Pickup>(p => p.gameObject.activeInHierarchy));
        }

        [UnityTest]
        public IEnumerator WaveWithAnEscapedEnemy_DropsNothing()
        {
            yield return PlayWave(3, false);
            Assert.AreEqual(0, Count<Pickup>(p => p.gameObject.activeInHierarchy));
        }

        [UnityTest]
        public IEnumerator WeakShip_WaveWithAnEscapedEnemy_StillDropsItsReward()
        {
            // Catch-up: a ship below power 3 is never left without items.
            yield return PlayWave(3, false, power: 1);
            Assert.AreEqual(1, Count<Pickup>(p => p.gameObject.activeInHierarchy));
        }

        [UnityTest]
        public IEnumerator BigWaveWithOneEscapedEnemy_StillDropsItsReward()
        {
            yield return PlayWave(4, false);
            Assert.AreEqual(1, Count<Pickup>(p => p.gameObject.activeInHierarchy));
        }

        [UnityTest]
        public IEnumerator Kills_FillTheMeter_HalfTheLevelsEnemies()
        {
            Assert.AreEqual(Mathf.Max(150, Mathf.CeilToInt(_director.Level.EnemyCount * 0.5f)), _meter.KillsNeeded);
            for (int i = 0; i < _meter.KillsNeeded; i++)
            {
                Assert.IsFalse(_meter.IsFull, $"full after {i} kills");
                Enemy scout = _spawner.Spawn(Prefab("EnemyScout"), new Vector2(5f, 8f));
                scout.TakeDamage(999, scout.transform.position);
            }
            yield return null;
            Assert.IsTrue(_meter.IsFull);
        }

        [UnityTest]
        public IEnumerator StarLance_NeedsAFullMeter()
        {
            yield return null;
            Assert.IsFalse(_lance.Activate());
            _meter.Add(1f);
            Assert.IsTrue(_lance.Activate());
            Assert.AreEqual(0f, _meter.Charge);
        }

        [UnityTest]
        public IEnumerator StarLance_ClearsBullets_AndDestroysEnemiesInItsPath()
        {
            _player.GetComponent<PlayerWeapon>().enabled = false;
            Vector3 ship = _player.transform.position;
            Enemy inPath = _spawner.Spawn(Prefab("EnemyScout"), new Vector2(ship.x, 6f));
            Enemy aside = _spawner.Spawn(Prefab("EnemyGunship"), new Vector2(ship.x + 5.5f, 9f));
            var pools = Object.FindAnyObjectByType<Pools>();
            Pool<Bullet> shots = pools.For(inPath.Config.bulletPrefab);
            for (int i = 0; i < 3; i++)
                shots.Get(new Vector3(-5f + i * 2f, 2f, 0f)).Launch(Vector2.down * 0.1f, 1, shots.ReleaseAction);
            yield return null;

            _meter.Add(1f);
            Assert.IsTrue(_lance.Activate());
            Assert.IsTrue(_player.Shielded);
            yield return new WaitForSeconds(0.4f);
            Assert.IsFalse(inPath.gameObject.activeSelf, "the enemy in the column is destroyed");
            Assert.IsTrue(aside.gameObject.activeSelf, "an enemy beside the column is untouched");
            Assert.AreEqual(0, Count<Bullet>(b => b.Hostile && b.gameObject.activeInHierarchy));

            yield return WaitUntil(() => !_lance.IsActive, 3f);
            Assert.IsFalse(_player.Shielded);
        }

        [UnityTest]
        public IEnumerator Wingmen_FlyBesideTheShip_AndShoot()
        {
            _player.Invulnerable = true;
            _player.GetComponent<PlayerWeapon>().enabled = false;
            _collector.Collect(PickupKind.Wingmen);
            yield return new WaitForSeconds(0.8f);

            Wingman[] craft = Object.FindObjectsByType<Wingman>();
            Assert.AreEqual(2, craft.Length);
            Assert.That(craft.Select(w => Mathf.Sign(w.transform.position.x - _player.transform.position.x)).Distinct().Count(),
                Is.EqualTo(2), "one on each side");
            foreach (Wingman w in craft)
                Assert.Greater(Count<Bullet>(b => !b.Hostile && Mathf.Abs(b.transform.position.x - w.transform.position.x) < 0.3f), 0);
        }
    }
}
