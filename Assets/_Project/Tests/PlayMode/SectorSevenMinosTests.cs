using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>Admiral Minos: his lashing tentacles, the lightning before his eye beam, his hatch and his mouth's pull.</summary>
    public partial class SectorSevenTests
    {
        const float MinosHover = 6.2f;

        /// <summary>He is spawned where he hovers, his own attack list stopped, so a test runs one move.</summary>
        Enemy Minos()
        {
            Enemy minos = Spawn("BossMinos", 0f, MinosHover);
            var brain = minos.GetComponent<BossBrain>();
            brain.StopAllCoroutines();
            brain.Steered = true;
            minos.transform.position = new Vector3(0f, MinosHover, 0f);
            return minos;
        }

        static BossConfig.Attack Lash(int count, bool both, float warn) => new()
        {
            kind = BossAttackKind.Lash, count = count, volleys = both ? 2 : 1, volleyGap = 0.5f, telegraph = warn,
            duration = 1.2f
        };

        [UnityTest]
        public IEnumerator Minos_Lash_BlinksAndMarksItsPath_ThenSweepsTheShipsSide_AndComesBack()
        {
            Enemy minos = Minos();
            var arms = minos.GetComponent<MinosTentacles>();
            yield return null;
            Vector3 spot = new(-5f, -6f, 0f);
            _player.transform.position = spot;
            _player.Invulnerable = false;
            int health = _player.Current;
            bool warned = false, outBeforeHurt = false, warnedOnly = true, pictureHidden = false;
            int lashing = -1;
            IEnumerator lash = arms.Perform(Lash(1, false, 0.8f));
            while (lash.MoveNext())
            {
                for (int i = 0; i < arms.Count; i++)
                {
                    if (arms.IsWarning(i)) { warned = true; lashing = i; }
                    if (arms.IsOut(i))
                    {
                        lashing = i;
                        pictureHidden |= !minos.transform.Find($"Giant/Visual/Tentacle{i + 1}/Picture")
                            .GetComponent<SpriteRenderer>().enabled;
                    }
                }
                bool anyOut = Enumerable.Range(0, arms.Count).Any(arms.IsOut);
                if (_player.Current == health && anyOut) outBeforeHurt = true;
                if (_player.Current < health && !outBeforeHurt) warnedOnly = false;
                if (_player.Current == health) _player.transform.position = spot;
                yield return lash.Current;
            }
            Assert.IsTrue(warned, "the tentacle blinks and its path is marked first");
            Assert.IsTrue(warnedOnly, "the warning itself does no harm");
            Assert.AreEqual(health - 1, _player.Current, "the sweep caught the ship on its side");
            Assert.Less(arms.Side(lashing), 0f, "the tentacle on the ship's side lashed");
            Assert.IsTrue(pictureHidden, "his picture of it is hidden while it is long");
            Assert.IsTrue(Enumerable.Range(0, arms.Count).All(i => !arms.IsOut(i) && !arms.IsWarning(i)), "all back");
            Assert.IsTrue(minos.transform.Find($"Giant/Visual/Tentacle{lashing + 1}/Picture").GetComponent<SpriteRenderer>()
                .enabled, "and back on his shell");
            Assert.IsFalse(arms.Lash(lashing).Find("Body").gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Minos_Lash_MissesAShipThatCrossesToHisOtherSide()
        {
            Enemy minos = Minos();
            var arms = minos.GetComponent<MinosTentacles>();
            yield return null;
            // The ship is on his left when he picks; it then crosses under him to the right.
            _player.transform.position = new Vector3(-5f, -6f, 0f);
            IEnumerator lash = arms.Perform(Lash(1, false, 0.8f));
            lash.MoveNext();
            _player.Invulnerable = false;
            int health = _player.Current;
            bool lashed = false;
            while (lash.MoveNext())
            {
                _player.transform.position = new Vector3(3f, -10f, 0f);
                lashed |= Enumerable.Range(0, arms.Count).Any(i => arms.IsOut(i) && arms.Side(i) < 0f);
                yield return lash.Current;
            }
            Assert.IsTrue(lashed, "the left tentacle lashed");
            Assert.AreEqual(health, _player.Current, "the far side is the way out");
        }

        [UnityTest]
        public IEnumerator Minos_LashOnBothSides_LeavesTheGapUnderHim()
        {
            Enemy minos = Minos();
            var arms = minos.GetComponent<MinosTentacles>();
            yield return null;
            _player.transform.position = new Vector3(0f, -6f, 0f);
            _player.Invulnerable = false;
            int health = _player.Current;
            int mostOut = 0;
            IEnumerator lash = arms.Perform(Lash(1, true, 0.8f));
            while (lash.MoveNext())
            {
                _player.transform.position = new Vector3(0f, -6f, 0f);
                mostOut = Mathf.Max(mostOut, Enumerable.Range(0, arms.Count).Count(arms.IsOut));
                yield return lash.Current;
            }
            Assert.AreEqual(2, mostOut, "one tentacle from each side at once");
            Assert.AreEqual(health, _player.Current, "the ship is safe right under him");
        }

        [UnityTest]
        public IEnumerator Minos_LightningCracklesBetweenHisHorns_WhileHisEyeBeamCharges()
        {
            Enemy minos = Minos();
            var beam = minos.GetComponent<ColumnWarning>();
            GameObject lightning = minos.transform.Find("Giant/Visual/Lightning").gameObject;
            GameObject eye = minos.transform.Find("EyeGlow").gameObject;
            yield return null;
            Assert.IsFalse(lightning.activeSelf);
            beam.Show(true);
            yield return null;
            Assert.IsTrue(lightning.activeSelf, "lightning while the beam is marked");
            Assert.IsTrue(eye.activeSelf, "and his eye glows");
            beam.Show(false);
            beam.Fire(true);
            yield return null;
            Assert.IsTrue(lightning.activeSelf, "and while it fires");
            Assert.IsFalse(eye.activeSelf);
            // The beam comes from his eye, straight down.
            Transform ray = minos.transform.Find("Beam");
            Assert.AreEqual(0f, ray.position.x - minos.transform.position.x, 0.01f);
            Assert.Less(ray.position.y, minos.transform.position.y - 2.5f);
            beam.Fire(false);
            yield return null;
            Assert.IsFalse(lightning.activeSelf);
        }

        [UnityTest]
        public IEnumerator Minos_MouthPullsTheShipUp()
        {
            Enemy minos = Minos();
            yield return null;
            _player.transform.position = new Vector3(0f, -9f, 0f);
            yield return minos.GetComponent<BossTractor>().Pull(_player.transform, 0.3f, 1.2f);
            Assert.Greater(_player.transform.position.y, -9f + 2f, "dragged up towards his mouth");
        }

        [UnityTest]
        public IEnumerator Minos_HatchOpensAtTwoThirds_AndLaunchesHornlets()
        {
            Enemy minos = Spawn("BossMinos", 0f, MinosHover);
            var brain = minos.GetComponent<BossBrain>();
            _player.transform.position = new Vector3(0f, -11f, 0f);
            yield return WaitUntil(() => brain.Engaged, 8f);
            Assert.IsTrue(brain.Engaged);
            minos.TakeDamage(minos.MaxHitPoints * 0.4f, minos.transform.position);
            yield return WaitUntil(() => _spawner.Alive.Any(e => e.name.StartsWith("EnemyHornlet")), 16f);
            Assert.AreEqual(1, brain.Phase, "the hatch phase");
            Assert.IsTrue(_spawner.Alive.Any(e => e.name.StartsWith("EnemyHornlet")), "Hornlets come out of his hatch");
        }
    }
}
