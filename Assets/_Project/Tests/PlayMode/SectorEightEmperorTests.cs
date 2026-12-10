using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// Emperor Zharuun's moves: the electro lance, the pendulum, the fin glaives, the electro grid, the exhaust embers,
    /// the stasis net and the porthole mines.
    /// </summary>
    public partial class SectorEightTests
    {
        const float EmperorHover = 8.2f;

        /// <summary>The Emperor at his place, his brain stopped, so a test runs one move at a time.</summary>
        Enemy Emperor()
        {
            Enemy emperor = Spawn("BossEmperor", 0f, EmperorHover);
            var brain = emperor.GetComponent<BossBrain>();
            brain.StopAllCoroutines();
            brain.Steered = true;
            emperor.transform.position = new Vector3(0f, EmperorHover, 0f);
            return emperor;
        }

        static BossConfig.Attack Move(BossAttackKind kind, float warn, float duration = 0f, int count = 1,
            int volleys = 1, float gap = 0f, float angle = 0f, float speed = 0f) => new()
        {
            kind = kind, telegraph = warn, duration = duration, count = count, volleys = volleys, volleyGap = gap,
            angle = angle, bulletSpeed = speed, muzzles = new[] { Vector2.zero }
        };

        /// <summary>Runs a move frame by frame, holding the ship on <paramref name="spot"/> until it is hit.</summary>
        IEnumerator RunHolding(IEnumerator move, Vector3 spot, System.Action eachFrame = null)
        {
            _player.transform.position = spot;
            _player.Invulnerable = false;
            int health = _player.Current;
            while (move.MoveNext())
            {
                eachFrame?.Invoke();
                if (_player.Current == health) _player.transform.position = spot;
                yield return move.Current;
            }
        }

        [UnityTest]
        public IEnumerator Emperor_Lance_MarksItsColumn_ThenBurnsTheShip_HisOwnShips_AndEveryShotInIt()
        {
            Enemy emperor = Emperor();
            var lance = emperor.GetComponent<EmperorLance>();
            yield return null;
            Enemy spark = Parked("EnemySpark", 0f, -2f);
            Silence(spark);
            Bullet shot = Object.Instantiate(emperor.GetComponent<BossBrain>().Config.bulletPrefab,
                new Vector3(0f, -4f, 0f), Quaternion.identity);
            shot.Launch(Vector2.zero, 1, b => b.gameObject.SetActive(false));
            int health = _player.Current;
            bool marked = false, hurtWhileMarked = false, fired = false;
            yield return RunHolding(lance.Perform(Move(BossAttackKind.Lance, 0.5f, 0.8f)), new Vector3(0f, -7f, 0f), () =>
            {
                if (lance.Column.Active)
                {
                    marked = true;
                    if (_player.Current < health) hurtWhileMarked = true;
                }
                fired |= lance.Column.Firing;
            });
            Assert.IsTrue(marked, "the column is marked first");
            Assert.IsFalse(hurtWhileMarked, "the mark does no harm");
            Assert.IsTrue(fired);
            Assert.AreEqual(health - 1, _player.Current, "the beam hit the ship under his nose");
            Assert.IsFalse(spark.gameObject.activeSelf, "it burns his own ships");
            Assert.GreaterOrEqual(emperor.GetComponent<FriendlyFire>().Burnt, 1);
            Assert.IsFalse(shot.gameObject.activeSelf, "and wipes out the shots in it");
            Assert.GreaterOrEqual(lance.ShotsWiped, 1);
            Assert.IsFalse(lance.Column.Firing, "and it is over");
            Assert.IsFalse(emperor.GetComponent<BossBrain>().Steered, "he is free to move again");
        }

        [UnityTest]
        public IEnumerator Emperor_Pendulum_SweepsTheShipBelowHim()
        {
            Enemy emperor = Emperor();
            var pendulum = emperor.GetComponent<EmperorPendulum>();
            yield return null;
            int health = _player.Current;
            float most = 0f;
            yield return RunHolding(pendulum.Perform(Move(BossAttackKind.Pendulum, 0.4f, 0.8f, volleys: 2, angle: 32f)),
                new Vector3(0f, -5f, 0f), () => most = Mathf.Max(most, Mathf.Abs(pendulum.Angle)));
            Assert.AreEqual(health - 1, _player.Current, "the bolt swept through the ship below him");
            Assert.AreEqual(32f, most, 0.5f, "he swings to his full angle");
            Assert.AreEqual(0f, pendulum.Angle, 0.01f, "and comes upright again");
            Assert.AreEqual(Quaternion.identity, emperor.transform.rotation);
        }

        [UnityTest]
        public IEnumerator Emperor_Pendulum_MissesTheShipLowUnderTheArc()
        {
            Enemy emperor = Emperor();
            var pendulum = emperor.GetComponent<EmperorPendulum>();
            yield return null;
            int health = _player.Current;
            yield return RunHolding(pendulum.Perform(Move(BossAttackKind.Pendulum, 0.4f, 0.8f, volleys: 2, angle: 32f)),
                new Vector3(0f, -11.5f, 0f));
            Assert.AreEqual(health, _player.Current, "low on the screen, under the arc, is safe");
        }

        [UnityTest]
        public IEnumerator Emperor_FinGlaives_GlowFirst_LoopThroughTheShip_AndComeBack()
        {
            Enemy emperor = Emperor();
            var fins = emperor.GetComponent<EmperorFins>();
            yield return null;
            Vector3[] rest = fins.Fins.Select(f => f.localPosition).ToArray();
            int health = _player.Current;
            bool glowed = false, flew = false;
            float widest = 0f;
            yield return RunHolding(fins.Perform(Move(BossAttackKind.FinGlaives, 0.4f)), new Vector3(0f, -6f, 0f), () =>
            {
                glowed |= fins.Fins[0].Find("Glow").gameObject.activeSelf;
                flew |= fins.Flying;
                if (fins.Flying) widest = Mathf.Max(widest, fins.Fins[1].position.x - fins.Fins[0].position.x);
            });
            Assert.IsTrue(glowed, "the fins glow first");
            Assert.IsTrue(flew);
            Assert.AreEqual(health - 1, _player.Current, "a fin flew through the ship");
            Assert.Greater(widest, 8f, "they loop out wide, one to each side");
            for (int i = 0; i < 2; i++)
            {
                Assert.AreEqual(rest[i], fins.Fins[i].localPosition, "back in its place on his hull");
                Assert.IsFalse(fins.Fins[i].GetComponent<Collider2D>().enabled, "harmless at rest");
            }
        }

        [UnityTest]
        public IEnumerator Emperor_Grid_ABarSweepsDownTheScreen_ItsGapIsSafe()
        {
            Enemy emperor = Emperor();
            var grid = emperor.GetComponent<EmperorGrid>();
            yield return null;
            int health = _player.Current;
            IEnumerator sweep = grid.Perform(Move(BossAttackKind.Grid, 0.4f, speed: 9f));
            Assert.IsTrue(sweep.MoveNext());
            float gap = grid.GapX(0);
            bool moved = false;
            yield return RunHolding(sweep, new Vector3(gap, -5f, 0f), () => moved |= grid.Moving(0));
            Assert.IsTrue(moved);
            Assert.AreEqual(health, _player.Current, "in the gap, the bar passes by");

            sweep = grid.Perform(Move(BossAttackKind.Grid, 0.4f, speed: 9f));
            Assert.IsTrue(sweep.MoveNext());
            gap = grid.GapX(0);
            float away = gap > 0f ? gap - 4f : gap + 4f;
            yield return RunHolding(sweep, new Vector3(away, -5f, 0f));
            Assert.AreEqual(health - 1, _player.Current, "away from the gap, it hits");
            Assert.AreEqual(0, grid.BarsMoving, "and it is gone");
        }

        [UnityTest]
        public IEnumerator Emperor_Embers_RainInARow_WithAGapNearTheShip()
        {
            Enemy emperor = Emperor();
            var embers = emperor.GetComponent<EmperorEmbers>();
            yield return null;
            _player.transform.position = new Vector3(1f, -8f, 0f);
            IEnumerator rain = embers.Perform(Move(BossAttackKind.Embers, 0.3f, count: 17, speed: 3f));
            Bullet[] row = null;
            while (true)
            {
                // The last step fires the row and ends the move: look before stopping.
                bool more = rain.MoveNext();
                if (embers.RowsFired == 1 && row == null)
                    row = Shots().Where(b => b.name.StartsWith("EmperorEmber")).ToArray();
                if (!more) break;
                yield return rain.Current;
            }
            Assert.IsNotNull(row);
            EmperorStormConfig storm = embers.Config;
            Assert.GreaterOrEqual(row.Length, 12, "a curtain across the screen");
            Assert.IsTrue(row.All(b => Mathf.Abs(b.transform.position.x - embers.GapX) >= storm.gapHalfWidth - 0.01f),
                "none in the gap");
            Assert.LessOrEqual(Mathf.Abs(embers.GapX - 1f), storm.emberGapDrift + 0.01f, "the first gap is near the ship");
            Assert.IsTrue(row.All(b => b.transform.position.y > 12f), "from the top of the screen");
        }

        [UnityTest]
        public IEnumerator Emperor_StasisNet_ShotsStopAndHang_ThenAllTurnOnTheShip()
        {
            Enemy emperor = Emperor();
            var net = emperor.GetComponent<EmperorStasis>();
            yield return null;
            Vector3 ship = new(3f, -9f, 0f);
            _player.transform.position = ship;
            IEnumerator cast = net.Perform(Move(BossAttackKind.StasisNet, 0.3f, count: 8, volleys: 2, gap: 0.2f));
            bool held = false;
            while (cast.MoveNext())
            {
                if (net.Holding && !held)
                {
                    held = true;
                    Assert.IsTrue(Shots().All(b => b.Velocity.sqrMagnitude < 0.01f), "the whole net hangs still");
                    Assert.AreEqual(16, net.ShotsInNet, "two rings of eight");
                }
                yield return cast.Current;
            }
            Assert.IsTrue(held);
            yield return null;
            Bullet[] turned = Shots();
            Assert.AreEqual(16, turned.Length);
            foreach (Bullet b in turned)
                Assert.Greater(Vector2.Dot(b.Velocity.normalized, ((Vector2)ship - (Vector2)b.transform.position).normalized),
                    0.99f, "every shot turns on the ship");
        }

        [UnityTest]
        public IEnumerator Emperor_Mines_SpreadIntoALine_LinkedByLightning_AndAShotMineOpensAGap()
        {
            Enemy emperor = Emperor();
            yield return null;
            Enemy minePrefab = emperor.GetComponent<BossBrain>().Config.phases.SelectMany(p => p.attacks)
                .First(a => a.summon != null && a.summon.name == "EnemyEmperorMine").summon;
            Vector2 porthole = emperor.transform.position;
            var mines = new System.Collections.Generic.List<Enemy>();
            for (int i = 0; i < 7; i++)
            {
                mines.Add(_spawner.Spawn(minePrefab, porthole));
                yield return new WaitForSeconds(0.15f);
            }
            MineDrift[] drifts = mines.Select(m => m.GetComponent<MineDrift>()).ToArray();
            yield return WaitUntil(() => drifts.All(d => d.Settled), 3f);
            Assert.AreEqual(1, drifts.Select(d => d.Line).Distinct().Count(), "one line");
            CollectionAssert.AreEquivalent(Enumerable.Range(0, 7), drifts.Select(d => d.Place), "seven places");
            float[] xs = drifts.OrderBy(d => d.Place).Select(d => d.transform.position.x).ToArray();
            Assert.Greater(xs.Last() - xs.First(), 11f, "spread across the screen");

            MineLinks[] links = mines.Select(m => m.GetComponent<MineLinks>()).ToArray();
            yield return new WaitForSeconds(drifts[0].Config.warnTime + 0.2f);
            Assert.AreEqual(6, links.Count(l => l.Burning), "lightning burns between each pair");

            // Shoot the middle mine: the links either side of it go out, and the gap stays open.
            Enemy middle = mines[System.Array.FindIndex(drifts, d => d.Place == 3)];
            middle.TakeDamage(9999f, middle.transform.position);
            yield return null;
            yield return null;
            MineLinks left = links.First(l => l.Drift.Place == 2);
            Assert.IsNull(left.Partner, "no link across the gap");
            Assert.AreEqual(4, links.Count(l => l.isActiveAndEnabled && l.Burning));
        }
    }
}
