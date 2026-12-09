using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The Sector 7 machines: Hornlets, the Lasher's whips, the Watcher's alarm, the Reaper's blades, the Welder's torch,
    /// the Crane's girder, the Tug's barge, the Mimic, the Lodestone's field, the Bellower's roar and the dock walls.
    /// </summary>
    public partial class SectorSevenTests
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
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemyHornlet"), count = 1 } };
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

        /// <summary>Spawned and kept where it is: its movement is switched off.</summary>
        Enemy Parked(string name, float x, float y)
        {
            Enemy enemy = Spawn(name, x, y);
            if (enemy.TryGetComponent(out EnemyMovement fall)) fall.enabled = false;
            if (enemy.TryGetComponent(out HoverMovement hover)) hover.enabled = false;
            return enemy;
        }

        static void Silence(Enemy enemy)
        {
            if (enemy.TryGetComponent(out EnemyShooter gun)) gun.enabled = false;
        }

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.time + seconds;
            while (!done() && Time.time < deadline) yield return null;
        }

        static Bullet[] Shots(bool hostile) => Object.FindObjectsByType<Bullet>()
            .Where(b => b.Hostile == hostile && b.gameObject.activeInHierarchy).ToArray();

        /// <summary>Lets the ship be hurt and holds it on <paramref name="spot"/> until it is, or the frames run out.</summary>
        IEnumerator HoldShipOn(System.Func<Vector2> spot, int frames)
        {
            _player.Invulnerable = false;
            int full = _player.Current;
            for (int i = 0; i < frames && _player.Current == full; i++)
            {
                _player.transform.position = spot();
                yield return new WaitForFixedUpdate();
            }
        }

        [UnityTest]
        public IEnumerator Hornlets_WeaveAsTheyFall_AndFirePairs()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy hornlet = Spawn("EnemyHornlet", 0f, 10f);
            float lowX = 99f, highX = -99f;
            int most = 0;
            for (float t = 0f; t < 2.5f; t += Time.deltaTime)
            {
                lowX = Mathf.Min(lowX, hornlet.transform.position.x);
                highX = Mathf.Max(highX, hornlet.transform.position.x);
                most = Mathf.Max(most, Shots(true).Length);
                yield return null;
            }
            Assert.Greater(highX - lowX, 1f, "it weaves");
            Assert.Less(hornlet.transform.position.y, 4f, "as it falls");
            Assert.GreaterOrEqual(most, 2, "a pair of shots");
        }

        [UnityTest]
        public IEnumerator Lasher_MarksItsFlanks_ThenLashesOut_AndTheWhipHurts()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy lasher = Spawn("EnemyLasher", 0f, 9f);
            Silence(lasher);
            var whips = lasher.GetComponent<WhipLash>();
            yield return WaitUntil(() => whips.Warning, 8f);
            Assert.IsTrue(whips.Warning, "the flanks are marked first");
            Assert.AreEqual(0f, whips.Extension, "nothing out yet");
            yield return WaitUntil(() => whips.Extension >= 1f, 2f);
            Assert.AreEqual(1f, whips.Extension, "lashed out");
            Transform right = lasher.transform.Find("WhipRight");
            Vector2 tip = (Vector2)right.position + (Vector2)right.right * (whips.Config.reach * 0.7f);
            Assert.Greater(tip.x, lasher.transform.position.x + 2f, "out to the side");
            yield return HoldShipOn(() => (Vector2)right.position + (Vector2)right.right * (whips.Config.reach * 0.7f), 20);
            Assert.Less(_player.Current, _player.Max, "the whip hurts");
        }

        [UnityTest]
        public IEnumerator Watcher_TheLightOnTheShip_SoundsTheAlarm_AndTheMachinesAboveFireTogether()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy watcher = Spawn("EnemyWatcher", 0f, 13f);
            Enemy above = Parked("EnemyHornlet", 3f, 8f), below = Parked("EnemyHornlet", -3f, -11f);
            Silence(above);
            Silence(below);
            var light = watcher.GetComponent<Searchlight>();
            int alarms = 0;
            System.Action counted = () => alarms++;
            Searchlight.Alarmed += counted;
            try
            {
                yield return WaitUntil(() => light.Shining, 8f);
                Assert.IsTrue(light.Shining, "the light comes on once it holds");
                Assert.AreEqual(0, alarms, "not before it finds the ship");
                // The ship stays in the light (where the beam points, 8 units out).
                Transform beam = watcher.transform.Find("Beam");
                for (float t = 0f; t < 2f && alarms == 0; t += Time.deltaTime)
                {
                    _player.transform.position = (Vector2)beam.position - (Vector2)beam.up * 8f;
                    yield return null;
                }
                Assert.AreEqual(1, alarms, "caught");
                Assert.AreEqual("ALARM!", GameObject.Find("Callout").GetComponentInChildren<TMPro.TMP_Text>().text);
                Assert.AreEqual(0, Shots(true).Length, "a moment to react");
                yield return new WaitForSeconds(light.Config.alarmDelay + 0.05f);
                Bullet[] volley = Shots(true);
                Assert.AreEqual(2, volley.Length, "the Watcher and the machine above the ship; none from below");
                foreach (Bullet shot in volley)
                {
                    Vector2 toShip = (Vector2)_player.transform.position - (Vector2)shot.transform.position;
                    Assert.Less(Vector2.Angle(shot.Velocity, toShip), 10f, "aimed at the ship");
                }
            }
            finally
            {
                Searchlight.Alarmed -= counted;
            }
        }

        [UnityTest]
        public IEnumerator Reaper_ThrowsItsBlades_TheyLoopOutToTheShipOnBothSides_AndComeBack()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy reaper = Spawn("EnemyReaper", 0f, 13f);
            var thrower = reaper.GetComponent<BladeThrower>();
            yield return WaitUntil(() => thrower.Warning, 8f);
            Assert.IsTrue(thrower.Warning, "the blades glow first");
            yield return WaitUntil(() => thrower.Flying, 2f);
            Vector2 from = reaper.transform.position;
            float farthest = 0f, apart = 0f;
            while (thrower.Flying)
            {
                Vector2 a = thrower.Blades[0].position, b = thrower.Blades[1].position;
                farthest = Mathf.Max(farthest, Vector2.Distance(a, from));
                apart = Mathf.Max(apart, Vector2.Distance(a, b));
                yield return null;
            }
            float reach = Mathf.Min(Vector2.Distance(from, _player.transform.position), thrower.Config.maxReach);
            Assert.Greater(farthest, reach * 0.9f, "out to where the ship was");
            Assert.Greater(apart, thrower.Config.swing * 1.5f, "one loops to each side");
            Assert.Less(Vector2.Distance(thrower.Blades[0].position, reaper.transform.position), 1.5f, "back home");
        }

        [UnityTest]
        public IEnumerator Welder_TakesTheShipsHeight_SputtersThenBurns_AndTheFlameHurts()
        {
            _player.transform.position = new Vector3(0f, -5f, 0f);
            Enemy welder = Spawn("EnemyWelder", -6f, 14f);
            var torch = welder.GetComponent<SparkCone>();
            Assert.AreEqual(-5f, welder.transform.position.y, 0.3f, "at the ship's height");
            Assert.Less(welder.transform.position.x, -7.5f, "coming in from the left edge");
            yield return WaitUntil(() => torch.Warning, 6f);
            Assert.IsTrue(torch.Warning, "it sputters first");
            Assert.IsFalse(welder.transform.Find("Flame").gameObject.activeSelf);
            yield return WaitUntil(() => torch.Burning, 2f);
            Transform flame = welder.transform.Find("Flame");
            Assert.IsTrue(flame.gameObject.activeSelf);
            Assert.Greater(((Vector2)(-flame.up)).x, 0.9f, "the flame points across the screen");
            yield return HoldShipOn(() => (Vector2)flame.position - (Vector2)flame.up * 3f, 20);
            Assert.Less(_player.Current, _player.Max, "the flame hurts");
        }

        [UnityTest]
        public IEnumerator Crane_UnfoldsItsGirder_AndSweepsItAcross_AndTheGirderHurts()
        {
            _player.transform.position = new Vector3(-6f, -12f, 0f);
            Enemy crane = Spawn("EnemyCrane", 6f, 14f);
            Silence(crane);
            var arm = crane.GetComponent<CraneArm>();
            Assert.AreEqual(0f, arm.Extension, "folded while it arrives");
            yield return WaitUntil(() => arm.Extension >= 1f, 5f);
            Assert.AreEqual(1f, arm.Extension);
            Assert.Greater(crane.transform.position.x, 5f, "it holds at the right edge");
            float first = arm.Angle;
            yield return new WaitForSeconds(arm.Config.period / 3f);
            Assert.Greater(Mathf.Abs(arm.Angle - first), 25f, "sweeping");
            Transform girder = crane.transform.Find("Arm/Girder");
            Assert.Less(girder.position.x, crane.transform.position.x - 2f, "out across the screen");
            yield return HoldShipOn(() => girder.position, 20);
            Assert.Less(_player.Current, _player.Max, "the girder hurts");
        }

        [UnityTest]
        public IEnumerator Tug_TowsABargeAbove_ThatStopsTheShotsFromAbove()
        {
            _player.transform.position = new Vector3(0f, -10f, 0f);
            Enemy tug = Parked("EnemyTug", 0f, -2f);
            Silence(tug);
            Transform barge = tug.GetComponent<TugTow>().Barge;
            Assert.Greater(barge.position.y, tug.transform.position.y + 2f, "towed behind, above");
            // A Hornlet straight above, firing down at the ship through the barge.
            Parked("EnemyHornlet", 0f, 9f);
            float bargeBottom = barge.position.y - tug.GetComponent<TugTow>().Config.halfSize.x;
            int fired = 0;
            for (float t = 0f; t < 4f; t += Time.deltaTime)
            {
                fired = Mathf.Max(fired, Shots(true).Length);
                Assert.IsFalse(Shots(true).Any(s => s.transform.position.y < bargeBottom - 0.3f), "stopped by the barge");
                yield return null;
            }
            Assert.Greater(fired, 0, "it did fire");
        }

        [UnityTest]
        public IEnumerator Mimic_IsACrateUntilShotOrApproached_ThenBitesWithRings_ARealCrateNeverDoes()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy mimic = Parked("EnemyMimic", -3f, 6f), crate = Parked("EnemyCrate", 3f, 6f);
            var bite = mimic.GetComponent<MimicBite>();
            Sprite closed = mimic.GetComponentInChildren<SpriteRenderer>().sprite;
            Assert.AreEqual(crate.GetComponentInChildren<SpriteRenderer>().sprite, closed, "they look the same");
            yield return new WaitForSeconds(1.5f);
            Assert.IsFalse(bite.IsAwake, "asleep while the ship is far");
            Assert.AreEqual(0, Shots(true).Length);

            // Close to the real crate: nothing; shot: it opens.
            _player.transform.position = new Vector3(3f, 3f, 0f);
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(0, Shots(true).Length, "a real crate never bites");
            _player.transform.position = new Vector3(0f, -11f, 0f);
            mimic.TakeDamage(1f, mimic.transform.position);
            Assert.IsTrue(bite.IsAwake, "shot: it wakes");
            Assert.AreNotEqual(closed, mimic.GetComponentInChildren<SpriteRenderer>().sprite, "teeth");
            yield return new WaitForSeconds(bite.Config.firstRingDelay + 0.1f);
            Assert.AreEqual(bite.Config.ringBullets, Shots(true).Length, "a ring");
        }

        [UnityTest]
        public IEnumerator Lodestone_BendsTheShipsShotsAway_OnlyInsideItsField()
        {
            Enemy lodestone = Parked("EnemyLodestone", 0f, 4f);
            Silence(lodestone);
            var guns = _player.GetComponent<PlayerWeapon>();
            // Just off its middle: the shots pass through the field (shots left from the set-up cleared first).
            foreach (Bullet early in Shots(false)) early.Despawn();
            _player.transform.position = new Vector3(1.1f, -6f, 0f);
            guns.enabled = true;
            bool bent = false;
            for (float t = 0f; t < 1.5f && !bent; t += Time.deltaTime)
            {
                bent = Shots(false).Any(s => Mathf.Abs(s.Velocity.x) > 3f &&
                                             Vector2.Distance(s.transform.position, lodestone.transform.position) <
                                             lodestone.GetComponent<MagnetField>().Config.radius + 1f);
                yield return null;
            }
            Assert.IsTrue(bent, "pushed aside");

            // Far to the side the shots fly straight.
            _player.transform.position = new Vector3(-6f, -6f, 0f);
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(Shots(false).Where(s => s.transform.position.x < -4f).All(s => Mathf.Abs(s.Velocity.x) < 3f));
        }

        [UnityTest]
        public IEnumerator Bellower_SwellsThenRoars_AndTheRoarShovesTheShipAway()
        {
            _player.transform.position = new Vector3(0f, -3f, 0f);
            Enemy bellower = Spawn("EnemyBellower", 0f, 13f);
            Silence(bellower);
            var roar = bellower.GetComponent<RoarPush>();
            yield return WaitUntil(() => roar.WindingUp, 8f);
            Assert.IsTrue(roar.WindingUp, "it swells first");
            yield return WaitUntil(() => roar.Roaring, 2f);
            Vector2 before = _player.transform.position;
            yield return new WaitForSeconds(2f);
            Vector2 after = _player.transform.position;
            Assert.Less(after.y, before.y - roar.Config.pushDistance * 0.8f, "shoved away from it");
            Assert.AreEqual(_player.Max, _player.Current, "a shove, not a hit");
        }

        [UnityTest]
        public IEnumerator DockWall_StopsEveryonesShots_Hurts_AndTheGapLetsTheShipThrough()
        {
            Enemy wall = Parked("EnemyDockWall", 0f, 2f);
            float gap = wall.GetComponent<DockWall>().Config.gapHalfWidth;
            Enemy target = Parked("EnemyHornlet", 4f, 7f);
            Silence(target);
            // Behind the wall (placed before the guns start: they fire at once): the ship's shots stop at it. Shots
            // left from the moment before the set-up stopped the guns are cleared first.
            foreach (Bullet early in Shots(false)) early.Despawn();
            _player.transform.position = new Vector3(4f, -6f, 0f);
            var guns = _player.GetComponent<PlayerWeapon>();
            guns.enabled = true;
            for (float t = 0f; t < 1.5f; t += Time.deltaTime)
            {
                Assert.IsFalse(Shots(false).Any(s => s.transform.position.y > 3f), "nothing gets past the wall");
                yield return null;
            }
            Assert.AreEqual(target.MaxHitPoints, target.HitPoints, "the machine behind it is safe");

            // Under the gap: through.
            _player.transform.position = new Vector3(0f, -6f, 0f);
            yield return WaitUntil(() => Shots(false).Any(s => s.transform.position.y > 4f), 1.5f);
            Assert.IsTrue(Shots(false).Any(s => s.transform.position.y > 4f), "through the gap");
            guns.enabled = false;

            // The walls hurt; the gap does not.
            yield return HoldShipOn(() => new Vector2(0f, 2f), 15);
            Assert.AreEqual(_player.Max, _player.Current, "the gap is safe");
            yield return HoldShipOn(() => new Vector2(gap + 2f, 2f), 20);
            Assert.Less(_player.Current, _player.Max, "the wall hurts");
            Assert.IsTrue(wall.gameObject.activeSelf, "and cannot be rammed away");
        }
    }
}
