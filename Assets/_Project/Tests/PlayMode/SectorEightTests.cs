using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The Imperial Guard of Sector 8: the Herald's horn, the Gale's gust, the Stasis's frozen volley, the Glaive's
    /// blade, the Aegis's shield, the Relay's links, the Comet's trail, the Ricochet's shots and the Beacon's sweep.
    /// </summary>
    public class SectorEightTests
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
            empty.waves = new[] { new LevelDefinition.Wave { time = 1000f, enemy = Prefab("EnemySpark"), count = 1 } };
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

        /// <summary>Spawned and kept where it is: its movement is switched off (it counts as holding still).</summary>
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

        static Bullet[] Shots() => Object.FindObjectsByType<Bullet>()
            .Where(b => b.Hostile && b.gameObject.activeInHierarchy).ToArray();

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

        /// <summary>A parked hovering enemy is not "holding" until its hover says so: wait for it.</summary>
        static IEnumerator Settled(Enemy enemy)
        {
            var hold = enemy.GetComponent<IHoldsStill>();
            if (hold != null) yield return WaitUntil(() => hold.IsHolding, 6f);
            Assert.IsTrue(hold == null || hold.IsHolding, $"{enemy.name} settles");
        }

        [UnityTest]
        public IEnumerator Herald_MakesTheShipsNearItFireFaster_WhileItLives()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy herald = Parked("EnemyHerald", 0f, 8f);
            Silence(herald);
            Enemy near = Parked("EnemySpark", 2f, 7f), far = Parked("EnemySpark", -5f, -2f);
            yield return null;
            yield return null;
            Assert.IsTrue(near.GetComponent<EnemyShooter>().Hastened, "inside its circle");
            Assert.IsFalse(far.GetComponent<EnemyShooter>().Hastened, "outside it");
            Assert.IsTrue(herald.transform.Find("Reach").gameObject.activeSelf, "its circle shows");
            herald.TakeDamage(9999f, herald.transform.position);
            yield return null;
            yield return null;
            Assert.IsFalse(near.GetComponent<EnemyShooter>().Hastened, "the horn stops with it");
        }

        [UnityTest]
        public IEnumerator Gale_MarksALane_ThenTheGustPushesTheShipAcross()
        {
            _player.transform.position = new Vector3(0f, -6f, 0f);
            Enemy gale = Spawn("EnemyGale", -6f, 14f);
            Silence(gale);
            var gust = gale.GetComponent<GustLane>();
            yield return WaitUntil(() => gust.Warning, 8f);
            Assert.IsTrue(gust.Warning, "the lane is marked first");
            Assert.Less(gale.transform.position.x, 0f, "at the left edge");
            Assert.AreEqual(1f, gust.Push.x, "it blows away from the Gale");
            yield return WaitUntil(() => gust.Blowing, 3f);
            Assert.IsTrue(gust.Blowing);
            float lane = gust.LaneHeight, startX = -2f;
            _player.transform.position = new Vector3(startX, lane, 0f);
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                Vector3 p = _player.transform.position;
                _player.transform.position = new Vector3(p.x, lane, 0f);
                yield return null;
            }
            Assert.Greater(_player.transform.position.x, startX + 1f, "pushed across");
            // Out of the lane, nothing pushes.
            float outside = lane + gust.Config.halfHeight + 1.5f;
            _player.transform.position = new Vector3(startX, outside, 0f);
            yield return null;
            yield return null;
            if (gust.Blowing) Assert.AreEqual(startX, _player.transform.position.x, 0.01f, "safe outside the lane");
        }

        [UnityTest]
        public IEnumerator Stasis_ItsShotsStopDead_ThenAllTurnOnTheShip()
        {
            _player.transform.position = new Vector3(2f, -9f, 0f);
            Enemy stasis = Spawn("EnemyStasis", 0f, 13f);
            yield return Settled(stasis);
            var volley = stasis.GetComponent<StasisVolley>();
            yield return WaitUntil(() => volley.Holding, 8f);
            Assert.IsTrue(volley.Holding);
            Bullet[] hanging = Shots();
            Assert.AreEqual(volley.Config.count, hanging.Length, "the whole fan");
            Assert.IsTrue(hanging.All(b => b.Velocity == Vector2.zero), "they hang still");
            yield return WaitUntil(() => !volley.Holding, 2f);
            yield return null;
            Vector2 ship = _player.transform.position;
            foreach (Bullet b in hanging.Where(b => b.gameObject.activeSelf))
            {
                Vector2 to = (ship - (Vector2)b.transform.position).normalized;
                Assert.Greater(Vector2.Dot(b.Velocity.normalized, to), 0.95f, "each flies at the ship");
            }
        }

        [UnityTest]
        public IEnumerator Glaive_ThrowsItsBlade_OutAtTheShip_AndCatchesItAgain()
        {
            _player.transform.position = new Vector3(0f, -9f, 0f);
            Enemy glaive = Spawn("EnemyGlaive", 0f, 13f);
            yield return Settled(glaive);
            var thrower = glaive.GetComponent<BladeThrower>();
            Transform blade = thrower.Blades[0];
            Vector3 rest = blade.localPosition;
            yield return WaitUntil(() => thrower.Flying, 8f);
            Assert.IsTrue(thrower.Flying);
            float furthest = 0f;
            while (thrower.Flying)
            {
                furthest = Mathf.Max(furthest, Vector2.Distance(blade.position, glaive.transform.position));
                yield return null;
            }
            Assert.Greater(furthest, 8f, "it flies far down towards the ship");
            Assert.AreEqual(rest, blade.localPosition, "back on its back");
        }

        [UnityTest]
        public IEnumerator Aegis_ShotsDoNoHarm_WhileItsShieldIsClosed()
        {
            Enemy aegis = Parked("EnemyAegis", 0f, 6f);
            Silence(aegis);
            var shield = aegis.GetComponent<PulseShield>();
            yield return WaitUntil(() => shield.Closing, 6f);
            Assert.IsTrue(shield.Closing, "it flickers first");
            Assert.IsTrue(aegis.transform.Find("Shield").gameObject.activeSelf);
            yield return WaitUntil(() => shield.Closed, 2f);
            yield return null;
            float before = aegis.HitPoints;
            aegis.TakeDamage(5f, aegis.transform.position);
            Assert.AreEqual(before, aegis.HitPoints, "closed: no harm");
            aegis.TakeDamage(5f, aegis.transform.position, pierce: true);
            Assert.Less(aegis.HitPoints, before, "the Star Lance still goes through");
            yield return WaitUntil(() => !shield.Closed, shield.Config.onTime + 1f);
            yield return null;
            yield return null;
            before = aegis.HitPoints;
            aegis.TakeDamage(5f, aegis.transform.position);
            Assert.Less(aegis.HitPoints, before, "open: hit it now");
        }

        [UnityTest]
        public IEnumerator Relay_LinksTheShipsNearIt_AndTheLinksHurt()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy relay = Spawn("EnemyRelay", 0f, 13f);
            yield return Settled(relay);
            Vector2 at = relay.transform.position;
            Enemy other = Parked("EnemySpark", at.x + 2.5f, at.y), distant = Parked("EnemySpark", 6f, -8f);
            Silence(other);
            Silence(distant);
            var links = relay.GetComponent<RelayLinks>();
            yield return WaitUntil(() => links.Warning, 6f);
            Assert.IsTrue(links.Warning, "the links flicker first");
            Assert.Contains(other, links.Partners.ToList());
            Assert.IsFalse(links.Partners.Contains(distant), "out of reach");
            yield return WaitUntil(() => links.Burning, 2f);
            Assert.IsTrue(links.Burning);
            yield return HoldShipOn(() => Vector2.Lerp(relay.transform.position, other.transform.position, 0.5f), 20);
            Assert.Less(_player.Current, _player.Max, "the link hurts");
            // Breaking it: the linked ship destroyed.
            _player.Invulnerable = true;
            other.TakeDamage(9999f, other.transform.position);
            yield return null;
            yield return null;
            Assert.IsFalse(links.Burning, "nothing left to link");
        }

        [UnityTest]
        public IEnumerator Comet_DivesAtTheShip_LeavingAFireTrailThatHurts()
        {
            _player.transform.position = new Vector3(0f, -9f, 0f);
            Enemy comet = Spawn("EnemyComet", 0f, 13f);
            var trail = comet.GetComponent<CometTrail>();
            yield return WaitUntil(() => trail.Burning >= 4, 6f);
            Assert.GreaterOrEqual(trail.Burning, 4, "a trail along its dive");
            Ember ember = Object.FindObjectsByType<Ember>().First(e => e.gameObject.activeSelf && e.Burning);
            Vector2 at = ember.transform.position;
            yield return HoldShipOn(() => at, 20);
            Assert.Less(_player.Current, _player.Max, "the fire hurts");
            // It burns out.
            yield return WaitUntil(() => !ember.gameObject.activeSelf, trail.Config.life + 1f);
            Assert.IsFalse(ember.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Ricochet_ItsShotsBounceOffTheSides()
        {
            _player.transform.position = new Vector3(0f, -9f, 0f);
            Parked("EnemyRicochet", 0f, 8f);
            BounceOffSides bounced = null;
            yield return WaitUntil(() =>
            {
                bounced = Object.FindObjectsByType<BounceOffSides>()
                    .FirstOrDefault(b => b.gameObject.activeSelf && b.Bounces > 0);
                return bounced != null;
            }, 10f);
            Assert.IsNotNull(bounced, "a diamond came back off a side");
            var shot = bounced.GetComponent<Bullet>();
            Assert.AreEqual(-Mathf.Sign(shot.transform.position.x), Mathf.Sign(shot.Velocity.x),
                "heading back in from the side it hit");
            Assert.LessOrEqual(Mathf.Abs(shot.transform.position.x), bounced.Config.halfWidth + 0.5f, "still on screen");
        }

        [UnityTest]
        public IEnumerator Glaive_RisesFromAGoldenPortOnThePlanet_WhichOpens_AndMovesWithTheGround()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            LevelDefinition stormGate = _director.Catalog.levels.First(l => l.name == "Level36");
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.layers = stormGate.layers;
            level.ports = stormGate.ports;
            level.completeDelay = 0.1f;
            level.waves = new[]
            {
                new LevelDefinition.Wave { time = 3f, enemy = Prefab("EnemyGlaive"), count = 1, x = 0f, fromMoon = true }
            };
            var moon = Object.FindAnyObjectByType<MoonLaunches>();
            var openings = Object.FindAnyObjectByType<PortOpenings>();
            Enemy arrived = null;
            _director.Spawned += (enemy, _) => arrived = enemy;
            _director.Load(level);

            yield return WaitUntil(() => moon.Pending == 1, 1f);
            Assert.AreEqual(1, openings.Playing, "its port opens");
            Transform opening = openings.transform.Cast<Transform>().Single(t => t.gameObject.activeSelf);
            Transform rising = moon.transform.Cast<Transform>().Single(t => t.gameObject.activeSelf);
            float worldHeight = Camera.main.orthographicSize * 2f;
            Assert.IsTrue(SurfacePorts.TryFind(level, worldHeight, _director.Elapsed, 0f, out SurfacePorts.Port port));
            Assert.Less(Vector2.Distance(opening.position, port.Position), 0.3f, "a golden port on the ground opens");
            Assert.Less(Vector2.Distance(rising.position, port.Position), 0.3f, "and the ship leaves from it");
            Assert.Less(rising.localScale.x, 0.35f, "tiny, far below");

            float openingY = opening.position.y;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(openingY - 0.4f * stormGate.layers[0].speed, opening.position.y, 0.15f,
                "the opening moves down with the ground");
            yield return WaitUntil(() => arrived != null, moon.Config.flightTime + 0.5f);
            Assert.IsNotNull(arrived, "it joins the fight");
            Assert.AreEqual(3f, _director.Elapsed, 0.2f, "on its wave's time");
            Assert.AreEqual(0, openings.Playing, "the port has closed");
        }

        [UnityTest]
        public IEnumerator Beacon_MarksItsCircle_ThenTheBeamTurnsAFullCircle()
        {
            _player.transform.position = new Vector3(0f, -9f, 0f);
            Enemy beacon = Spawn("EnemyBeacon", 0f, 13f);
            yield return Settled(beacon);
            var light = beacon.GetComponent<BeaconBeam>();
            yield return WaitUntil(() => light.Warning, 6f);
            Assert.IsTrue(light.Warning, "its circle is marked first");
            Assert.IsTrue(beacon.transform.Find("Reach").gameObject.activeSelf);
            Assert.IsFalse(beacon.transform.Find("Beam/Ray").GetComponent<Collider2D>().enabled, "harmless yet");
            yield return WaitUntil(() => light.Sweeping, 2f);
            Assert.IsTrue(beacon.transform.Find("Beam/Ray").GetComponent<Collider2D>().enabled);
            float start = light.Angle, turned = 0f, last = start;
            while (light.Sweeping)
            {
                turned += Mathf.Abs(Mathf.DeltaAngle(last, light.Angle));
                last = light.Angle;
                yield return null;
            }
            Assert.AreEqual(360f, turned, 25f, "one full circle");
            Assert.IsFalse(beacon.transform.Find("Beam").gameObject.activeSelf, "then dark");
        }
    }
}
