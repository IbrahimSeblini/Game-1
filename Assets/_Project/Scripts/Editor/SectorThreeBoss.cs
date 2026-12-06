using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Commander Ruvane and his Crimson Mantis, the boss of Sector 3, and level 15 that leads to him.
    /// </summary>
    public static partial class SectorThree
    {
        // The final picture (owner pick B3, redrawn at 512 px). Points are measured on it, in pixels from the top left,
        // and it is drawn RuvaneScale times its size.
        const string RuvanePicture = "boss_ruvane";
        const float RuvaneScale = 1.125f, RuvanePictureCentre = 256f;
        static Vector2 OnRuvane(float px, float py) =>
            new Vector2(px - RuvanePictureCentre, RuvanePictureCentre - py) * (RuvaneScale / ProceduralArt.PixelsPerUnit);
        static float RuvanePixels(float pixels) => pixels * RuvaneScale / ProceduralArt.PixelsPerUnit;

        /// <summary>The crescent orb in its chest: the weak point, behind a mirror once the arms are gone.</summary>
        static Vector2 RuvaneCore => OnRuvane(255f, 240f);
        /// <summary>The fists that hold the scythes: each arm is a target of its own.</summary>
        static Vector2 LeftArm => OnRuvane(119f, 346f);
        static Vector2 RightArm => OnRuvane(393f, 346f);
        static Vector2 RuvaneMouth => OnRuvane(256f, 286f);
        static Vector2[] WingTips => new[] { OnRuvane(22f, 26f), OnRuvane(490f, 26f) };
        static float CoreRadius => RuvanePixels(28f);
        static float ArmRadius => RuvanePixels(34f);
        /// <summary>The scythe beam leaves the blade's root, under the fist.</summary>
        static float ArmMuzzle => RuvanePixels(32f);

        const float ScytheWidth = 1.1f, ScythePicture = 1.6f, ScytheLength = 30f, ScytheTaper = 1.4f;
        static readonly string[] PinkBeam = { "#FFE0F6", "#FF4FD0", "#8A1458" };
        /// <summary>A sweep turns the beam this far, in degrees: far enough to cut a side of the screen, never all of it.</summary>
        const float SweepOut = 40f, SweepIn = 32f;

        static LevelBuilder.BossLook RuvaneLook(Bullet shard) => new()
        {
            Sprite = SectorTwo.Picture(RuvanePicture),
            Scale = RuvaneScale,
            Core = RuvaneCore,
            CoreRadius = CoreRadius,
            // Not on the core: there the mirror's shine must stay readable.
            Warnings = new[] { RuvaneMouth, WingTips[0], WingTips[1] },
            WarningSize = 1.8f,
            ExplosionScale = 6f,
            CoreColor = Hex("#FF4FD0"),
            Wrecks = new[] { LeftArm, RightArm },
            WreckSize = 2.2f,
            Extra = go => RuvaneMirror(go, shard)
        };

        /// <summary>
        /// The mirror over the core: a box in front of it that sends shots back while closed, and its shine.
        /// </summary>
        static void RuvaneMirror(GameObject go, Bullet shard)
        {
            BossMirrorConfig config = Data<BossMirrorConfig>("RuvaneMirror", c =>
            {
                c.closedTime = 2.2f; c.openTime = 2.6f; c.shardSpeed = 6f; c.shardDamage = 1; c.reflectCooldown = 0.3f;
            });
            config.shardPrefab = shard;
            EditorUtility.SetDirty(config);

            float radius = CoreRadius;
            GameObject face = Child(go, "Mirror", RuvaneCore);
            face.layer = EnemyShip;
            var box = face.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(radius * 3f, radius * 2.4f);
            AddKinematicBody(face);
            var surface = face.AddComponent<MirrorSurface>();

            // Closed: a silver-white shine over the orb, above the attack warnings. Open: the pink weak-point glow shows instead.
            GameObject gleam = Child(go, "MirrorShine", RuvaneCore);
            GameObject disc = Child(gleam, "Disc");
            disc.transform.localScale = Vector3.one * (radius * 3.2f);
            SpriteRenderer discSprite = AddSprite(disc, ProceduralArt.Glow("glow_mirror_core", 32, Hex("#D8E4FF")),
                EnemyOrder + 4);
            discSprite.color = new Color(1f, 1f, 1f, 0.9f);
            GameObject streak = Child(gleam, "Streak");
            streak.transform.localScale = new Vector3(radius * 1.8f, radius * 1.8f, 1f);
            SpriteRenderer streakSprite = AddSprite(streak, ProceduralArt.MirrorGleam(), EnemyOrder + 5);
            Set(gleam.AddComponent<Flicker>(), ("targets", new[] { discSprite, streakSprite }), ("amount", 0.12f),
                ("speed", 5f));
            gleam.SetActive(false);

            Set(go.AddComponent<BossMirror>(), ("config", config), ("surface", surface), ("gleam", gleam));
        }

        static EnemyConfig RuvaneBody() => Data<EnemyConfig>("BossRuvane", c =>
        {
            c.hitPoints = 220; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0f; c.gold = 3000;
            c.bulletPrefab = null;
        });

        /// <summary>
        /// One scythe arm (used twice): a hit zone with a pink pulse that shows it can be hit, a glow before it attacks,
        /// and a pink beam from its blade that may sweep.
        /// </summary>
        static Enemy RuvaneArm()
        {
            var config = Data<EnemyConfig>("BossRuvaneArm", c =>
            {
                c.hitPoints = 140; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.1f; c.gold = 350;
                c.bulletPrefab = null;
            });
            const string name = "BossRuvaneArm";
            var go = new GameObject(name) { layer = EnemyShip };
            var circle = go.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = ArmRadius;
            AddKinematicBody(go);
            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var settings = new SerializedObject(enemy);
            settings.FindProperty("explosionScale").floatValue = 3.5f;
            settings.ApplyModifiedPropertiesWithoutUndo();

            GameObject mark = Child(go, "WeakPoint");
            mark.transform.localScale = Vector3.one * (ArmRadius * 2.4f);
            SpriteRenderer glow = AddSprite(mark, ProceduralArt.Glow("glow_core_BossRuvane", 32, Hex("#FF4FD0")),
                EnemyOrder + 1);
            glow.color = new Color(1f, 1f, 1f, 0.45f);
            Set(go.AddComponent<Flicker>(), ("targets", new[] { glow }));

            GameObject warning = Child(go, "AttackWarning");
            warning.transform.localScale = Vector3.one * 2.2f;
            AddSprite(warning, ProceduralArt.Glow("glow_boss", 32, Hex("#FF7A1E")), EnemyOrder + 3);
            warning.SetActive(false);
            Set(go.AddComponent<BossPart>(), ("warning", warning));

            Sprite line = ProceduralArt.WarningColumn("warning_scythe", ScytheWidth, ScytheLength, ScytheTaper);
            Sprite[] frames = ProceduralArt.Beam("beam_scythe", ScythePicture, ScytheLength, 6, ScytheTaper, 0f, PinkBeam);
            GameObject beam = SectorTwo.BeamObject(go, frames, ScytheWidth, ArmMuzzle, ScytheLength);
            SectorTwo.Column(go, line, ScytheWidth / 2f, ArmMuzzle, beam, ScytheLength);
            return SavePrefab(go, name).GetComponent<Enemy>();
        }

        /// <summary>
        /// Ruvane is proud of his blades. While both arms stand, the core is sealed: the scythes sweep beams outward
        /// (stand between them), the fists fire fans, the mouth throws rings and moths come from the wing tips. Break an
        /// arm and the other rages: it sweeps inward too (get behind the blade) and fires faster. Break both and the
        /// mirror carapace takes over: it opens and closes, and the core can be hit only while it is open, under
        /// rings, spirals and falling crystals.
        /// </summary>
        static BossConfig RuvaneAttacks(Bullet shard, Enemy arm, Cast c)
        {
            var mouth = new[] { RuvaneMouth };
            var core = new[] { RuvaneCore };
            Vector2[] fists = { LeftArm, RightArm };
            // From above the screen, over the left, middle and right.
            Vector2[] sky = { new(-4.4f, 7f), new(0.2f, 7.5f), new(4.2f, 7f) };

            BossConfig.Attack Fan(int part, int count, float angle, float speed, int volleys, float gap, float pause) =>
                new()
                {
                    kind = BossAttackKind.AimedFan, part = part, count = count, angle = angle, bulletSpeed = speed,
                    volleys = volleys, volleyGap = gap, muzzles = new[] { fists[part - 1] }, telegraph = 0.6f,
                    pauseAfter = pause
                };
            BossConfig.Attack Sweep(int part, float from, float to, float warn, float fire, float pause,
                bool overlap = false) => new()
            {
                kind = BossAttackKind.Beam, part = part, count = 1, volleys = 1, telegraph = warn, duration = fire,
                pauseAfter = pause, overlap = overlap, sweepFrom = from, sweepTo = to
            };
            // Outward: the left arm turns left (negative), the right arm right.
            float Out(int part) => part == 1 ? -SweepOut : SweepOut;
            float In(int part) => part == 1 ? SweepIn : -SweepIn;
            BossConfig.Attack Drop(Enemy what, Vector2[] from, int volleys, float gap, float telegraph, float pause) =>
                new()
                {
                    kind = BossAttackKind.Summon, count = 1, volleys = volleys, volleyGap = gap, muzzles = from,
                    telegraph = telegraph, pauseAfter = pause, summon = what
                };
            BossConfig.Attack Ring(int count, float twist, float speed, int volleys, float gap, float pause,
                Vector2[] from) => new()
            {
                kind = BossAttackKind.Ring, count = count, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = from, telegraph = 0.6f, pauseAfter = pause
            };
            BossConfig.Attack CoreFan(float pause) => new()
            {
                kind = BossAttackKind.AimedFan, count = 5, angle = 44f, bulletSpeed = 6f, volleys = 3,
                volleyGap = 0.35f, muzzles = core, telegraph = 0.5f, pauseAfter = pause
            };

            return Data<BossConfig>("BossRuvaneAttacks", b =>
            {
                b.pilotName = "RUVANE";
                b.machineName = "CRIMSON MANTIS";
                b.entryHeight = 20f; b.hoverHeight = 7.2f; b.entrySpeed = 2.5f;
                b.swayAmplitude = 1.5f; b.swayFrequency = 0.5f;
                b.bulletPrefab = shard; b.bulletDamage = 1; b.bulletPrewarm = 400; b.phaseChangePause = 1.6f;
                // Owner: 20 % faster than first built.
                b.attackRate = 1.2f;
                b.blasts = 26; b.blastArea = new Vector2(5f, 4.5f); b.finalBlastScale = 5.5f;
                b.parts = new[]
                {
                    new BossConfig.Part { enemy = arm, offset = LeftArm },
                    new BossConfig.Part { enemy = arm, offset = RightArm }
                };
                b.phases = new[]
                {
                    // Both arms: the core is sealed.
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, maxPartsLeft = 2, moveScale = 1f, attacks = new[]
                        {
                            Sweep(1, 0f, Out(1), 1.5f, 2.0f, 0f, overlap: true), Fan(2, 5, 50f, 5.2f, 2, 0.45f, 0.8f),
                            Ring(10, 12f, 4.2f, 2, 0.5f, 0.9f, mouth),
                            Sweep(2, 0f, Out(2), 1.5f, 2.0f, 0f, overlap: true), Fan(1, 5, 50f, 5.2f, 2, 0.45f, 0.8f),
                            Drop(c.Glint, WingTips, 1, 0f, 0.5f, 1.0f),
                            // Both blades outward at once: stand between them.
                            Sweep(1, 0f, Out(1), 1.5f, 2.0f, 0f, overlap: true), Sweep(2, 0f, Out(2), 1.5f, 2.0f, 1.0f)
                        }
                    },
                    // One arm left: it sweeps inward too, and more moths come from the wing tips. (No Bladewings: with the
                    // beams cutting off a side, their dash at the ship's height could not be dodged.)
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, maxPartsLeft = 1, moveScale = 1.35f,
                        shout = "AN ARM IS DOWN!\nTHE MANTIS IS ENRAGED!",
                        attacks = new[]
                        {
                            Sweep(1, 0f, In(1), 1.4f, 2.2f, 0f, overlap: true),
                            Sweep(2, 0f, In(2), 1.4f, 2.2f, 0f, overlap: true),
                            Fan(1, 7, 60f, 5.6f, 3, 0.4f, 0.6f), Fan(2, 7, 60f, 5.6f, 3, 0.4f, 0.6f),
                            Drop(c.Glint, WingTips, 1, 0f, 0.5f, 0.8f),
                            Ring(3, -20f, 4.4f, 10, 0.22f, 1.0f, mouth),
                            Sweep(1, 0f, Out(1), 1.3f, 2.0f, 0f, overlap: true),
                            Sweep(2, 0f, Out(2), 1.3f, 2.0f, 0f, overlap: true),
                            Fan(1, 5, 50f, 5.6f, 2, 0.4f, 0.8f), Fan(2, 5, 50f, 5.6f, 2, 0.4f, 0.8f),
                            Drop(c.GlintDiver, WingTips, 1, 0f, 0.5f, 1.0f)
                        }
                    },
                    // Both arms gone: the mirror carapace opens and closes over the core.
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, maxPartsLeft = 0, moveScale = 1.7f,
                        shout = "BOTH ARMS DOWN!\nHIT THE CORE WHEN IT GLOWS!",
                        attacks = new[]
                        {
                            Ring(12, 15f, 4.2f, 3, 0.5f, 1.0f, core),
                            Drop(c.CrystalSmall, sky, 1, 0f, 0f, 0.8f),
                            CoreFan(1.0f),
                            Ring(4, 18f, 4.4f, 12, 0.2f, 1.0f, mouth),
                            Drop(c.GlintDiver, WingTips, 1, 0f, 0.5f, 1.0f),
                            CoreFan(1.0f)
                        }
                    }
                };
            });
        }

        static Enemy RuvanePrefab(Bullet shard, Cast c) =>
            BossPrefab("BossRuvane", RuvaneLook(shard), RuvaneBody(), RuvaneAttacks(shard, RuvaneArm(), c));

        // ------------------------------------------------------------------------------------------ level 15

        static LevelDefinition.Difficulty Level15Difficulty => Hard(2.75f, 1.38f, 1.66f);
        static (float offence, float defence) Level15Strength => Built(3f, 1.8f);
        /// <summary>Ruvane arrives at this time, after two and a half minutes of everything the sector has.</summary>
        const float RuvaneTime = 150f;

        /// <summary>Level 15: every Sector 3 enemy, then Commander Ruvane.</summary>
        static Wave[] Level15Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Glint, 7, 0.4f, -0.5f, 0f, power);
            Snake(w, 8, c.Zigzag, 0.5f, power);
            w.Add(14, c.Spinner, 2, 1.2f, -0.6f, 1.2f);
            w.Add(18, c.Pylon, 1, 0, -0.45f);
            w.Add(26, c.GlintDiver, 5, 0.45f, -0.7f, 0.35f, power);
            w.Add(32, c.Geode, 2, 1.2f, -0.55f, 1.1f);
            Snake(w, 38, c.Weave, -0.5f);
            w.Add(46, c.Mortar, 2, 1f, -0.5f, 1f, power);
            w.Add(52, c.Bladewing, 2, 1.4f, -1f, 2f);
            w.Add(58, c.Phantom, 2, 1.2f, 0f);
            w.Add(64, c.Glint, 8, 0.35f, 0.6f, 0f, power);
            w.Add(68, c.Mirrorback, 1, 0, -0.3f);
            Snake(w, 76, c.Loop, -0.5f, wingmen);
            w.Add(86, c.Needler, 2, 0.8f, -0.6f, 1.2f);
            w.Add(92, c.Spinner, 3, 0.9f, -0.65f, 0.65f, power);
            w.Add(82, c.Spinner, 2, 1f, 0.6f, -1.2f);
            w.Add(102, c.Pylon, 1, 0, 0.6f);
            Snake(w, 108, c.Weave, 0.5f, power);
            w.Add(112, c.Mortar, 2, 1f, -0.5f, 1f);
            w.Add(118, c.Bladewing, 2, 1.1f, 1f, -1f);
            w.Add(124, c.Geode, 1, 0, -0.5f);
            Snake(w, 128, c.Zigzag, -0.5f);
            w.Add(134, c.Glint, 8, 0.35f, 0f, 0f, power);
            Drift(w, c, 20f, 138f, 12f, 16f);
            w.Add(RuvaneTime, c.Boss, 1, 0, 0f);
            return w.ToArray();
        }

        /// <summary>Level 15, and the developer level that starts just before Ruvane.</summary>
        static (LevelDefinition level, LevelDefinition bossTest) Level15(DisplayConfig display, Stars stars, Cast c,
            Pickup power, Pickup wingmen)
        {
            LevelDefinition level = Level("Level15", "LEVEL 15", "Ruvane's citadel - the Crimson Mantis",
                Level15Difficulty, 4f, Level15Waves(c, power, wingmen), Pay(3f, 5000), Level15Strength);
            // Developer level (owner request): level 15 from just before Ruvane, powered up. Pays nothing.
            LevelDefinition bossTest = Level("LevelBossTest3", "BOSS TEST 3", "Developer level - Ruvane",
                Level15Difficulty, 4f, Level15Waves(c, power, wingmen), Pay(0f, 0), Level15Strength);
            bossTest.startTime = RuvaneTime - 4f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;
            // The darkest, reddest sky of the sector.
            Scenery(level, display, stars, 0, "#26060F", "#1A040C", "#0E0207");
            Scenery(bossTest, display, stars, 0, "#26060F", "#1A040C", "#0E0207");

            // Each arm drops a power item when destroyed.
            BossConfig ruvane = c.Boss.GetComponent<BossBrain>().Config;
            ruvane.partReward = power;
            EditorUtility.SetDirty(ruvane);
            EditorUtility.SetDirty(level);
            EditorUtility.SetDirty(bossTest);
            return (level, bossTest);
        }
    }
}
