using System.Collections;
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

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync("Level");
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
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
            var movement = _player.GetComponent<PlayerMovement>();
            movement.Move(Vector2.right, 100f);
            yield return null;
            Assert.Less(_player.transform.position.x, 10f);
        }

        [UnityTest]
        public IEnumerator AutoFire_DestroysEnemyAhead()
        {
            Enemy enemy = _spawner.Spawn((Vector2)_player.transform.position + Vector2.up * 4f);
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
            _spawner.Spawn(dead.transform.position);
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
            _spawner.Spawn(new Vector2(4f, 3f));
            float deadline = Time.time + 4f;
            PlayerHealth player = _player;
            while (Time.time < deadline && !player.IsDead) yield return null;
            Assert.IsTrue(player.IsDead);
        }
    }
}
