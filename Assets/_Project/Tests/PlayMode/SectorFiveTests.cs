using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 5 saucers: the Raptor's attack runs, the Beamer's laser and the Tractor's pull.</summary>
    public class SectorFiveTests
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
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyDisklet"), count = 1 } };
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

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.time + seconds;
            while (!done() && Time.time < deadline) yield return null;
        }

        static Bullet[] Hostile() => Object.FindObjectsByType<Bullet>()
            .Where(b => b.Hostile && b.gameObject.activeInHierarchy).ToArray();

        [UnityTest]
        public IEnumerator Tractor_DragsAShipInItsCone_AndLeavesAShipOutsideAlone()
        {
            _player.transform.position = new Vector3(6f, -10f, 0f);
            Enemy tractor = Spawn("EnemyTractor", 0f, 9f);
            var beam = tractor.GetComponent<TractorBeam>();
            SpriteRenderer cone = tractor.transform.Find("Cone").GetComponent<SpriteRenderer>();
            Assert.IsFalse(cone.enabled, "no cone while it flies in");
            yield return WaitUntil(() => cone.enabled, 6f);
            Assert.IsTrue(cone.enabled && !beam.Pulling, "the cone warns before it pulls");
            yield return WaitUntil(() => beam.Pulling, 3f);
            Assert.IsTrue(beam.Pulling);

            Vector2 outside = _player.transform.position;
            Assert.IsFalse(beam.Catches(outside));
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(outside.x, _player.transform.position.x, 0.001f);
            Assert.AreEqual(outside.y, _player.transform.position.y, 0.001f);

            _player.transform.position = new Vector3(tractor.transform.position.x + 1f, -10f, 0f);
            yield return new WaitForSeconds(0.5f);
            Assert.Greater(_player.transform.position.y, -9f, "dragged up the cone");
            Assert.Less(Mathf.Abs(_player.transform.position.x - tractor.transform.position.x), 1f, "and towards it");
            Assert.Less(beam.Config.pullSpeed, _player.GetComponent<PlayerMovement>().Config.moveSpeed,
                "the ship can always fly out");

            tractor.TakeDamage(tractor.HitPoints, tractor.transform.position);
            yield return null;
            Assert.IsFalse(cone.enabled, "the cone goes with the saucer");
        }

        [UnityTest]
        public IEnumerator Raptor_FliesItsRunMirroredFromTheRight_Firing_AndLeaves()
        {
            _player.transform.position = new Vector3(0f, -10f, 0f);
            Enemy raptor = Spawn("EnemyRaptorStrafe", 4f, 14f);
            yield return null;
            Assert.Greater(raptor.transform.position.x, 8f, "a wave on the right starts the run on the right");
            yield return WaitUntil(() => Hostile().Length > 0, 3f);
            Assert.GreaterOrEqual(Hostile().Length, 2, "it fires on the way");
            Assert.Less(raptor.transform.position.x, 8f);
            yield return WaitUntil(() => _spawner.Alive.Count == 0, 8f);
            Assert.AreEqual(0, _spawner.Alive.Count, "it flies off at the end of the run");
        }

        [UnityTest]
        public IEnumerator Beamer_MarksALine_ThenItsLaserHurtsTheShipUnderIt()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy beamer = Spawn("EnemyBeamer", 0f, 10f);
            var column = beamer.GetComponent<ColumnWarning>();
            var beam = beamer.GetComponent<BeamAttack>();
            yield return WaitUntil(() => column.Active, 6f);
            Assert.IsTrue(column.Active, "the line is marked");
            Assert.IsFalse(beam.Firing);
            int health = _player.Current;
            _player.Invulnerable = false;
            yield return WaitUntil(() => beam.Firing, 2f);
            Assert.IsTrue(beam.Firing);
            yield return new WaitForSeconds(0.3f);
            Assert.Less(_player.Current, health);
        }
    }
}
