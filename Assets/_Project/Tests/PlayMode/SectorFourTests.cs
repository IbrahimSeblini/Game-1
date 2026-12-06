using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 4 enemies: revenant hounds, webs that slow the ship, the Mirage's copies, bone snakes.</summary>
    public class SectorFourTests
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
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyWisp"), count = 1 } };
            _director.Load(empty);
            _player.GetComponent<PlayerWeapon>().enabled = false;
            _player.Invulnerable = true;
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

        int Alive(Enemy prefab) => _spawner.Alive.Count(e => e.name.StartsWith(prefab.name + "("));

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
        public IEnumerator Hound_Destroyed_RisesOnceAsAGhost_ThatCannotBeHitUntilItIsThere()
        {
            _player.transform.position = new Vector3(6f, -11f, 0f);
            Enemy hound = Spawn("EnemyHound", 0f, 9f);
            Enemy ghostPrefab = hound.GetComponent<SplitOnDeath>().Config.piece;
            yield return null;
            Destroy(hound);
            yield return null;
            Enemy ghost = _spawner.Alive.Single(e => e.name.StartsWith(ghostPrefab.name + "("));
            var rise = ghost.GetComponent<Materialise>();
            Assert.IsFalse(rise.IsSolid, "it fades in first");
            Assert.Less(Vector2.Distance(ghost.transform.position, new Vector2(0f, 9f)), 0.6f, "where the hound fell");

            float health = ghost.HitPoints;
            ShootUp((Vector2)ghost.transform.position + Vector2.down * 2f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(health, ghost.HitPoints, "shots pass through while it fades in");

            yield return WaitUntil(() => rise.IsSolid, 2f);
            Assert.IsTrue(rise.IsSolid, "then it is there");
            yield return new WaitForSeconds(0.6f);
            Assert.Less(ghost.transform.position.y, 8.5f, "and lunges at the ship");

            Destroy(ghost);
            yield return null;
            Assert.AreEqual(0, Alive(ghostPrefab), "it does not rise a second time");
        }

        [UnityTest]
        public IEnumerator Weaver_SpinsAWeb_ThatSlowsTheShip_AndStaysAfterIt()
        {
            _player.transform.position = new Vector3(0f, -12f, 0f);
            Enemy weaver = Spawn("EnemyWeaver", -3f, 14f);
            var spinner = weaver.GetComponent<WebSpinner>();
            Assert.Less(weaver.transform.position.x, -8f, "it comes in from the left");
            yield return WaitUntil(() => weaver.transform.position.x > 1f, 8f);
            WebStrand strand = spinner.Strand;
            Assert.IsNotNull(strand);
            Assert.Greater(Vector2.Distance(strand.From, strand.To), 8f, "the strand reaches back to where it came in");

            var slow = _player.GetComponent<ShipSlow>();
            var movement = _player.GetComponent<PlayerMovement>();
            Assert.IsFalse(slow.IsSlowed);
            Vector2 start = _player.transform.position;
            movement.Move(Vector2.right, 0.1f);
            float free = Vector2.Distance(start, _player.transform.position);

            _player.transform.position = Vector2.Lerp(strand.From, strand.To, 0.4f);
            yield return null;
            Assert.IsTrue(slow.IsSlowed, "caught in the web");
            start = _player.transform.position;
            movement.Move(Vector2.right, 0.1f);
            Assert.AreEqual(free * spinner.Config.slowFactor, Vector2.Distance(start, _player.transform.position),
                free * 0.05f, "slower");

            _player.transform.position = new Vector3(0f, -12f, 0f);
            yield return new WaitForSeconds(1.2f);
            Assert.IsFalse(slow.IsSlowed, "free again soon after leaving it");

            Destroy(weaver);
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(strand.gameObject.activeInHierarchy, "the web stays after the Weaver is gone");
            yield return WaitUntil(() => !strand.gameObject.activeInHierarchy, 8f);
            Assert.IsFalse(strand.gameObject.activeInHierarchy, "then fades away");
        }

        [UnityTest]
        public IEnumerator Mirage_FliesWithTwoCopies_OnlyTheRealOneIsHurt_AndAllThreeFire()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy mirage = Spawn("EnemyMirage", 0f, 14f);
            var copies = mirage.GetComponent<MirageCopies>();
            var hold = mirage.GetComponent<HoverMovement>();
            float[] xs = copies.Copies.Select(c => c.position.x).Append(mirage.transform.position.x).OrderBy(x => x)
                .ToArray();
            float spacing = copies.Config.spacing;
            Assert.AreEqual(spacing, xs[1] - xs[0], 0.01f, "three in a row");
            Assert.AreEqual(spacing, xs[2] - xs[1], 0.01f);
            Assert.AreEqual(0f, xs[1], 0.01f, "centred where the wave put it");

            yield return WaitUntil(() => hold.IsHolding, 8f);
            float health = mirage.HitPoints;
            ShootUp((Vector2)copies.Copies[0].position + Vector2.down * 3f);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(health, mirage.HitPoints, "shots pass through a copy");
            ShootUp((Vector2)mirage.transform.position + Vector2.down * 3f);
            yield return new WaitForSeconds(0.3f);
            Assert.Less(mirage.HitPoints, health, "the real one is hurt");

            var shooter = mirage.GetComponent<EnemyShooter>();
            bool fired = false;
            shooter.Fired += () => fired = true;
            yield return WaitUntil(() => fired, 6f);
            Assert.IsTrue(fired);
            float row = mirage.transform.position.y;
            Assert.AreEqual(3 * mirage.Config.bulletCount,
                Hostile().Count(b => Mathf.Abs(b.transform.position.y - row) < 1f), "the copies fire with it");

            Transform copy = copies.Copies[0];
            Destroy(mirage);
            yield return null;
            Assert.IsFalse(copy.gameObject.activeInHierarchy, "the copies vanish with it");
        }

        static Bomblet[] LiveBomblets() =>
            Object.FindObjectsByType<Bomblet>().Where(b => b.Marked || b.Blasting).ToArray();

        static Vector2 Middle(Bomblet[] bomblets) =>
            bomblets.Aggregate(Vector2.zero, (sum, b) => sum + b.Centre) / bomblets.Length;

        [UnityTest]
        public IEnumerator Slinger_ThrowsADisk_ThatBurstsIntoFourBomblets_WhereTheShipWas_AndTheyBlowUp()
        {
            Vector2 aimedAt = new(-2f, -6f);
            _player.transform.position = aimedAt;
            Enemy slinger = Spawn("EnemySlinger", 0f, 14f);
            var thrower = slinger.GetComponent<DiskThrower>();
            bool thrown = false;
            thrower.Thrown += () => thrown = true;
            yield return WaitUntil(() => thrown, 10f);
            Assert.IsTrue(thrown, "it throws");
            Bullet disk = Hostile().Single(b => b.GetComponent<DiskSplit>() != null);
            // Out of the way: the disk flies on to where the ship was.
            _player.transform.position = new Vector3(5f, -11f, 0f);

            yield return WaitUntil(() => LiveBomblets().Length > 0, 4f);
            Assert.IsFalse(disk.gameObject.activeInHierarchy, "the disk is gone");
            Bomblet[] bomblets = LiveBomblets();
            Assert.AreEqual(4, bomblets.Length, "four bomblets");
            Assert.Less(Vector2.Distance(Middle(bomblets), aimedAt), 0.5f, "around where the ship was");
            DiskConfig config = thrower.Config;
            foreach (Bomblet b in bomblets)
            {
                Vector2 off = b.Centre - Middle(bomblets);
                Assert.AreEqual(config.skidDistance, off.magnitude, 0.05f);
                Assert.AreEqual(Mathf.Abs(off.x), Mathf.Abs(off.y), 0.05f, "in an X");
            }

            // Sitting on one spot when it blows up hurts.
            _player.Invulnerable = false;
            int health = _player.Current;
            _player.transform.position = bomblets[0].Centre;
            yield return WaitUntil(() => _player.Current < health, config.skidTime + config.fuseTime + 0.5f);
            Assert.Less(_player.Current, health, "the blast hurts");
            yield return WaitUntil(() => LiveBomblets().Length == 0, 1f);
            Assert.AreEqual(0, LiveBomblets().Length, "then they are gone");
        }

        [UnityTest]
        public IEnumerator Disk_ThatHitsTheShip_DoesNotBurst()
        {
            _player.transform.position = new Vector3(0f, -6f, 0f);
            _player.Invulnerable = false;
            int health = _player.Current;
            Enemy slinger = Spawn("EnemySlinger", 0f, 14f);
            bool thrown = false;
            slinger.GetComponent<DiskThrower>().Thrown += () => thrown = true;
            yield return WaitUntil(() => thrown, 10f);
            slinger.GetComponent<DiskThrower>().enabled = false;
            yield return WaitUntil(() => _player.Current < health, 4f);
            Assert.Less(_player.Current, health, "the disk hits the ship standing still");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(0, LiveBomblets().Length, "and does not burst");
        }

        [UnityTest]
        public IEnumerator Harrower_CrossesHigh_BombingDownToTheShipsHeight_InPluses()
        {
            const float shipY = -8f;
            _player.transform.position = new Vector3(0f, shipY, 0f);
            Enemy harrower = Spawn("EnemyHarrower", -3f, 14f);
            Assert.Less(harrower.transform.position.x, -8f, "it comes in from the left");
            Assert.Greater(harrower.transform.position.y, 5f, "high up");
            var thrower = harrower.GetComponent<DiskThrower>();
            var throwsAt = new System.Collections.Generic.List<float>();
            thrower.Thrown += () => throwsAt.Add(harrower.transform.position.x);
            yield return WaitUntil(() => throwsAt.Count >= 2, 10f);
            Assert.GreaterOrEqual(throwsAt.Count, 2, "a run of throws");
            Assert.Greater(throwsAt[1], throwsAt[0], "along its path");
            Assert.LessOrEqual(Mathf.Abs(throwsAt[0]), thrower.Config.throwWithinX + 0.01f, "not from off screen");

            // The first disk bursts before the second one does.
            yield return WaitUntil(() => LiveBomblets().Length >= 4, 3f);
            Bomblet[] first = LiveBomblets();
            Assert.AreEqual(4, first.Length);
            Vector2 middle = Middle(first);
            Assert.AreEqual(shipY, middle.y, 0.3f, "at the ship's height");
            Assert.AreEqual(throwsAt[0], middle.x, 0.3f, "straight below where it was thrown");
            Assert.AreEqual(2, first.Count(b => Mathf.Abs(b.Centre.x - middle.x) < 0.05f), "a +: two above each other");
            Assert.AreEqual(2, first.Count(b => Mathf.Abs(b.Centre.y - middle.y) < 0.05f), "and two side by side");
        }

        [UnityTest]
        public IEnumerator BoneSnake_IsAHeadAndATrainOfWagons()
        {
            LevelDefinition level16 = _director.Catalog.levels[15];
            LevelDefinition.Wave[] snake = level16.waves.Where(w => w.enemy.name.StartsWith("EnemyBone"))
                .OrderBy(w => w.time).Take(2).ToArray();
            Assert.IsTrue(snake[0].enemy.name.StartsWith("EnemyBoneHead"));
            Assert.IsTrue(snake[1].enemy.name.StartsWith("EnemyBoneLink"));
            Assert.GreaterOrEqual(snake[1].count, 14);
            Enemy head = _spawner.Spawn(snake[0].enemy, new Vector2(-3f, 14f));
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(head.gameObject.activeInHierarchy);
            Assert.Less(head.transform.position.y, 14f, "it follows its path down");
        }
    }
}
