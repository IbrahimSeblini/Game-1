using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The Sector 6 saucers: Bolt spirals, the Grabber's claw, the Driller's rams, the Rocketeer's rockets.</summary>
    public partial class SectorSixTests
    {
        PlayerHealth _player;
        PlayerMovement _movement;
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
            _movement = _player.GetComponent<PlayerMovement>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            yield return null;
            // An empty level, so that only what a test spawns is there; the ship holds its fire.
            var empty = ScriptableObject.CreateInstance<LevelDefinition>();
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyBolt"), count = 1 } };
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

        static void Destroy(Enemy enemy) => enemy.TakeDamage(enemy.HitPoints, enemy.transform.position);

        /// <summary>Only the claw: its gun is switched off, so that no shot hurts the ship first.</summary>
        Enemy Grabber(float x, float y)
        {
            Enemy grabber = Spawn("EnemyGrabber", x, y);
            grabber.GetComponent<EnemyShooter>().enabled = false;
            return grabber;
        }

        [UnityTest]
        public IEnumerator Bolts_FallInSpirals_MirroredOnTheTwoHalves()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy left = Spawn("EnemyBolt", -3f, 12f), right = Spawn("EnemyBolt", 3f, 12f);
            left.GetComponent<EnemyShooter>().enabled = right.GetComponent<EnemyShooter>().enabled = false;
            float lowX = 99f, highX = -99f;
            for (float t = 0f; t < 2.2f; t += Time.deltaTime)
            {
                lowX = Mathf.Min(lowX, left.transform.position.x);
                highX = Mathf.Max(highX, left.transform.position.x);
                yield return null;
            }
            Assert.Greater(highX - lowX, 1.5f, "it circles");
            Assert.Less(left.transform.position.y, 10f, "while it falls");
            Assert.AreEqual(-left.transform.position.x, right.transform.position.x, 0.05f, "the halves mirror");
            Assert.AreEqual(left.transform.position.y, right.transform.position.y, 0.05f);
        }

        [UnityTest]
        public IEnumerator Grabber_AimsAtTheShip_CatchesIt_HoldsItHelpless_AndLetsItGoBlinking()
        {
            _player.Invulnerable = false;
            _player.transform.position = new Vector3(3f, -6f, 0f);
            Enemy grabber = Grabber(0f, 9f);
            var claw = grabber.GetComponent<GrabClaw>();
            var line = grabber.GetComponent<ColumnWarning>();
            yield return WaitUntil(() => line.Active, 6f);
            Assert.IsTrue(line.Active, "the line warns first");
            int full = _player.Current;
            yield return new WaitForSeconds(claw.Config.warnTime - 0.05f);
            Assert.IsTrue(line.Contains(_player.transform.position, 0f), "aimed at the ship");
            yield return WaitUntil(() => claw.Holding, 2f);
            Assert.IsTrue(claw.Holding, "caught");
            Assert.IsFalse(line.Active, "the line goes once the claw has the ship");
            Assert.AreEqual(full - 1, _player.Current, "1 health (owner)");
            Assert.IsTrue(_movement.Held);
            Vector2 caught = _player.transform.position;
            _movement.Move(Vector2.left, 0.2f);
            Assert.AreEqual(caught, (Vector2)_player.transform.position, "the controls do nothing");
            yield return new WaitForSeconds(0.25f);
            Assert.Greater(_player.transform.position.y, caught.y + 0.5f, "reeled in");

            yield return WaitUntil(() => !claw.Holding, 1.5f);
            Assert.IsFalse(claw.Holding, "let go after a short hold");
            Assert.IsFalse(_movement.Held);
            Assert.IsTrue(_player.IsRecovering, "let go blinking, safe");
            Assert.AreEqual(full - 1, _player.Current);
        }

        [UnityTest]
        public IEnumerator Grabber_MissesAShipThatLeavesTheLine_AndLetsGoWhenShotDown()
        {
            _player.Invulnerable = false;
            _player.transform.position = new Vector3(3f, -6f, 0f);
            Enemy grabber = Grabber(0f, 9f);
            var claw = grabber.GetComponent<GrabClaw>();
            var line = grabber.GetComponent<ColumnWarning>();
            yield return WaitUntil(() => line.Active, 6f);
            // Once the aim has locked, the ship slips out sideways.
            yield return new WaitForSeconds(claw.Config.warnTime - claw.Config.lockTime + 0.05f);
            _player.transform.position = new Vector3(-3f, -6f, 0f);
            int full = _player.Current;
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(full, _player.Current, "a missed grab does nothing");
            Assert.IsFalse(_movement.Held);

            // Caught on the next try, then the Grabber is shot down: the ship is free at once.
            yield return WaitUntil(() => claw.Holding, 6f);
            Assert.IsTrue(claw.Holding);
            Destroy(grabber);
            yield return null;
            Assert.IsFalse(_movement.Held, "free once the Grabber is gone");
        }

        [UnityTest]
        public IEnumerator Driller_MarksALine_RamsDownIt_AndFliesBackToItsPost()
        {
            _player.transform.position = new Vector3(3f, -8f, 0f);
            Enemy driller = Spawn("EnemyDrillSaucer", 0f, 13f);
            var ram = driller.GetComponent<RamMovement>();
            var line = driller.GetComponent<ColumnWarning>();
            yield return WaitUntil(() => line.Active, 6f);
            Assert.IsTrue(line.Active, "the line warns first");
            Vector2 post = driller.transform.position;
            yield return WaitUntil(() => ram.IsRamming, 2f);
            Assert.IsTrue(ram.IsRamming);
            Assert.IsFalse(line.Active, "the line goes when it rams");
            float closest = 99f;
            while (ram.IsRamming)
            {
                closest = Mathf.Min(closest, Vector2.Distance(driller.transform.position, _player.transform.position));
                yield return null;
            }
            Assert.Less(closest, 1f, "it rammed down the line, through where the ship is");
            yield return WaitUntil(() => line.Active, 6f);
            Assert.AreEqual(post.x, driller.transform.position.x, 0.05f, "back at its post");
            Assert.AreEqual(post.y, driller.transform.position.y, 0.05f);
        }

        [UnityTest]
        public IEnumerator Rocketeer_LaunchesRockets_ThatStopNearTheShip_MarkARing_AndBlowUp()
        {
            _player.Invulnerable = false;
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Rocketeer(0f, 12f);
            yield return WaitUntil(() => Rockets().Length > 0, 8f);
            Enemy[] launched = Rockets();
            Assert.AreEqual(2, launched.Length, "in pairs");
            // Only one rocket for this test.
            Destroy(launched[1]);
            Enemy rocket = launched[0];
            var fuse = rocket.GetComponent<RocketFuse>();
            var ring = rocket.GetComponent<DangerCircle>();
            yield return WaitUntil(() => fuse.Armed, 6f);
            Assert.IsTrue(fuse.Armed);
            Assert.IsTrue(ring.Active, "the ring is marked before the blast");
            Assert.Less(Vector2.Distance(ring.Centre, _player.transform.position), ring.Radius, "round the ship");
            int full = _player.Current;
            yield return WaitUntil(() => _player.Current < full, 2f);
            Assert.AreEqual(full - 2, _player.Current, "the blast hurts a ship that stays");
            yield return WaitUntil(() => !rocket.gameObject.activeSelf, 1f);
            Assert.IsFalse(rocket.gameObject.activeSelf, "and the rocket is gone");
        }

        [UnityTest]
        public IEnumerator Rocket_ShotDownWhileArmed_DoesNotBlowUp()
        {
            _player.Invulnerable = false;
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy rocketeer = Rocketeer(0f, 12f);
            yield return WaitUntil(() => Rockets().Length > 0, 8f);
            Destroy(rocketeer);
            Enemy[] launched = Rockets();
            Destroy(launched[1]);
            var fuse = launched[0].GetComponent<RocketFuse>();
            yield return WaitUntil(() => fuse.Armed, 6f);
            int full = _player.Current;
            Destroy(launched[0]);
            yield return new WaitForSeconds(fuse.Config.armTime + 0.5f);
            Assert.AreEqual(full, _player.Current);
            Assert.IsFalse(launched[0].GetComponent<DangerCircle>().Active, "the ring goes with it");
        }

        /// <summary>Only the rockets: its gun is switched off.</summary>
        Enemy Rocketeer(float x, float y)
        {
            Enemy rocketeer = Spawn("EnemyRocketeer", x, y);
            rocketeer.GetComponent<EnemyShooter>().enabled = false;
            return rocketeer;
        }

        Enemy[] Rockets() => _spawner.Alive.Where(e => e.name.StartsWith("EnemyRocket(")).ToArray();
    }
}
