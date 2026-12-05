using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 2 enemies: rocks, Warden, Sower and its mines, Driller, Tumbler, Lancer, Cutter.</summary>
    public class SectorTwoTests
    {
        PlayerHealth _player;
        EnemySpawner _spawner;
        LevelDirector _director;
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
            yield return null;
            // An empty level, so that only what a test spawns is there; the ship holds its fire.
            var empty = ScriptableObject.CreateInstance<LevelDefinition>();
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyMite"), count = 1 } };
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

        static int HostileBullets() =>
            Object.FindObjectsByType<Bullet>().Count(b => b.Hostile && b.gameObject.activeInHierarchy);

        int Count(Enemy prefab) => _spawner.Alive.Count(e => e.name.StartsWith(prefab.name + "("));

        static void Destroy(Enemy enemy) => enemy.TakeDamage(enemy.HitPoints, enemy.transform.position);

        [UnityTest]
        public IEnumerator BigRock_BreaksIntoTwo_ThatBreakIntoTwoAgain()
        {
            _player.Invulnerable = true;
            Enemy rock = Spawn("EnemyRockBig", 0f, 5f);
            Enemy medium = rock.GetComponent<SplitOnDeath>().Config.piece;
            Enemy small = medium.GetComponent<SplitOnDeath>().Config.piece;
            Destroy(rock);
            yield return null;
            Assert.AreEqual(2, Count(medium));
            Assert.AreEqual(2, _spawner.Alive.Count);

            foreach (Enemy piece in _spawner.Alive.ToArray()) Destroy(piece);
            yield return null;
            Assert.AreEqual(4, Count(small));
            foreach (Enemy piece in _spawner.Alive.ToArray()) Destroy(piece);
            yield return null;
            Assert.AreEqual(0, _spawner.Alive.Count, "the smallest rocks leave nothing");
        }

        [UnityTest]
        public IEnumerator Warden_ShieldsWhatIsNear_ButNotItself_AndTheLancePierces()
        {
            _player.Invulnerable = true;
            Enemy warden = Spawn("EnemyWarden", 0f, 7f);
            float radius = warden.GetComponent<ShieldAura>().Config.radius;
            Enemy near = Spawn("EnemyTumbler", radius * 0.5f, 7f);
            Enemy far = Spawn("EnemyTumbler", -radius - 1.5f, 7f);
            yield return null;
            yield return null;

            Assert.IsTrue(near.IsShielded);
            Assert.IsFalse(far.IsShielded);
            Assert.IsFalse(warden.IsShielded);
            float health = near.HitPoints;
            near.TakeDamage(3f, near.transform.position);
            Assert.AreEqual(health, near.HitPoints, "shots do no harm under the shield");
            near.TakeDamage(3f, near.transform.position, pierce: true);
            Assert.AreEqual(health - 3f, near.HitPoints, 0.001f, "the Star Lance goes through");

            Destroy(warden);
            yield return null;
            yield return null;
            yield return null;
            Assert.IsFalse(near.IsShielded, "the shield goes with the Warden");
        }

        [UnityTest]
        public IEnumerator Sower_LaysMines_ThatBurstIntoARing()
        {
            _player.Invulnerable = true;
            Enemy sower = Spawn("EnemySower", -1f, 14f);
            MineLayerConfig laying = sower.GetComponent<MineLayer>().Config;
            MineConfig fuse = laying.mine.GetComponent<MineFuse>().Config;
            yield return WaitUntil(() => Count(laying.mine) > 0, 6f);
            Assert.Greater(Count(laying.mine), 0, "a mine is dropped while crossing");

            Destroy(sower);
            foreach (Enemy other in _spawner.Alive.Skip(1).ToArray()) other.Despawn();
            Assert.AreEqual(0, HostileBullets());
            yield return WaitUntil(() => _spawner.Alive.Count == 0, fuse.fuse + 1f);
            Assert.AreEqual(0, _spawner.Alive.Count, "the mine is gone once it bursts");
            Assert.AreEqual(fuse.bullets, HostileBullets());
        }

        [UnityTest]
        public IEnumerator Driller_MarksItsPath_ThenCharges()
        {
            _player.Invulnerable = true;
            Enemy driller = Spawn("EnemyDriller", 0f, 12f);
            var column = driller.GetComponent<ColumnWarning>();
            Assert.IsFalse(column.Active);
            yield return WaitUntil(() => column.Active, 3f);
            Assert.IsTrue(column.Active, "the path is marked");
            float x = driller.transform.position.x, y = driller.transform.position.y;
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(y, driller.transform.position.y, 0.01f, "it holds still while marking");
            yield return WaitUntil(() => !column.Active, 2f);
            yield return new WaitForSeconds(0.3f);
            Assert.Less(driller.transform.position.y, y - 2f);
            Assert.AreEqual(x, driller.transform.position.x, 0.01f, "it charges straight down the marked path");
        }

        [UnityTest]
        public IEnumerator Tumbler_BreaksIntoTwoDrones_ThatDiveAtTheShip()
        {
            _player.Invulnerable = true;
            Enemy tumbler = Spawn("EnemyTumbler", 0f, 6f);
            Enemy drone = tumbler.GetComponent<SplitOnDeath>().Config.piece;
            Destroy(tumbler);
            yield return null;
            Assert.AreEqual(2, Count(drone));
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(_spawner.Alive.All(e => e.transform.position.y < 5f), "both are on their way down");
        }

        [UnityTest]
        public IEnumerator Lancer_MarksALine_ThenItsBeamHurtsTheShipUnderIt()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy lancer = Spawn("EnemyLancer", 0f, 10f);
            var column = lancer.GetComponent<ColumnWarning>();
            var beam = lancer.GetComponent<BeamAttack>();
            yield return WaitUntil(() => column.Active, 5f);
            Assert.IsTrue(column.Active, "the line is marked first");
            Assert.IsFalse(beam.Firing);
            Assert.AreEqual(_player.Max, _player.Current, "the warning does not hurt");

            yield return WaitUntil(() => beam.Firing, 2f);
            Assert.IsTrue(beam.Firing);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(_player.Max - 1, _player.Current);

            yield return WaitUntil(() => !beam.Firing, 2f);
            Assert.IsFalse(beam.Firing, "the beam ends");
        }

        [UnityTest]
        public IEnumerator Beam_DoesNotTakeTheShipsShotsForTheLancer()
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy lancer = Spawn("EnemyLancer", 0f, 10f);
            var beam = lancer.GetComponent<BeamAttack>();
            yield return WaitUntil(() => beam.Firing, 7f);
            float health = lancer.HitPoints;
            var weapon = _player.GetComponent<PlayerWeapon>();
            weapon.enabled = true;
            // Long enough for shots to enter the beam, too short for them to reach the Lancer.
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(health, lancer.HitPoints);
        }

        [UnityTest]
        public IEnumerator Cutter_TakesTheEdge_ThenItsBeamCutsAcross()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy cutter = Spawn("EnemyCutter", -6f, 14f);
            var column = cutter.GetComponent<ColumnWarning>();
            yield return WaitUntil(() => column.Active, 5f);
            Assert.IsTrue(column.Active, "the line is marked first");
            Vector2 at = cutter.transform.position;
            Assert.Less(at.x, -5f, "it holds at the left edge");
            Assert.AreEqual(1f, column.Direction.x, 0.01f, "it faces across the screen");
            Assert.IsTrue(column.Contains(at + Vector2.right * 4f, 0f), "the lane runs across");
            Assert.IsFalse(column.Contains(at + Vector2.up * 2f, 0f));
            Assert.IsFalse(column.Contains(at + Vector2.right * 14f, 0f), "it does not reach the far edge");

            // Put the ship in the lane: the beam hurts it.
            _player.transform.position = new Vector3(at.x + 4f, at.y, 0f);
            yield return WaitUntil(() => column.Firing, 3f);
            Assert.IsTrue(column.Firing);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(_player.Max - 1, _player.Current);
        }

        [UnityTest]
        public IEnumerator SkarvoHead_Destroyed_DropsAPowerItem()
        {
            _player.Invulnerable = true;
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Spawn("BossSkarvo", 0f, 14f);
            yield return null;
            Enemy head = _spawner.Alive.First(e => e.GetComponent<BossPart>() != null);
            Destroy(head);
            yield return null;
            yield return null;
            int items = Object.FindObjectsByType<Pickup>()
                .Count(p => p.gameObject.activeInHierarchy && p.Kind == PickupKind.Power);
            Assert.AreEqual(1, items, "one power item where the head was");
        }

        [UnityTest]
        public IEnumerator SideRock_EntersFromItsSide_AndCrosses()
        {
            _player.Invulnerable = true;
            Enemy rock = Spawn("EnemyRockSide", 6f, 14f);
            float x = rock.transform.position.x;
            Assert.Greater(x, 7.5f, "it starts off the right edge");
            Assert.Less(rock.transform.position.y, 12f, "beside the screen, not above it");
            yield return new WaitForSeconds(1f);
            Assert.Less(rock.transform.position.x, x - 1f, "it crosses towards the left");
        }

        [UnityTest]
        public IEnumerator LevelSix_PlaysFromTheCatalog()
        {
            LevelProgress.Current = 5;
            yield return SceneManager.LoadSceneAsync("Level");
            yield return null;
            var director = Object.FindAnyObjectByType<LevelDirector>();
            Assert.AreSame(director.Catalog.levels[5], director.Level);
            Assert.AreEqual("LEVEL 6", director.Level.title);
            Assert.IsTrue(director.HasNextLevel);
        }
    }
}
