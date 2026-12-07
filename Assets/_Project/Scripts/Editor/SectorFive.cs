using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Layer = Game.LevelDefinition.Layer;
using Wave = Game.LevelDefinition.Wave;
using Serpent = Game.EditorTools.SectorThree.Serpent;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 5, Zharuun's frontier: Admiral Blaki's saucer fleet (owner: UFO disks, pink as in his drawing) with the
    /// Empire's throne world far away, bigger each level. Shots are orange. Levels 21 and 22 so far.
    /// </summary>
    public static partial class SectorFive
    {
        const string Art = Root + "/Art";

        /// <summary>The Sector 5 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Disklet, Beamer, Tractor;
            /// <summary>The same fighter on its three attack runs.</summary>
            public Enemy RaptorStrafe, RaptorDive, RaptorLoop;
            public Serpent Arc, Hook, Low, Zig;
            public Bullet Bullet;

            public static Cast Build(Bullet shot) => new()
            {
                Bullet = shot,
                Disklet = DiskletPrefab(shot),
                Beamer = BeamerPrefab(),
                Tractor = TractorPrefab(shot),
                // Attack runs are written coming in on the left; a wave on the right half mirrors them.
                RaptorStrafe = RaptorPrefab("Strafe", shot, P(-9.2f, 12f), P(-3f, 9f), P(1.5f, 3.5f), P(4.5f, 0f),
                    P(5.5f, 4f), P(9.2f, 9f)),
                RaptorDive = RaptorPrefab("Dive", shot, P(-4f, 15f), P(-3.5f, 8f), P(-1.5f, 2f), P(2f, -2f), P(5.5f, 0f),
                    P(9.2f, 6f)),
                RaptorLoop = RaptorPrefab("Loop", shot, P(-9.2f, 5f), P(-2f, 5.5f), P(3f, 8.5f), P(0.5f, 12f),
                    P(-3.5f, 9f), P(-1f, 4f), P(9.2f, 1.5f)),
                // Saucer convoys: wide arcs high up, then two paths through the ship's own space.
                Arc = Convoy("SaucerArc", shot, P(-9.2f, 11f), P(-2f, 11.5f), P(4f, 8f), P(2f, 4f), P(-3f, 4.5f),
                    P(-4f, 9f), P(0f, 13f), P(9.2f, 12f)),
                Hook = Convoy("SaucerHook", shot, P(-3f, 14.4f), P(-4f, 8f), P(-1f, 3f), P(3.5f, 2f), P(4.5f, 6f),
                    P(1f, 8f), P(-9.2f, 7f)),
                Low = Convoy("SaucerLow", shot, P(-9.2f, 2f), P(-4.5f, -1f), P(-1.5f, -6f), P(2f, -8f), P(5f, -5f),
                    P(9.2f, 0f)),
                Zig = Convoy("SaucerZig", shot, P(5f, 14.4f), P(-5f, 10f), P(5f, 5.5f), P(-5f, 1f), P(5f, -3.5f),
                    P(-9.2f, -8f))
            };
        }

        static Vector2 P(float x, float y) => SectorThree.P(x, y);

        /// <summary>A convoy: cargo saucers behind a lead saucer that fires.</summary>
        static Serpent Convoy(string name, Bullet shot, params Vector2[] points) =>
            SectorThree.SerpentPrefabs(name, "Saucer", "saucer", shot, (14, 22), (4, 4), c =>
            {
                c.firstShotDelay = 0.8f; c.shotInterval = 1.25f; c.bulletSpeed = 5.8f; c.spreadAngle = 40f;
            }, points);

        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>Fodder: little saucers that drift down in weaving lines, firing quick pairs.</summary>
        static Enemy DiskletPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyDisklet", c =>
            {
                c.hitPoints = 4; c.fallSpeed = 3.4f; c.swayAmplitude = 2.4f; c.swayFrequency = 1.8f; c.contactDamage = 2;
                c.specialCharge = 0.04f; c.gold = 7;
                c.firstShotDelay = 0.7f; c.shotInterval = 1.3f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 5.9f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = shot;
                c.burstCount = 2; c.burstGap = 0.18f;
            });
            const float scale = 0.9f;
            return SectorTwo.Prefab("EnemyDisklet", SectorTwo.Picture("enemy_disklet"), config, 0.4f * scale, 0.8f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    go.AddComponent<EnemyMovement>();
                    SectorTwo.Shooter(go, warning);
                    body.gameObject.AddComponent<Spin>();
                });
        }

        /// <summary>
        /// The Raptor, the dogfighter (owner: ships that move like fighters and shoot): swoops through on an attack run,
        /// banking into its turns and firing volleys of three as it passes.
        /// </summary>
        static Enemy RaptorPrefab(string run, Bullet shot, params Vector2[] points)
        {
            var config = Data<EnemyConfig>("EnemyRaptor", c =>
            {
                c.hitPoints = 9; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.07f; c.gold = 16;
                c.firstShotDelay = 0.55f; c.shotInterval = 0.85f; c.telegraphTime = 0.25f;
                c.bulletSpeed = 7f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 24f; c.bulletPrefab = shot;
            });
            SnakePathConfig path = Data<SnakePathConfig>($"RaptorRun{run}", c =>
            {
                c.points = points;
                c.speed = 8.5f;
            });
            const float scale = 1.15f;
            return SectorTwo.Prefab($"EnemyRaptor{run}", SectorTwo.Picture("enemy_raptor"), config, 0.4f * scale, 1.1f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<SnakeMovement>(), ("path", path));
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>The Beamer: hovers, marks the line below it, then fires an orange laser down it.</summary>
        static Enemy BeamerPrefab()
        {
            var config = Data<EnemyConfig>("EnemyBeamer", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 5f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 28;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("BeamerHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0f;
                c.strafeFrequency = 0f; c.maxCentreX = 5.5f; c.stayTime = 8f; c.leaveSpeed = 6f; c.leaveSink = 0.3f;
            });
            var attack = Data<BeamConfig>("BeamerBeam", c =>
            {
                c.firstDelay = 0.4f; c.warnTime = 0.85f; c.fireTime = 0.9f; c.pause = 1f;
            });
            Sprite line = ProceduralArt.WarningColumn("warning_beam", SectorTwo.BeamHitWidth, SectorTwo.ColumnLength,
                SectorTwo.BeamTaper);
            Sprite[] frames = ProceduralArt.Beam("beam_saucer", SectorTwo.BeamPictureWidth, SectorTwo.ColumnLength, 6,
                SectorTwo.BeamTaper, 0f, new[] { "#FFF1D6", "#FF8A1E", "#8A2A00" });
            const float scale = 1.35f, muzzle = 0.75f;
            return SectorTwo.Prefab("EnemyBeamer", SectorTwo.Picture("enemy_beamer"), config, 0.45f * scale, 1.6f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject beam = SectorTwo.BeamObject(go, frames, SectorTwo.BeamHitWidth, muzzle);
                    ColumnWarning column = SectorTwo.Column(go, line, SectorTwo.BeamHitWidth / 2f, muzzle, beam);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<BeamAttack>(), ("config", attack), ("column", column));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The Tractor: hovers and drags the ship up towards itself and its aimed shots.</summary>
        static Enemy TractorPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyTractor", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 30;
                c.firstShotDelay = 1.5f; c.shotInterval = 1.8f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 4; c.spreadAngle = 52f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("TractorHover", c =>
            {
                c.stopHeight = new Vector2(6f, 8.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0.6f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 4.5f; c.stayTime = 10f; c.leaveSpeed = 5f; c.leaveSink = 0.3f;
            });
            TractorConfig pull = Data<TractorConfig>("TractorPull", c =>
            {
                c.firstDelay = 0.5f; c.warnTime = 0.8f; c.pullTime = 2.4f; c.pause = 1.5f; c.halfWidth = 2.6f;
                c.length = 22f; c.pullSpeed = 4.2f;
            });
            Sprite cone = ProceduralArt.TractorCone("tractor_cone", pull.halfWidth, pull.length);
            const float scale = 1.4f;
            return SectorTwo.Prefab("EnemyTractor", SectorTwo.Picture("enemy_tractor"), config, 0.45f * scale, 1.7f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject picture = Child(go, "Cone", new Vector2(0f, -pull.length / 2f));
                    SpriteRenderer renderer = AddSprite(picture, cone, EnemyOrder - 3);
                    renderer.enabled = false;
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<TractorBeam>(), ("config", pull), ("cone", renderer));
                    SectorTwo.Shooter(go, warning);
                });
        }

        // ------------------------------------------------------------------------------------------ levels

        /// <summary>Adds levels 21 and 22 after Sector 4's in the catalog.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            var levels = new[]
            {
                Level("Level21", "LEVEL 21", "The frontier of Zharuun", Hard(3.5f, 1.63f, 2.5f), 2f,
                    Level21Waves(cast, power, wingmen), Pay(3.7f, 7200), Built(3.8f, 2.1f)),
                Level("Level22", "LEVEL 22", "The saucer docks", Hard(3.55f, 1.64f, 2.5f), 2f,
                    Level22Waves(cast, power, wingmen), Pay(3.8f, 7400), Built(3.95f, 2.15f))
            };
            var stars = new Stars(display);
            Level21Scenery(levels[0], display, stars);
            Level22Scenery(levels[1], display, stars);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            catalog.levels = catalog.levels.Concat(levels).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        // ------------------------------------------------------------------------------------------ scenery

        // Everything behind is dimmed: the orange shots and the pink saucers must stay the brightest things.
        static readonly Color ThroneTint = new(0.86f, 0.84f, 0.94f);
        static readonly Color DockTint = new(0.4f, 0.38f, 0.46f);
        static readonly Color BeaconTint = new(0.6f, 0.56f, 0.66f);
        static readonly Color VioletNebula = new(0.5f, 0.35f, 0.85f);
        static readonly Color GoldNebula = new(0.65f, 0.48f, 0.22f);
        /// <summary>So slow that the throne world only creeps down a few units over a whole level.</summary>
        const float ThroneDrift = 0.008f;

        static Sprite Background(string name) => ProceduralArt.Load($"{Art}/Backgrounds/{name}.png");

        /// <summary>The goal of the war, hanging far away: bigger each level (owner).</summary>
        static Layer Throne(float x, float y, float scale) => new()
        {
            sprite = Background("throne_world"), start = new Vector2(x, y), speed = ThroneDrift, scale = scale,
            tint = ThroneTint, sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
        };

        static void Level21Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite dock = Background("frontier_dock"), beacon = Background("frontier_beacon");
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Throne(3f, 6.2f, 0.58f),
                Landmark(beacon, display, -5.6f, 12f, 0.9f, 1f, BeaconTint, LandmarkOrder),
                Landmark(beacon, display, 5.4f, 60f, 0.9f, 1f, BeaconTint, LandmarkOrder),
                Landmark(dock, display, -4.2f, 95f, 0.55f, 1.5f, DockTint, LandmarkOrder),
                Landmark(beacon, display, -5f, 170f, 0.9f, 1f, BeaconTint, LandmarkOrder),
                Landmark(dock, display, 4.6f, 220f, 0.55f, 1.1f, DockTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(3, 0.2f, VioletNebula, 0f),
                Nebula(2, 0.1f, GoldNebula, 80f)
            };
            level.sky = Sky("#0B0716", "#0D0718", "#080510");
        }

        /// <summary>Closer in: the throne world larger, and the saucer fleet's docks all round.</summary>
        static void Level22Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite dock = Background("frontier_dock"), beacon = Background("frontier_beacon");
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Throne(-2.8f, 6.2f, 0.66f),
                Landmark(dock, display, 4.4f, 5f, 0.6f, 1.8f, DockTint, LandmarkOrder),
                Landmark(beacon, display, -5.2f, 40f, 0.9f, 1.1f, BeaconTint, LandmarkOrder),
                Landmark(dock, display, -4.6f, 75f, 0.55f, 1.3f, DockTint, LandmarkOrder),
                Landmark(dock, display, 3.6f, 140f, 0.5f, 2.2f, DockTint, LandmarkOrder),
                Landmark(beacon, display, 5.6f, 180f, 0.9f, 1f, BeaconTint, LandmarkOrder),
                Landmark(dock, display, -3.8f, 225f, 0.6f, 1.6f, DockTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(2, 0.2f, VioletNebula, 0f),
                Nebula(3, 0.12f, GoldNebula, 40f)
            };
            level.sky = Sky("#100820", "#0E0719", "#090510");
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>Level 21: swarms of Disklets, Raptor attack runs and the first saucer convoys.</summary>
        static Wave[] Level21Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Disklet, 7, 0.45f, -0.5f, 0f, power);
            w.Add(9, c.Disklet, 8, 0.42f, 0.5f, 0f, power);
            // The Raptor, alone first: it swoops through, firing as it passes.
            w.Add(16, c.RaptorStrafe, 1, 0f, -0.5f);
            w.Add(20, c.RaptorDive, 2, 0.6f, 0.5f, 0f);
            w.Add(26, c.Disklet, 9, 0.4f, -0.6f, 0f, power);
            w.Add(40, c.RaptorStrafe, 3, 0.45f, 0.5f, 0f);
            w.Add(48, c.Disklet, 9, 0.38f, 0.4f, 0f, wingmen);
            w.Add(56, c.RaptorLoop, 3, 0.45f, -0.5f, 0f, power);
            // From here the runs come from both sides.
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 11; i++)
            {
                float t = 66f + i * 20f, x = side[i % 2];
                int size = 9 + i / 3, flight = 3 + i / 5;
                w.Add(t, c.Disklet, size, 0.34f, x, 0f, i % 2 == 0 ? power : null);
                Enemy run = (i % 3) switch { 0 => c.RaptorStrafe, 1 => c.RaptorDive, _ => c.RaptorLoop };
                w.Add(t + 7f, run, flight, 0.45f, -x, 0f, i == 5 ? wingmen : null);
                w.Add(t + 12f, c.Disklet, size - 2, 0.34f, -x, 0f);
                // Two flights crossing each other.
                if (i >= 4)
                {
                    Enemy other = (i % 3) switch { 0 => c.RaptorDive, 1 => c.RaptorLoop, _ => c.RaptorStrafe };
                    w.Add(t + 15f, other, 2, 0.5f, x, 0f);
                }
            }
            Serpent[] paths = { c.Arc, c.Hook, c.Low, c.Zig };
            for (int i = 0; i < 12; i++)
                SectorThree.Snake(w, 33f + i * 21f, paths[i % 4], side[(i + 1) % 2], i % 3 == 1 ? power : null);
            return w.ToArray();
        }

        /// <summary>Level 22 adds the Beamer's lasers and the Tractor's pull.</summary>
        static Wave[] Level22Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Disklet, 7, 0.45f, -0.5f, 0f, power);
            w.Add(9, c.Disklet, 7, 0.45f, 0.5f, 0f, power);
            // The Beamer, alone first.
            w.Add(15, c.Beamer, 1, 0f, 0.2f, 0f, power);
            w.Add(23, c.RaptorStrafe, 3, 0.45f, -0.5f, 0f, power);
            // The Tractor, alone first: fly out of its cone, or shoot it before it has you.
            w.Add(32, c.Tractor, 1, 0f, 0f, 0f, power);
            w.Add(44, c.Disklet, 9, 0.38f, 0.5f, 0f, wingmen);
            w.Add(52, c.RaptorDive, 3, 0.45f, 0.5f, 0f);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 11; i++)
            {
                float t = 62f + i * 20.5f, x = side[i % 2];
                int size = 8 + i / 3, flight = 3 + i / 5;
                w.Add(t, c.Disklet, size, 0.34f, x, 0f, i % 2 == 0 ? power : null);
                if (i % 2 == 0) w.Add(t + 3f, c.Beamer, i >= 6 ? 2 : 1, 1.5f, -x, x * 2f);
                else w.Add(t + 3f, c.Tractor, 1, 0f, -x * 0.6f);
                Enemy run = (i % 3) switch { 0 => c.RaptorLoop, 1 => c.RaptorStrafe, _ => c.RaptorDive };
                w.Add(t + 9f, run, flight, 0.45f, -x, 0f, i == 5 ? wingmen : null);
                w.Add(t + 14f, c.Disklet, size - 2, 0.34f, -x, 0f);
                // Late on, the two come together: pulled towards the laser.
                if (i >= 7) w.Add(t + 16f, i % 2 == 0 ? c.Tractor : c.Beamer, 1, 0f, x * 0.8f);
            }
            Serpent[] paths = { c.Hook, c.Low, c.Zig, c.Arc };
            for (int i = 0; i < 12; i++)
                SectorThree.Snake(w, 27f + i * 21.5f, paths[i % 4], side[i % 2], i % 3 == 1 ? power : null);
            return w.ToArray();
        }
    }
}
