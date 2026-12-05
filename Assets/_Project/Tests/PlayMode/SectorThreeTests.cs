using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 3 enemies: shatter crystals, Glint, Mirrorback, Needler.</summary>
    public class SectorThreeTests
    {
        PlayerHealth _player;
        EnemySpawner _spawner;
        LevelDirector _director;
        Pools _pools;
        int _savedUnlocked;

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            _savedUnlocked = PlayerPrefs.GetInt(LevelProgress.UnlockedKey, 1);
            Profile.Clear();
            LevelProgress.Current = 0;
            yield return SceneManager.LoadSceneAsync("Level");
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _pools = Object.FindAnyObjectByType<Pools>();
            yield return null;
            // An empty level, so that only what a test spawns is there; the ship holds its fire.
            var empty = ScriptableObject.CreateInstance<LevelDefinition>();
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyGlint"), count = 1 } };
            _director.Load(empty);
            _player.GetComponent<PlayerWeapon>().enabled = false;
        }

        [TearDown]
        public void RestoreProgress()
        {
            LevelProgress.Current = 0;
            PlayerPrefs.SetInt(LevelProgress.UnlockedKey, _savedUnlocked);
        }

        Enemy Prefab(string name) =>
            _director.Catalog.levels.SelectMany(l => l.waves).First(w => w.enemy.name == name).enemy;

        Enemy Spawn(string name, float x, float y) => _spawner.Spawn(Prefab(name), new Vector2(x, y));

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.time + seconds;
            while (!done() && Time.time < deadline) yield return null;
        }

        static Bullet[] Hostile() => Object.FindObjectsByType<Bullet>()
            .Where(b => b.Hostile && b.gameObject.activeInHierarchy).ToArray();

        static void Destroy(Enemy enemy) => enemy.TakeDamage(enemy.HitPoints, enemy.transform.position);

        /// <summary>One of the ship's own shots, fired straight up from <paramref name="from"/>.</summary>
        void ShootUp(Vector2 from)
        {
            Bullet prefab = Resources.FindObjectsOfTypeAll<Bullet>().First(b => !b.Hostile && b.name == "PlayerBullet");
            Pool<Bullet> pool = _pools.For(prefab);
            pool.Get(from).Launch(Vector2.up * 20f, 1f, pool.ReleaseAction);
        }

        [UnityTest]
        public IEnumerator Crystal_Broken_BurstsIntoShards_AndTwoSmallCrystals()
        {
            _player.Invulnerable = true;
            Enemy crystal = Spawn("EnemyCrystal", 0f, 5f);
            Enemy small = crystal.GetComponent<SplitOnDeath>().Config.piece;
            int shards = crystal.GetComponent<ShardBurst>().Config.shards;
            Destroy(crystal);
            yield return null;
            Assert.AreEqual(2, _spawner.Alive.Count(e => e.name.StartsWith(small.name + "(")));
            Assert.AreEqual(shards, Hostile().Length, "a ring of shards");
            Assert.IsTrue(Hostile().All(b => Vector2.Distance(b.transform.position, new Vector2(0f, 5f)) < 1.5f));
        }

        [UnityTest]
        public IEnumerator Mirrorback_SendsShotsBack_WhileClosed_AndIsHurtOnlyWhileOpen()
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(0f, -10f, 0f);
            Enemy mirrorback = Spawn("EnemyMirrorback", 0f, 14f);
            var mirror = mirrorback.GetComponent<MirrorShield>();
            var hold = mirrorback.GetComponent<HoverMovement>();
            yield return WaitUntil(() => hold.IsHolding && !mirror.IsOpen, 8f);
            Assert.IsTrue(hold.IsHolding && !mirror.IsOpen, "it settles with its mirror closed");

            Vector2 at = mirrorback.transform.position;
            float health = mirrorback.HitPoints;
            ShootUp(at + Vector2.down * 3f);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(health, mirrorback.HitPoints, "the mirror blocks the shot");
            Assert.IsTrue(Hostile().Any(b => b.Velocity.y < 0f && Mathf.Abs(b.transform.position.x - at.x) < 0.6f),
                "and sends a shard back down");

            yield return WaitUntil(() => mirror.IsOpen, 6f);
            Assert.IsTrue(mirror.IsOpen, "it opens to fire");
            at = mirrorback.transform.position;
            ShootUp(at + Vector2.down * 3f);
            yield return new WaitForSeconds(0.25f);
            Assert.Less(mirrorback.HitPoints, health, "open, the shot gets through");
        }

        [UnityTest]
        public IEnumerator Needler_FollowsTheShipWithItsLine_ThenFiresANeedleDownIt()
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(3.5f, -8f, 0f);
            Enemy needler = Spawn("EnemyNeedler", -2f, 14f);
            var line = needler.GetComponent<ColumnWarning>();
            yield return WaitUntil(() => line.Active, 8f);
            Assert.IsTrue(line.Active, "the line is shown first");
            yield return new WaitForSeconds(1.1f);
            Vector2 toShip = ((Vector2)(_player.transform.position - needler.transform.position)).normalized;
            Assert.Greater(Vector2.Dot(line.Direction, toShip), 0.99f, "it has turned to the ship");
            Assert.IsTrue(line.Contains(_player.transform.position, 0f));

            yield return WaitUntil(() => Hostile().Length > 0, 2f);
            Bullet needle = Hostile().Single();
            Assert.Greater(Vector2.Dot(needle.Velocity.normalized, toShip), 0.99f, "down the line");
            Assert.Greater(needle.Velocity.magnitude, 12f, "fast");
        }

        [UnityTest]
        public IEnumerator LevelEleven_PlaysFromTheCatalog()
        {
            LevelProgress.Current = 10;
            yield return SceneManager.LoadSceneAsync("Level");
            yield return null;
            var director = Object.FindAnyObjectByType<LevelDirector>();
            Assert.AreSame(director.Catalog.levels[10], director.Level);
            Assert.AreEqual("LEVEL 11", director.Level.title);
            Assert.IsTrue(director.HasNextLevel);
        }
    }
}
