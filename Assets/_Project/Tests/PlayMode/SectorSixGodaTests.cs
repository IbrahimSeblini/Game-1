using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Al-Sahn Goda Goda: his grab, knocked-out limbs, free-flying drill, clap and rocket heads.</summary>
    public partial class SectorSixTests
    {
        /// <summary>He is spawned and held still above the ship, his own attack list stopped, so a test runs one move.</summary>
        Enemy Goda()
        {
            Enemy goda = Spawn("BossGoda", 0f, 4f);
            var brain = goda.GetComponent<BossBrain>();
            brain.StopAllCoroutines();
            brain.Steered = true;
            goda.transform.position = new Vector3(0f, 4f, 0f);
            return goda;
        }

        static BossConfig.Attack Move(BossAttackKind kind, int count, float warn) =>
            new() { kind = kind, count = count, volleys = 1, telegraph = warn };

        [UnityTest]
        public IEnumerator Goda_Grab_SqueezesForOneHealth_FlingsTheShipAway_ThenLetsGo()
        {
            Enemy goda = Goda();
            yield return null;
            _player.Invulnerable = false;
            _player.transform.position = new Vector3(0f, -5f, 0f);
            int health = _player.Current;
            bool held = false;
            float lowest = float.MaxValue, caughtAt = float.MinValue, widest = 0f;
            IEnumerator grab = goda.GetComponent<GodaGrab>().Perform(Move(BossAttackKind.Grab, 1, 0.6f));
            while (grab.MoveNext())
            {
                if (_movement.Held && !held) caughtAt = _player.transform.position.y;
                held |= _movement.Held;
                if (held) lowest = Mathf.Min(lowest, _player.transform.position.y);
                if (held) widest = Mathf.Max(widest, Mathf.Abs(_player.transform.position.x));
                yield return grab.Current;
            }
            Assert.IsTrue(held, "the hand caught the ship");
            Assert.AreEqual(health - 1, _player.Current, "one health (owner)");
            Assert.IsFalse(_movement.Held, "then lets it go");
            Assert.Less(lowest, caughtAt - 2f, "thrown towards the bottom");
            Assert.Greater(widest, 4f, "and a distance to the side (owner)");
            Assert.IsFalse(_player.CanBeHurt, "and it blinks, safe for a moment");
            yield return WaitUntil(() => goda.GetComponent<GodaArms>().Limbs.All(l => l.Ready), 3f);
            Assert.IsTrue(goda.GetComponent<GodaArms>().Limbs.All(l => l.Ready), "the hand is back");
        }

        [UnityTest]
        public IEnumerator Goda_GrabThatMisses_StopsAtTheEdge_AndTheHandComesBack()
        {
            Enemy goda = Goda();
            yield return null;
            // The blinking ship slips through, so the hand flies on to the bottom edge.
            _player.transform.position = new Vector3(0f, -10f, 0f);
            GodaLimb[] limbs = goda.GetComponent<GodaArms>().Limbs;
            float lowest = float.MaxValue;
            IEnumerator grab = goda.GetComponent<GodaGrab>().Perform(Move(BossAttackKind.Grab, 2, 0.5f));
            while (grab.MoveNext())
            {
                lowest = Mathf.Min(lowest, limbs.Min(l => l.Position.y));
                yield return grab.Current;
            }
            Assert.Less(lowest, -10f, "it reached far down");
            yield return WaitUntil(() => limbs.All(l => l.Ready), 3f);
            Assert.IsTrue(limbs.All(l => l.gameObject.activeSelf), "no hand was lost off screen");
            Assert.IsTrue(limbs.All(l => l.Ready), "all back by his body");
        }

        [UnityTest]
        public IEnumerator Goda_HandShotWhileOut_GoesLimp_AndRegrows()
        {
            Enemy goda = Goda();
            yield return null;
            GodaLimb hand = goda.GetComponent<GodaArms>().Limbs.First(l => l.HasArm);
            Assert.IsFalse(hand.GetComponent<Collider2D>().enabled, "it cannot be shot at rest");
            hand.Send();
            hand.MoveTo(hand.Position + Vector2.down * 4f);
            yield return null;
            Assert.IsTrue(hand.GetComponent<Collider2D>().enabled, "out, it can be shot");
            Destroy(hand.Enemy);
            Assert.AreEqual(GodaLimb.State.Limp, hand.Current);
            Assert.IsTrue(hand.gameObject.activeSelf, "knocked out, not destroyed");
            Assert.AreEqual(hand.Enemy.MaxHitPoints, hand.Enemy.HitPoints, 0.01f, "its health refills");
            yield return WaitUntil(() => hand.Current == GodaLimb.State.Regrowing, 3f);
            Assert.Less(hand.HandScale, 1f, "shrunken by his body");
            yield return WaitUntil(() => hand.Ready, 6f);
            Assert.IsTrue(hand.Ready, "it regrows");
            Assert.AreEqual(1f, hand.HandScale, 0.001f);
        }

        [UnityTest]
        public IEnumerator Goda_Drill_FliesFreeAtTheShip_AndCurvesBackToHim()
        {
            Enemy goda = Goda();
            yield return null;
            GodaLimb drill = goda.GetComponent<GodaArms>().Drill;
            Assert.IsFalse(drill.HasArm, "a projectile on no arm (owner)");
            _player.Invulnerable = false;
            _player.transform.position = new Vector3(-1f, -6f, 0f);
            int health = _player.Current;
            float farthest = 0f, lowest = float.MaxValue;
            // Run on him, and watched every frame (yielding it here would run its flight home in one step).
            var pierce = goda.GetComponent<GodaPierce>();
            bool done = false;
            pierce.StartCoroutine(Then(pierce.Perform(Move(BossAttackKind.Pierce, 1, 0.7f)), () => done = true));
            var path = new System.Collections.Generic.List<Vector2>();
            // The attack ends as the drill heads home; it is watched until it is back.
            for (float t = 0f; !(done && drill.Ready) && t < 10f; t += Time.deltaTime)
            {
                farthest = Mathf.Max(farthest, Vector2.Distance(drill.Position, goda.transform.position));
                lowest = Mathf.Min(lowest, drill.Position.y);
                if (drill.IsOut) path.Add(drill.Position);
                yield return null;
            }
            Assert.IsTrue(done);
            Assert.Less(lowest, -6f, "it flew past the ship");
            Assert.Greater(farthest, 10f, "far from him");
            Assert.Less(_player.Current, health, "it hurts on touch");
            Assert.IsTrue(drill.Ready, "back by his body");
            // Its way back bends away from the straight line home.
            int low = path.FindLastIndex(p => Mathf.Approximately(p.y, path.Min(q => q.y)));
            Vector2 from = path[low], to = path[path.Count - 1], line = (to - from).normalized;
            float bend = path.Skip(low).Max(p => Mathf.Abs(line.x * (p - from).y - line.y * (p - from).x));
            Assert.Greater(bend, 2f, "it curves back");
        }

        static IEnumerator Then(IEnumerator move, System.Action after)
        {
            yield return move;
            after();
        }

        [UnityTest]
        public IEnumerator Goda_Clap_BringsTwoHandsTogetherAtTheShip()
        {
            Enemy goda = Goda();
            yield return null;
            _player.transform.position = new Vector3(1f, -5f, 0f);
            var clap = goda.GetComponent<GodaClap>();
            int claps = 0;
            clap.Clapped += () => claps++;
            yield return clap.Perform(Move(BossAttackKind.Clap, 2, 0.8f));
            Assert.AreEqual(1, claps);
            Assert.IsTrue(goda.GetComponent<GodaArms>().Limbs.Any(l => l.IsOut), "the attack is over before the hands are home");
            Assert.Less(Mathf.Abs(clap.LastMeeting.y - -5f), 1.5f, "at the ship's height");
            yield return WaitUntil(() => goda.GetComponent<GodaArms>().Limbs.All(l => l.Ready), 3f);
            Assert.IsTrue(goda.GetComponent<GodaArms>().Limbs.All(l => l.Ready), "both hands back");
        }

        [UnityTest]
        public IEnumerator Goda_RocketHeads_FlyOff_AndTwoNewHeadsGrow()
        {
            Enemy goda = Goda();
            yield return null;
            var heads = goda.GetComponent<GodaHeads>();
            Assert.AreEqual(2, heads.HeadsOn);
            yield return heads.Perform(Move(BossAttackKind.HeadRockets, 2, 0.5f));
            Assert.AreEqual(0, heads.HeadsOn, "both heads left");
            Assert.AreEqual(2, Object.FindObjectsByType<RocketFuse>(FindObjectsSortMode.None)
                .Count(r => r.gameObject.activeInHierarchy), "as two rockets");
            GodaHeadsConfig config = heads.Config;
            yield return WaitUntil(() => heads.HeadsOn == 2, config.regrowDelay + config.regrowTime + 2f);
            Assert.AreEqual(2, heads.HeadsOn, "two new heads (owner)");
        }

        [UnityTest]
        public IEnumerator Goda_RestingLimbs_RideOnHisBobbingBody()
        {
            Enemy goda = Goda();
            yield return null;
            Transform body = goda.transform.Find("Giant/Visual");
            GodaLimb hand = goda.GetComponent<GodaArms>().Limbs.First(l => l.HasArm);
            yield return new WaitForEndOfFrame();
            Vector3 before = body.InverseTransformPoint(hand.Position);
            float moved = 0f;
            for (int i = 0; i < 40; i++)
            {
                // At the end of the frame, once both have moved.
                yield return new WaitForEndOfFrame();
                moved = Mathf.Max(moved, Vector3.Distance(body.InverseTransformPoint(hand.Position), before));
            }
            Assert.Less(moved, 0.01f, "it stays put on his body picture as that bobs (owner: attached)");
        }

        [UnityTest]
        public IEnumerator Goda_HisLimbsFallWithHim()
        {
            Enemy goda = Goda();
            yield return null;
            GodaLimb[] limbs = goda.GetComponent<GodaArms>().Limbs;
            Assert.AreEqual(4, limbs.Length);
            Destroy(goda);
            yield return WaitUntil(() => limbs.All(l => !l.gameObject.activeInHierarchy), 10f);
            Assert.IsTrue(limbs.All(l => !l.gameObject.activeInHierarchy));
        }
    }
}
