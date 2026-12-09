using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Admiral Minos's thunder, his whirlpool and his spore pods (owner request after milestone 11d).</summary>
    public partial class SectorSevenTests
    {
        static BossConfig.Attack Thunder(int lanes, int waves, float warn) => new()
        {
            kind = BossAttackKind.Thunder, count = lanes, volleys = waves, telegraph = warn, volleyGap = 0.2f
        };

        static BossConfig.Attack Whirl(float warn, float spin) => new()
        {
            kind = BossAttackKind.Whirl, count = 1, volleys = 1, telegraph = warn, duration = spin
        };

        Enemy SporePrefab() => Prefab("BossMinos").GetComponent<BossBrain>().Config.phases
            .SelectMany(p => p.attacks).First(a => a.summon != null && a.summon.name == "EnemyMinosSpore").summon;

        [UnityTest]
        public IEnumerator Minos_Thunder_MarksLanesRoundTheShip_ThenStrikesDownThem()
        {
            Enemy minos = Minos();
            var thunder = minos.GetComponent<MinosThunder>();
            GameObject antennae = minos.transform.Find("Giant/Visual/AntennaGlow").gameObject;
            yield return null;
            Vector3 spot = new(2f, -9f, 0f);
            _player.transform.position = spot;
            _player.Invulnerable = false;
            int health = _player.Current;
            bool marked = false, struck = false, hurtWhileMarked = false, glowed = false;
            float[] lanes = null;
            IEnumerator strike = thunder.Perform(Thunder(3, 1, 0.6f));
            while (strike.MoveNext())
            {
                if (thunder.Marked)
                {
                    marked = true;
                    glowed |= antennae.activeSelf;
                    lanes = Enumerable.Range(0, thunder.LanesUsed).Select(thunder.LaneX).ToArray();
                    if (_player.Current < health) hurtWhileMarked = true;
                }
                struck |= thunder.Striking;
                if (_player.Current == health) _player.transform.position = spot;
                yield return strike.Current;
            }
            Assert.IsTrue(marked, "the lanes are marked first");
            Assert.IsTrue(glowed, "his antennae glow while they are");
            Assert.IsFalse(hurtWhileMarked, "the marks do no harm");
            Assert.IsTrue(struck);
            Assert.AreEqual(3, lanes.Length);
            Assert.AreEqual(2f, lanes[1], 0.01f, "the middle lane is on the ship");
            Assert.AreEqual(thunder.Config.laneSpacing, lanes[2] - lanes[1], 0.01f);
            Assert.AreEqual(health - 1, _player.Current, "the lightning hit the ship in its lane");
            Assert.IsFalse(antennae.activeSelf);
            Assert.IsTrue(Enumerable.Range(1, 5).All(i => !minos.transform.Find($"Thunder{i}/Bolt").gameObject.activeSelf),
                "and it is over");
        }

        [UnityTest]
        public IEnumerator Minos_Thunder_ChasesTheShip_ButMissesItBetweenLanes()
        {
            Enemy minos = Minos();
            var thunder = minos.GetComponent<MinosThunder>();
            yield return null;
            _player.transform.position = new Vector3(-6f, -9f, 0f);
            _player.Invulnerable = false;
            int health = _player.Current;
            var middles = new System.Collections.Generic.List<float>();
            bool wasMarked = false, wasStriking = false;
            IEnumerator strike = thunder.Perform(Thunder(3, 3, 0.5f));
            while (strike.MoveNext())
            {
                // Each wave is aimed at the ship: it slips between two lanes, and once the strike is over it moves
                // right, where the next wave follows it.
                if (thunder.Marked && !wasMarked)
                {
                    middles.Add(thunder.LaneX(1));
                    _player.transform.position = new Vector3(thunder.LaneX(1) + thunder.Config.laneSpacing / 2f, -9f, 0f);
                }
                if (wasStriking && !thunder.Striking)
                    _player.transform.position = new Vector3(middles.Last() + 4f, -9f, 0f);
                wasMarked = thunder.Marked;
                wasStriking = thunder.Striking;
                yield return strike.Current;
            }
            Assert.AreEqual(3, middles.Count, "three waves");
            Assert.Greater(middles[1], middles[0], "each wave follows the ship");
            Assert.Greater(middles[2], middles[1]);
            Assert.AreEqual(health, _player.Current, "between two lanes is safe");
        }

        [UnityTest]
        public IEnumerator Minos_Whirl_MarksItsCircle_ThenSpinsRound_HittingInsideIt()
        {
            Enemy minos = Minos();
            var arms = minos.GetComponent<MinosTentacles>();
            yield return null;
            int left = Enumerable.Range(0, arms.Count).Where(i => arms.Side(i) < 0f)
                .OrderBy(i => arms.Lash(i).localPosition.y).First();
            Vector2 root = arms.Lash(left).position;
            // Inside his left tentacle's circle (and out of his right one's), below and outside its root.
            Vector3 spot = root + new Vector2(-arms.Config.whirlReach * 0.3f, -arms.Config.whirlReach * 0.5f);
            _player.transform.position = spot;
            _player.Invulnerable = false;
            int health = _player.Current;
            bool ringShown = false, hurtWhileWarned = false;
            int whirling = 0;
            float least = float.MaxValue, most = float.MinValue;
            IEnumerator whirl = arms.Perform(Whirl(0.6f, 1.5f));
            while (whirl.MoveNext())
            {
                ringShown |= arms.Lash(left).Find("WhirlMark").gameObject.activeSelf;
                if (arms.IsWarning(left) && _player.Current < health) hurtWhileWarned = true;
                whirling = Mathf.Max(whirling, Enumerable.Range(0, arms.Count).Count(i => arms.IsWhirling(i)));
                if (arms.IsOut(left) && arms.Length(left) >= arms.Config.whirlReach - 0.01f)
                {
                    least = Mathf.Min(least, arms.Angle(left));
                    most = Mathf.Max(most, arms.Angle(left));
                }
                if (_player.Current == health) _player.transform.position = spot;
                yield return whirl.Current;
            }
            Assert.IsTrue(ringShown, "a ring marks the circle first");
            Assert.IsFalse(hurtWhileWarned, "the ring does no harm");
            Assert.AreEqual(2, whirling, "his lowest tentacle on each side");
            Assert.Greater(most - least, 300f, "it spins (almost) a full circle");
            Assert.AreEqual(health - 1, _player.Current, "it swept the ship inside its circle");
            Assert.IsTrue(Enumerable.Range(0, arms.Count).All(i => !arms.IsOut(i) && !arms.IsWhirling(i)), "all back");
            Assert.IsFalse(arms.Lash(left).Find("WhirlMark").gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Minos_Whirl_MissesAShipOutsideItsCircle()
        {
            Enemy minos = Minos();
            var arms = minos.GetComponent<MinosTentacles>();
            yield return null;
            _player.transform.position = new Vector3(0f, -11f, 0f);
            _player.Invulnerable = false;
            int health = _player.Current;
            IEnumerator whirl = arms.Perform(Whirl(0.4f, 1.5f));
            while (whirl.MoveNext())
            {
                _player.transform.position = new Vector3(0f, -11f, 0f);
                yield return whirl.Current;
            }
            Assert.AreEqual(health, _player.Current, "low on the screen is out of reach");
        }

        [UnityTest]
        public IEnumerator Minos_SporePod_SwellsAndBurstsIntoARing_UnlessShotFirst()
        {
            _player.transform.position = new Vector3(0f, -11f, 0f);
            Enemy pod = _spawner.Spawn(SporePrefab(), new Vector2(-3f, 4f));
            var burst = pod.GetComponent<SporeBurst>();
            int before = Shots(true).Length;
            yield return WaitUntil(() => burst.Swelling, burst.Config.fuse + 1f);
            Assert.IsTrue(burst.Swelling, "it swells when its fuse runs out");
            Assert.IsTrue(pod.transform.Find("Glow").gameObject.activeSelf, "and glows");
            Assert.Less(pod.transform.position.y, 4f, "it drifted down meanwhile");
            yield return WaitUntil(() => !pod.gameObject.activeInHierarchy, burst.Config.swellTime + 1f);
            Assert.IsFalse(pod.gameObject.activeInHierarchy, "it burst");
            Assert.AreEqual(burst.Config.ringBullets, Shots(true).Length - before, "into a ring of shots");

            // A second one, shot before its fuse runs out: no ring.
            Enemy second = _spawner.Spawn(SporePrefab(), new Vector2(3f, 4f));
            int now = Shots(true).Length;
            yield return null;
            second.TakeDamage(second.MaxHitPoints, second.transform.position);
            yield return new WaitForSeconds(burst.Config.fuse + burst.Config.swellTime + 0.3f);
            Assert.IsFalse(second.gameObject.activeInHierarchy, "broken");
            Assert.LessOrEqual(Shots(true).Length, now, "it never burst");
        }

        [UnityTest]
        public IEnumerator Minos_SporePod_BurstsEarly_WhenTheShipComesClose()
        {
            Enemy pod = _spawner.Spawn(SporePrefab(), new Vector2(0f, 0f));
            var burst = pod.GetComponent<SporeBurst>();
            _player.transform.position = new Vector3(0f, -11f, 0f);
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(burst.Swelling, "the ship is far");
            _player.transform.position = (Vector2)pod.transform.position + new Vector2(burst.Config.wakeRadius * 0.6f, 0f);
            yield return null;
            yield return null;
            Assert.IsTrue(burst.Swelling, "it wakes as soon as the ship is near");
        }
    }
}
