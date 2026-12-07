using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The other six Sector 6 saucers, and the launches from the Dark Moon.</summary>
    public partial class SectorSixTests
    {
        static Bullet[] Shots(bool hostile) => Object.FindObjectsByType<Bullet>()
            .Where(b => b.Hostile == hostile && b.gameObject.activeInHierarchy).ToArray();

        [UnityTest]
        public IEnumerator MoonLaunch_StartsTinyOnTheMoon_GrowsOnTheWayUp_ThenJoinsTheFight()
        {
            _player.transform.position = new Vector3(4f, -11f, 0f);
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.moonSite = new Vector2(-3f, -7f);
            level.completeDelay = 0.1f;
            level.waves = new[]
            {
                new LevelDefinition.Wave { time = 3f, enemy = Prefab("EnemyBolt"), count = 1, x = 0.5f, fromMoon = true }
            };
            var moon = Object.FindAnyObjectByType<MoonLaunches>();
            Enemy arrived = null;
            bool complete = false;
            _director.Spawned += (enemy, _) => arrived = enemy;
            _director.Completed += () => complete = true;
            _director.Load(level);

            yield return WaitUntil(() => moon.Pending == 1, 1f);
            Assert.Less(_director.Elapsed, 1f, "it leaves early, to arrive at its wave's time");
            Transform rising = moon.transform.Cast<Transform>().Single(t => t.gameObject.activeSelf);
            Assert.AreEqual(0, _spawner.Alive.Count, "not an enemy yet: it can't be hit");
            Assert.IsNull(rising.GetComponentInChildren<Collider2D>(), "and can't hurt");
            Assert.Less(Vector2.Distance(rising.position, level.moonSite), moon.Config.siteSpread + 0.5f, "on the moon");
            float small = rising.localScale.x, low = rising.position.y;
            Assert.Less(small, 0.35f, "very small");

            yield return new WaitForSeconds(moon.Config.flightTime * 0.6f);
            Assert.Greater(rising.localScale.x, small * 2f, "bigger");
            Assert.Greater(rising.position.y, low + 3f, "coming up");
            Assert.IsFalse(complete, "the level waits for what is on its way");

            yield return WaitUntil(() => arrived != null, moon.Config.flightTime);
            Assert.IsNotNull(arrived, "it joins its wave");
            Assert.AreEqual(3f, _director.Elapsed, 0.2f, "on time");
            Assert.AreEqual(0, moon.Pending);
            Assert.IsFalse(rising.gameObject.activeSelf);
            Assert.AreEqual(moon.Config.arrivalHeight, arrived.transform.position.y, 0.5f);
        }

        [UnityTest]
        public IEnumerator Sawblade_BouncesOffTheSides()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy saw = Spawn("EnemySawblade", -4f, 12f);
            saw.GetComponent<EnemyShooter>().enabled = false;
            var bounce = saw.GetComponent<RicochetMovement>();
            float previous = saw.transform.position.x;
            bool wentRight = false, cameBack = false;
            for (float t = 0f; t < 2.5f; t += Time.deltaTime)
            {
                yield return null;
                float x = saw.transform.position.x;
                if (x > previous) wentRight = true;
                else if (wentRight && x < previous) cameBack = true;
                Assert.LessOrEqual(Mathf.Abs(x), bounce.Config.halfWidth + 0.01f, "it stays between the walls");
                previous = x;
            }
            Assert.IsTrue(cameBack, "it bounced");
            Assert.Less(bounce.BouncesLeft, bounce.Config.bounces);
        }

        [UnityTest]
        public IEnumerator Mender_RepairsTheDamagedSaucerNearIt_UntilItIsShotDown()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy mender = Spawn("EnemyMender", 2f, 10f), other = Grabber(-2f, 9f);
            mender.GetComponent<EnemyShooter>().enabled = false;
            other.GetComponent<GrabClaw>().enabled = false;
            other.TakeDamage(other.MaxHitPoints * 0.8f, other.transform.position);
            float hurt = other.HitPoints;
            yield return new WaitForSeconds(1f);
            Assert.AreSame(other, mender.GetComponent<RepairBeam>().Patient);
            Assert.Greater(other.HitPoints, hurt, "repaired");

            Destroy(mender);
            float after = other.HitPoints;
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(after, other.HitPoints, "no more once the Mender is gone");
        }

        [UnityTest]
        public IEnumerator Lander_HoldsItsFireUntilItHasSetDown_ThenSprays()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy lander = Spawn("EnemyLander", 0f, 13f);
            var hover = lander.GetComponent<HoverMovement>();
            var pad = lander.transform.Find("Pad").gameObject;
            while (!hover.IsHolding)
            {
                Assert.AreEqual(0, Shots(true).Length, "silent on the way down");
                yield return null;
            }
            yield return null;
            Assert.IsTrue(pad.activeSelf, "its pad lights up");
            yield return new WaitForSeconds(1.6f);
            Assert.Greater(Shots(true).Length, 16, "a spray from the turret");
        }

        [UnityTest]
        public IEnumerator Flail_SwingsItsBallRoundItself_AndTheBallHurts()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy flail = Spawn("EnemyFlail", 0f, 6f);
            flail.GetComponent<EnemyShooter>().enabled = false;
            var swing = flail.GetComponent<FlailSwing>();
            yield return new WaitForSeconds(1.2f);
            Vector2 from = swing.Ball.position - flail.transform.position;
            Assert.AreEqual(swing.Config.radius, from.magnitude, 0.05f, "at the end of the chain");
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(Vector2.Angle(from, swing.Ball.position - flail.transform.position), 20f, "swinging");

            _player.Invulnerable = false;
            int full = _player.Current;
            for (int i = 0; i < 10 && _player.Current == full; i++)
            {
                _player.transform.position = swing.Ball.position;
                yield return new WaitForFixedUpdate();
            }
            Assert.Less(_player.Current, full, "the ball hurts");
        }

        [UnityTest]
        public IEnumerator Jammer_StopsTheGunsAndWingmenInsideItsCircle_Only()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            var guns = _player.GetComponent<PlayerWeapon>();
            guns.enabled = true;
            Wingman wingman = Object.FindObjectsByType<Wingman>(FindObjectsInactive.Include).First();
            wingman.Join(_player.transform, new Vector2(1f, 0f));
            int jams = 0;
            guns.JamStarted += () => jams++;

            Enemy jammer = Spawn("EnemyJammer", 0f, -6f);
            jammer.GetComponent<EnemyShooter>().enabled = false;
            // Time for the shots fired before it came to leave the screen.
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(guns.Jammed);
            Assert.AreEqual(0, Shots(false).Length, "neither the ship nor the wingman fires");
            Assert.AreEqual(1, jams, "told once, not every frame");

            _player.transform.position = new Vector3(0f, -12f, 0f);
            jammer.transform.position = new Vector3(4f, 8f, 0f);
            yield return new WaitForSeconds(0.4f);
            Assert.IsFalse(guns.Jammed);
            Assert.Greater(Shots(false).Length, 0, "firing again outside");
        }

        [UnityTest]
        public IEnumerator Pounder_SlamsARingOfShots_WithOneWayThroughNearTheShip()
        {
            _player.transform.position = new Vector3(0f, -8f, 0f);
            Enemy pounder = Spawn("EnemyPounder", 0f, 12f);
            var slam = pounder.GetComponent<ShockwaveSlam>();
            bool slammed = false;
            slam.Slammed += () => slammed = true;
            yield return WaitUntil(() => slam.WindingUp, 8f);
            Assert.IsTrue(slam.WindingUp, "it swells first");
            yield return WaitUntil(() => slammed, 2f);
            Bullet[] ring = Shots(true);
            Assert.Greater(ring.Length, 25);
            Vector2 toShip = _player.transform.position - pounder.transform.position;
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(toShip.y, toShip.x) * Mathf.Rad2Deg, slam.GapAngle)),
                slam.Config.gapOffset + 0.1f, "the way through is near the ship");
            foreach (Bullet shot in ring)
            {
                float angle = Mathf.Atan2(shot.Velocity.y, shot.Velocity.x) * Mathf.Rad2Deg;
                Assert.GreaterOrEqual(Mathf.Abs(Mathf.DeltaAngle(angle, slam.GapAngle)), slam.Config.gap * 0.5f - 0.1f);
            }
        }
    }
}
