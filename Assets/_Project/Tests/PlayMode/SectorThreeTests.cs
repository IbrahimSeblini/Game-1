using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 3 enemies: crystals, snakes and the machines of the fleet.</summary>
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
        public IEnumerator Snake_WagonsFollowOnePath_MirroredFromTheRight()
        {
            _player.Invulnerable = true;
            Enemy first = Spawn("EnemySerpentLinkZigzag", -3f, 14f);
            SnakePathConfig path = first.GetComponent<SnakeMovement>().Path;
            yield return new WaitForSeconds(0.5f);
            Enemy second = Spawn("EnemySerpentLinkZigzag", -3f, 14f);
            Vector2 passed = first.transform.position;
            yield return new WaitForSeconds(0.5f);
            Assert.Less(Vector2.Distance(second.transform.position, passed), 0.3f, "the next wagon follows");
            Assert.Greater(Vector2.Distance(first.transform.position, second.transform.position), 1.5f);

            Enemy right = Spawn("EnemySerpentLinkZigzag", 3f, 14f);
            Assert.AreEqual(-path.At(0f).x, right.transform.position.x, 0.01f, "mirrored from the right");
            yield return WaitUntil(() => !right.gameObject.activeSelf, path.Length / path.speed + 1f);
            Assert.IsFalse(right.gameObject.activeSelf, "gone at the end of its path");
        }

        [UnityTest]
        public IEnumerator Bladewing_MarksItsLane_ThenDashesAcross()
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(0f, -4f, 0f);
            Enemy bladewing = Spawn("EnemyBladewing", -6f, 14f);
            var lane = bladewing.GetComponent<ColumnWarning>();
            var dash = bladewing.GetComponent<DashMovement>();
            Assert.AreEqual(-4f, bladewing.transform.position.y, 0.01f, "at the ship's height");
            yield return WaitUntil(() => lane.Active, 3f);
            Assert.IsFalse(dash.IsDashing, "the lane is marked before it moves");
            Assert.IsTrue(lane.Contains(new Vector2(0f, -4f), 0f));
            yield return WaitUntil(() => bladewing.transform.position.x > 5f, 3f);
            Assert.Greater(bladewing.transform.position.x, 5f, "it dashed across");
            Assert.IsNotEmpty(Hostile(), "leaving shards");
        }

        [UnityTest]
        public IEnumerator Phantom_CanOnlyBeHit_WhileItIsThere()
        {
            _player.Invulnerable = true;
            Enemy phantom = Spawn("EnemyPhantom", 0f, 14f);
            var blink = phantom.GetComponent<PhantomBlink>();
            float health = phantom.HitPoints;
            Assert.IsFalse(blink.IsSolid);
            ShootUp((Vector2)phantom.transform.position + Vector2.down * 2f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(health, phantom.HitPoints, "shots pass while it is gone");

            yield return WaitUntil(() => blink.IsSolid, 3f);
            ShootUp((Vector2)phantom.transform.position + Vector2.down * 2f);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(phantom.HitPoints, health, "there, it can be hit");
        }

        [UnityTest]
        public IEnumerator Pylons_WallSendsShotsBack_UntilOnePylonIsDestroyed()
        {
            _player.Invulnerable = true;
            Enemy pylon = Spawn("EnemyPylon", -3f, 8f);
            var pair = pylon.GetComponent<PylonPair>();
            yield return null;
            Assert.IsTrue(pair.WallUp);
            Enemy partner = pair.Partner;
            Assert.AreEqual(2, _spawner.Alive.Count);
            float middle = (pylon.transform.position.x + partner.transform.position.x) / 2f;
            ShootUp(new Vector2(middle, pylon.transform.position.y - 2f));
            yield return new WaitForSeconds(0.25f);
            Assert.IsTrue(Hostile().Any(b => b.Velocity.y < 0f && Mathf.Abs(b.transform.position.x - middle) < 0.5f),
                "the wall sends the shot back");

            Destroy(partner);
            yield return null;
            Assert.IsFalse(pair.WallUp, "the wall falls with either pylon");
        }

        [UnityTest]
        public IEnumerator Geode_GrowsWhileItLives()
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(0f, -10f, 0f);
            Enemy geode = Spawn("EnemyGeode", 0f, 9f);
            var attack = geode.GetComponent<GeodeAttack>();
            yield return WaitUntil(() => Hostile().Length > 0, 4f);
            int young = Hostile().Length;
            Assert.AreEqual(attack.Config.shards, young);
            yield return WaitUntil(() => attack.Stage >= 2, 10f);
            Assert.GreaterOrEqual(attack.Stage, 2, "it grows");
            foreach (Bullet b in Hostile()) b.Despawn();
            yield return WaitUntil(() => Hostile().Length > 0, 4f);
            Assert.Greater(Hostile().Length, young, "and fires more");
        }

        [UnityTest]
        public IEnumerator Mortar_MarksTheShipsSpot_AndHurtsAShipThatStays()
        {
            _player.transform.position = new Vector3(1f, -7f, 0f);
            Enemy mortar = Spawn("EnemyMortar", 0f, 14f);
            var mark = mortar.GetComponent<DangerCircle>();
            yield return WaitUntil(() => mark.Active, 8f);
            Assert.IsTrue(mark.Active);
            Assert.Less(Vector2.Distance(mark.Centre, _player.transform.position), 0.1f, "under the ship");
            int health = _player.Current;
            yield return WaitUntil(() => !mark.Active, 3f);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(_player.Current, health, "the bomb lands");

            // Destroyed with a bomb in the air, nothing lands.
            yield return WaitUntil(() => mark.Active, 6f);
            Assert.IsTrue(mark.Active);
            Destroy(mortar);
            yield return null;
            foreach (Bullet b in Hostile()) b.Despawn();
            health = _player.Current;
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(health, _player.Current);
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
