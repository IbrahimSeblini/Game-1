using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 3, Ruby, the crimson crystal world: shatter crystals and the machines of the occupying fleet (owner pick B:
    /// deep crimson armour, gold trim, pink crystal). Their shots are crystal shards. Each level adds one new idea.
    /// </summary>
    public static partial class SectorThree
    {
        const string Art = Root + "/Art";
        /// <summary>The Needler's warning line reaches past the bottom of the screen from anywhere.</summary>
        const float NeedleLine = 30f, NeedleLineWidth = 0.22f;

        /// <summary>The Sector 3 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Crystal, CrystalSmall, CrystalSide, Glint, GlintDiver, Mirrorback, Needler, Bladewing,
                Spinner, Phantom, Pylon, Geode, Mortar, Boss;
            public Serpent Weave, Zigzag, Loop;
            public Bullet Shard;

            public static Cast Build(Bullet shard, Bullet needle)
            {
                ShardBurstConfig smallBurst = Burst("CrystalBurstSmall", shard, 5, 3.4f);
                ShardBurstConfig bigBurst = Burst("CrystalBurstBig", shard, 8, 3.6f);
                RockConfig drift = Data<RockConfig>("CrystalDrift", c =>
                {
                    c.drift = new Vector2(0.25f, 1.2f); c.spin = 30f; c.fromSide = false;
                });
                RockConfig side = Data<RockConfig>("CrystalDriftSide", c =>
                {
                    c.drift = new Vector2(0.25f, 1.2f); c.spin = 30f; c.fromSide = true;
                    c.sideHeight = new Vector2(4f, 11f); c.sideEntryX = 8.8f; c.sideSpeed = new Vector2(1.8f, 2.6f);
                });
                Enemy small = CrystalPrefab("EnemyCrystalSmall", 0.8f, 3, 0.42f, 2.2f, 3, null, smallBurst, drift);
                SplitConfig split = SectorTwo.Split("CrystalSplit", small, 2, 0.6f, 1.6f);
                var cast = new Cast
                {
                    Shard = shard,
                    CrystalSmall = small,
                    Crystal = CrystalPrefab("EnemyCrystal", 1.45f, 10, 0.8f, 1.5f, 9, split, bigBurst, drift),
                    CrystalSide = CrystalPrefab("EnemyCrystalSide", 1.45f, 10, 0.8f, 1.5f, 9, split, bigBurst, side),
                    Glint = GlintPrefab(shard), GlintDiver = GlintDiverPrefab(),
                    Mirrorback = MirrorbackPrefab(shard), Needler = NeedlerPrefab(needle),
                    Bladewing = BladewingPrefab(shard), Spinner = SpinnerPrefab(shard), Phantom = PhantomPrefab(shard),
                    Pylon = PylonPrefabs(shard), Geode = GeodePrefab(shard), Mortar = MortarPrefab(shard),
                    // Wide S curves down the screen.
                    Weave = SerpentPrefabs("Weave", shard, P(-4f, 14.4f), P(-4.8f, 10f), P(0f, 8f), P(5f, 5.8f),
                        P(4f, 2.8f), P(-1f, 1.8f), P(-5f, -0.4f), P(-3f, -3.2f), P(3f, -3.8f), P(9.2f, -3f)),
                    // Back and forth across the upper half.
                    Zigzag = SerpentPrefabs("Zigzag", shard, P(-9.2f, 10.5f), P(-3f, 10f), P(4f, 9.2f), P(5.6f, 7.2f),
                        P(3f, 5.6f), P(-4f, 5f), P(-5.6f, 3f), P(-3f, 1.4f), P(3f, 1f), P(9.2f, 1.8f)),
                    // In from the side, a full circle, and out.
                    Loop = SerpentPrefabs("Loop", shard, P(-9.2f, 3f), P(-4.5f, 3.4f), P(0f, 2.8f), P(3.8f, 5.4f),
                        P(2.2f, 9.2f), P(-2.2f, 9.2f), P(-3.8f, 5.4f), P(0f, 2.8f), P(4.5f, 1.4f), P(9.2f, 2f))
                };
                cast.Boss = RuvanePrefab(shard, cast);
                return cast;
            }
        }

        internal static ShardBurstConfig Burst(string name, Bullet shard, int shards, float speed)
        {
            ShardBurstConfig config = Data<ShardBurstConfig>(name, c =>
            {
                c.shards = shards; c.shardSpeed = speed; c.shardDamage = 1;
            });
            config.bulletPrefab = shard;
            EditorUtility.SetDirty(config);
            return config;
        }

        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>
        /// A shatter crystal: drifts like a rock and soaks up shots; broken, it bursts into a ring of shards (the big one
        /// also into two small crystals).
        /// </summary>
        static Enemy CrystalPrefab(string name, float scale, int hitPoints, float radius, float fallSpeed, int gold,
            SplitConfig split, ShardBurstConfig burst, RockConfig drift)
        {
            var config = Data<EnemyConfig>(name, c =>
            {
                c.hitPoints = hitPoints; c.fallSpeed = fallSpeed; c.contactDamage = 2; c.specialCharge = 0.03f;
                c.gold = gold; c.bulletPrefab = null;
            });
            return SectorTwo.Prefab(name, SectorTwo.Picture("hazard_crystal"), config, radius, scale, (go, body, _) =>
            {
                body.transform.localScale = new Vector3(scale, scale, 1f);
                Set(go.AddComponent<RockDrift>(), ("config", drift), ("visual", body.transform));
                if (split != null) Set(go.AddComponent<SplitOnDeath>(), ("config", split));
                Set(go.AddComponent<ShardBurst>(), ("config", burst));
            });
        }

        /// <summary>Fodder: crystal-winged moths that weave down in long snaking lines, now and then firing a shard.</summary>
        static Enemy GlintPrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyGlint", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 3.2f; c.swayAmplitude = 2.4f; c.swayFrequency = 1.7f; c.contactDamage = 2;
                c.specialCharge = 0.04f; c.gold = 6;
                c.firstShotDelay = 1.3f; c.shotInterval = 2.6f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 5.6f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = shard;
            });
            return SectorTwo.Prefab("EnemyGlint", SectorTwo.Picture("enemy_glint"), config, 0.38f, 0.8f,
                (go, body, warning) =>
                {
                    go.AddComponent<EnemyMovement>();
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The same moth, swooping: drops in, flashes, then dives straight down.</summary>
        static Enemy GlintDiverPrefab()
        {
            var config = Data<EnemyConfig>("EnemyGlintDiver", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 4.2f; c.swayAmplitude = 0f; c.swayFrequency = 0f; c.contactDamage = 2;
                c.specialCharge = 0.04f; c.gold = 6; c.bulletPrefab = null;
            });
            var dive = Data<DiverConfig>("GlintDive", c =>
            {
                c.aimHeight = 6.5f; c.warnTime = 0.6f; c.diveSpeed = 11f;
            });
            return EnemyPrefab("EnemyGlintDiver", SectorTwo.Picture("enemy_glint"), WarningOrb, config, 0.38f,
                new Vector2(0f, -0.3f), 0.8f, dive);
        }

        static Sprite WarningOrb => ProceduralArt.Load($"{Art}/Sprites/bullet_enemy.png");

        // The Mirrorback picture (64 px, drawn 1.5 times its size: a heavy machine): the body sits in the upper half,
        // the crescent mirror across the lower half.
        const float MirrorbackScale = 1.5f;
        const float MirrorY = -0.42f * MirrorbackScale, MirrorWidth = 1.15f * MirrorbackScale, MirrorThickness = 0.4f;
        const float MirrorbackBodyY = 0.2f * MirrorbackScale, MirrorbackBodyRadius = 0.4f * MirrorbackScale;

        /// <summary>
        /// The Mirrorback: hovers behind a crystal mirror that blocks shots from below and sends some back as shards. It
        /// swings the mirror open to fire its fans: the moment to hit it.
        /// </summary>
        static Enemy MirrorbackPrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyMirrorback", c =>
            {
                c.hitPoints = 20; c.fallSpeed = 3f; c.contactDamage = 3; c.specialCharge = 0.18f; c.gold = 26;
                c.firstShotDelay = 2.2f; c.shotInterval = 3.6f; c.telegraphTime = 0.6f;
                c.bulletSpeed = 4.6f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 50f; c.bulletPrefab = shard;
                c.pattern = ShotPattern.Aimed; c.burstCount = 2; c.burstGap = 0.35f;
            });
            var hover = Data<HoverConfig>("MirrorbackHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 1f;
                c.strafeFrequency = 0.5f; c.maxCentreX = 5f; c.stayTime = 11f; c.leaveSpeed = 3.5f; c.leaveSink = 0.3f;
            });
            MirrorConfig mirror = Data<MirrorConfig>("MirrorbackMirror", c =>
            {
                c.shardSpeed = 6f; c.shardDamage = 1; c.reflectCooldown = 0.25f; c.openBefore = 0.6f; c.openAfter = 0.7f;
            });
            mirror.shardPrefab = shard;
            EditorUtility.SetDirty(mirror);
            Sprite shine = ProceduralArt.MirrorGleam();
            return SectorTwo.Prefab("EnemyMirrorback", SectorTwo.Picture("enemy_mirrorback"), config,
                MirrorbackBodyRadius, 1.6f, (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(MirrorbackScale, MirrorbackScale, 1f);
                    // Only the body can be hit; the mirror below it is a surface of its own.
                    go.GetComponent<CircleCollider2D>().offset = new Vector2(0f, MirrorbackBodyY);
                    GameObject face = Child(go, "Mirror", new Vector2(0f, MirrorY));
                    face.layer = EnemyShip;
                    var box = face.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(MirrorWidth, MirrorThickness);
                    AddKinematicBody(face);
                    var surface = face.AddComponent<MirrorSurface>();
                    GameObject gleam = Child(go, "Gleam", new Vector2(0f, MirrorY));
                    gleam.transform.localScale = new Vector3(0.85f * MirrorbackScale, MirrorbackScale, 1f);
                    SpriteRenderer gleamSprite = AddSprite(gleam, shine, EnemyOrder + 1);
                    Set(gleam.AddComponent<Flicker>(), ("targets", new[] { gleamSprite }), ("amount", 0.15f),
                        ("speed", 6f));

                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    SectorTwo.Shooter(go, warning);
                    Set(go.AddComponent<MirrorShield>(), ("config", mirror), ("surface", surface), ("gleam", gleam));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Needler: hovers high, follows the ship with a thin warning line, holds it still, then fires one fast
        /// needle down it.
        /// </summary>
        static Enemy NeedlerPrefab(Bullet needle)
        {
            var config = Data<EnemyConfig>("EnemyNeedler", c =>
            {
                c.hitPoints = 12; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.12f; c.gold = 20;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("NeedlerHover", c =>
            {
                c.stopHeight = new Vector2(8f, 10.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0f;
                c.strafeFrequency = 0f; c.maxCentreX = 5.5f; c.stayTime = 8f; c.leaveSpeed = 5f; c.leaveSink = 0.3f;
            });
            NeedleConfig attack = Data<NeedleConfig>("NeedlerShot", c =>
            {
                c.firstDelay = 0.6f; c.trackTime = 1f; c.lockTime = 0.45f; c.pause = 1.6f; c.turnSpeed = 140f;
                c.needleSpeed = 17f; c.needleDamage = 1;
            });
            attack.needlePrefab = needle;
            EditorUtility.SetDirty(attack);
            Sprite line = ProceduralArt.WarningColumn("warning_needle", NeedleLineWidth, NeedleLine, 0.6f);
            const float scale = 1.2f, muzzle = 0.6f * scale; // the tip of its needle barrel
            return SectorTwo.Prefab("EnemyNeedler", SectorTwo.Picture("enemy_needler"), config, 0.45f * scale, 1.3f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    ColumnWarning column = SectorTwo.Column(go, line, NeedleLineWidth, muzzle, null, NeedleLine);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<NeedleAttack>(), ("config", attack), ("column", column), ("muzzle", muzzle));
                    SectorTwo.Bob(go, body);
                });
        }

        // ------------------------------------------------------------------------------------------ levels

        /// <summary>Adds levels 11-15 (Ruvane) after Sector 2's in the catalog, and Ruvane's boss test.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            var levels = new[]
            {
                Level("Level11", "LEVEL 11", "Ruby - the crystal fields", Hard(2.2f, 1.3f, 1.55f), 2f,
                    Level11Waves(cast, power, wingmen), Pay(2.5f, 3800), Built(2.4f, 1.6f)),
                Level("Level12", "LEVEL 12", "The mirror lines", Hard(2.35f, 1.32f, 1.58f), 2f,
                    Level12Waves(cast, power, wingmen), Pay(2.6f, 4000), Built(2.55f, 1.65f)),
                Level("Level13", "LEVEL 13", "Blades and spinners", Hard(2.5f, 1.34f, 1.6f), 2f,
                    Level13Waves(cast, power, wingmen), Pay(2.7f, 4200), Built(2.7f, 1.7f)),
                Level("Level14", "LEVEL 14", "The pylon lines", Hard(2.65f, 1.36f, 1.63f), 2f,
                    Level14Waves(cast, power, wingmen), Pay(2.8f, 4400), Built(2.85f, 1.75f))
            };
            var stars = new Stars(display);
            Scenery(levels[0], display, stars, 0, "#1A0A12", "#12070E", "#0A0509");
            Scenery(levels[1], display, stars, 1, "#1C0912", "#13060F", "#0B0409");
            Scenery(levels[2], display, stars, 2, "#1E0814", "#150610", "#0C030A");
            Scenery(levels[3], display, stars, 3, "#210711", "#17050E", "#0D0309");
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            (LevelDefinition level15, LevelDefinition bossTest) = Level15(display, stars, cast, power, wingmen);

            catalog.levels = catalog.levels.Concat(levels).Append(level15).ToArray();
            catalog.bossTests = catalog.bossTests.Append(bossTest).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        static readonly Color RubyNebula = new(0.85f, 0.32f, 0.55f);
        static readonly Color FormationTint = new(0.5f, 0.42f, 0.5f);
        static readonly Color PlanetTint = new(0.42f, 0.34f, 0.42f);

        /// <summary>
        /// Ruby below, pink nebulae and floating crystal formations. The formations behind are dim and small, so they
        /// are not taken for the shatter crystals that can be hit.
        /// </summary>
        static void Scenery(LevelDefinition level, DisplayConfig display, Stars stars, int first, params string[] sky)
        {
            Sprite planet = ProceduralArt.Load($"{Art}/Backgrounds/ruby_planet.png");
            Sprite[] formations = Numbered($"{Art}/Backgrounds/crystal_formation_", 4);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                // Mostly off the side of the screen, and dimmed: the bullets must stay the brightest things.
                Landmark(planet, display, first % 2 == 0 ? 5.6f : -5.6f, 4f, 0.35f, 2.4f, PlanetTint, PlanetOrder),
                Landmark(formations[first % 4], display, -3.4f, 40f, 0.7f, 1.6f, FormationTint, LandmarkOrder),
                Landmark(formations[(first + 1) % 4], display, 3.2f, 130f, 0.7f, 1.9f, FormationTint, LandmarkOrder),
                Landmark(formations[(first + 2) % 4], display, -2.4f, 220f, 0.7f, 1.5f, FormationTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(3, 0.26f, RubyNebula, 0f),
                Rocks(formations, false, 6, 0f, Forever, 5f)
            };
            level.sky = Sky(sky);
            // The painting has its own ruby planet.
            PaintedSkies.Use(level, display, PaintedSkies.Sector3, dropPlanets: true);
        }

        // Rewards (power, wingmen) drop from waves destroyed completely. Side crystals enter from the side their x
        // points to.

        /// <summary>
        /// A steady drift between the set waves: from <paramref name="from"/> to <paramref name="to"/> seconds, a crystal
        /// from the side every <paramref name="every"/> seconds (sides alternating), and every
        /// <paramref name="glintsEvery"/> seconds a short line of moths.
        /// </summary>
        static void Drift(Waves w, Cast c, float from, float to, float every, float glintsEvery)
        {
            int n = 0;
            for (float t = from; t <= to; t += every, n++) w.Add(t, c.CrystalSide, 1, 0, n % 2 == 0 ? -1f : 1f);
            n = 0;
            for (float t = from + glintsEvery / 2f; t <= to; t += glintsEvery, n++)
            {
                float x = n % 2 == 0 ? 0.55f : -0.55f;
                w.Add(t, c.Glint, 3, 0.45f, x, 0f);
            }
        }

        /// <summary>Level 11: shatter crystals and the Glint swarms.</summary>
        static Wave[] Level11Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Glint, 5, 0.5f, -0.5f, 0f, power);
            w.Add(9, c.Glint, 5, 0.5f, 0.5f, 0f);
            // The first crystal, alone: break it from afar.
            w.Add(14, c.Crystal, 1, 0, 0f);
            w.Add(20, c.Glint, 6, 0.45f, 0f, 0f, power);
            w.Add(26, c.Crystal, 2, 1.6f, -0.6f, 1.2f);
            w.Add(32, c.GlintDiver, 3, 0.6f, -0.6f, 0.6f);
            w.Add(38, c.Glint, 7, 0.4f, 0.6f, 0f, power);
            w.Add(44, c.CrystalSide, 1, 0, -1f);
            w.Add(48, c.GlintDiver, 4, 0.5f, 0.7f, -0.45f);
            w.Add(54, c.Glint, 7, 0.4f, -0.6f, 0f);
            w.Add(60, c.Crystal, 3, 1f, -0.7f, 0.7f, wingmen);
            w.Add(68, c.Glint, 8, 0.35f, 0f, 0f, power);
            w.Add(76, c.GlintDiver, 5, 0.45f, -0.8f, 0.4f);
            w.Add(84, c.Crystal, 2, 0.8f, 0.5f, -1f);
            w.Add(90, c.Glint, 8, 0.35f, 0.6f, 0f);
            w.Add(96, c.Glint, 8, 0.35f, -0.6f, 0f, power);
            w.Add(104, c.GlintDiver, 5, 0.45f, 0.8f, -0.4f);
            w.Add(112, c.Crystal, 3, 0.8f, 0.7f, -0.7f);
            w.Add(120, c.Glint, 9, 0.32f, 0f, 0f, power);
            w.Add(128, c.GlintDiver, 6, 0.4f, -0.8f, 0.32f);
            w.Add(136, c.Crystal, 3, 0.7f, -0.7f, 0.7f);
            w.Add(142, c.Glint, 8, 0.32f, 0.6f, 0f, wingmen);
            w.Add(150, c.Glint, 8, 0.32f, -0.6f, 0f);
            w.Add(158, c.GlintDiver, 6, 0.4f, 0.8f, -0.32f, power);
            w.Add(166, c.Crystal, 4, 0.6f, -0.75f, 0.5f);
            w.Add(174, c.Glint, 10, 0.3f, 0f, 0f);
            w.Add(182, c.GlintDiver, 6, 0.35f, -0.8f, 0.32f, power);
            w.Add(190, c.Crystal, 3, 0.6f, 0.7f, -0.7f);
            w.Add(198, c.Glint, 9, 0.3f, 0.6f, 0f);
            w.Add(204, c.Glint, 9, 0.3f, -0.6f, 0f, power);
            w.Add(212, c.GlintDiver, 7, 0.35f, 0.8f, -0.27f);
            w.Add(220, c.Crystal, 4, 0.55f, -0.75f, 0.5f);
            w.Add(228, c.Glint, 10, 0.28f, 0f, 0f, power);
            w.Add(236, c.GlintDiver, 7, 0.35f, -0.8f, 0.27f);
            w.Add(244, c.Crystal, 3, 0.5f, 0.7f, -0.7f);
            // Finale.
            w.Add(252, c.Glint, 10, 0.28f, 0.6f, 0f, wingmen);
            w.Add(258, c.Glint, 10, 0.28f, -0.6f, 0f);
            w.Add(264, c.GlintDiver, 8, 0.3f, -0.8f, 0.23f, power);
            w.Add(272, c.Crystal, 5, 0.45f, -0.8f, 0.4f);
            w.Add(280, c.Glint, 12, 0.25f, 0f, 0f);
            w.Add(288, c.GlintDiver, 8, 0.3f, 0.8f, -0.23f);
            // Crystal snakes: shoot the wagons as the train goes by.
            Snake(w, 34, c.Weave, -0.5f, power);
            Snake(w, 100, c.Zigzag, 0.5f);
            Snake(w, 154, c.Loop, -0.5f, power);
            Snake(w, 208, c.Weave, 0.5f);
            Snake(w, 260, c.Zigzag, -0.5f);
            Snake(w, 268, c.Zigzag, 0.5f);
            Drift(w, c, 70f, 270f, 12f, 14f);
            return w.ToArray();
        }

        /// <summary>Level 12: the Mirrorback and the Needler, among the crystals and swarms.</summary>
        static Wave[] Level12Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Glint, 6, 0.45f, -0.5f, 0f, power);
            w.Add(9, c.GlintDiver, 3, 0.6f, 0.6f, -0.6f);
            w.Add(14, c.Glint, 6, 0.45f, 0.5f, 0f, power);
            // The Mirrorback arrives, alone first: wait for its mirror to open.
            w.Add(22, c.Mirrorback, 1, 0, 0f);
            w.Add(36, c.Glint, 7, 0.4f, -0.6f, 0f, power);
            w.Add(42, c.Crystal, 2, 1.4f, -0.6f, 1.2f);
            // The Needler, alone first: step out of its line.
            w.Add(50, c.Needler, 1, 0, 0.4f);
            w.Add(60, c.GlintDiver, 4, 0.5f, -0.7f, 0.45f);
            w.Add(66, c.Glint, 8, 0.35f, 0.6f, 0f, wingmen);
            w.Add(74, c.Mirrorback, 2, 1.2f, -0.5f, 1f);
            w.Add(84, c.Glint, 8, 0.35f, 0f, 0f, power);
            w.Add(92, c.Needler, 2, 1f, -0.6f, 1.2f);
            w.Add(100, c.Crystal, 3, 0.8f, 0.7f, -0.7f);
            w.Add(108, c.GlintDiver, 5, 0.45f, 0.8f, -0.4f, power);
            w.Add(116, c.Mirrorback, 1, 0, 0.5f);
            w.Add(118, c.Glint, 8, 0.35f, -0.6f, 0f);
            w.Add(128, c.Needler, 2, 0.8f, 0.6f, -1.2f);
            w.Add(134, c.Glint, 9, 0.32f, 0.6f, 0f, power);
            w.Add(142, c.Crystal, 3, 0.7f, -0.7f, 0.7f);
            w.Add(150, c.Mirrorback, 2, 1f, 0.5f, -1f, wingmen);
            w.Add(160, c.GlintDiver, 6, 0.4f, -0.8f, 0.32f);
            w.Add(168, c.Needler, 3, 0.8f, -0.6f, 0.6f, power);
            w.Add(176, c.Glint, 10, 0.3f, 0f, 0f);
            w.Add(184, c.Crystal, 4, 0.6f, 0.75f, -0.5f);
            w.Add(192, c.Mirrorback, 2, 0.9f, -0.5f, 1f, power);
            w.Add(194, c.Needler, 1, 0, 0f);
            w.Add(204, c.Glint, 9, 0.3f, 0.6f, 0f);
            w.Add(212, c.GlintDiver, 7, 0.35f, 0.8f, -0.27f, power);
            w.Add(220, c.Needler, 2, 0.7f, -0.6f, 1.2f);
            w.Add(228, c.Crystal, 4, 0.55f, -0.75f, 0.5f);
            w.Add(236, c.Mirrorback, 1, 0, 0f);
            w.Add(238, c.Glint, 10, 0.28f, -0.6f, 0f, power);
            // Finale.
            w.Add(250, c.Mirrorback, 2, 0.8f, -0.5f, 1f, wingmen);
            w.Add(254, c.Glint, 10, 0.28f, 0.6f, 0f);
            w.Add(262, c.Needler, 3, 0.6f, -0.6f, 0.6f, power);
            w.Add(270, c.GlintDiver, 8, 0.3f, -0.8f, 0.23f);
            w.Add(278, c.Crystal, 5, 0.45f, 0.8f, -0.4f);
            w.Add(284, c.Glint, 12, 0.25f, 0f, 0f);
            Snake(w, 30, c.Zigzag, -0.5f);
            Snake(w, 80, c.Loop, 0.5f, power);
            Snake(w, 122, c.Weave, -0.5f);
            Snake(w, 156, c.Zigzag, 0.5f, power);
            Snake(w, 198, c.Weave, 0.5f);
            Snake(w, 244, c.Loop, -0.5f);
            Snake(w, 264, c.Weave, -0.5f);
            Snake(w, 268, c.Weave, 0.5f, power);
            Drift(w, c, 70f, 270f, 11f, 13f);
            return w.ToArray();
        }
    }
}
