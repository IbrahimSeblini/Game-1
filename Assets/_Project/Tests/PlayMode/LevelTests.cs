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
        public IEnumerator EnemyBody_KillsPlayer_AndLevelRestartsWithinOneSecond()
        {
            PlayerHealth dead = _player;
            _spawner.Spawn(Prefab("EnemyScout"), dead.transform.position);
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(dead.IsDead);

            yield return new WaitForSeconds(0.9f);
            Assert.IsTrue(dead == null, "old level should be unloaded");
            var fresh = Object.FindAnyObjectByType<PlayerHealth>();
            Assert.IsNotNull(fresh);
            Assert.IsFalse(fresh.IsDead);
        }

        [UnityTest]
        public IEnumerator EnemyBullet_KillsPlayer()
        {
            // High above and off to the side, so only its aimed shot can reach the player.
            _spawner.Spawn(Prefab("EnemyScout"), new Vector2(4f, 3f));
            PlayerHealth player = _player;
            yield return WaitUntil(() => player.IsDead, 4f);
            Assert.IsTrue(player.IsDead);
        }

        [UnityTest]
        public IEnumerator Diver_HitsAPlayerWhoStandsStill()
        {
            _spawner.Spawn(Prefab("EnemyDiver"), new Vector2(5f, 4f));
            PlayerHealth player = _player;
            yield return WaitUntil(() => player.IsDead, 4f);
            Assert.IsTrue(player.IsDead);
        }

        [UnityTest]
        public IEnumerator Diver_CanBeDodgedAfterItsWarning()
        {
            Enemy diver = _spawner.Spawn(Prefab("EnemyDiver"), new Vector2(5f, 4f));
            GameObject warning = diver.transform.Find("ShotWarning").gameObject;
            yield return WaitUntil(() => warning.activeSelf, 3f);
            Assert.IsTrue(warning.activeSelf, "the diver must warn before charging");

            _player.transform.position = new Vector3(-6f, -3.2f, 0f);
            yield return WaitUntil(() => !diver.gameObject.activeSelf, 4f);
            Assert.IsFalse(diver.gameObject.activeSelf);
            Assert.IsFalse(_player.IsDead);
        }

        [UnityTest]
        public IEnumerator Gunship_FiresAFanOfFive()
        {
            _player.Invulnerable = true;
            _spawner.Spawn(Prefab("EnemyGunship"), new Vector2(5f, 4f));
            yield return WaitUntil(() => HostileBullets() > 0, 4f);
            Assert.AreEqual(5, HostileBullets());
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
