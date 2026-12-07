using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 5 saucers: attack runs, laser, tractor pull, orbiting drones, laser gate, brood.</summary>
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

        int Count(string name) => _spawner.Alive.Count(e => e.name.StartsWith(name + "("));

        static void Destroy(Enemy enemy) => enemy.TakeDamage(enemy.HitPoints, enemy.transform.position);

        [UnityTest]
        public IEnumerator Orbiter_IsCircledByDrones_ThatFlyOffDownwardsWhenItDies()
        {
            _player.transform.position = new Vector3(6f, -11f, 0f);
            Enemy orbiter = Spawn("EnemyOrbiter", 0f, 8f);
            var guard = orbiter.GetComponent<OrbitGuard>();
            Assert.AreEqual(guard.Config.drones, guard.Guards);
            yield return new WaitForSeconds(0.5f);
            Enemy[] drones = _spawner.Alive.Where(e => e != orbiter).ToArray();
            foreach (Enemy drone in drones)
                Assert.AreEqual(guard.Config.radius,
                    Vector2.Distance(drone.transform.position, orbiter.transform.position), 0.2f);

            Destroy(drones[0]);
            Assert.AreEqual(guard.Config.drones - 1, guard.Guards);
            Destroy(orbiter);
            float[] heights = drones.Skip(1).Select(d => d.transform.position.y).ToArray();
            yield return new WaitForSeconds(0.5f);
            for (int i = 0; i < heights.Length; i++)
                Assert.Less(drones[i + 1].transform.position.y, heights[i], "each drone leaves downwards");
            yield return WaitUntil(() => _spawner.Alive.Count == 0, 10f);
            Assert.AreEqual(0, _spawner.Alive.Count, "none is left to keep the level from ending");
        }

        [UnityTest]
        public IEnumerator Gate_WarmsUpThenItsFenceHurts_AndFallsWithEitherSaucer()
        {
            _player.transform.position = new Vector3(6f, -11f, 0f);
            Enemy left = Spawn("EnemyGate", -3f, 6f);
            var gate = left.GetComponent<GateFence>();
            Enemy right = gate.Partner;
            Assert.IsNotNull(right);
            Assert.IsFalse(gate.FenceUp, "it only flickers at first");
            yield return WaitUntil(() => gate.FenceUp, 3f);
            Assert.IsTrue(gate.FenceUp);
            Assert.AreEqual(left.transform.position.y, right.transform.position.y, 0.05f, "they sink level");

            int health = _player.Current;
            _player.Invulnerable = false;
            _player.transform.position = left.transform.position + new Vector3(gate.Config.gap / 2f, -0.1f, 0f);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(_player.Current, health);
            _player.Invulnerable = true;

            Destroy(right);
            yield return null;
            Assert.IsFalse(gate.FenceUp);
        }

        [UnityTest]
        public IEnumerator Hatcher_BreaksIntoThreeDisklets()
        {
            _player.transform.position = new Vector3(6f, -11f, 0f);
            Enemy hatcher = Spawn("EnemyHatcher", 0f, 8f);
            yield return null;
            Destroy(hatcher);
            yield return null;
            Assert.AreEqual(3, Count("EnemyDisklet"));
        }

        [UnityTest]
        public IEnumerator Blinker_AppearsAndFiresAFullRing()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy blinker = Spawn("EnemyBlinker", 0f, 8f);
            var blink = blinker.GetComponent<PhantomBlink>();
            Assert.IsFalse(blink.IsSolid, "only a glint at first");
            yield return WaitUntil(() => Hostile().Length > 0, 5f);
            Assert.AreEqual(blink.Config.shards, Hostile().Length);
            Assert.IsTrue(Hostile().Any(b => b.Velocity.y > 0f) && Hostile().Any(b => b.Velocity.y < 0f), "all round");
        }

        [UnityTest]
        public IEnumerator Blaki_TractorDragsTheShip_CannonsCanBeShotOff_AndTheCoreIsOpenAllAlong()
        {
            _player.transform.position = new Vector3(0f, -10f, 0f);
            Enemy blaki = Spawn("BossBlaki", 0f, 0f);
            var brain = blaki.GetComponent<BossBrain>();
            yield return WaitUntil(() => brain.Engaged, 10f);
            Assert.IsTrue(brain.Engaged);
            Assert.AreEqual(2, brain.PartsLeft);
            Assert.IsTrue(brain.CoreExposed, "his cannons do not shield the core");

            // Pulled up the cone, towards the gun hub.
            var tractor = blaki.GetComponent<BossTractor>();
            BossConfig.Attack pull = brain.Config.phases[1].attacks.First(a => a.kind == BossAttackKind.Tractor);
            float y = _player.transform.position.y;
            StartCoroutineOn(blaki, tractor.Pull(_player.transform, pull.telegraph, pull.duration));
            yield return WaitUntil(() => tractor.Pulling, 3f);
            Assert.IsTrue(tractor.Pulling);
            yield return new WaitForSeconds(0.6f);
            Assert.Greater(_player.transform.position.y, y + 1f, "dragged up");
            yield return WaitUntil(() => !tractor.Pulling, 5f);
            Assert.IsFalse(blaki.transform.Find("TractorCone").GetComponent<SpriteRenderer>().enabled);

            // Shoot off both laser cannons: the fight goes on, the core still open.
            foreach (Enemy cannon in _spawner.Alive.Where(e => e.GetComponent<BossPart>() != null).ToArray())
                Destroy(cannon);
            yield return null;
            Assert.AreEqual(0, brain.PartsLeft);
            Assert.IsTrue(blaki.gameObject.activeSelf);
            Assert.IsTrue(brain.CoreExposed);
        }

        static void StartCoroutineOn(Component host, IEnumerator routine) =>
            host.GetComponent<BossBrain>().StartCoroutine(routine);

        [UnityTest]
        public IEnumerator Blaki_LaunchesSaucersFromHisHangars()
        {
            _player.transform.position = new Vector3(0f, -10f, 0f);
            Enemy blaki = Spawn("BossBlaki", 0f, 0f);
            var brain = blaki.GetComponent<BossBrain>();
            yield return WaitUntil(() => _spawner.Alive.Any(e => e.name.StartsWith("EnemyDisklet(")), 15f);
            Enemy first = _spawner.Alive.First(e => e.name.StartsWith("EnemyDisklet("));
            Vector2 offset = first.transform.position - blaki.transform.position;
            Assert.Greater(Mathf.Abs(offset.x), 2.5f, "out of a hangar on the side, not the middle");
            Assert.AreEqual(brain.Config.phases[0].attacks[0].muzzles[0].y, offset.y, 1f);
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
