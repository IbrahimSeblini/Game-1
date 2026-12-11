using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// Sector 8 (levels 36 on, Emperor Zharuun's throne world): the Imperial Guard, the fleets back from Sectors 5 and
    /// 6, the lime shots, the scrolling surface and the difficulty.
    /// </summary>
    public class SectorEightDataTests
    {
        static LevelCatalog Catalog() => AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/_Project/Data/Levels.asset");

        static LevelDefinition[] Sector() => Catalog().levels.Skip(35).Take(5).ToArray();

        static Enemy Named(string name) =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/{name}.prefab").GetComponent<Enemy>();

        static readonly string[] Guard =
        {
            "EnemySpark", "EnemyGlaive", "EnemyHerald", "EnemyGale", "EnemyStasis",
            "EnemyAegis", "EnemyRelay", "EnemyComet", "EnemyRicochet", "EnemyBeacon",
            "EnemyEcho", "EnemyLancelet", "EnemyCrossfire", "EnemyHalo", "EnemyHurler",
            "EnemyDreadnought", "EnemyCarrier", "EnemySerpent", "EnemyZealot", "EnemySpire",
            "EnemySwarmer"
        };

        /// <summary>The Guard's fodder: met in numbers from the start, never alone.</summary>
        static readonly string[] Fodder = { "EnemySpark", "EnemySwarmer" };

        static float HitPointsPerMinute(LevelDefinition level) =>
            level.waves.Sum(w => w.count * w.enemy.Config.hitPoints * level.difficulty.health) / (level.Duration / 60f);

        [Test]
        public void SectorEight_BringsTheGuard_EachAloneFirst_AndFleetsFromSectorsFiveAndSix()
        {
            LevelDefinition[] levels = Catalog().levels, sector = Sector();
            Assert.GreaterOrEqual(sector.Length, 4, "levels 36 to 39 are built");
            var old = levels.Take(35).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var used = sector.SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            foreach (string name in Guard) Assert.IsTrue(used.Any(e => e.name == name), name);
            Assert.IsFalse(used.Where(e => Guard.Contains(e.name)).Any(old.Contains), "the Guard is new");

            // The fleets that come back (owner): from Sectors 5 and 6 only.
            var sectorFive = levels.Skip(20).Take(5).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var sectorSix = levels.Skip(25).Take(5).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var back = used.Where(e => !Guard.Contains(e.name) && e.name != "BossEmperor").ToList();
            Assert.IsTrue(back.All(e => sectorFive.Contains(e) || sectorSix.Contains(e)),
                string.Join(", ", back.Select(e => e.name)));
            Assert.IsTrue(back.Any(sectorFive.Contains) && back.Any(sectorSix.Contains), "from both sectors");
            Assert.IsTrue(back.All(e => e.GetComponent<BossBrain>() == null), "no old boss");

            // Each new one is met alone first: nothing else of the Guard but its fodder on screen with it.
            foreach (LevelDefinition level in sector)
            {
                var earlier = levels.TakeWhile(l => l != level).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
                foreach (var first in level.waves.Where(w => !earlier.Contains(w.enemy) && !Fodder.Contains(w.enemy.name))
                             .GroupBy(w => w.enemy).Select(g => g.OrderBy(w => w.time).First()))
                {
                    bool crowded = level.waves.Any(w => w.enemy != first.enemy && !Fodder.Contains(w.enemy.name) &&
                                                        Guard.Contains(w.enemy.name) &&
                                                        Mathf.Abs(w.time - first.time) < 4f &&
                                                        // The Relay is met with ships to link.
                                                        first.enemy.name != "EnemyRelay");
                    Assert.IsFalse(crowded, $"{level.title}: {first.enemy.name} comes alone first");
                }
            }
        }

        [Test]
        public void SectorEight_TheGuard_EachDoesSomethingOfItsOwn_AndWarnsFirst()
        {
            Assert.IsNotNull(Named("EnemyGlaive").GetComponent<BladeThrower>());
            Assert.AreEqual(1, Named("EnemyGlaive").GetComponent<BladeThrower>().Blades.Length, "one great blade");
            Assert.IsNotNull(Named("EnemyHerald").GetComponent<HeraldHorn>());
            Assert.IsNotNull(Named("EnemyGale").GetComponent<GustLane>());
            Assert.IsNotNull(Named("EnemyGale").GetComponent<EdgeMovement>());
            Assert.IsNotNull(Named("EnemyStasis").GetComponent<StasisVolley>());
            Assert.IsNotNull(Named("EnemyAegis").GetComponent<PulseShield>());
            Assert.IsNotNull(Named("EnemyRelay").GetComponent<RelayLinks>());
            Assert.IsNotNull(Named("EnemyComet").GetComponent<CometTrail>());
            Assert.IsNotNull(Named("EnemyComet").GetComponent<DiverMovement>());
            Assert.IsNotNull(Named("EnemyBeacon").GetComponent<BeaconBeam>());
            Assert.IsNotNull(Named("EnemyRicochet").Config.bulletPrefab.GetComponent<BounceOffSides>());

            Assert.GreaterOrEqual(Named("EnemyGlaive").GetComponent<BladeThrower>().Config.warnTime, 0.6f);
            Assert.GreaterOrEqual(Named("EnemyGale").GetComponent<GustLane>().Config.warnTime, 0.8f);
            Assert.GreaterOrEqual(Named("EnemyStasis").GetComponent<StasisVolley>().Config.holdTime, 0.6f,
                "time to move before the frozen shots turn");
            Assert.GreaterOrEqual(Named("EnemyAegis").GetComponent<PulseShield>().Config.warnTime, 0.5f);
            Assert.Greater(Named("EnemyAegis").GetComponent<PulseShield>().Config.offTime,
                Named("EnemyAegis").GetComponent<PulseShield>().Config.onTime, "open longer than closed");
            Assert.GreaterOrEqual(Named("EnemyRelay").GetComponent<RelayLinks>().Config.warnTime, 0.6f);
            Assert.GreaterOrEqual(Named("EnemyBeacon").GetComponent<BeaconBeam>().Config.warnTime, 0.8f);

            // What hurts has a body of its own, so that the ship's shots never take it for the enemy.
            foreach (Transform part in new[]
                     {
                         Named("EnemyGlaive").transform.Find("Blade"), Named("EnemyRelay").transform.Find("Link0"),
                         Named("EnemyBeacon").transform.Find("Beam/Ray")
                     })
            {
                Assert.IsNotNull(part);
                Assert.AreEqual(LayerMask.NameToLayer("EnemyShot"), part.gameObject.layer, part.name);
                Assert.IsNotNull(part.GetComponent<Hazard>(), part.name);
                Assert.IsNotNull(part.GetComponent<Rigidbody2D>(), part.name);
            }
            // The Beacon's beam can be escaped: its circle leaves room on the screen.
            DisplayConfig display = AssetDatabase.LoadAssetAtPath<DisplayConfig>("Assets/_Project/Data/Display.asset");
            Assert.Less(Named("EnemyBeacon").GetComponent<BeaconBeam>().Config.length * 2f, display.WorldWidth,
                "narrower than the screen");
            Assert.Less(Named("EnemyBeacon").GetComponent<BeaconBeam>().Config.length, display.WorldHeight / 3f);
        }

        [Test]
        public void SectorEight_LevelsThirtyEightAndNine_EachNewShipHasItsOwnTrick_AndWarnsFirst()
        {
            Assert.IsNotNull(Named("EnemyEcho").GetComponent<EchoFollow>());
            Assert.GreaterOrEqual(Named("EnemyEcho").GetComponent<EchoFollow>().Config.delay, 1f, "a moment behind");
            Assert.IsNotNull(Named("EnemyLancelet").GetComponent<FriendlyFire>(), "its lance burns its own side");
            Assert.GreaterOrEqual(Named("EnemyCrossfire").GetComponent<CrossfireBeams>().Config.warnTime, 0.8f);
            HaloConfig halo = Named("EnemyHalo").GetComponent<HaloRing>().Config;
            Assert.GreaterOrEqual(halo.holdTime + halo.warnTime, 1.2f, "time to find the gap");
            Assert.GreaterOrEqual(halo.gap, 2, "a gap wide enough to fly through");
            Assert.IsNotNull(Named("EnemyHurler").Config.bulletPrefab.GetComponent<AcceleratingShot>());
            Assert.IsNotNull(Named("EnemySerpent").Config.bulletPrefab.GetComponent<WavyShot>());
            Assert.Greater(Named("EnemySerpent").Config.burstCount, 3, "a stream");
            TurretMounts pods = Named("EnemyDreadnought").GetComponent<TurretMounts>();
            Assert.AreEqual(3, pods.Config.mounts.Length, "three turret pods");
            Assert.IsNotNull(pods.Config.pod.GetComponent<EnemyShooter>(), "the pods fire");
            Assert.AreEqual(2, Named("EnemyCarrier").GetComponents<Launcher>().Length, "a deck on each side");
            Assert.IsTrue(Named("EnemyCarrier").GetComponents<Launcher>().All(l => l.Config.launched.name == "EnemySwarmer"));
            Assert.IsNotNull(Named("EnemyZealot").GetComponent<DiverMovement>());
            Assert.Greater(Named("EnemyZealot").GetComponent<ShardBurst>().Config.onlyWithin, 0f, "bursts only when shot close");
            Assert.AreEqual(ShotPattern.Ring, Named("EnemySpire").Config.pattern);
            Assert.AreNotEqual(0f, Named("EnemySpire").Config.ringTwist, "its rings turn");

            // What hurts has a body of its own, so that the ship's shots never take it for the enemy.
            foreach (Transform part in new[]
                     {
                         Named("EnemyCrossfire").transform.Find("Cross/Arm0/Ray"),
                         Named("EnemyLancelet").transform.Find("Beam/Ray")
                     })
            {
                Assert.IsNotNull(part);
                Assert.AreEqual(LayerMask.NameToLayer("EnemyShot"), part.gameObject.layer, part.name);
                Assert.IsNotNull(part.GetComponent<Hazard>(), part.name);
            }
        }

        [Test]
        public void SectorEight_LevelThirtyNine_IsFullOfAMeleeSwarm_ThatDiesEasily()
        {
            // Owner: "like 25 enemies on screen perma, but they're all melee so it's easy to kill".
            LevelDefinition level = Sector().Single(l => l.name == "Level39");
            Enemy swarmer = Named("EnemySwarmer");
            Assert.IsNull(swarmer.Config.bulletPrefab, "melee: no guns");
            Assert.IsNotNull(swarmer.GetComponent<RamBurst>(), "it breaks when it rams");
            Assert.LessOrEqual(swarmer.Config.contactDamage, 1, "a ram costs little");
            Assert.LessOrEqual(swarmer.Config.hitPoints * level.difficulty.health, 6f, "one or two hits");
            foreach (string melee in new[] { "EnemyEcho", "EnemyZealot" })
                Assert.IsNotNull(Named(melee).GetComponent<RamBurst>(), melee);

            // Fed steadily from early on to the end: drones a second over every 10-second stretch.
            var swarm = level.waves.Where(w => w.enemy == swarmer).ToList();
            float end = level.waves.Max(w => w.EndTime);
            SwarmConfig dive = swarmer.GetComponent<SwarmDive>().Config;
            float onScreen = 26.7f / dive.speed;
            for (float t = 30f; t < end - 10f; t += 10f)
            {
                float start = t;
                int drones = swarm.Sum(w => Enumerable.Range(0, w.count).Count(i =>
                    w.time + i * w.interval >= start && w.time + i * w.interval < start + 10f));
                // Left alone, a drone stays on screen about onScreen seconds: 25 alive needs 25 / onScreen a second.
                Assert.GreaterOrEqual(drones / 10f * onScreen, 25f, $"{start:F0}-{start + 10f:F0} s");
            }
            Assert.GreaterOrEqual(swarmer.GetComponent<SwarmDive>().Config.prewarm, 30, "made up front, not mid-level");
        }
        [Test]
        public void SectorEight_LevelForty_TheSwarmUntilJustBeforeTheEmperor_ThenHimLast()
        {
            LevelDefinition level = Sector().Single(l => l.name == "Level40");
            Enemy emperor = Named("BossEmperor"), swarmer = Named("EnemySwarmer");
            LevelDefinition.Wave last = level.waves.OrderBy(w => w.time).Last();
            Assert.AreEqual(emperor, last.enemy, "level 40 ends with him");
            var swarm = level.waves.Where(w => w.enemy == swarmer).ToList();
            float stop = swarm.Max(w => w.EndTime);
            Assert.That(last.time - stop, Is.InRange(5f, 20f), "a quiet moment before he comes, not a long wait");
            float onScreen = 26.7f / swarmer.GetComponent<SwarmDive>().Config.speed;
            for (float t = 30f; t < stop - 10f; t += 10f)
            {
                float start = t;
                int drones = swarm.Sum(w => Enumerable.Range(0, w.count).Count(i =>
                    w.time + i * w.interval >= start && w.time + i * w.interval < start + 10f));
                Assert.GreaterOrEqual(drones / 10f * onScreen, 25f, $"the swarm, {start:F0}-{start + 10f:F0} s");
            }
            Assert.IsTrue(level.waves.Any(w => w.enemy.name == "EnemyDreadnought") &&
                          level.waves.Any(w => w.enemy.name == "EnemyAegis") &&
                          level.waves.Any(w => w.enemy.name == "EnemyEcho"), "every part of his Guard on the way");
            LevelDefinition bossTest = Catalog().bossTests.Last();
            Assert.AreEqual(emperor, bossTest.waves.Last().enemy);
            Assert.That(last.time - bossTest.startTime, Is.InRange(1f, 8f), "the boss test starts just before him");
        }

        [Test]
        public void SectorEight_Emperor_FifteenAttacksInThreePhases_EachDoneByAPartOfHis()
        {
            Enemy emperor = Named("BossEmperor");
            BossConfig boss = emperor.GetComponent<BossBrain>().Config;
            Assert.AreEqual("VEGA", boss.pilotName); // owner 2026-12-12: "refer to the final boss as Vega"
            Assert.AreEqual(3, boss.phases.Length);
            Assert.IsNotNull(boss.phaseReward, "each phase drops a power item");
            BossConfig.Attack[] all = boss.phases.SelectMany(p => p.attacks).ToArray();
            string Name(BossConfig.Attack a) => a.kind == BossAttackKind.Summon ? $"Summon {a.summon.name}" : a.kind.ToString();
            string[] Phase(int p) => boss.phases[p].attacks.Select(Name).Distinct().ToArray();
            Assert.AreEqual(15, all.Select(Name).Distinct().Count(), string.Join(", ", all.Select(Name).Distinct()));

            // GDD: phase 1, then what each later phase adds.
            CollectionAssert.IsSubsetOf(new[]
            {
                "Lance", "AimedFan", "Broadside", "Ring", "Summon EnemySwarmer", "Summon EnemyDisklet",
                "Summon EnemyEmperorMine"
            }, Phase(0));
            string[] rises = { "FinGlaives", "Descend", "Pendulum", "StasisNet", "Grid", "Summon EnemyRocket" };
            string[] enraged = { "StormHalo", "Embers" };
            CollectionAssert.IsSubsetOf(rises, Phase(1));
            CollectionAssert.IsSubsetOf(enraged, Phase(2));
            Assert.IsFalse(Phase(0).Intersect(rises.Concat(enraged)).Any(), "phase 1 holds the later attacks back");
            Assert.IsFalse(Phase(1).Intersect(enraged).Any());
            Assert.IsTrue(boss.phases[2].attacks.Any(a => a.kind == BossAttackKind.Lance && a.sweepTo != 0f),
                "enraged, the lance sweeps");
            Assert.IsTrue(boss.phases.Take(2).SelectMany(p => p.attacks)
                .All(a => a.kind != BossAttackKind.Lance || a.sweepTo == 0f));
            Assert.Greater(boss.phases[2].moveScale, boss.phases[0].moveScale);
            Assert.IsTrue(all.Where(a => a.kind == BossAttackKind.AimedFan)
                .All(a => a.bullet != null && a.bullet.GetComponent<FacesFlight>() != null), "long needles");

            // His own moves are done by his parts; every one warns first, the lance longest.
            IBossAttack[] moves = emperor.GetComponents<IBossAttack>();
            foreach (BossAttackKind kind in all.Select(a => a.kind).Distinct().Where(k =>
                         k != BossAttackKind.AimedFan && k != BossAttackKind.Ring && k != BossAttackKind.Summon &&
                         k != BossAttackKind.Descend))
                Assert.IsTrue(moves.Any(m => m.Performs(kind)), $"{kind} has a part that does it");
            Assert.IsTrue(all.All(a => a.telegraph >= 0.5f), "every attack warns first");
            Assert.GreaterOrEqual(all.Where(a => a.kind == BossAttackKind.Lance).Min(a => a.telegraph), 1.5f);
            Assert.IsNotNull(emperor.GetComponent<BossDescent>());
            Assert.IsNotNull(emperor.GetComponent<ColumnWarning>(), "the ram's column is on him, where the bot reads it");
        }

        [Test]
        public void SectorEight_Emperor_HisHullIsTheTarget_AShieldEveryTwentySeconds_AndHisPartsHurtOnTheirOwn()
        {
            Enemy emperor = Named("BossEmperor");
            var hull = emperor.GetComponent<CapsuleCollider2D>();
            Assert.IsNotNull(hull, "his whole hull is the target (GDD)");
            Assert.Greater(hull.size.y, 8f);
            Assert.Greater(hull.size.x, 2.5f);

            // Owner: every 20 s a 5 s shield.
            PulseShieldConfig shield = emperor.GetComponent<PulseShield>().Config;
            Assert.AreEqual(5f, shield.onTime, 0.01f);
            Assert.AreEqual(20f, shield.offTime + shield.warnTime + shield.onTime, 0.01f);
            Assert.GreaterOrEqual(shield.warnTime, 0.5f, "it flickers before it closes");

            foreach (Transform part in new[]
                     {
                         emperor.transform.Find("FinLeft"), emperor.transform.Find("FinRight"),
                         emperor.transform.Find("Lance/Beam/Ray"), emperor.transform.Find("Bolt/Beam/Ray"),
                         emperor.transform.Find("Grid/Bar1/Left"), emperor.transform.Find("Grid/Bar5/Right"),
                         Named("EnemyEmperorMine").transform.Find("Link")
                     })
            {
                Assert.IsNotNull(part);
                Assert.AreEqual(LayerMask.NameToLayer("EnemyShot"), part.gameObject.layer, part.name);
                Assert.IsNotNull(part.GetComponent<Hazard>(), part.name);
                Assert.IsNotNull(part.GetComponent<Rigidbody2D>(), part.name);
            }
            Assert.IsNotNull(Named("EnemyEmperorMine").GetComponent<MineDrift>());

            // PixelLab loops on his picture: the saucer on his mast, his porthole, the lightning over his nose.
            foreach (string loop in new[] { "Giant/Visual/Saucer", "Giant/Visual/Porthole", "Giant/Visual/LanceCharge/Arcs" })
                Assert.AreEqual(8, emperor.transform.Find(loop).GetComponent<FrameLoop>().Frames.Length, loop);
        }

        [Test]
        public void SectorEight_TheGuardIsAnimated_AndItsEdgeFollowsTheFrame()
        {
            foreach (string name in Guard.Where(n => n != "EnemyGlaive"))
            {
                Enemy enemy = Named(name);
                Transform visual = enemy.transform.Find("Visual");
                var loop = visual.GetComponent<FrameLoop>();
                Assert.IsNotNull(loop, $"{name} is animated");
                Assert.GreaterOrEqual(loop.Frames.Length, 7, name);
                Assert.IsNotNull(visual.Find("Outline").GetComponent<OutlineFrames>(), $"{name}'s red edge follows the frame");
                // Drawn at 128 pixels (the cruisers at 256; PixelLab Tier 2): about as fine as the 48-a-unit art of
                // earlier sectors, or finer.
                Assert.GreaterOrEqual(loop.Frames[0].pixelsPerUnit, 40f, name);
            }
        }

        [Test]
        public void SectorEight_ShotsAreElectricLime_UnlikeTheShipsCyan()
        {
            Color Ring(string prefab)
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/{prefab}.prefab");
                var texture = new Texture2D(2, 2);
                texture.LoadImage(System.IO.File.ReadAllBytes(
                    AssetDatabase.GetAssetPath(go.GetComponent<SpriteRenderer>().sprite)));
                Color c = texture.GetPixel(3, texture.height / 2);
                Object.DestroyImmediate(texture);
                return c;
            }
            Color lime = Ring("ThroneShot");
            Assert.Greater(lime.g, 0.9f);
            Assert.That(lime.r, Is.InRange(0.55f, 0.85f));
            Assert.Less(lime.b, 0.35f, "lime, not the ship's cyan");

            foreach (Enemy enemy in Sector().SelectMany(l => l.waves).Select(w => w.enemy).Distinct()
                         .Where(e => Guard.Contains(e.name)))
            {
                if (enemy.Config.bulletPrefab != null)
                    Assert.That(new[] { "ThroneShot", "RicochetShot", "HurlerShell", "SerpentShot" }, Does.Contain(enemy.Config.bulletPrefab.name),
                        enemy.name);
                foreach (IFiresBullets part in enemy.GetComponents<IFiresBullets>())
                    Assert.That(new[] { "ThroneShot", "HaloOrb" }, Does.Contain(part.BulletPrefab.name), enemy.name);
            }
        }

        [Test]
        public void SectorEight_TheSurfaceScrollsPast_AndLoops()
        {
            DisplayConfig display = AssetDatabase.LoadAssetAtPath<DisplayConfig>("Assets/_Project/Data/Display.asset");
            foreach (LevelDefinition level in Sector())
            {
                LevelDefinition.Layer surface = level.layers.Single(l => l.sprite.name == "throne_surface");
                Assert.IsTrue(surface.repeat, $"{level.title}: one long strip that loops");
                // Owner: flying in the atmosphere, the ground must be seen moving: a new screen of it every 25 s at most.
                Assert.GreaterOrEqual(surface.speed, display.WorldHeight / 25f, level.title);
                // The fleet patrols between the ground and the clouds, so it passes faster than the ground.
                foreach (LevelDefinition.Layer ship in level.layers.Where(l => l.sprite != surface.sprite))
                    Assert.Greater(ship.speed, surface.speed, $"{level.title}: {ship.sprite.name}");
                float width = surface.sprite.bounds.size.x * surface.scale;
                Assert.GreaterOrEqual(width / 2f - Mathf.Abs(surface.start.x), display.WorldWidth / 2f,
                    $"{level.title}: covers the screen's width");
                Assert.GreaterOrEqual(surface.sprite.bounds.size.y * surface.scale, display.WorldHeight * 3f,
                    $"{level.title}: a long way before it repeats");
                // Clouds nearer the ship pass faster than the ground.
                Assert.IsTrue(level.clouds.All(c => c.speed > surface.speed), level.title);
            }
        }

        [Test]
        public void SectorEight_HalfTheGuardRisesFromThePlanet_FromAPortAlwaysInSight()
        {
            DisplayConfig display = AssetDatabase.LoadAssetAtPath<DisplayConfig>("Assets/_Project/Data/Display.asset");
            var rise = AssetDatabase.LoadAssetAtPath<MoonLaunchConfig>("Assets/_Project/Data/MoonLaunch.asset");
            LevelDefinition[] sector = Sector();
            // Owner: half of the sector's own ships come up from the planet's golden circles. A type always does.
            var guardUsed = sector.SelectMany(l => l.waves).Select(w => w.enemy.name).Where(Guard.Contains).Distinct()
                .ToList();
            var rising = sector.SelectMany(l => l.waves).Where(w => w.fromMoon).Select(w => w.enemy.name).Distinct()
                .ToList();
            Assert.IsTrue(rising.All(Guard.Contains), "only the Guard rises: " + string.Join(", ", rising));
            Assert.AreEqual(guardUsed.Count / 2, rising.Count, string.Join(", ", rising));
            foreach (LevelDefinition level in sector)
                foreach (LevelDefinition.Wave wave in level.waves)
                    Assert.AreEqual(rising.Contains(wave.enemy.name), wave.fromMoon,
                        $"{level.title} {wave.time}s {wave.enemy.name}: every wave of a rising type rises");

            foreach (LevelDefinition level in sector)
            {
                SurfacePortsConfig ports = level.ports;
                Assert.IsNotNull(ports, level.title);
                Assert.Greater(ports.opening.Length, 0, "the circle opens");
                Rect picture = ports.surface.rect;
                foreach (Vector3 p in ports.ports)
                    Assert.IsTrue(p.x >= 0f && p.x < picture.width && p.y >= 0f && p.y < picture.height && p.z > 0f,
                        $"port {p} is on the picture");

                // Over one whole turn of the ground, a port is always on screen, wherever the ship is headed.
                LevelDefinition.Layer ground = level.layers.Single(l => l.sprite == ports.surface);
                float loop = ports.surface.bounds.size.y * ground.scale / ground.speed;
                int samples = 0, shortRises = 0;
                for (float t = 0f; t < loop; t += 0.1f)
                    foreach (float x in new[] { -5f, 0f, 5f })
                    {
                        Assert.IsTrue(SurfacePorts.TryFind(level, display.WorldHeight, t, x, out SurfacePorts.Port port),
                            $"{level.title}: a port in sight at {t:F1}s");
                        Assert.LessOrEqual(Mathf.Abs(port.Position.x), ports.maxX);
                        Assert.LessOrEqual(Mathf.Abs(port.Position.y), display.WorldHeight / 2f - ports.edgeMargin);
                        samples++;
                        if (rise.arrivalHeight - port.Position.y < 3f) shortRises++;
                    }
                // The ship is seen growing on its way up: at least 3 units of it, nearly always.
                Assert.Less(shortRises, samples / 20, $"{level.title}: too many launches from the top of the screen");
            }
        }

        [Test]
        public void SectorEight_IsNoEasierThanSectorSeven_AndHarderEachLevel()
        {
            LevelDefinition before = Catalog().levels[33];
            LevelDefinition[] sector = Sector();
            foreach (LevelDefinition level in sector)
            {
                Assert.Greater(level.difficulty.health, before.difficulty.health, level.title);
                Assert.GreaterOrEqual(HitPointsPerMinute(level), HitPointsPerMinute(before) * 0.6f, $"{level.title}: health");
            }
            for (int i = 1; i < sector.Length; i++)
            {
                Assert.Greater(sector[i].difficulty.health, sector[i - 1].difficulty.health, sector[i].title);
                Assert.Greater(HitPointsPerMinute(sector[i]), HitPointsPerMinute(sector[i - 1]),
                    $"{sector[i].title}: more to break through");
            }
        }
    }
}
