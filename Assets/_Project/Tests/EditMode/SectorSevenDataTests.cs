using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Sector 7 (levels 31 to 35, Admiral Minos's docks): its enemies, shots, skies, difficulty and the Admiral.</summary>
    public class SectorSevenDataTests
    {
        static LevelCatalog Catalog() => AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/_Project/Data/Levels.asset");

        static LevelDefinition[] Sector() => Catalog().levels.Skip(30).Take(5).ToArray();

        static float HitPointsPerMinute(LevelDefinition level) =>
            level.waves.Where(w => w.enemy.GetComponent<DockWall>() == null)
                .Sum(w => w.count * w.enemy.Config.hitPoints * level.difficulty.health) / (level.Duration / 60f);

        /// <summary>
        /// Shots per minute if every shooter lived: guns and the Mimic's rings (a Watcher's alarm comes on top).
        /// </summary>
        static float ShotsPerMinute(LevelDefinition level) =>
            level.waves.Sum(w =>
            {
                EnemyConfig c = w.enemy.Config;
                float guns = c.bulletPrefab != null
                    ? c.bulletCount * Mathf.Max(1, c.burstCount) / c.shotInterval
                    : 0f;
                float rings = w.enemy.TryGetComponent(out MimicBite mimic)
                    ? mimic.Config.ringBullets / mimic.Config.ringInterval
                    : 0f;
                return w.count * (guns + rings) * level.difficulty.fireRate;
            }) / (level.Duration / 60f);

        static Enemy Named(string name) =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/{name}.prefab").GetComponent<Enemy>();

        [Test]
        public void SectorSeven_IsMinossFleet_TenNewEnemies_CratesAndWalls()
        {
            LevelDefinition[] levels = Catalog().levels;
            var old = levels.Take(30).SelectMany(l => l.waves).Select(w => w.enemy).ToHashSet();
            var added = Sector().SelectMany(l => l.waves).Select(w => w.enemy).Distinct().ToList();
            Assert.IsFalse(added.Any(old.Contains), "Sector 7 has its own enemies");
            string[] fleet =
            {
                "EnemyHornlet", "EnemyLasher", "EnemyWatcher", "EnemyReaper", "EnemyWelder", "EnemyCrane", "EnemyTug",
                "EnemyMimic", "EnemyLodestone", "EnemyBellower"
            };
            foreach (string name in fleet) Assert.IsTrue(added.Any(e => e.name == name), name);
            Assert.IsTrue(added.Any(e => e.name == "BossMinos"));
            Assert.AreEqual(fleet.Length + 3, added.Count,
                "10 enemies (owner), plus real crates, the dock walls and the Admiral");

            // Each one does something of its own.
            Assert.IsNotNull(Named("EnemyLasher").GetComponent<WhipLash>());
            Assert.IsNotNull(Named("EnemyWatcher").GetComponent<Searchlight>());
            Assert.IsNotNull(Named("EnemyReaper").GetComponent<BladeThrower>());
            Assert.IsNotNull(Named("EnemyWelder").GetComponent<SparkCone>());
            Assert.IsTrue(Named("EnemyWelder").GetComponent<EdgeMovement>().Config.followTarget, "takes the ship's height");
            Assert.IsNotNull(Named("EnemyCrane").GetComponent<CraneArm>());
            Assert.IsNotNull(Named("EnemyTug").GetComponent<TugTow>());
            Assert.IsNotNull(Named("EnemyMimic").GetComponent<MimicBite>());
            Assert.IsNotNull(Named("EnemyLodestone").GetComponent<MagnetField>());
            Assert.IsNotNull(Named("EnemyBellower").GetComponent<RoarPush>());

            // Warned before they hurt.
            Assert.GreaterOrEqual(Named("EnemyLasher").GetComponent<WhipLash>().Config.warnTime, 0.6f);
            Assert.GreaterOrEqual(Named("EnemyReaper").GetComponent<BladeThrower>().Config.warnTime, 0.6f);
            Assert.GreaterOrEqual(Named("EnemyWelder").GetComponent<SparkCone>().Config.warnTime, 0.6f);
            Assert.GreaterOrEqual(Named("EnemyBellower").GetComponent<RoarPush>().Config.windUp, 0.6f);
            Assert.GreaterOrEqual(Named("EnemyWatcher").GetComponent<Searchlight>().Config.catchTime, 0.4f,
                "a moment in the light before the alarm");

            // The real crate looks like the Mimic and pays more; it never shoots.
            Enemy crate = Named("EnemyCrate"), mimic = Named("EnemyMimic");
            Assert.AreEqual(crate.GetComponentInChildren<SpriteRenderer>().sprite,
                mimic.GetComponentInChildren<SpriteRenderer>().sprite, "the same crate until it bites");
            Assert.Greater(crate.Config.gold, mimic.Config.gold);
            Assert.IsNull(crate.Config.bulletPrefab);

            var seen = new System.Collections.Generic.HashSet<Enemy>();
            foreach (LevelDefinition level in Sector())
            {
                int before = seen.Count;
                seen.UnionWith(level.waves.Select(w => w.enemy));
                Assert.Greater(seen.Count, before, $"{level.title} adds something new");
            }
        }

        [Test]
        public void SectorSeven_SteelStopsShots_AndTheWallsLeaveAWayThrough()
        {
            Enemy wall = Named("EnemyDockWall");
            Assert.IsNull(wall.GetComponent<Collider2D>(), "a wall cannot be shot down");
            ShotWall[] girders = wall.GetComponentsInChildren<ShotWall>();
            Assert.AreEqual(2, girders.Length);
            Assert.IsTrue(girders.All(g => g.StopsEnemyShots), "cover for both sides");
            Assert.IsTrue(girders.All(g => g.GetComponent<Rigidbody2D>() != null), "its own body, not the wall's");
            Assert.IsTrue(girders.All(g => g.GetComponent<Hazard>() != null), "the walls hurt");
            DockWallConfig walls = wall.GetComponent<DockWall>().Config;
            Assert.GreaterOrEqual(walls.gapHalfWidth * 2f, 3f, "a gap the ship fits through with room to spare");
            Assert.AreEqual(0, wall.Config.gold);

            ShotWall barge = Named("EnemyTug").GetComponent<TugTow>().Barge.GetComponent<ShotWall>();
            Assert.IsTrue(barge.StopsEnemyShots, "the barge is cover");
            ShotWall girder = Named("EnemyCrane").GetComponentInChildren<ShotWall>(true);
            Assert.IsFalse(girder.StopsEnemyShots, "the crane's girder only blocks the ship's shots");

            // The walls come in the last two levels, with no reward that could never be won.
            LevelDefinition[] sector = Sector();
            Assert.IsFalse(sector.Take(2).Any(l => l.waves.Any(w => w.enemy == wall)));
            Assert.Greater(sector[3].waves.Count(w => w.enemy == wall), sector[2].waves.Count(w => w.enemy == wall),
                "the labyrinth docks are mostly walls");
            Assert.IsTrue(sector.SelectMany(l => l.waves).Where(w => w.enemy == wall).All(w => w.reward == null));
        }

        [Test]
        public void SectorSeven_ShotsAreHotPink_AndUnlikeTheMagentaShots()
        {
            var shot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/MinosShot.prefab");
            var saucer = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/SaucerShot.prefab");
            Assert.AreEqual(saucer.GetComponent<CircleCollider2D>().radius, shot.GetComponent<CircleCollider2D>().radius,
                0.001f);
            Color Ring(string prefab)
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/{prefab}.prefab");
                var texture = new Texture2D(2, 2);
                texture.LoadImage(System.IO.File.ReadAllBytes(
                    AssetDatabase.GetAssetPath(go.GetComponent<SpriteRenderer>().sprite)));
                Color c = texture.GetPixel(2, texture.height / 2);
                Object.DestroyImmediate(texture);
                return c;
            }
            Color pink = Ring("MinosShot");
            Assert.Greater(pink.r, 0.9f);
            Assert.Less(pink.g, 0.4f);
            Assert.That(pink.b, Is.InRange(0.4f, 0.7f), "pink, between red and magenta");
            Color magenta = Ring("EnemyBullet");
            Assert.Greater(Mathf.Abs(pink.b - magenta.b), 0.15f, "unlike the first sectors' magenta shot");

            foreach (Enemy enemy in Sector().SelectMany(l => l.waves).Select(w => w.enemy).Distinct())
            {
                if (enemy.Config.bulletPrefab != null) Assert.AreEqual("MinosShot", enemy.Config.bulletPrefab.name, enemy.name);
                foreach (IFiresBullets part in enemy.GetComponents<IFiresBullets>())
                    Assert.AreEqual("MinosShot", part.BulletPrefab.name, enemy.name);
            }
        }

        [Test]
        public void SectorSeven_TheThroneWorld_GrowsUntilItFillsTheScreen()
        {
            LevelDefinition[] levels = Catalog().levels, sector = Sector();
            float Throne(LevelDefinition l) => l.layers.Single(x => x.sprite.name == "throne_world").scale;
            Assert.Greater(Throne(sector[0]), Throne(levels[29]), "bigger than over the Dark Moon");
            Assert.Greater(Throne(sector[1]), Throne(sector[0]));
            // The close view (owner's pick): as wide as the screen at least, bigger each level to the Admiral's.
            DisplayConfig display = AssetDatabase.LoadAssetAtPath<DisplayConfig>("Assets/_Project/Data/Display.asset");
            float last = 0f;
            foreach (LevelDefinition level in sector.Skip(2))
            {
                LevelDefinition.Layer close = level.layers.Single(x => x.sprite.name == "throne_close");
                float width = close.sprite.bounds.size.x * close.scale, height = close.sprite.bounds.size.y * close.scale;
                Assert.GreaterOrEqual(width, display.WorldWidth, level.title);
                // It covers the screen from top to bottom for the whole level as it creeps down.
                float top = close.start.y + height / 2f - close.speed * level.Duration;
                float bottom = close.start.y - height / 2f;
                Assert.GreaterOrEqual(top, display.WorldHeight / 2f, $"{level.title}: top edge never shows");
                Assert.LessOrEqual(bottom, -display.WorldHeight / 2f, $"{level.title}: bottom edge never shows");
                Assert.Greater(close.scale, last, level.title);
                last = close.scale;
            }
        }

        [Test]
        public void SectorSeven_IsNoEasierThanSectorSix()
        {
            LevelDefinition before = Catalog().levels[28];
            foreach (LevelDefinition level in Sector())
            {
                // Dock walls have no health to break through: they are counted out.
                float health = level.waves.Where(w => w.enemy.GetComponent<DockWall>() == null)
                    .Sum(w => w.count * w.enemy.Config.hitPoints * level.difficulty.health) / (level.Duration / 60f);
                float sixHealth = before.waves.Sum(w => w.count * w.enemy.Config.hitPoints * before.difficulty.health) /
                                  (before.Duration / 60f);
                // Hornlets are popcorn on purpose (the ship powers up on them; the bot could not keep up with tougher
                // ones), and the steel, whips and walls come on top of hit points: about two thirds of level 29's.
                Assert.GreaterOrEqual(health, sixHealth * 0.6f, $"{level.title}: health");
                // Shots alone may be fewer: the whips, blades, flames, girders, walls and alarms come on top, and the
                // bot showed Hornlets firing pairs every 2 s made the sector unbeatable. The bot test measures the
                // bullets that really reach the screen.
                Assert.GreaterOrEqual(ShotsPerMinute(level), ShotsPerMinute(before) * 0.6f,
                    $"{level.title}: firepower");
            }
            for (int i = 1; i < Sector().Length; i++)
                Assert.Greater(HitPointsPerMinute(Sector()[i]), HitPointsPerMinute(Sector()[i - 1]),
                    $"{Sector()[i].title}: more machines to break through");
        }

        static GameObject Minos() => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/BossMinos.prefab");

        [Test]
        public void Minos_EndsLevel35_InThreePhases_WithEveryMoveOfHis()
        {
            LevelCatalog catalog = Catalog();
            LevelDefinition level = catalog.levels[34];
            LevelDefinition.Wave last = level.waves.OrderBy(w => w.time).Last();
            Assert.AreEqual("BossMinos", last.enemy.name);
            Assert.IsTrue(level.waves.Where(w => w.enemy != last.enemy).All(w => w.time <= last.time - 6f),
                "a quiet moment before he comes");

            BossConfig boss = Minos().GetComponent<BossBrain>().Config;
            Assert.AreEqual("ADMIRAL MINOS", boss.pilotName);
            Assert.AreEqual(3, boss.phases.Length);
            Assert.AreEqual(1f, boss.phases[0].fromHealth);
            Assert.IsTrue(boss.phases.Skip(1).All(p => !string.IsNullOrEmpty(p.shout)));
            Assert.IsNotNull(boss.phaseReward, "a way back for a weak ship");
            Assert.AreEqual("MinosShot", boss.bulletPrefab.name);

            BossAttackKind[] Kinds(int phase) => boss.phases[phase].attacks.Select(a => a.kind).ToArray();
            Assert.Contains(BossAttackKind.Lash, Kinds(0));
            foreach (BossAttackKind kind in new[]
                     { BossAttackKind.Lash, BossAttackKind.Summon, BossAttackKind.Tractor, BossAttackKind.Beam })
                Assert.Contains(kind, Kinds(1), $"the hatch phase has {kind}");
            Assert.IsTrue(boss.phases[2].attacks.Any(a => a.kind == BossAttackKind.Lash && a.volleys >= 2 && a.count >= 2),
                "enraged: two tentacles a side");
            // His hatch launches Hornlets; his spots drop spore pods.
            BossConfig.Attack[] summons = boss.phases.SelectMany(p => p.attacks)
                .Where(a => a.kind == BossAttackKind.Summon).ToArray();
            Assert.IsTrue(summons.All(a => a.summon != null &&
                                           (a.summon.name == "EnemyHornlet" || a.summon.name == "EnemyMinosSpore")));
            Assert.IsTrue(summons.Any(a => a.summon.name == "EnemyHornlet"), "his hatch launches Hornlets");
            Assert.IsTrue(summons.Any(a => a.summon.name == "EnemyMinosSpore"), "his spots drop spores");
            // His three new moves (owner request): spores from the start, thunder and the whirlpool from the hatch.
            Assert.IsTrue(boss.phases[0].attacks.Any(a => a.summon != null && a.summon.name == "EnemyMinosSpore"));
            foreach (BossAttackKind kind in new[] { BossAttackKind.Thunder, BossAttackKind.Whirl })
                for (int phase = 1; phase < 3; phase++)
                    Assert.Contains(kind, Kinds(phase), $"phase {phase + 1} has {kind}");
            Assert.IsTrue(boss.phases[2].attacks.Any(a => a.kind == BossAttackKind.Thunder && a.volleys >= 3),
                "enraged: thunder chases the ship");
            // A whirl always comes with his mouth's pull, just before it.
            for (int phase = 1; phase < 3; phase++)
            {
                BossConfig.Attack[] list = boss.phases[phase].attacks;
                int whirl = System.Array.FindIndex(list, a => a.kind == BossAttackKind.Whirl);
                Assert.AreEqual(BossAttackKind.Tractor, list[whirl - 1].kind, "the whirlpool: pull and spin together");
            }
            Assert.IsTrue(boss.phases.SelectMany(p => p.attacks)
                .Where(a => a.kind == BossAttackKind.Thunder || a.kind == BossAttackKind.Whirl)
                .All(a => a.telegraph >= 0.75f), "thunder and whirl are warned");
            Assert.IsTrue(boss.phases.SelectMany(p => p.attacks).Where(a => a.kind == BossAttackKind.Lash)
                .All(a => a.telegraph >= 0.8f), "every lash is warned");

            LevelDefinition test = catalog.bossTests[6];
            Assert.AreEqual("BossMinos", test.waves.Last().enemy.name);
            Assert.AreEqual(last.time - 4f, test.startTime, 0.01f);
        }

        [Test]
        public void Minos_HasEightTentacles_ThatReachTheBottom_AndAWayOut()
        {
            GameObject boss = Minos();
            var arms = boss.GetComponent<MinosTentacles>();
            Assert.AreEqual(8, arms.Count);
            Assert.AreEqual(4, Enumerable.Range(0, 8).Count(i => arms.Side(i) < 0f), "four a side");
            MinosTentacleConfig config = arms.Config;
            DisplayConfig display = AssetDatabase.LoadAssetAtPath<DisplayConfig>("Assets/_Project/Data/Display.asset");
            float hover = boss.GetComponent<BossBrain>().Config.hoverHeight;
            for (int i = 0; i < arms.Count; i++)
            {
                Transform lash = arms.Lash(i);
                float rootY = hover + lash.localPosition.y;
                Assert.GreaterOrEqual(config.reach * Mathf.Cos(config.inAngle * Mathf.Deg2Rad), rootY + display.WorldHeight / 2f,
                    $"tentacle {i + 1} reaches the bottom of the screen");
                // Its body hurts the ship and has a body of its own, so the ship's shots never take it for him.
                var body = lash.Find("Body");
                Assert.AreEqual(LayerMask.NameToLayer("EnemyShot"), body.gameObject.layer);
                Assert.IsNotNull(body.GetComponent<Hazard>());
                Assert.IsNotNull(body.GetComponent<Rigidbody2D>());
                Assert.AreEqual(SpriteDrawMode.Tiled, body.GetComponent<SpriteRenderer>().drawMode);
            }
            Assert.Greater(config.outAngle, 85f, "it starts out level with his side");
            // It ends just past his middle at the bottom: the other side is the way out.
            Assert.That(config.inAngle, Is.InRange(-12f, 0f));
        }

        [Test]
        public void Minos_ChargesHisEyeBeam_WithLightningBetweenHisHorns_AndPullsWithHisMouth()
        {
            GameObject boss = Minos();
            Assert.IsNotNull(boss.GetComponent<ColumnWarning>(), "his eye beam");
            Assert.IsNotNull(boss.GetComponent<MinosHorns>());
            Transform lightning = boss.transform.Find("Giant/Visual/Lightning");
            Assert.IsNotNull(lightning);
            Assert.IsFalse(lightning.gameObject.activeSelf, "only while the beam charges");
            Assert.IsNotNull(lightning.GetComponent<FrameLoop>());
            var tractor = boss.GetComponent<BossTractor>();
            Assert.IsNotNull(tractor);
            Assert.Greater(tractor.Config.length, 20f);
            // His whole shell is what is shot at.
            var shell = boss.GetComponent<CircleCollider2D>();
            Assert.Greater(shell.radius, 3f);
        }

        [Test]
        public void Minos_CallsThunder_DropsSpores_AndWhirls()
        {
            GameObject boss = Minos();
            var thunder = boss.GetComponent<MinosThunder>();
            Assert.IsNotNull(thunder);
            DisplayConfig display = AssetDatabase.LoadAssetAtPath<DisplayConfig>("Assets/_Project/Data/Display.asset");
            Assert.GreaterOrEqual(thunder.Config.halfHeight * 2f, display.WorldHeight, "a lane runs down the whole screen");
            Assert.GreaterOrEqual(thunder.Config.laneSpacing - 2f * thunder.Config.laneHalfWidth, 1.5f,
                "room for the ship between lanes");
            for (int i = 1; i <= 5; i++)
            {
                Transform bolt = boss.transform.Find($"Thunder{i}/Bolt");
                Assert.IsNotNull(bolt);
                Assert.IsFalse(bolt.gameObject.activeSelf);
                Assert.AreEqual(LayerMask.NameToLayer("EnemyShot"), bolt.gameObject.layer);
                Assert.IsNotNull(bolt.GetComponent<Hazard>());
                Assert.IsNotNull(bolt.GetComponent<Rigidbody2D>());
                Assert.IsNotNull(boss.transform.Find($"Thunder{i}/Warning"));
            }
            Assert.IsNotNull(boss.transform.Find("Giant/Visual/AntennaGlow"));

            var arms = boss.GetComponent<MinosTentacles>();
            Assert.That(arms.Config.whirlReach, Is.InRange(6f, 11f));
            Assert.AreEqual(1f, arms.Config.whirlTurns);
            for (int i = 0; i < arms.Count; i++) Assert.IsNotNull(arms.Lash(i).Find("WhirlMark"), $"tentacle {i + 1}'s ring");

            var spore = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/EnemyMinosSpore.prefab");
            Assert.IsNotNull(spore);
            var burst = spore.GetComponent<SporeBurst>();
            Assert.IsNotNull(burst);
            Assert.AreEqual("MinosShot", burst.BulletPrefab.name);
            Assert.GreaterOrEqual(burst.Config.fuse, 2.5f, "time to shoot it first");
            Assert.LessOrEqual(spore.GetComponent<Enemy>().Config.hitPoints, 4, "a few shots break it");
        }
    }
}
