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
            "EnemyAegis", "EnemyRelay", "EnemyComet", "EnemyRicochet", "EnemyBeacon"
        };

        static float HitPointsPerMinute(LevelDefinition level) =>
            level.waves.Sum(w => w.count * w.enemy.Config.hitPoints * level.difficulty.health) / (level.Duration / 60f);

        [Test]
        public void SectorEight_BringsTheGuard_EachAloneFirst_AndFleetsFromSectorsFiveAndSix()
        {
            LevelDefinition[] levels = Catalog().levels, sector = Sector();
            Assert.GreaterOrEqual(sector.Length, 2, "levels 36 and 37 are built");
            var old = levels.Take(35).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var used = sector.SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            foreach (string name in Guard) Assert.IsTrue(used.Any(e => e.name == name), name);
            Assert.IsFalse(used.Where(e => Guard.Contains(e.name)).Any(old.Contains), "the Guard is new");

            // The fleets that come back (owner): from Sectors 5 and 6 only.
            var sectorFive = levels.Skip(20).Take(5).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var sectorSix = levels.Skip(25).Take(5).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var back = used.Where(e => !Guard.Contains(e.name)).ToList();
            Assert.IsTrue(back.All(e => sectorFive.Contains(e) || sectorSix.Contains(e)),
                string.Join(", ", back.Select(e => e.name)));
            Assert.IsTrue(back.Any(sectorFive.Contains) && back.Any(sectorSix.Contains), "from both sectors");
            Assert.IsTrue(back.All(e => e.GetComponent<BossBrain>() == null), "no old boss");

            // Each new one is met alone first: nothing else of the Guard but Sparks on screen with it.
            foreach (LevelDefinition level in sector)
            {
                var earlier = levels.TakeWhile(l => l != level).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
                foreach (var first in level.waves.Where(w => !earlier.Contains(w.enemy) && w.enemy.name != "EnemySpark")
                             .GroupBy(w => w.enemy).Select(g => g.OrderBy(w => w.time).First()))
                {
                    bool crowded = level.waves.Any(w => w.enemy != first.enemy && w.enemy.name != "EnemySpark" &&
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
                // Drawn at 128 pixels (PixelLab Tier 2): finer than the 48-a-unit art of earlier sectors.
                Assert.Greater(loop.Frames[0].pixelsPerUnit, 48f, name);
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
                    Assert.That(enemy.Config.bulletPrefab.name, Is.EqualTo("ThroneShot").Or.EqualTo("RicochetShot"),
                        enemy.name);
                foreach (IFiresBullets part in enemy.GetComponents<IFiresBullets>())
                    Assert.AreEqual("ThroneShot", part.BulletPrefab.name, enemy.name);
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
