using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using Wave = Game.LevelDefinition.Wave;
using Layer = Game.LevelDefinition.Layer;
using CloudLayer = Game.LevelDefinition.CloudLayer;
using Difficulty = Game.LevelDefinition.Difficulty;
using Attack = Game.BossConfig.Attack;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 1, Earth: from Earth orbit to the far side of the Moon, five levels, each harder than the one before
    /// (tougher enemies and more of them), ending with Captain Grax.
    /// </summary>
    public static class SectorOne
    {
        /// <summary>The enemies and items the levels are made of.</summary>
        public struct Cast
        {
            public Enemy Scout, Diver, Gunship, Raider, Orb, Boss;
            public Pickup Power, Wingmen;
        }

        internal const float Forever = 100000f;
        const string Art = Root + "/Art";

        public static LevelCatalog Build(DisplayConfig display, Cast cast)
        {
            var levels = new[]
            {
                Level("Level01", "LEVEL 1", "Earth orbit - to the Moon", Hard(1f, 1f, 1f), 2f, Level1Waves(cast),
                    Pay(1f, 400), Built(1f, 1f)),
                Level("Level02", "LEVEL 2", "High orbit - the satellite graveyard", Hard(1.15f, 1.05f, 1.1f), 2f,
                    Level2Waves(cast), Pay(1.15f, 600), Built(1.1f, 1f)),
                Level("Level03", "LEVEL 3", "The wreck of a Planet Vega cruiser", Hard(1.3f, 1.1f, 1.2f), 2f,
                    Level3Waves(cast), Pay(1.3f, 800), Built(1.25f, 1.1f)),
                Level("Level04", "LEVEL 4", "Lunar approach - enemy outposts", Hard(1.45f, 1.15f, 1.3f), 2f,
                    Level4Waves(cast), Pay(1.45f, 1000), Built(1.4f, 1.2f)),
                // Owner playtests: L5 got easy once powered up: 7 power items (was 8). Health x1.6 or 6 items left a test run
                // under-powered, so health stays x1.5.
                Level("Level05", "LEVEL 5", "Far side of the Moon - Captain Grax", Level5Difficulty, 4f, Level5Waves(cast),
                    Pay(1.6f, 1500), Level5Strength)
            };
            // Developer level (owner request): Level 5 from just before Captain Grax, powered up as a good run arrives.
            // It pays nothing, so it can't be used to farm gold.
            LevelDefinition bossTest = Level("LevelBossTest", "BOSS TEST", "Developer level - Captain Grax",
                Level5Difficulty, 4f, Level5Waves(cast), Pay(0f, 0), Level5Strength);
            bossTest.startTime = 131f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;

            // Scenery art is regenerated on every build, so it is always reassigned.
            var stars = new Stars(display);
            Level1Scenery(levels[0], display, stars);
            Level2Scenery(levels[1], display, stars);
            Level3Scenery(levels[2], display, stars);
            Level4Scenery(levels[3], display, stars);
            Level5Scenery(levels[4], display, stars);
            Level5Scenery(bossTest, display, stars);
            // Grax's fight (Level 5, its boss test) drops the faded moon surface: it looked out of place over the
            // painted sky (owner, 2026-12-11).
            foreach (LevelDefinition level in levels.Take(5).Append(bossTest))
                PaintedSkies.Use(level, display, PaintedSkies.Sector1,
                    dropPlanets: level == levels[4] || level == bossTest);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            EditorUtility.SetDirty(bossTest);

            var catalog = Data<LevelCatalog>("Levels", _ => { });
            catalog.levels = levels;
            catalog.allLevelsOpen = true; // owner request: pick any level from the pause menu while playtesting
            catalog.bossTests = new[] { bossTest };
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        internal static Difficulty Hard(float health, float bulletSpeed, float fireRate) =>
            new() { health = health, bulletSpeed = bulletSpeed, fireRate = fireRate };

        static Difficulty Level5Difficulty => Hard(1.5f, 1.2f, 1.4f);

        /// <summary>The ship strength a level is built for: firepower and toughness (1 = no upgrades).</summary>
        internal static (float offence, float defence) Built(float offence, float defence) => (offence, defence);

        static (float offence, float defence) Level5Strength => Built(1.6f, 1.3f);

        /// <summary>What a level pays: its gold scale (on every kill) and its first-win bonus.</summary>
        internal static (float scale, int win) Pay(float goldScale, int winGold) => (goldScale, winGold);

        internal static LevelDefinition Level(string asset, string title, string subtitle, Difficulty difficulty, float completeDelay,
            Wave[] waves, (float scale, int win) pay, (float offence, float defence) built) =>
            Data<LevelDefinition>(asset, c =>
        {
            c.title = title;
            c.subtitle = subtitle;
            c.difficulty = difficulty;
            c.completeDelay = completeDelay;
            c.waves = waves;
            c.goldScale = pay.scale;
            c.winGold = pay.win;
            c.expectedOffence = built.offence;
            c.expectedDefence = built.defence;
        });

        // ------------------------------------------------------------------------------------------ Captain Grax

        // Grax-Horn is a giant almost as wide as the screen. Its picture is 512 px; the points below are measured on
        // it, in pixels from the top left, and turned into world units from the boss centre.
        const float GraxScale = 1.2f, GraxPictureCentre = 256f;
        static Vector2 OnGrax(float px, float py) =>
            new Vector2(px - GraxPictureCentre, GraxPictureCentre - py) * (GraxScale / ProceduralArt.PixelsPerUnit);
        static Vector2 GraxCore => OnGrax(256f, 224f);
        static Vector2 GraxMouth => OnGrax(256f, 405f);
        static Vector2[] GraxCannons => new[] { OnGrax(80.5f, 470f), OnGrax(430.5f, 470f) };

        /// <summary>The giant picture; only the glowing reactor core in its chest can be hit.</summary>
        internal static BossLook GraxHornLook() => new()
        {
            Sprite = ProceduralArt.Load($"{Art}/Sprites/boss_grax_horn_giant.png"),
            Scale = GraxScale,
            Core = GraxCore,
            CoreRadius = 58f / ProceduralArt.PixelsPerUnit * GraxScale, // the orange disc and its bronze ring
            Warnings = new[] { GraxMouth, GraxCannons[0], GraxCannons[1] },
            WarningSize = 3f,
            ExplosionScale = 6f
        };

        public static EnemyConfig GraxHornBody() => Data<EnemyConfig>("BossGraxHorn", c =>
        {
            c.hitPoints = 600; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0f; c.gold = 1500;
            c.bulletPrefab = null;
        });

        /// <summary>
        /// Grax-Horn, the bull-beast: arm cannons (fans, streams) and a furnace mouth (rings, spirals); it launches
        /// beasts from its cannons. Three phases, each faster and denser.
        /// </summary>
        public static BossConfig GraxHornAttacks(Bullet bullet, Enemy scout, Enemy diver, Enemy raider)
        {
            Vector2[] arms = GraxCannons;
            var mouth = new[] { GraxMouth };
            Attack Fan(int count, float angle, float speed, int volleys, float gap, float telegraph, float pause) => new()
            {
                kind = BossAttackKind.AimedFan, count = count, angle = angle, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = arms, telegraph = telegraph, pauseAfter = pause
            };
            Attack Ring(int count, float twist, float speed, int volleys, float gap, float telegraph, float pause,
                Vector2[] from) => new()
            {
                kind = BossAttackKind.Ring, count = count, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = from, telegraph = telegraph, pauseAfter = pause
            };
            Attack Summon(Enemy enemy, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = volleys, volleyGap = gap, muzzles = arms,
                pauseAfter = pause, summon = enemy
            };

            return Data<BossConfig>("BossGraxHornAttacks", c =>
            {
                c.pilotName = "CAPTAIN GRAX";
                c.machineName = "GRAX-HORN";
                // Starts fully above the screen; hovers with its top at the screen edge and its core just below the boss bar.
                c.entryHeight = 19.5f; c.hoverHeight = 8f; c.entrySpeed = 2.5f;
                // Too big to swing far: a slow sway keeps its core moving.
                c.swayAmplitude = 1.2f; c.swayFrequency = 0.5f;
                c.bulletPrefab = bullet; c.bulletDamage = 1; c.bulletPrewarm = 400; c.phaseChangePause = 1.4f;
                c.blasts = 24; c.blastArea = new Vector2(5.5f, 4f); c.finalBlastScale = 5f;
                c.phases = new[]
                {
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, moveScale = 1f, attacks = new[]
                        {
                            // Owner playtest: attacks came too close together to dodge. Fewer bullets per volley,
                            // fewer volleys and longer pauses, so one pattern has thinned out before the next arrives.
                            Fan(5, 50f, 5.5f, 2, 0.45f, 0.6f, 1.4f),
                            Ring(12, 15f, 4f, 3, 0.5f, 0.6f, 1.6f, mouth),
                            Summon(scout, 2, 0.6f, 1.2f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.66f, moveScale = 1.4f, attacks = new[]
                        {
                            Ring(5, 14f, 4.2f, 18, 0.16f, 0.5f, 1.4f, mouth),
                            Fan(6, 60f, 6f, 2, 0.6f, 0.5f, 1.4f),
                            Summon(diver, 1, 0f, 1.2f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.33f, moveScale = 1.9f, attacks = new[]
                        {
                            Ring(12, 12f, 4.4f, 3, 0.5f, 0.5f, 1.2f, mouth),
                            Fan(3, 24f, 7f, 4, 0.3f, 0.5f, 1.2f),
                            // Twin spirals from the arms: dense but with clear lanes.
                            Ring(3, -24f, 4.6f, 12, 0.22f, 0.5f, 1.6f, arms),
                            Summon(raider, 1, 0f, 1.2f)
                        }
                    }
                };
            });
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>Collects waves: time, enemy, count, seconds between them, first x (-1..1), x step, reward.</summary>
        internal sealed class Waves
        {
            readonly List<Wave> _waves = new();

            public void Add(float time, Enemy enemy, int count, float interval, float x, float xStep = 0f,
                Pickup reward = null, bool fromMoon = false) =>
                _waves.Add(new Wave
                {
                    time = time, enemy = enemy, count = count, interval = interval, x = x, xStep = xStep, reward = reward,
                    fromMoon = fromMoon
                });

            /// <summary>In time order (OrderBy keeps the order of waves added at the same time).</summary>
            public Wave[] ToArray() => _waves.OrderBy(w => w.time).ToArray();
        }

        // Rewards (power, wingmen) drop from waves destroyed completely.

        static Wave[] Level1Waves(Cast c)
        {
            var w = new Waves();
            // Warm up: scouts only.
            w.Add(3, c.Scout, 1, 0, 0f);
            w.Add(8, c.Scout, 2, 1.2f, -0.5f, 1f);
            w.Add(15, c.Scout, 3, 1f, -0.6f, 0.6f, c.Power);
            w.Add(23, c.Scout, 4, 0.9f, 0.7f, -0.45f);
            w.Add(32, c.Scout, 3, 0.6f, -0.7f, 0.15f);
            w.Add(34, c.Scout, 3, 0.6f, 0.7f, -0.15f);
            w.Add(44, c.Scout, 5, 0.8f, -0.8f, 0.4f, c.Power);
            // The diver arrives, alone first.
            w.Add(56, c.Diver, 1, 0, 0f);
            w.Add(62, c.Diver, 2, 1.6f, -0.6f, 1.2f);
            w.Add(70, c.Diver, 3, 1.2f, -0.7f, 0.7f, c.Wingmen);
            w.Add(80, c.Scout, 4, 1f, -0.6f, 0.4f);
            w.Add(83, c.Diver, 2, 2f, 0.5f, -1f);
            w.Add(94, c.Scout, 6, 0.7f, -0.8f, 0.32f, c.Power);
            w.Add(104, c.Diver, 4, 1f, 0.75f, -0.5f);
            w.Add(112, c.Scout, 3, 0.8f, -0.3f, 0.3f);
            w.Add(114, c.Diver, 2, 1.5f, -0.8f, 1.6f);
            // The gunship arrives.
            w.Add(128, c.Gunship, 1, 0, 0f, 0f, c.Power);
            w.Add(142, c.Scout, 4, 1f, 0.8f, -0.5f);
            w.Add(152, c.Gunship, 1, 0, -0.45f);
            w.Add(160, c.Diver, 3, 1.3f, 0.6f, -0.2f);
            w.Add(170, c.Scout, 6, 0.6f, -0.75f, 0.3f, c.Power);
            w.Add(180, c.Gunship, 2, 3f, -0.55f, 1.1f, c.Wingmen);
            // Everything together.
            w.Add(196, c.Scout, 5, 0.7f, 0.8f, -0.4f);
            w.Add(204, c.Diver, 5, 0.9f, -0.8f, 0.4f);
            w.Add(214, c.Gunship, 1, 0, 0.3f);
            w.Add(216, c.Scout, 4, 1.2f, -0.8f, 0.15f, c.Power);
            w.Add(228, c.Diver, 3, 0.7f, -0.2f, 0.2f);
            w.Add(232, c.Scout, 6, 0.6f, 0.75f, -0.3f);
            w.Add(242, c.Gunship, 1, 0, -0.6f, 0f, c.Power);
            w.Add(245, c.Gunship, 1, 0, 0.6f);
            w.Add(256, c.Diver, 4, 1.2f, 0.7f, -0.45f);
            // Finale.
            w.Add(266, c.Scout, 8, 0.5f, -0.85f, 0.24f, c.Power);
            w.Add(272, c.Diver, 6, 0.9f, 0.8f, -0.32f);
            w.Add(278, c.Gunship, 1, 0, 0f, 0f, c.Wingmen);
            w.Add(284, c.Scout, 8, 0.6f, 0.85f, -0.24f);
            w.Add(292, c.Gunship, 2, 2f, -0.5f, 1f);
            w.Add(296, c.Scout, 4, 1f, -0.4f, 0.27f);
            return w.ToArray();
        }

        static Wave[] Level2Waves(Cast c)
        {
            var w = new Waves();
            // A busier opening than Level 1's.
            w.Add(3, c.Scout, 3, 0.8f, -0.5f, 0.5f);
            w.Add(9, c.Scout, 4, 0.7f, 0.7f, -0.45f, c.Power);
            w.Add(16, c.Diver, 2, 1f, -0.6f, 1.2f);
            w.Add(22, c.Scout, 5, 0.6f, -0.8f, 0.4f, c.Power);
            w.Add(30, c.Diver, 3, 0.9f, 0.7f, -0.7f);
            w.Add(36, c.Scout, 4, 0.5f, -0.7f, 0.15f);
            w.Add(38, c.Scout, 4, 0.5f, 0.7f, -0.15f);
            // The raider arrives: alone, then in pairs.
            w.Add(48, c.Raider, 1, 0, 0f, 0f, c.Power);
            w.Add(58, c.Raider, 2, 1.5f, -0.6f, 1.2f);
            w.Add(66, c.Scout, 6, 0.5f, -0.85f, 0.34f);
            w.Add(74, c.Raider, 2, 0.8f, 0.7f, -1.4f, c.Wingmen);
            w.Add(82, c.Diver, 4, 0.8f, -0.75f, 0.5f);
            w.Add(90, c.Scout, 6, 0.6f, 0.8f, -0.32f, c.Power);
            w.Add(100, c.Gunship, 1, 0, -0.4f);
            w.Add(104, c.Raider, 2, 1f, 0.6f, -1.2f);
            w.Add(114, c.Diver, 5, 0.7f, 0.8f, -0.4f);
            w.Add(124, c.Scout, 8, 0.45f, -0.85f, 0.24f, c.Power);
            w.Add(134, c.Raider, 3, 1f, -0.7f, 0.7f);
            w.Add(146, c.Gunship, 2, 2.5f, -0.5f, 1f, c.Power);
            w.Add(152, c.Scout, 5, 0.6f, 0f);
            w.Add(162, c.Diver, 4, 0.6f, -0.8f, 0.55f);
            w.Add(170, c.Raider, 4, 1.2f, -0.75f, 0.5f, c.Wingmen);
            w.Add(182, c.Scout, 6, 0.5f, 0.85f, -0.34f);
            w.Add(186, c.Diver, 3, 0.8f, -0.6f, 0.6f);
            w.Add(196, c.Gunship, 1, 0, 0.45f, 0f, c.Power);
            w.Add(200, c.Raider, 2, 1f, -0.7f, 0.4f);
            w.Add(212, c.Scout, 8, 0.4f, -0.85f, 0.24f);
            w.Add(218, c.Diver, 5, 0.6f, 0.8f, -0.4f);
            w.Add(228, c.Raider, 3, 0.8f, 0.7f, -0.7f, c.Power);
            w.Add(238, c.Gunship, 2, 1.5f, -0.6f, 1.2f);
            w.Add(246, c.Scout, 6, 0.5f, 0.85f, -0.34f);
            // Finale.
            w.Add(258, c.Raider, 4, 0.7f, -0.75f, 0.5f, c.Power);
            w.Add(264, c.Diver, 6, 0.7f, 0.8f, -0.32f);
            w.Add(272, c.Gunship, 1, 0, 0f, 0f, c.Wingmen);
            w.Add(276, c.Scout, 10, 0.4f, -0.85f, 0.19f);
            w.Add(284, c.Raider, 4, 0.8f, 0.75f, -0.5f);
            w.Add(292, c.Gunship, 2, 2f, -0.5f, 1f);
            return w.ToArray();
        }

        static Wave[] Level3Waves(Cast c)
        {
            var w = new Waves();
            // The first item comes from a wave that can be destroyed at power 1.
            w.Add(3, c.Scout, 4, 0.6f, -0.6f, 0.4f, c.Power);
            w.Add(8, c.Raider, 2, 1f, -0.5f, 1f);
            w.Add(16, c.Diver, 3, 0.8f, 0.7f, -0.7f);
            w.Add(22, c.Scout, 6, 0.5f, -0.85f, 0.34f, c.Power);
            w.Add(30, c.Raider, 3, 0.9f, 0.7f, -0.7f);
            // The orb mine arrives: turning rings of bullets.
            w.Add(42, c.Orb, 1, 0, 0f, 0f, c.Power);
            w.Add(52, c.Scout, 6, 0.5f, 0.85f, -0.34f);
            w.Add(56, c.Orb, 2, 1.5f, -0.55f, 1.1f);
            w.Add(66, c.Diver, 4, 0.7f, -0.8f, 0.5f);
            w.Add(72, c.Raider, 2, 0.8f, 0.6f, -1.2f, c.Wingmen);
            w.Add(80, c.Orb, 3, 1.2f, -0.7f, 0.7f);
            w.Add(88, c.Scout, 8, 0.4f, -0.85f, 0.24f, c.Power);
            w.Add(98, c.Gunship, 1, 0, 0.4f);
            w.Add(100, c.Orb, 2, 1f, -0.7f, 0.4f);
            w.Add(110, c.Raider, 3, 0.8f, -0.7f, 0.7f);
            w.Add(118, c.Diver, 5, 0.6f, 0.8f, -0.4f, c.Power);
            w.Add(128, c.Orb, 4, 1f, -0.75f, 0.5f);
            w.Add(134, c.Scout, 6, 0.5f, 0.85f, -0.34f);
            w.Add(144, c.Gunship, 2, 2f, -0.55f, 1.1f, c.Power);
            w.Add(150, c.Raider, 2, 1f, 0f);
            w.Add(160, c.Orb, 3, 0.8f, 0.7f, -0.7f);
            w.Add(164, c.Diver, 4, 0.6f, -0.8f, 0.55f);
            w.Add(174, c.Scout, 10, 0.35f, -0.85f, 0.19f, c.Wingmen);
            w.Add(184, c.Raider, 4, 0.8f, -0.75f, 0.5f);
            w.Add(194, c.Gunship, 1, 0, -0.45f, 0f, c.Power);
            w.Add(196, c.Orb, 2, 1f, 0.5f, 0.2f);
            w.Add(206, c.Diver, 6, 0.6f, 0.8f, -0.32f);
            w.Add(214, c.Scout, 8, 0.4f, -0.85f, 0.24f);
            w.Add(222, c.Raider, 3, 0.8f, 0.7f, -0.7f, c.Power);
            w.Add(230, c.Orb, 4, 0.8f, -0.75f, 0.5f);
            w.Add(238, c.Gunship, 2, 2f, 0.5f, -1f);
            w.Add(248, c.Diver, 5, 0.5f, -0.8f, 0.4f);
            // Finale.
            w.Add(258, c.Scout, 10, 0.35f, 0.85f, -0.19f, c.Power);
            w.Add(264, c.Raider, 4, 0.7f, -0.75f, 0.5f);
            w.Add(270, c.Orb, 4, 0.8f, -0.6f, 0.4f);
            w.Add(276, c.Gunship, 1, 0, 0f, 0f, c.Wingmen);
            w.Add(282, c.Diver, 6, 0.6f, -0.8f, 0.32f);
            w.Add(288, c.Raider, 4, 0.7f, 0.75f, -0.5f);
            w.Add(294, c.Gunship, 2, 2f, -0.5f, 1f);
            return w.ToArray();
        }

        static Wave[] Level4Waves(Cast c)
        {
            var w = new Waves();
            // Everything, from the start, in bigger groups (heavy shooters thinned after the beatability tests).
            w.Add(3, c.Scout, 6, 0.5f, -0.85f, 0.34f, c.Power);
            w.Add(8, c.Raider, 2, 0.8f, 0.6f, -1.2f);
            w.Add(14, c.Diver, 4, 0.6f, -0.8f, 0.5f);
            w.Add(20, c.Orb, 2, 1f, -0.5f, 1f, c.Power);
            w.Add(28, c.Scout, 8, 0.4f, 0.85f, -0.24f);
            w.Add(34, c.Raider, 2, 0.8f, -0.6f, 1.2f);
            w.Add(42, c.Gunship, 1, 0, 0f, 0f, c.Power);
            w.Add(46, c.Diver, 5, 0.5f, 0.8f, -0.4f);
            w.Add(56, c.Orb, 2, 0.8f, -0.6f, 1.2f);
            w.Add(60, c.Scout, 8, 0.4f, -0.85f, 0.24f, c.Wingmen);
            w.Add(70, c.Raider, 3, 0.8f, 0.7f, -0.7f);
            w.Add(78, c.Gunship, 2, 1.5f, -0.55f, 1.1f);
            w.Add(84, c.Diver, 6, 0.5f, -0.8f, 0.32f, c.Power);
            w.Add(94, c.Orb, 2, 0.8f, 0.6f, -1.2f);
            w.Add(98, c.Scout, 6, 0.4f, -0.85f, 0.34f);
            w.Add(106, c.Raider, 4, 0.7f, -0.75f, 0.5f, c.Power);
            w.Add(116, c.Gunship, 1, 0, 0.45f);
            w.Add(120, c.Diver, 5, 0.5f, -0.8f, 0.4f);
            w.Add(128, c.Orb, 2, 0.8f, -0.6f, 1.2f);
            w.Add(134, c.Scout, 10, 0.35f, 0.85f, -0.19f, c.Power);
            w.Add(144, c.Raider, 4, 0.7f, -0.8f, 0.4f);
            w.Add(152, c.Gunship, 1, 0, -0.4f);
            w.Add(154, c.Gunship, 1, 0, 0.4f, 0f, c.Wingmen);
            w.Add(164, c.Diver, 6, 0.5f, 0.8f, -0.32f);
            w.Add(170, c.Orb, 2, 0.7f, -0.6f, 1.2f);
            w.Add(178, c.Scout, 10, 0.35f, -0.85f, 0.19f, c.Power);
            w.Add(188, c.Raider, 3, 0.6f, 0.7f, -0.7f);
            w.Add(196, c.Gunship, 2, 1.5f, -0.55f, 1.1f);
            w.Add(202, c.Diver, 6, 0.5f, -0.8f, 0.32f);
            w.Add(210, c.Orb, 3, 0.7f, 0.7f, -0.7f, c.Power);
            w.Add(220, c.Scout, 8, 0.35f, 0.85f, -0.24f);
            w.Add(224, c.Raider, 3, 0.7f, -0.7f, 0.7f);
            w.Add(234, c.Gunship, 1, 0, -0.3f);
            w.Add(244, c.Diver, 8, 0.45f, 0.85f, -0.24f);
            // Finale.
            w.Add(254, c.Orb, 3, 0.6f, -0.7f, 0.7f, c.Power);
            w.Add(260, c.Scout, 12, 0.3f, -0.85f, 0.155f);
            w.Add(266, c.Raider, 4, 0.6f, 0.8f, -0.4f, c.Wingmen);
            w.Add(274, c.Gunship, 1, 0, -0.4f);
            w.Add(280, c.Diver, 8, 0.45f, -0.85f, 0.24f);
            w.Add(286, c.Orb, 2, 0.6f, 0.6f, -1.2f);
            w.Add(292, c.Gunship, 2, 1.2f, -0.6f, 1.2f);
            return w.ToArray();
        }

        static Wave[] Level5Waves(Cast c)
        {
            var w = new Waves();
            // A hard run over the Moon that can be powered up for the boss: light waves with items first, then more heavy
            // shooters per minute than Level 4. Seven power items (was eight: the owner found the run too easy once powered;
            // with six, a test run could not power up).
            w.Add(3, c.Scout, 5, 0.5f, -0.8f, 0.4f, c.Power);
            w.Add(8, c.Diver, 3, 0.6f, 0.6f, -0.6f);
            w.Add(11, c.Raider, 2, 0.8f, 0.6f, -1.2f);
            w.Add(13, c.Scout, 5, 0.5f, 0.8f, -0.4f, c.Power);
            w.Add(19, c.Raider, 2, 0.8f, -0.6f, 1.2f);
            w.Add(25, c.Diver, 4, 0.5f, -0.75f, 0.5f, c.Power);
            w.Add(31, c.Orb, 3, 1f, -0.6f, 0.6f);
            w.Add(37, c.Scout, 8, 0.4f, -0.85f, 0.24f, c.Power);
            w.Add(44, c.Gunship, 1, 0, 0f);
            w.Add(47, c.Raider, 4, 0.7f, 0.75f, -0.5f, c.Wingmen);
            w.Add(55, c.Diver, 6, 0.45f, 0.8f, -0.32f);
            w.Add(61, c.Orb, 3, 0.8f, 0.6f, -0.6f, c.Power);
            w.Add(67, c.Scout, 8, 0.35f, -0.85f, 0.24f);
            w.Add(74, c.Raider, 4, 0.6f, -0.75f, 0.5f);
            w.Add(80, c.Gunship, 2, 1.5f, -0.55f, 1.1f, c.Power);
            w.Add(88, c.Diver, 6, 0.45f, -0.8f, 0.32f);
            w.Add(93, c.Orb, 4, 0.7f, -0.75f, 0.5f);
            w.Add(99, c.Scout, 10, 0.3f, 0.85f, -0.19f);
            w.Add(107, c.Raider, 4, 0.6f, 0.75f, -0.5f);
            w.Add(112, c.Diver, 6, 0.4f, -0.8f, 0.32f);
            w.Add(117, c.Orb, 3, 0.8f, -0.6f, 0.6f, c.Wingmen);
            w.Add(122, c.Gunship, 2, 1.5f, -0.5f, 1f);
            w.Add(124, c.Scout, 8, 0.3f, -0.85f, 0.24f, c.Power);
            // Captain Grax.
            w.Add(135, c.Boss, 1, 0, 0f);
            return w.ToArray();
        }

        // ------------------------------------------------------------------------------------------ scenery

        /// <summary>The two star layers every level shares.</summary>
        internal sealed class Stars
        {
            public readonly Layer Far, Near;

            public Stars(DisplayConfig display)
            {
                int w = display.referenceWidth, h = display.referenceHeight;
                Far = new Layer
                {
                    sprite = ProceduralArt.Stars("stars_far", w, h, 520, 0.55f, false, 42), repeat = true, speed = 0.25f,
                    scale = 1f, tint = Color.white, sortingOrder = FarStarsOrder, visibleUntil = Forever, fadeTime = 1f
                };
                Near = new Layer
                {
                    sprite = ProceduralArt.Stars("stars_near", w, h, 2600, 1f, false, 77), repeat = true, speed = 0.7f,
                    scale = 1f, tint = Color.white, sortingOrder = NearStarsOrder, visibleUntil = Forever, fadeTime = 1f
                };
            }
        }

        /// <summary>A picture that drifts down through the screen, its top edge entering at <paramref name="arrive"/> seconds.</summary>
        internal static Layer Landmark(Sprite sprite, DisplayConfig display, float x, float arrive, float speed, float scale,
            Color tint, int order)
        {
            float top = display.WorldHeight / 2f + sprite.bounds.extents.y * scale;
            return new Layer
            {
                sprite = sprite, start = new Vector2(x, top + speed * arrive), speed = speed, scale = scale, tint = tint,
                sortingOrder = order, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
            };
        }

        internal static Gradient Sky(params string[] colours)
        {
            var keys = new GradientColorKey[colours.Length];
            for (int i = 0; i < colours.Length; i++) keys[i] = new GradientColorKey(Hex(colours[i]), i / (colours.Length - 1f));
            var sky = new Gradient();
            sky.SetKeys(keys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return sky;
        }

        static Sprite[] Nebulae => Numbered($"{Art}/Backgrounds/nebula_", 4);
        internal static Sprite[] Asteroids => Numbered($"{Art}/Backgrounds/asteroid_", 4);
        static Sprite[] Debris => Numbered($"{Art}/Backgrounds/debris_", 4);

        internal static CloudLayer Nebula(int count, float alpha, Color tint, float from) => new()
        {
            sprites = Nebulae, count = count, speed = 0.3f, alpha = alpha, sortingOrder = NebulaOrder,
            scaleRange = new Vector2(3f, 4f), tint = tint, visibleFrom = from, visibleUntil = Forever, fadeTime = 25f
        };

        internal static CloudLayer Rocks(Sprite[] sprites, bool near, int count, float from, float until, float fade) => new()
        {
            sprites = sprites, count = count, speed = near ? 2.6f : 1.3f, alpha = 1f,
            sortingOrder = near ? NearRockOrder : FarRockOrder,
            scaleRange = near ? new Vector2(0.9f, 1.3f) : new Vector2(0.45f, 0.7f),
            tint = near ? new Color(0.55f, 0.57f, 0.66f) : new Color(0.32f, 0.34f, 0.44f), spin = near ? 20f : 12f,
            visibleFrom = from, visibleUntil = until, fadeTime = fade
        };

        static readonly Color BlueNebula = new(0.5f, 0.52f, 0.78f);
        static readonly Color VioletNebula = new(0.55f, 0.4f, 0.75f);
        static readonly Color DimMoon = new(0.5f, 0.52f, 0.6f);
        static readonly Color EnemyStructure = new(0.5f, 0.5f, 0.6f);

        static void Level1Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite earth = ProceduralArt.CutOutSky($"{Art}/Backgrounds/earth_orbit.png", "earth_planet");
            Sprite station = ProceduralArt.Load($"{Art}/Sprites/orbital_station.png");
            Sprite moon = ProceduralArt.Load($"{Art}/Backgrounds/moon.png");
            float bottom = -display.WorldHeight / 2f;
            const float moonSpeed = 0.16f;
            level.layers = new[]
            {
                stars.Far, stars.Near,
                // The ship launches over Earth, which slowly sinks out of view.
                new Layer { sprite = earth, start = new Vector2(0f, bottom + 3.2f), speed = 0.12f, scale = 2.4f,
                    tint = SceneryTint, sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f },
                // The orbital station the ship takes off from.
                new Layer { sprite = station, start = new Vector2(0f, -7.4f), speed = 1.1f, scale = 1.6f,
                    tint = SceneryTint, sortingOrder = LandmarkOrder, visibleFrom = 0f, visibleUntil = 40f, fadeTime = 1f },
                // The Moon rises over the last part of the level.
                new Layer { sprite = moon, start = new Vector2(2.5f, 3f + moonSpeed * 300f), speed = moonSpeed, scale = 2.6f,
                    tint = DimMoon, sortingOrder = PlanetOrder, visibleFrom = 170f, visibleUntil = Forever, fadeTime = 1f }
            };
            level.clouds = new[]
            {
                // Dim and bluish so they stay far back and enemy bullets stand out against them.
                Nebula(2, 0.32f, BlueNebula, 30f),
                // An asteroid belt in the middle of the level: a dim far layer and a near layer.
                Rocks(Asteroids, false, 6, 85f, 215f, 15f),
                Rocks(Asteroids, true, 4, 110f, 200f, 10f)
            };
            // Deep blue lit by Earth at the start, darkening to violet-black near the Moon.
            level.sky = Sky("#0C1636", "#080D24", "#0A0820", "#050410");
        }

        static void Level2Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite earth = ProceduralArt.Load($"{Art}/Backgrounds/earth_planet.png");
            float bottom = -display.WorldHeight / 2f;
            level.layers = new[]
            {
                stars.Far, stars.Near,
                // Earth, further away now, sinking out of view at the bottom.
                new Layer { sprite = earth, start = new Vector2(-1.5f, bottom + 1.2f), speed = 0.05f, scale = 1.6f,
                    tint = SceneryTint, sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f }
            };
            level.clouds = new[]
            {
                Nebula(2, 0.28f, BlueNebula, 0f),
                // Dead satellites drifting and turning: a dim far layer all level, a near layer in the middle.
                Rocks(Debris, false, 5, 0f, Forever, 5f),
                Rocks(Debris, true, 3, 60f, 240f, 10f)
            };
            level.sky = Sky("#0A1230", "#080E26", "#060A1C");
        }

        static void Level3Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite hull = ProceduralArt.Load($"{Art}/Backgrounds/derelict_hull.png");
            Sprite moon = ProceduralArt.Load($"{Art}/Backgrounds/moon.png");
            level.layers = new[]
            {
                stars.Far, stars.Near,
                // The broken Zharuun cruiser drifts past in the middle of the level.
                Landmark(hull, display, 2.4f, 70f, 0.6f, 1.8f, EnemyStructure, LandmarkOrder),
                // The Moon, still small, appears near the end.
                Landmark(moon, display, -3f, 215f, 0.12f, 1.3f, DimMoon, PlanetOrder)
            };
            level.clouds = new[]
            {
                // A violet gas cloud fills this stretch of space.
                Nebula(4, 0.38f, VioletNebula, 0f),
                Rocks(Debris, false, 3, 0f, 120f, 10f),
                Rocks(Asteroids, false, 5, 150f, Forever, 15f),
                Rocks(Asteroids, true, 3, 190f, 270f, 10f)
            };
            level.sky = Sky("#0E0A26", "#0B0820", "#08061A");
        }

        static void Level4Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite moon = ProceduralArt.Load($"{Art}/Backgrounds/moon.png");
            Sprite[] outposts = Numbered($"{Art}/Backgrounds/outpost_", 2);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                // The Moon fills the sky and sinks slowly as the ship closes in.
                new Layer { sprite = moon, start = new Vector2(3.6f, 7f), speed = 0.05f, scale = 3f,
                    tint = new Color(0.3f, 0.32f, 0.4f), sortingOrder = PlanetOrder, visibleFrom = 0f,
                    visibleUntil = Forever, fadeTime = 1f },
                // Zharuun outposts guarding the way.
                Landmark(outposts[0], display, -3f, 30f, 0.9f, 1.6f, EnemyStructure, LandmarkOrder),
                Landmark(outposts[1], display, 3.2f, 130f, 0.9f, 1.6f, EnemyStructure, LandmarkOrder),
                Landmark(outposts[0], display, -2.6f, 230f, 0.9f, 1.6f, EnemyStructure, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(2, 0.25f, BlueNebula, 0f),
                Rocks(Asteroids, false, 4, 0f, Forever, 5f),
                Rocks(Debris, true, 2, 80f, 200f, 10f)
            };
            level.sky = Sky("#0A0C20", "#080918", "#06060F");
        }

        static void Level5Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            // Grax's base sits in the big crater; it passes under the ship as the boss arrives.
            Sprite surface = ProceduralArt.FadeEdges($"{Art}/Backgrounds/moon_surface.png", "moon_surface_faded", 36);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Landmark(surface, display, 0f, 77f, 0.18f, 2.1f, new Color(0.34f, 0.36f, 0.44f), PlanetOrder)
            };
            level.clouds = new[]
            {
                Rocks(Asteroids, false, 4, 0f, Forever, 5f)
            };
            // The far side: the darkest sky of the sector.
            level.sky = Sky("#07070F", "#060610", "#050309");
        }
    }
}
