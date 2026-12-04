using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public class LevelTests
    {
        PlayerHealth _player;
        EnemySpawner _spawner;
        LevelDirector _director;

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync("Level");
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            // Most tests place their own enemies; the timeline must not add more.
            _director.enabled = false;
        }

        [TearDown]
        public void RestoreTime() => Time.timeScale = 1f;

        Enemy Prefab(string name) => _director.Level.waves.First(w => w.enemy.name == name).enemy;

        static int HostileBullets() => Object.FindObjectsByType<Bullet>().Count(b => b.Hostile);

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        [UnityTest]
        public IEnumerator Player_FiresWithoutInput()
        {
            yield return new WaitForSeconds(0.3f);
            Assert.IsNotEmpty(Object.FindObjectsByType<Bullet>());
        }

        [UnityTest]
        public IEnumerator Player_CannotLeaveTheScreen()
        {
            _player.GetComponent<PlayerMovement>().Move(Vector2.right, 100f);
            yield return null;
            Assert.Less(_player.transform.position.x, 10f);
        }

        [UnityTest]
        public IEnumerator AutoFire_DestroysScoutAhead()
        {
            Enemy enemy = _spawner.Spawn(Prefab("EnemyScout"), (Vector2)_player.transform.position + Vector2.up * 4f);
            // The enemy sways, so keep the ship underneath it.
            float deadline = Time.time + 1.5f;
            while (Time.time < deadline && enemy.gameObject.activeSelf)
            {
                Vector3 ship = _player.transform.position;
                ship.x = enemy.transform.position.x;
                _player.transform.position = ship;
                yield return null;
            }
            Assert.IsFalse(enemy.gameObject.activeSelf);
            Assert.IsFalse(_player.IsDead);
        }

        [UnityTest]
        public IEnumerator EnemyBody_CostsHealth_ThenTheShipRecovers()
        {
            Enemy scout = _spawner.Spawn(Prefab("EnemyScout"), _player.transform.position);
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(_player.Max - scout.Config.contactDamage, _player.Current);
            Assert.IsTrue(_player.IsRecovering);

            // Still touching the enemy, but blinking: no further damage.
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(_player.Max - scout.Config.contactDamage, _player.Current);
            Assert.IsFalse(_player.IsDead);
        }

        [UnityTest]
        public IEnumerator EmptyHealth_KillsPlayer_AndLevelRestartsWithinOneSecond()
        {
            PlayerHealth dead = _player;
            dead.TakeDamage(dead.Max);
            yield return null;
            Assert.IsTrue(dead.IsDead);

            yield return new WaitForSeconds(0.9f);
            Assert.IsTrue(dead == null, "old level should be unloaded");
            var fresh = Object.FindAnyObjectByType<PlayerHealth>();
            Assert.IsNotNull(fresh);
            Assert.IsFalse(fresh.IsDead);
        }

        [UnityTest]
        public IEnumerator EnemyBullet_CostsOneHealth()
        {
            // High above and off to the side, so only its aimed shot can reach the player.
            _spawner.Spawn(Prefab("EnemyScout"), new Vector2(4f, 4f));
            yield return WaitUntil(() => _player.Current < _player.Max, 5f);
            Assert.AreEqual(_player.Max - 1, _player.Current);
        }

        [UnityTest]
        public IEnumerator Diver_HitsAPlayerWhoStandsStill()
        {
            // Otherwise auto-fire can shoot the diver down just before it arrives.
            _player.GetComponent<PlayerWeapon>().enabled = false;
            _spawner.Spawn(Prefab("EnemyDiver"), new Vector2(4f, 9f));
            yield return WaitUntil(() => _player.Current < _player.Max, 5f);
            Assert.Less(_player.Current, _player.Max);
        }

        [UnityTest]
        public IEnumerator Diver_CanBeDodgedAfterItsWarning()
        {
            Enemy diver = _spawner.Spawn(Prefab("EnemyDiver"), new Vector2(4f, 9f));
            GameObject warning = diver.transform.Find("ShotWarning").gameObject;
            yield return WaitUntil(() => warning.activeSelf, 3f);
            Assert.IsTrue(warning.activeSelf, "the diver must warn before charging");

            Vector3 dodge = _player.transform.position;
            dodge.x = -5.5f;
            _player.transform.position = dodge;
            yield return WaitUntil(() => !diver.gameObject.activeSelf, 5f);
            Assert.IsFalse(diver.gameObject.activeSelf);
            Assert.AreEqual(_player.Max, _player.Current);
        }

        [UnityTest]
        public IEnumerator Gunship_FiresItsWholeFan()
        {
            _player.Invulnerable = true;
            Enemy gunship = _spawner.Spawn(Prefab("EnemyGunship"), new Vector2(4f, 9f));
            yield return WaitUntil(() => HostileBullets() > 0, 5f);
            Assert.AreEqual(gunship.Config.bulletCount, HostileBullets());
        }

        [UnityTest]
        public IEnumerator HealthBar_ShowsOneVisiblePipPerHealthPoint()
        {
            yield return null;
            var pips = GameObject.Find("Health").GetComponentsInChildren<UnityEngine.UI.Image>()
                .Where(i => i.gameObject.name.StartsWith("Pip")).ToArray();
            Assert.AreEqual(_player.Max, pips.Length);
            Color full = pips[0].color;
            Assert.Greater(((RectTransform)pips[0].transform).rect.width, 5f, "pips must have a size");

            _player.TakeDamage(1);
            yield return null;
            Assert.AreEqual(full, pips[_player.Max - 2].color);
            Assert.AreNotEqual(full, pips[_player.Max - 1].color, "the lost point must look empty");
        }

        [UnityTest]
        public IEnumerator GameIsDrawnIntoThePortraitPlayArea()
        {
            yield return null;
            var camera = Object.FindObjectsByType<Camera>().First(c => c.name == "GameCamera");
            Assert.IsNotNull(camera.targetTexture);
            Assert.AreEqual(720f / 1280f, camera.targetTexture.width / (float)camera.targetTexture.height, 0.001f);
            Assert.AreEqual(camera.targetTexture, Object.FindAnyObjectByType<UnityEngine.UI.RawImage>().texture);
        }

        [UnityTest]
        public IEnumerator Pause_FreezesTheLevel()
        {
            _director.enabled = true;
            var pause = Object.FindAnyObjectByType<PauseMenu>();
            yield return null;
            pause.SetPaused(true);
            float before = _director.Elapsed;
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(before, _director.Elapsed);

            pause.SetPaused(false);
            yield return new WaitForSeconds(0.1f);
            Assert.Greater(_director.Elapsed, before);
        }

        [UnityTest]
        public IEnumerator ShortLevel_IsWonOnceItsEnemiesAreGone()
        {
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.completeDelay = 0.2f;
            level.waves = new[]
            {
                new LevelDefinition.Wave { time = 0.1f, enemy = Prefab("EnemyScout"), count = 2, interval = 0.2f }
            };
            _player.Invulnerable = true;
            _director.Load(level);
            _director.enabled = true;
            Time.timeScale = 5f;

            yield return null;
            Assert.IsFalse(_director.IsComplete);
            yield return WaitUntil(() => _director.IsComplete, 10f);

            Assert.IsTrue(_director.IsComplete);
            Assert.IsEmpty(_spawner.Alive);
            Object.Destroy(level);
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator Level1_PlaysThroughToTheEnd()
        {
            _player.Invulnerable = true;
            _director.enabled = true;
            Time.timeScale = 10f;
            int mostEnemies = 0;

            yield return WaitUntil(() =>
            {
                mostEnemies = Mathf.Max(mostEnemies, _spawner.Alive.Count);
                return _director.IsComplete;
            }, 90f);

            Assert.IsTrue(_director.IsComplete, $"stopped at {_director.Elapsed:F0}s");
            Debug.Log($"Level 1: won at {_director.Elapsed:F0}s, at most {mostEnemies} enemies at once");
        }
    }
}
