using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The levels of sectors 1 to 5, their difficulty, each sector's new enemies and the boss data.</summary>
    public class SectorDataTests
    {
        static LevelCatalog Catalog() => AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/_Project/Data/Levels.asset");

        /// <summary>Enemy hit points per minute of level, after the difficulty multiplier.</summary>
        static float HitPointsPerMinute(LevelDefinition level) =>
            level.waves.Sum(w => w.count * w.enemy.Config.hitPoints * level.difficulty.health) / (level.Duration / 60f);

        static float EnemiesPerMinute(LevelDefinition level) => level.waves.Sum(w => w.count) / (level.Duration / 60f);

        const int SectorOneLevels = 5;

        [Test]
        public void Catalog_HasEveryLevelBuiltSoFar_EachSectorEndingWithItsBoss()
        {
            LevelCatalog catalog = Catalog();
            // Seven sectors of five, and Sector 8 as far as it is built.
            Assert.AreEqual(39, catalog.Count);
            Assert.IsTrue(catalog.levels.All(l => l != null));
            string[] bosses = { "CAPTAIN GRAX", "SKARVO", "RUVANE", "QUEEN MIRETH", "ADMIRAL BLAKI", "AL-SAHN GODA GODA",
                "ADMIRAL MINOS" };
            for (int sector = 0; sector < bosses.Length; sector++)
            {
                Enemy last = catalog.levels[sector * 5 + 4].waves.OrderBy(w => w.time).Last().enemy;
                Assert.IsTrue(last.TryGetComponent(out BossBrain boss), $"sector {sector + 1} ends with a boss");
                Assert.AreEqual(bosses[sector], boss.Config.pilotName);
                Assert.AreEqual(bosses[sector], catalog.bossTests[sector].waves.Last().enemy.GetComponent<BossBrain>()
                    .Config.pilotName, "one boss test per boss, in order");
            }
            Assert.AreEqual(7, catalog.levels.Sum(l => l.waves.Count(w => w.enemy.GetComponent<BossBrain>() != null)),
                "one boss per sector");
        }

        [Test]
        public void Skarvo_HasTwoHeads_AndEachHeadDownStartsAPhase()
        {
            BossConfig boss = Catalog().levels[9].waves.Last().enemy.GetComponent<BossBrain>().Config;
            Assert.AreEqual(2, boss.parts.Length);
            Assert.IsTrue(boss.parts.All(p => p.enemy.GetComponent<BossPart>() != null));
            Assert.AreEqual(-boss.parts[0].offset.x, boss.parts[1].offset.x, 0.01f, "one head on each side");
            Assert.AreEqual(3, boss.phases.Length);
            Assert.AreEqual(0, boss.PhaseFor(0.9f, 2));
            Assert.AreEqual(1, boss.PhaseFor(0.6f, 1));
            Assert.AreEqual(2, boss.PhaseFor(0.4f, 0));
            // Every head attack belongs to a head that exists; each head has a beam of its own.
            foreach (BossConfig.Phase phase in boss.phases)
                Assert.IsTrue(phase.attacks.All(a => a.part <= boss.parts.Length));
            for (int head = 1; head <= 2; head++)
                Assert.IsTrue(boss.phases[0].attacks.Any(a => a.part == head && a.kind == BossAttackKind.Beam));
            // Once both heads are gone, nothing needs them.
            Assert.IsTrue(boss.phases[2].attacks.All(a => a.part == 0));
            // Laser pressure (owner): both horns fire at once, and the open furnace has a beam of its own.
            BossConfig.Attack[] first = boss.phases[0].attacks;
            Assert.IsTrue(Enumerable.Range(0, first.Length - 1).Any(i => first[i].kind == BossAttackKind.Beam &&
                first[i].overlap && first[i + 1].kind == BossAttackKind.Beam && first[i + 1].part != first[i].part),
                "a twin beam");
            Assert.IsTrue(boss.phases[2].attacks.Any(a => a.kind == BossAttackKind.Beam), "the furnace beam");
        }

        [Test]
        public void Ruvane_HasTwoScytheArms_ThatSweep_AndAMirrorOverTheCore()
        {
            Enemy ruvane = Catalog().levels[14].waves.OrderBy(w => w.time).Last().enemy;
            BossConfig boss = ruvane.GetComponent<BossBrain>().Config;
            Assert.AreEqual(2, boss.parts.Length);
            Assert.AreEqual(-boss.parts[0].offset.x, boss.parts[1].offset.x, 0.01f, "one arm on each side");
            Assert.IsNotNull(boss.partReward, "each arm drops power");
            Assert.AreEqual(3, boss.phases.Length);
            Assert.AreEqual(1, boss.PhaseFor(0.6f, 1));
            Assert.AreEqual(2, boss.PhaseFor(0.4f, 0));
            Assert.IsNotNull(ruvane.GetComponent<BossMirror>(), "the mirror over the core");
            Assert.AreEqual(1.2f, boss.attackRate, 0.001f, "owner: attacks 20 % faster");

            // Both arms: each sweeps outward (left arm to the left), and once both together (the scissor).
            BossConfig.Attack[] first = boss.phases[0].attacks;
            foreach (int arm in new[] { 1, 2 })
                Assert.IsTrue(first.Any(a => a.part == arm && a.kind == BossAttackKind.Beam &&
                    (arm == 1 ? a.sweepTo < a.sweepFrom : a.sweepTo > a.sweepFrom)), $"arm {arm} sweeps outward");
            Assert.IsTrue(Enumerable.Range(0, first.Length - 1).Any(i => first[i].kind == BossAttackKind.Beam &&
                first[i].overlap && first[i + 1].kind == BossAttackKind.Beam && first[i + 1].part != first[i].part),
                "the scissor");
            // One arm left: it also sweeps inward.
            Assert.IsTrue(boss.phases[1].attacks.Any(a => a.kind == BossAttackKind.Beam && a.part == 1 &&
                a.sweepTo > a.sweepFrom));
            // Both gone: nothing needs them.
            Assert.IsTrue(boss.phases[2].attacks.All(a => a.part == 0));
        }

        [Test]
        public void Mireth_DropsOnTheShip_HidesAmongCopies_AndWebs_AndOutlastsRuvane()
        {
            LevelDefinition[] levels = Catalog().levels;
            Enemy mireth = levels[19].waves.OrderBy(w => w.time).Last().enemy;
            BossConfig boss = mireth.GetComponent<BossBrain>().Config;
            Assert.AreEqual("QUEEN MIRETH", boss.pilotName);
            Assert.AreEqual(0, boss.parts.Length, "no parts: the tricks are her own");
            Assert.IsNotNull(boss.phaseReward, "no parts to break, so each new phase drops power instead");
            Assert.AreEqual(3, boss.phases.Length);
            Assert.AreEqual(0, boss.PhaseFor(0.9f));
            Assert.AreEqual(1, boss.PhaseFor(0.6f));
            Assert.AreEqual(2, boss.PhaseFor(0.3f));

            // New gameplay (owner: not like the bosses before): she drops into the ship's space, down a marked column.
            Assert.IsNotNull(mireth.GetComponent<BossDescent>());
            Assert.IsNotNull(mireth.GetComponent<ColumnWarning>(), "the column she drops down is marked first");
            Assert.IsTrue(boss.phases.All(p => p.attacks.Any(a => a.kind == BossAttackKind.Descend)), "a drop in every phase");
            Assert.IsTrue(boss.phases.SelectMany(p => p.attacks).Where(a => a.kind == BossAttackKind.Descend)
                .All(a => a.height <= 1f && a.telegraph >= 0.8f), "low, and warned");
            Assert.IsTrue(boss.phases.SelectMany(p => p.attacks).Where(a => a.kind == BossAttackKind.Descend)
                .All(a => a.volleys > 0 && a.count > 0), "it fires while it hangs low");

            // She hides among two copies once wounded: no hitbox, no shadow, and they fire with her.
            var decoys = mireth.GetComponent<BossDecoys>();
            Assert.IsNotNull(decoys);
            Assert.AreEqual(2, decoys.Copies.Length);
            Assert.AreEqual(decoys.Copies.Length + 1, decoys.Config.spots.Length, "a spot for her and each copy");
            Assert.IsTrue(decoys.Copies.All(c => c.GetComponentInChildren<Collider2D>(true) == null), "shots pass through");
            Assert.IsTrue(decoys.Copies.All(c => c.GetComponentInChildren<DropShadow>(true) == null &&
                c.Find("Giant/Shadow") == null), "only the real one has a shadow");
            Assert.LessOrEqual(decoys.Config.copyAlpha, 0.6f, "and the copies are clearly see-through: the real one is solid");
            Assert.IsFalse(boss.phases[0].attacks.Any(a => a.kind == BossAttackKind.Shuffle), "not before she is hurt");
            Assert.AreEqual(BossAttackKind.Shuffle, boss.phases[1].attacks[0].kind, "the mist comes with phase 2");
            Assert.IsTrue(boss.phases.Skip(1).All(p => p.attacks.Any(a => a.echo)), "the copies fire too");

            // Webs that slow the ship, fanned out from her.
            var webs = mireth.GetComponent<BossWebs>();
            Assert.IsNotNull(webs);
            Assert.IsNotNull(webs.Config.web.strandPrefab);
            Assert.Less(webs.Config.web.slowFactor, 1f);
            Assert.IsTrue(boss.phases.All(p => p.attacks.Any(a => a.kind == BossAttackKind.Web)));

            // A bit harder than Ruvane (owner): more health in all, attacks coming faster.
            LevelDefinition ruvaneLevel = levels[14], mirethLevel = levels[19];
            Enemy ruvane = ruvaneLevel.waves.OrderBy(w => w.time).Last().enemy;
            BossConfig ruvaneBoss = ruvane.GetComponent<BossBrain>().Config;
            float ruvaneHealth = (ruvane.Config.hitPoints + ruvaneBoss.parts.Sum(p => p.enemy.Config.hitPoints)) *
                                 ruvaneLevel.difficulty.health;
            float mirethHealth = mireth.Config.hitPoints * mirethLevel.difficulty.health;
            Assert.Greater(mirethHealth, ruvaneHealth);
            Assert.Greater(boss.attackRate * mirethLevel.difficulty.fireRate,
                ruvaneBoss.attackRate * ruvaneLevel.difficulty.fireRate);
        }

        [Test]
        public void EveryLevel_IsHarderThanTheOneBefore()
        {
            LevelDefinition[] levels = Catalog().levels;
            for (int i = 1; i < levels.Length; i++)
            {
                LevelDefinition.Difficulty a = levels[i - 1].difficulty, b = levels[i].difficulty;
                string name = levels[i].title;
                Assert.GreaterOrEqual(b.health, a.health, name);
                Assert.GreaterOrEqual(b.bulletSpeed, a.bulletSpeed, name);
                Assert.GreaterOrEqual(b.fireRate, a.fireRate, name);
                Assert.IsTrue(b.health > a.health || b.bulletSpeed > a.bulletSpeed || b.fireRate > a.fireRate,
                    $"{name}: some enemy stat is higher");
                // Each sector brings its own enemies (and Sector 1 ends in a short boss level), so how much comes per
                // minute is compared inside a sector.
                if (i % SectorOneLevels == 0) continue;
                Assert.Greater(HitPointsPerMinute(levels[i]), HitPointsPerMinute(levels[i - 1]),
                    $"{name}: more enemy health to break through per minute");
                // Sector 2 sends fewer, tougher machines that make more in play (mines, drones, rock pieces), so
                // counting the waves says nothing there.
                if (i >= SectorOneLevels) continue;
                Assert.GreaterOrEqual(EnemiesPerMinute(levels[i]), EnemiesPerMinute(levels[i - 1]),
                    $"{name}: at least as many enemies per minute");
            }
        }

        [Test]
        public void EveryLevel_IsComplete()
        {
            foreach (LevelDefinition level in Catalog().levels)
            {
                Assert.IsNotEmpty(level.title);
                Assert.IsNotEmpty(level.subtitle, level.title);
                Assert.IsTrue(level.waves.All(w => w.enemy != null && w.count > 0), level.title);
                Assert.IsTrue(level.layers.All(l => l.sprite != null), $"{level.title}: scenery art");
                Assert.IsTrue(level.clouds.All(c => c.sprites.All(s => s != null)), $"{level.title}: drifting art");
                // Power is lost each level, so every level must offer enough items to rebuild it.
                Assert.GreaterOrEqual(level.waves.Count(w => w.reward != null && w.reward.Kind == PickupKind.Power), 6,
                    level.title);
            }
        }

        [Test]
        public void BossPhases_StartAtFullHealth_AndFollowFallingHealth()
        {
            BossConfig boss = Catalog().levels[4].waves.Last().enemy.GetComponent<BossBrain>().Config;
            Assert.AreEqual(1f, boss.phases[0].fromHealth);
            for (int i = 1; i < boss.phases.Length; i++)
            {
                Assert.Less(boss.phases[i].fromHealth, boss.phases[i - 1].fromHealth);
                Assert.Greater(boss.phases[i].moveScale, boss.phases[i - 1].moveScale, "each phase is faster");
                Assert.IsNotEmpty(boss.phases[i].attacks);
            }
            Assert.AreEqual(0, boss.PhaseFor(1f));
            Assert.AreEqual(0, boss.PhaseFor(0.7f));
            Assert.AreEqual(1, boss.PhaseFor(0.66f));
            Assert.AreEqual(2, boss.PhaseFor(0.1f));
        }

        [Test]
        public void SectorTwo_BringsAtLeastSixNewEnemies_AndBreakableRocks_OneIdeaAtATime()
        {
            LevelDefinition[] levels = Catalog().levels;
            var old = levels.Take(SectorOneLevels).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var added = levels.Skip(SectorOneLevels).Take(5).SelectMany(l => l.waves).Select(w => w.enemy).Distinct()
                .ToList();
            Assert.IsFalse(added.Any(old.Contains), "Sector 2 has its own enemies");
            // Owner: at least six new enemies, besides the rocks.
            Assert.GreaterOrEqual(added.Count(e => e.GetComponent<RockDrift>() == null), 6);
            Assert.IsTrue(added.Any(e => e.GetComponent<RockDrift>() != null && e.GetComponent<SplitOnDeath>() != null));
            Assert.IsTrue(added.Any(e => e.GetComponent<ShieldAura>() != null), "shield carrier");
            Assert.IsTrue(added.Any(e => e.GetComponent<MineLayer>() != null), "mine layer");

            var seen = new System.Collections.Generic.HashSet<Enemy>();
            foreach (LevelDefinition level in levels.Skip(SectorOneLevels))
            {
                int before = seen.Count;
                seen.UnionWith(level.waves.Select(w => w.enemy));
                Assert.Greater(seen.Count, before, $"{level.title} adds something new");
            }
        }

        [Test]
        public void SectorThree_BringsItsOwnEnemies_ShatterCrystalsAndMirrors()
        {
            LevelDefinition[] levels = Catalog().levels;
            var old = levels.Take(10).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var added = levels.Skip(10).Take(5).SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            Assert.IsFalse(added.Any(old.Contains), "Sector 3 has its own enemies");
            Assert.IsTrue(added.Any(e => e.GetComponent<ShardBurst>() != null && e.GetComponent<SplitOnDeath>() != null),
                "shatter crystals that break into smaller ones");
            Assert.IsTrue(added.Any(e => e.GetComponent<MirrorShield>() != null), "mirror shield (owner idea)");
            Assert.IsTrue(added.Any(e => e.GetComponent<NeedleAttack>() != null), "needle sniper");
            // The GDD's other four, and the owner's two more.
            Assert.IsTrue(added.Any(e => e.GetComponent<DashMovement>() != null), "Bladewing");
            Assert.IsTrue(added.Any(e => e.GetComponentInChildren<Spin>() != null), "Spinner");
            Assert.IsTrue(added.Any(e => e.GetComponent<PylonPair>() != null), "mirror pylons");
            Assert.IsTrue(added.Any(e => e.GetComponent<GeodeAttack>() != null), "Geode");
            Assert.IsTrue(added.Any(e => e.GetComponent<PhantomBlink>() != null), "Phantom");
            Assert.IsTrue(added.Any(e => e.GetComponent<MortarAttack>() != null), "Mortar");
            // Snakes (owner): trains of about fifteen, in every level of the sector.
            foreach (LevelDefinition level in levels.Skip(10).Take(5))
                Assert.GreaterOrEqual(level.waves.Count(w => w.enemy.GetComponent<SnakeMovement>() != null &&
                    w.count >= 14), 5, level.title);
        }

        [Test]
        public void SectorFour_BringsItsOwnEnemies_RevenantsWebsAndDecoys()
        {
            LevelDefinition[] levels = Catalog().levels;
            var old = levels.Take(15).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            LevelDefinition[] sector = levels.Skip(15).Take(5).ToArray();
            var added = sector.SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            Assert.IsFalse(added.Any(old.Contains), "Sector 4 has its own enemies");

            // Revenants (owner idea): the hound rises once as a ghost that fades in, and the ghost never rises again.
            Enemy hound = added.Single(e => e.name == "EnemyHound");
            Enemy ghost = hound.GetComponent<SplitOnDeath>().Config.piece;
            Assert.AreEqual(1, hound.GetComponent<SplitOnDeath>().Config.count);
            Assert.IsNotNull(ghost.GetComponent<Materialise>(), "the ghost fades in");
            Assert.IsNotNull(ghost.GetComponent<DiverMovement>(), "and lunges");
            Assert.IsNull(ghost.GetComponent<SplitOnDeath>(), "once only");

            // Webs that slow you (owner idea).
            Enemy weaver = added.Single(e => e.GetComponent<WebSpinner>() != null);
            Assert.IsNotNull(weaver.GetComponent<CrossMovement>());
            WebConfig web = weaver.GetComponent<WebSpinner>().Config;
            Assert.IsNotNull(web.strandPrefab);
            Assert.Less(web.slowFactor, 1f);

            // Decoys (owner idea): two copies that cannot be hit and have no shadow.
            var mirage = added.Single(e => e.GetComponent<MirageCopies>() != null).GetComponent<MirageCopies>();
            Assert.AreEqual(2, mirage.Copies.Length);
            Assert.IsTrue(mirage.Copies.All(c => c.GetComponentInChildren<Collider2D>(true) == null), "shots pass through");
            Assert.IsNull(mirage.transform.Find("Copy0/Shadow"));

            // Two disk throwers (owner, after the first playtest): a small disk that bursts into four pieces flying
            // off their own ways; the Slinger throws at the ship, the Harrower bombs straight down along its path.
            var throwers = added.Where(e => e.GetComponent<DiskThrower>() != null).ToList();
            Assert.AreEqual(2, throwers.Count);
            Assert.That(throwers.Select(e => e.GetComponent<DiskThrower>().Config.aim),
                Is.EquivalentTo(new[] { DiskAim.AtShip, DiskAim.DownToShip }));
            foreach (Enemy thrower in throwers)
            {
                DiskConfig disk = thrower.GetComponent<DiskThrower>().Config;
                Assert.AreEqual(4, disk.pieces, thrower.name);
                Assert.IsNotNull(disk.diskPrefab.GetComponent<DiskSplit>(), thrower.name);
                Assert.IsTrue(disk.diskPrefab.Hostile, thrower.name);
                Assert.Less(disk.diskPrefab.transform.localScale.x, 1f, $"{thrower.name}: a small disk");
                Assert.IsTrue(disk.piecePrefab.Hostile, thrower.name);
            }

            // Levels 18-19: the Banshee's rings have a gap, the Derelict sleeps, the Gravecaller raises ghosts, the Widowling
            // hangs on a thread, the Hexer's orb follows the ship and bursts, the Ossuary launches Wisps.
            Enemy banshee = added.Single(e => e.GetComponent<RingWail>() != null);
            Assert.Greater(banshee.GetComponent<RingWail>().Config.gapDegrees, 20f, "a gap the ship fits through");
            Assert.GreaterOrEqual(banshee.GetComponent<RingWail>().Config.rings, 2);
            Enemy derelict = added.Single(e => e.GetComponent<WreckWake>() != null);
            Assert.IsNotNull(derelict.transform.Find("Dim"), "dark while it sleeps");
            Enemy gravecaller = added.Single(e => e.GetComponent<Necromancy>() != null);
            Enemy wraith = gravecaller.GetComponent<Necromancy>().Config.ghost;
            Assert.IsNotNull(wraith.GetComponent<Materialise>(), "the risen fade in");
            Assert.IsNull(wraith.GetComponent<SplitOnDeath>(), "and rise no more");
            Enemy widowling = added.Single(e => e.GetComponent<ThreadDrop>() != null);
            Assert.IsNotNull(widowling.GetComponent<EnemyShooter>());
            Enemy hexer = added.Single(e => e.GetComponent<MineLayer>() != null && e.name == "EnemyHexer");
            Enemy orb = hexer.GetComponent<MineLayer>().Config.mine;
            Assert.IsNotNull(orb.GetComponent<HomingMovement>(), "the orb follows the ship");
            Assert.IsNotNull(orb.GetComponent<MineFuse>(), "and bursts");
            Enemy ossuary = added.Single(e => e.GetComponent<Launcher>() != null);
            Assert.AreEqual("EnemyWisp", ossuary.GetComponent<Launcher>().Config.launched.name);
            Assert.AreEqual(wraith, ossuary.GetComponent<SplitOnDeath>().Config.piece, "its pieces rise as revenants");

            // Bone snakes in every level of the sector (owner: more of them), some two at once. Level 20 has two and a
            // half minutes before the boss instead of five, so fewer.
            foreach (LevelDefinition level in sector)
            {
                LevelDefinition.Wave[] snakes = level.waves.Where(w => w.enemy.GetComponent<SnakeMovement>() != null &&
                    w.count >= 14 && w.enemy.name.StartsWith("EnemyBone")).ToArray();
                bool boss = level.waves.Any(w => w.enemy.GetComponent<BossBrain>() != null);
                Assert.GreaterOrEqual(snakes.Length, boss ? 6 : 12, level.title);
                Assert.GreaterOrEqual(snakes.Select(w => w.enemy).Distinct().Count(), 5, $"{level.title}: every path");
            }

            var seen = new System.Collections.Generic.HashSet<Enemy>();
            foreach (LevelDefinition level in sector)
            {
                int before = seen.Count;
                seen.UnionWith(level.waves.Select(w => w.enemy));
                Assert.Greater(seen.Count, before, $"{level.title} adds something new");
            }
        }

        [Test]
        public void SectorFive_IsASaucerFleet_WithFightersLasersTractorsAndTheThroneWorld()
        {
            LevelDefinition[] levels = Catalog().levels;
            var old = levels.Take(20).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            LevelDefinition[] sector = levels.Skip(20).Take(5).ToArray();
            var added = sector.SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            Assert.IsFalse(added.Any(old.Contains), "Sector 5 has its own enemies");

            // Fighters that swoop and shoot (owner), on three attack runs.
            var raptors = added.Where(e => e.name.StartsWith("EnemyRaptor")).ToList();
            Assert.AreEqual(3, raptors.Count);
            Assert.IsTrue(raptors.All(e => e.GetComponent<SnakeMovement>() != null &&
                                           e.GetComponent<EnemyShooter>() != null));
            Assert.IsNotNull(added.Single(e => e.name == "EnemyBeamer").GetComponent<BeamAttack>());
            var tractor = added.Single(e => e.name == "EnemyTractor").GetComponent<TractorBeam>();
            Assert.Greater(tractor.Config.warnTime, 0.5f, "warned before it pulls");

            // Saucer convoys in both levels, on every path.
            foreach (LevelDefinition level in sector)
            {
                LevelDefinition.Wave[] convoys = level.waves.Where(w => w.enemy.name.StartsWith("EnemySaucer") &&
                    w.count >= 14).ToArray();
                // The boss level has half the time before the boss, so fewer.
                bool boss = level.waves.Any(w => w.enemy.GetComponent<BossBrain>() != null);
                Assert.GreaterOrEqual(convoys.Length, boss ? 6 : 10, level.title);
                Assert.AreEqual(4, convoys.Select(w => w.enemy).Distinct().Count(), $"{level.title}: every path");
            }

            // Ten kinds of saucer in all (owner), each level bringing new ones.
            Assert.IsNotNull(added.Single(e => e.name == "EnemyBlinker").GetComponent<PhantomBlink>());
            Assert.IsNotNull(added.Single(e => e.name == "EnemyProbe").GetComponent<DiverMovement>());
            Assert.IsNotNull(added.Single(e => e.name == "EnemyBulwark").GetComponent<ShieldAura>());
            var brood = added.Single(e => e.name == "EnemyHatcher").GetComponent<SplitOnDeath>().Config;
            Assert.AreEqual("EnemyDisklet", brood.piece.name);
            Assert.AreEqual(3, brood.count);
            var orbit = added.Single(e => e.name == "EnemyOrbiter").GetComponent<OrbitGuard>().Config;
            Assert.IsNotNull(orbit.drone.GetComponent<OrbitDrone>());
            var gate = added.Single(e => e.name == "EnemyGate").GetComponent<GateFence>().Config;
            Assert.Greater(gate.warmUp, 0.5f, "the fence is shown before it burns");
            Assert.IsNull(gate.partner.GetComponent<GateFence>(), "one fence per pair");
            var seen = new System.Collections.Generic.HashSet<Enemy>();
            foreach (LevelDefinition level in sector)
            {
                int before = seen.Count;
                seen.UnionWith(level.waves.Select(w => w.enemy));
                Assert.Greater(seen.Count, before, $"{level.title} adds something new");
            }

            // Gates are placed from their left saucer: the right one must be on screen too.
            foreach (LevelDefinition level in sector)
                Assert.IsTrue(level.waves.Where(w => w.enemy.name == "EnemyGate").All(w => w.x <= 0f), level.title);

            // Saucer shots are 20 % smaller than the other enemies' (owner), hitbox and picture alike.
            var shot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/SaucerShot.prefab");
            var usual = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/EnemyBullet.prefab");
            float smaller = usual.GetComponent<CircleCollider2D>().radius * 0.8f;
            Assert.AreEqual(smaller, shot.GetComponent<CircleCollider2D>().radius, 0.001f);
            Assert.AreEqual(usual.GetComponent<SpriteRenderer>().sprite.rect.width * 0.8f,
                shot.GetComponent<SpriteRenderer>().sprite.rect.width, 0.001f);

            // The planet of the final boss is in the sky, bigger each level (owner).
            float[] throne = sector.Select(l => l.layers.Single(x => x.sprite.name == "throne_world").scale).ToArray();
            for (int i = 1; i < throne.Length; i++) Assert.Greater(throne[i], throne[i - 1], sector[i].title);
        }

        [Test]
        public void Blaki_LaunchesHisWholeFleet_FromHisHangars_AndHasGunsToShootOff()
        {
            LevelDefinition[] levels = Catalog().levels;
            Enemy blaki = levels[24].waves.OrderBy(w => w.time).Last().enemy;
            BossConfig boss = blaki.GetComponent<BossBrain>().Config;
            Assert.AreEqual("ADMIRAL BLAKI", boss.pilotName);
            Assert.AreEqual(3, boss.phases.Length);
            BossConfig.Attack[] attacks = boss.phases.SelectMany(p => p.attacks).ToArray();

            // Owner: every Sector 5 enemy takes part, launched out of his hangar holes.
            string[] fleet =
            {
                "EnemyDisklet", "EnemyRaptor", "EnemyBeamer", "EnemyTractor", "EnemyBlinker", "EnemyHatcher",
                "EnemyProbe", "EnemyBulwark", "EnemyOrbiter", "EnemyGate"
            };
            BossConfig.Attack[] launches = attacks.Where(a => a.kind == BossAttackKind.Summon).ToArray();
            foreach (string kind in fleet)
                Assert.IsTrue(launches.Any(a => a.summon.name.StartsWith(kind)), $"{kind} comes out of his hangars");
            Vector2[] hangars = launches.SelectMany(a => a.muzzles).Distinct().ToArray();
            Assert.AreEqual(2, hangars.Length, "two hangar holes");
            Assert.IsTrue(hangars.All(h => h.y < 0f && Mathf.Abs(h.x) > 3f), "low on each side of the disk");

            // Saucers he launches hover below his hull, lower than the same saucers in a wave.
            foreach (BossConfig.Attack launch in launches)
            {
                if (!launch.summon.TryGetComponent(out HoverMovement hover)) continue;
                var config = new SerializedObject(hover).FindProperty("config").objectReferenceValue as HoverConfig;
                Assert.Less(config.stopHeight.y, boss.hoverHeight + hangars[0].y, launch.summon.name);
            }

            // The gun hub (owner's drawing): three long guns fire bullets, two short laser cannons can be shot off,
            // and the red core can be hit all along.
            Assert.IsTrue(attacks.Any(a => a.kind == BossAttackKind.AimedFan && a.muzzles.Length == 3));
            Assert.AreEqual(2, boss.parts.Length);
            Assert.IsTrue(boss.parts.All(p => p.enemy.GetComponent<ColumnWarning>() != null), "laser cannons");
            Assert.IsTrue(attacks.Any(a => a.kind == BossAttackKind.Beam && a.part == 1));
            Assert.IsTrue(attacks.Any(a => a.kind == BossAttackKind.Beam && a.part == 2));
            Assert.IsFalse(boss.partsArmourCore);
            // Broadsides from the small ports round the rim, and his tractor beam.
            Assert.IsTrue(attacks.Any(a => a.kind == BossAttackKind.AimedFan && a.muzzles.Length >= 8));
            Assert.IsTrue(attacks.Any(a => a.kind == BossAttackKind.Tractor));
            Assert.IsNotNull(blaki.GetComponent<BossTractor>());
            // Owner: his beam pulls 15 % harder than at first (3), and his final art is in.
            var pull = AssetDatabase.LoadAssetAtPath<TractorConfig>("Assets/_Project/Data/BlakiTractor.asset");
            Assert.AreEqual(3f * 1.15f, pull.pullSpeed, 0.001f);
            Assert.IsTrue(blaki.GetComponentsInChildren<SpriteRenderer>(true)
                .Any(r => r.sprite != null && r.sprite.name == "boss_blaki"));
            Assert.IsNotNull(boss.phaseReward);
            Assert.IsNotNull(boss.partReward);

            // The final boss of a sector lasts longer than the one before.
            BossConfig mireth = levels[19].waves.OrderBy(w => w.time).Last().enemy.GetComponent<BossBrain>().Config;
            Assert.Greater(blaki.Config.hitPoints, levels[19].waves.OrderBy(w => w.time).Last().enemy.Config.hitPoints);
            // A boss's attacks speed up with its level's fire rate too: compare what the player meets.
            Assert.GreaterOrEqual(boss.attackRate * levels[24].difficulty.fireRate,
                mireth.attackRate * levels[19].difficulty.fireRate);
        }

        [Test]
        public void SectorSix_IsGodaGodasFleet_WithSpiralsClawsRamsRocketsAndRedShots()
        {
            LevelDefinition[] levels = Catalog().levels;
            var old = levels.Take(25).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            LevelDefinition[] sector = levels.Skip(25).Take(5).ToArray();
            var added = sector.SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            Assert.IsFalse(added.Any(old.Contains), "Sector 6 has its own enemies");

            Enemy bolt = added.Single(e => e.name == "EnemyBolt");
            Assert.IsNotNull(bolt.GetComponent<CorkscrewMovement>());
            Assert.IsNotNull(bolt.GetComponent<EnemyShooter>());
            // The Grabber foreshadows Goda Goda's hands (owner): warned, 1 health, a short hold.
            GrabConfig grab = added.Single(e => e.name == "EnemyGrabber").GetComponent<GrabClaw>().Config;
            Assert.Greater(grab.warnTime - grab.lockTime, 0.4f, "the aim follows the ship for a while");
            Assert.Greater(grab.lockTime, 0.2f, "then holds still, so the ship can get out of the line");
            Assert.AreEqual(1, grab.damage);
            Assert.That(grab.holdTime, Is.InRange(0.3f, 1.2f), "a short hold");
            // The Driller foreshadows his piercer: rams down a marked line, flies back, again.
            Enemy driller = added.Single(e => e.name == "EnemyDrillSaucer");
            RamConfig ram = driller.GetComponent<RamMovement>().Config;
            Assert.Greater(ram.warnTime, 0.6f);
            Assert.Greater(ram.ramSpeed, 15f, "a high-speed rush");
            Assert.GreaterOrEqual(ram.rams, 2, "it comes back for more");
            Assert.IsNotNull(driller.GetComponent<ColumnWarning>(), "the bot reads the line too");
            // The Rocketeer foreshadows his rocket heads: homing rockets that blow up in a marked ring.
            LauncherConfig launch = added.Single(e => e.name == "EnemyRocketeer").GetComponent<Launcher>().Config;
            Enemy rocket = launch.launched;
            Assert.IsNotNull(rocket.GetComponent<HomingMovement>());
            Assert.IsNotNull(rocket.GetComponent<DangerCircle>());
            RocketConfig fuse = rocket.GetComponent<RocketFuse>().Config;
            Assert.GreaterOrEqual(fuse.armTime, 0.6f, "time to get out of the ring");
            Assert.Less(fuse.triggerDistance, fuse.radius, "it stops with the ship inside its ring");
            Assert.LessOrEqual(rocket.Config.hitPoints, 3, "it can be shot down");

            var seen = new System.Collections.Generic.HashSet<Enemy>();
            foreach (LevelDefinition level in sector)
            {
                int before = seen.Count;
                seen.UnionWith(level.waves.Select(w => w.enemy));
                Assert.Greater(seen.Count, before, $"{level.title} adds something new");
            }

            // Shots red with a light core (owner), as small as the saucer shots.
            var shot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/GodaShot.prefab");
            var saucer = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/SaucerShot.prefab");
            Assert.AreEqual(saucer.GetComponent<CircleCollider2D>().radius, shot.GetComponent<CircleCollider2D>().radius,
                0.001f);
            var texture = new Texture2D(2, 2);
            texture.LoadImage(System.IO.File.ReadAllBytes(
                AssetDatabase.GetAssetPath(shot.GetComponent<SpriteRenderer>().sprite)));
            // Between the dark rim and the light core.
            Color ring = texture.GetPixel(2, texture.height / 2);
            Color core = texture.GetPixel(texture.width / 2, texture.height / 2);
            Object.DestroyImmediate(texture);
            Assert.Greater(core.g, 0.9f, "light core");
            Assert.Greater(ring.r, 0.8f);
            Assert.Less(ring.g, 0.3f, "red");
            Assert.IsTrue(added.Where(e => e.Config.bulletPrefab != null).All(e => e.Config.bulletPrefab.name == "GodaShot"));

            // The throne world closer than in Sector 5 and bigger each level (owner); the Dark Moon underneath.
            float Throne(LevelDefinition l) => l.layers.Single(x => x.sprite.name == "throne_world").scale;
            float last = Throne(levels[24]);
            foreach (LevelDefinition level in sector)
            {
                Assert.Greater(Throne(level), last, level.title);
                last = Throne(level);
                Assert.IsTrue(level.layers.Any(x => x.sprite.name == "dark_moon"), level.title);
                Assert.GreaterOrEqual(level.layers.Count(x => x.sprite.name.StartsWith("dark_giant") ||
                                                              x.sprite.name.StartsWith("dark_ice")), 6,
                    $"{level.title}: more planets (owner)");
            }
        }

        [Test]
        public void SectorSix_HasTenSaucers_AndSomeWavesRiseFromTheMoon()
        {
            LevelDefinition[] levels = Catalog().levels;
            LevelDefinition[] sector = levels.Skip(25).Take(5).ToArray();
            var added = sector.SelectMany(l => l.waves).Select(w => w.enemy)
                .Where(e => e.GetComponent<BossBrain>() == null).Distinct().ToList();
            Assert.AreEqual(10, added.Count, "10 saucers (owner); the Rocketeer's rocket is launched, not in a wave");

            Assert.IsNotNull(added.Single(e => e.name == "EnemySawblade").GetComponent<RicochetMovement>());
            Assert.IsNotNull(added.Single(e => e.name == "EnemyMender").GetComponent<RepairBeam>());
            Enemy lander = added.Single(e => e.name == "EnemyLander");
            Assert.IsTrue(lander.Config.onlyWhileHolding);
            Assert.Greater(lander.Config.burstCount, 4, "a spray");
            Assert.IsNotNull(added.Single(e => e.name == "EnemyFlail").GetComponent<FlailSwing>());
            Assert.IsNotNull(added.Single(e => e.name == "EnemyJammer").GetComponent<JamField>());
            ShockwaveConfig slam = added.Single(e => e.name == "EnemyPounder").GetComponent<ShockwaveSlam>().Config;
            Assert.AreEqual("GodaShot", slam.bulletPrefab.name);
            Assert.GreaterOrEqual(slam.gap, 45f, "a clear way through");
            Assert.GreaterOrEqual(slam.windUp, 0.6f, "warned");

            Assert.IsFalse(levels.Take(25).Any(l => l.waves.Any(w => w.fromMoon)), "only Sector 6 has the moon");
            foreach (LevelDefinition level in sector)
            {
                Assert.GreaterOrEqual(level.waves.Count(w => w.fromMoon), 8, $"{level.title}: from the moon (owner)");
                Assert.Less(level.waves.Count(w => w.fromMoon), level.waves.Length / 2, $"{level.title}: only some");
                // The launch site is on the moon's picture.
                var moon = level.layers.Single(x => x.sprite.name == "dark_moon");
                Assert.Less(Vector2.Distance(level.moonSite, moon.start), moon.sprite.bounds.extents.x * moon.scale,
                    level.title);
                Assert.AreEqual(moon.speed, level.moonDrift, 0.0001f, "the site moves with the moon");
                Assert.GreaterOrEqual(moon.sprite.rect.width, 512f, "the clear redraw (owner)");
            }
        }

        [Test]
        public void GodaGoda_EndsSectorSix_WithHandsDrillAndRocketHeads_AndNoOtherEnemies()
        {
            LevelCatalog catalog = Catalog();
            LevelDefinition level = catalog.levels[29];
            LevelDefinition.Wave last = level.waves.OrderBy(w => w.time).Last();
            Enemy goda = last.enemy;
            BossConfig config = goda.GetComponent<BossBrain>().Config;
            Assert.AreEqual("AL-SAHN GODA GODA", config.pilotName);
            Assert.IsEmpty(config.machineName, "his name alone (owner)");
            // No other enemies in his fight (owner): his fleet is gone before he comes, and he summons none.
            Assert.IsTrue(level.waves.Where(w => w.enemy != goda).All(w => w.time <= last.time - 10f), "a quiet moment first");
            Assert.IsFalse(config.phases.SelectMany(p => p.attacks).Any(a => a.kind == BossAttackKind.Summon));
            Assert.IsEmpty(config.parts, "his body is what takes him down (owner)");

            var kinds = config.phases.SelectMany(p => p.attacks).Select(a => a.kind).ToHashSet();
            foreach (BossAttackKind kind in new[] { BossAttackKind.Grab, BossAttackKind.Pierce, BossAttackKind.Clap,
                         BossAttackKind.HeadRockets })
                Assert.IsTrue(kinds.Contains(kind), kind.ToString());
            Assert.IsNotNull(goda.GetComponent<GodaGrab>());
            Assert.IsNotNull(goda.GetComponent<GodaPierce>());
            Assert.IsNotNull(goda.GetComponent<GodaClap>());
            Assert.IsNotNull(goda.GetComponent<GodaHeads>());

            // Three hands on armoured arms, and a drill that flies free (owner).
            GodaArmsConfig arms = goda.GetComponent<GodaArms>().Config;
            Assert.AreEqual(3, arms.limbs.Count(l => !l.drill));
            Assert.AreEqual(1, arms.limbs.Count(l => l.drill));
            foreach (GodaArmsConfig.Limb limb in arms.limbs)
                Assert.AreEqual(!limb.drill, limb.prefab.GetComponent<GodaLimb>().HasArm, limb.prefab.name);
            Assert.Greater(goda.GetComponent<GodaPierce>().Config.returnBend, 0f, "it curves back on its own");

            // His grab: one health, a short throw (owner).
            GodaGrabConfig grab = goda.GetComponent<GodaGrab>().Config;
            Assert.AreEqual(1, grab.damage);
            Assert.That(grab.throwDistance, Is.InRange(5f, 10f), "flung a distance (owner)");
            // Rocket heads can be shot down, and blow up in a marked ring.
            Enemy rocket = goda.GetComponent<GodaHeads>().Config.rocket;
            Assert.IsNotNull(rocket.GetComponent<DangerCircle>());
            Assert.Greater(rocket.GetComponent<RocketFuse>().Config.armTime, 0.6f);

            Assert.AreEqual("AL-SAHN GODA GODA", catalog.bossTests[5].waves.Last().enemy.GetComponent<BossBrain>()
                .Config.pilotName);
        }

        /// <summary>Enemy shots per minute of level if every shooter lived: a paper measure of how much fire it brings.</summary>
        static float ShotsPerMinute(LevelDefinition level) =>
            level.waves.Where(w => w.enemy.Config.bulletPrefab != null).Sum(w =>
                w.count * w.enemy.Config.bulletCount * Mathf.Max(1, w.enemy.Config.burstCount) *
                level.difficulty.fireRate / w.enemy.Config.shotInterval) / (level.Duration / 60f);

        [Test]
        public void SectorSix_IsNoEasierThanSectorFive()
        {
            LevelDefinition[] levels = Catalog().levels;
            // The last Sector 5 level without a boss (owner: the new sector felt easier than the one before).
            LevelDefinition before = levels[23];
            foreach (LevelDefinition level in levels.Skip(25).Take(5))
            {
                Assert.GreaterOrEqual(HitPointsPerMinute(level), HitPointsPerMinute(before), $"{level.title}: health");
                Assert.GreaterOrEqual(ShotsPerMinute(level), ShotsPerMinute(before), $"{level.title}: firepower");
            }
        }

        [Test]
        public void Ring_SpreadsBulletsEvenly_StartingDownwards()
        {
            Vector2 first = BulletPatterns.Ring(0, 8, 0f);
            Assert.AreEqual(0f, first.x, 0.0001f);
            Assert.AreEqual(-1f, first.y, 0.0001f);
            for (int i = 0; i < 8; i++)
                Assert.AreEqual(45f, Vector2.Angle(BulletPatterns.Ring(i, 8, 0f), BulletPatterns.Ring((i + 1) % 8, 8, 0f)),
                    0.01f);
            Assert.AreEqual(10f, Vector2.Angle(first, BulletPatterns.Ring(0, 8, 10f)), 0.01f);
        }
    }
}
