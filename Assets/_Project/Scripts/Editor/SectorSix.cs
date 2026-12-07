using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 6, the Dark Moon: Al-Sahn Goda Goda's saucer fleet (owner: UFO disks, 10 new enemies, in his colours),
    /// many of them foreshadowing his tools. Shots are red with a light core (owner). Levels 26 to 30; some waves are
    /// launched from the Dark Moon below (owner). This file has the Bolt, Grabber, Driller and Rocketeer; the other six
    /// saucers are in SectorSixSaucers, Goda Goda and level 30 in SectorSixBoss.
    /// </summary>
    public static partial class SectorSix
    {
        const string Art = Root + "/Art";

        /// <summary>The Sector 6 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Bolt, Grabber, Driller, Rocketeer, Rocket, Sawblade, Mender, Lander, Flail, Jammer, Pounder;
            public Bullet Bullet;

            public static Cast Build(Bullet shot)
            {
                Enemy rocket = RocketPrefab();
                return new Cast
                {
                    Bullet = shot,
                    Bolt = BoltPrefab(shot),
                    Grabber = GrabberPrefab(shot),
                    Driller = DrillerPrefab(shot),
                    Rocket = rocket,
                    Rocketeer = RocketeerPrefab(shot, rocket),
                    Sawblade = SawbladePrefab(shot),
                    Mender = MenderPrefab(shot),
                    Lander = LanderPrefab(shot),
                    Flail = FlailPrefab(shot),
                    Jammer = JammerPrefab(shot),
                    Pounder = PounderPrefab(shot)
                };
            }
        }

        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>Fodder: little saw-edged saucers that fall in spirals, firing single shots.</summary>
        static Enemy BoltPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyBolt", c =>
            {
                c.hitPoints = 4; c.fallSpeed = 3.1f; c.contactDamage = 2; c.specialCharge = 0.04f; c.gold = 8;
                c.firstShotDelay = 0.9f; c.shotInterval = 1.8f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 6f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = shot;
            });
            var spiral = Data<CorkscrewConfig>("BoltSpiral", c =>
            {
                c.radius = 0.9f; c.turns = 0.5f; c.squash = 0.45f;
            });
            const float scale = 0.95f;
            return SectorTwo.Prefab("EnemyBolt", SectorTwo.Picture("enemy_bolt"), config, 0.42f * scale, 0.8f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<CorkscrewMovement>(), ("config", spiral));
                    SectorTwo.Shooter(go, warning);
                    body.gameObject.AddComponent<Spin>();
                });
        }

        /// <summary>
        /// The Grabber (foreshadows Goda Goda's hands): hovers, aims a line at the ship and shoots its claw down it on a
        /// cable. A caught ship loses 1 health and is reeled in, out of control, before it is let go.
        /// </summary>
        static Enemy GrabberPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyGrabber", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 32;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.5f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 36f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("GrabberHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 0.4f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 4.5f; c.stayTime = 9f; c.leaveSpeed = 5f; c.leaveSink = 0.3f;
            });
            GrabConfig grab = Data<GrabConfig>("GrabberClaw", c =>
            {
                c.firstDelay = 0.8f; c.warnTime = 0.9f; c.lockTime = 0.35f; c.turnRate = 120f; c.reach = 18f;
                c.shootSpeed = 22f; c.reelSpeed = 7f; c.catchRadius = 0.6f; c.damage = 1; c.holdTime = 0.7f;
                c.pause = 1.6f; c.rest = 0.55f;
            });
            Sprite line = ProceduralArt.WarningColumn("warning_grab", grab.catchRadius * 2f, grab.reach, 0f);
            Sprite chain = ProceduralArt.GrabCable(), clawPicture = SectorTwo.Picture("grabber_claw");
            const float scale = 1.4f;
            return SectorTwo.Prefab("EnemyGrabber", SectorTwo.Picture("enemy_grabber"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    ColumnWarning column = SectorTwo.Column(go, line, grab.catchRadius, grab.rest, null, grab.reach);
                    GameObject cable = Child(go, "Cable");
                    AddSprite(cable, chain, EnemyOrder - 1);
                    // The claw's cuff is at the top of its picture: the claw hangs from the cable's end.
                    GameObject claw = Child(go, "Claw");
                    GameObject clawSprite = Child(claw, "Picture", new Vector2(0f, -0.35f));
                    AddSprite(clawSprite, clawPicture, EnemyOrder + 1);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<GrabClaw>(), ("config", grab), ("column", column), ("claw", claw.transform),
                        ("cable", cable.transform), ("body", body.transform));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Driller (foreshadows Goda Goda's piercer): takes a post, turns its drill on the ship, marks the line,
        /// rams down it and flies back, three times, throwing rings of shots.
        /// </summary>
        static Enemy DrillerPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyDrillSaucer", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 5f; c.contactDamage = 2; c.specialCharge = 0.13f; c.gold = 28;
                c.firstShotDelay = 1.1f; c.shotInterval = 3.4f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4.6f; c.bulletDamage = 1; c.bulletCount = 5; c.bulletPrefab = shot;
                c.pattern = ShotPattern.Ring; c.ringTwist = 22f;
            });
            RamConfig ram = Data<RamConfig>("DrillerRam", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9.5f); c.maxCentreX = 5f; c.brakeDistance = 3f; c.firstDelay = 0.5f;
                c.warnTime = 0.85f; c.lockTime = 0.3f; c.turnRate = 150f; c.ramSpeed = 19f; c.ramDistance = 20f;
                c.bounds = new Vector2(7.5f, 13f); c.returnSpeed = 9f; c.pause = 0.9f; c.rams = 3; c.leaveSpeed = 6f;
            });
            const float scale = 1.3f, halfWidth = 0.6f;
            Sprite line = ProceduralArt.WarningColumn("warning_ram", halfWidth * 2f, SectorTwo.ColumnLength, 0f);
            return SectorTwo.Prefab("EnemyDrillSaucer", SectorTwo.Picture("enemy_drillsaucer"), config, 0.45f * scale,
                1.5f, (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    ColumnWarning column = SectorTwo.Column(go, line, halfWidth, 0.6f);
                    Set(go.AddComponent<RamMovement>(), ("config", ram), ("column", column));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Rocketeer (foreshadows Goda Goda's rocket heads): hovers, launches homing rockets in pairs (its bay
        /// glows first) and fires spreads between launches.
        /// </summary>
        static Enemy RocketeerPrefab(Bullet shot, Enemy rocket)
        {
            var config = Data<EnemyConfig>("EnemyRocketeer", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 34;
                c.firstShotDelay = 1.6f; c.shotInterval = 2.7f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 60f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("RocketeerHover", c =>
            {
                c.stopHeight = new Vector2(7.5f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.8f;
                c.strafeFrequency = 0.5f; c.maxCentreX = 4.5f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            LauncherConfig launch = Data<LauncherConfig>("RocketeerLaunch", c =>
            {
                c.firstDelay = 1.2f; c.interval = 3.2f; c.telegraphTime = 0.5f; c.perLaunch = 2; c.spacing = 1.4f;
                c.maxAlive = 2; c.bay = new Vector2(0f, -0.4f);
            });
            launch.launched = rocket;
            EditorUtility.SetDirty(launch);
            Sprite glow = ProceduralArt.Glow("glow_rocket_bay", 32, Hex("#FF5A2A"));
            const float scale = 1.45f;
            return SectorTwo.Prefab("EnemyRocketeer", SectorTwo.Picture("enemy_rocketeer"), config, 0.45f * scale, 1.7f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    // The bay glows before a launch; the warning orb is the gun's.
                    GameObject bayGlow = Child(go, "BayGlow", launch.bay);
                    bayGlow.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
                    AddSprite(bayGlow, glow, EnemyOrder + 1);
                    bayGlow.SetActive(false);
                    Set(go.AddComponent<Launcher>(), ("config", launch), ("warning", bayGlow));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The Rocketeer's rocket: follows the ship, stops close to it, marks a ring and blows up in it.</summary>
        static Enemy RocketPrefab()
        {
            var config = Data<EnemyConfig>("EnemyRocket", c =>
            {
                c.hitPoints = 2; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.02f; c.gold = 3;
                c.bulletPrefab = null;
            });
            var homing = Data<HomingConfig>("RocketHoming", c => { c.speed = 5.5f; c.turnRate = 95f; });
            RocketConfig fuse = Data<RocketConfig>("RocketFuse", c =>
            {
                c.triggerDistance = 1.7f; c.fuseTime = 4.5f; c.armTime = 0.75f; c.radius = 2f; c.blastTime = 0.2f;
            });
            Sprite rim = ProceduralArt.MarkRing(), disc = ProceduralArt.MarkFill();
            Sprite flash = ProceduralArt.Glow("glow_rocket_blast", 32, Hex("#FF3A2A"));
            float flashScale = fuse.radius * 2f / (32f / ProceduralArt.PixelsPerUnit);
            const float scale = 1.1f;
            return SectorTwo.Prefab("EnemyRocket", SectorTwo.Picture("enemy_rocket"), config, 0.28f * scale, 1.1f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject ring = Child(go, "Mark");
                    AddSprite(ring, rim, EnemyOrder - 4);
                    ring.SetActive(false);
                    GameObject fill = Child(go, "MarkFill");
                    AddSprite(fill, disc, EnemyOrder - 5);
                    fill.SetActive(false);
                    // The blast hurts while it shows; it has its own body so that shots do not take it for the enemy.
                    GameObject blast = Child(go, "Blast");
                    blast.layer = EnemyShot;
                    blast.transform.localScale = new Vector3(flashScale, flashScale, 1f);
                    AddSprite(blast, flash, EnemyShotOrder - 1);
                    var circle = blast.AddComponent<CircleCollider2D>();
                    circle.isTrigger = true;
                    circle.radius = fuse.radius / flashScale;
                    AddKinematicBody(blast);
                    Set(blast.AddComponent<Hazard>(), ("damage", 2));
                    blast.SetActive(false);
                    Set(go.AddComponent<HomingMovement>(), ("config", homing));
                    Set(go.AddComponent<DangerCircle>(), ("ring", ring.transform), ("fill", fill.transform));
                    Set(go.AddComponent<RocketFuse>(), ("config", fuse), ("body", body.transform), ("blast", blast));
                });
        }

        // ------------------------------------------------------------------------------------------ levels

        /// <summary>Adds levels 26 to 30 after Sector 5's in the catalog, and the sixth boss test.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            Enemy goda = GodaPrefab(cast);
            var levels = new[]
            {
                Level("Level26", "LEVEL 26", "The Dark Moon", Hard(3.9f, 1.72f, 3f), 2f,
                    Level26Waves(cast, power, wingmen), Pay(4.2f, 9200), Built(4.5f, 2.35f)),
                Level("Level27", "LEVEL 27", "The launch fields", Hard(4f, 1.74f, 3f), 2f,
                    Level27Waves(cast, power, wingmen), Pay(4.3f, 9400), Built(4.65f, 2.4f)),
                Level("Level28", "LEVEL 28", "The repair docks", Hard(4.1f, 1.75f, 3f), 2f,
                    Level28Waves(cast, power, wingmen), Pay(4.4f, 9600), Built(4.8f, 2.45f)),
                Level("Level29", "LEVEL 29", "The silent ring", Hard(4.2f, 1.76f, 3.05f), 2f,
                    Level29Waves(cast, power, wingmen), Pay(4.5f, 9800), Built(4.95f, 2.5f)),
                Level30(cast, goda, power, wingmen)
            };
            var skies = new Skies(display);
            Level26Scenery(levels[0], skies);
            Level27Scenery(levels[1], skies);
            Level28Scenery(levels[2], skies);
            Level29Scenery(levels[3], skies);
            Level30Scenery(levels[4], skies);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            catalog.levels = catalog.levels.Concat(levels).ToArray();
            LevelDefinition bossTest = BossTest6(cast, goda, power, wingmen);
            Level30Scenery(bossTest, skies);
            catalog.bossTests = catalog.bossTests.Append(bossTest).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>
        /// A Bolt spiral: a line of Bolts entering at the same spot, so that they follow each other round the
        /// corkscrew.
        /// </summary>
        static void Spiral(Waves w, float time, Enemy bolt, int count, float x, Pickup reward = null,
            bool fromMoon = false) => w.Add(time, bolt, count, 0.32f, x, 0f, reward, fromMoon);

        /// <summary>Level 26: Bolt spirals, the Grabber's claw, and soon the Driller too.</summary>
        static Wave[] Level26Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            // A gentle opening with plenty of items, so the guns are up before the claws crowd in.
            // The first thing seen: saucers rising out of the moon below.
            Spiral(w, 3, c.Bolt, 6, -0.55f, power, true);
            Spiral(w, 8, c.Bolt, 6, 0.55f, power, true);
            Spiral(w, 13, c.Bolt, 7, -0.2f, power);
            Spiral(w, 18, c.Bolt, 7, 0.2f, power);
            // The Grabber, alone first: dodge its line, or be caught.
            w.Add(25, c.Grabber, 1, 0f, 0f, 0f, power);
            Spiral(w, 31, c.Bolt, 7, -0.65f, power);
            Spiral(w, 38, c.Bolt, 8, -0.6f, wingmen);
            Spiral(w, 42, c.Bolt, 8, 0.6f, power);
            w.Add(48, c.Grabber, 2, 2f, -0.6f, 1.2f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 55f + i * 18.5f, x = side[i % 2];
                int size = 8 + i / 2;
                Spiral(w, t, c.Bolt, size, x, i % 2 == 0 ? power : null);
                Spiral(w, t + 3f, c.Bolt, size, -x, i % 2 == 1 ? power : null);
                w.Add(t + 5f, c.Grabber, i >= 5 ? 2 : 1, 1.5f, -x * 0.8f, x * 1.6f, i == 5 ? wingmen : null,
                    i % 3 == 2);
                // From early on the Driller joins: a taste of the next level.
                if (i >= 2) w.Add(t + 10f, c.Driller, i >= 9 ? 2 : 1, 1.2f, x * 0.6f, -x * 1.2f);
                Spiral(w, t + 12f, c.Bolt, size - 2, -x * 0.4f, i % 3 == 1 ? power : null, true);
            }
            return w.ToArray();
        }

        /// <summary>Level 27: the Driller's rams and the Rocketeer's rockets, with Bolts and Grabbers.</summary>
        static Wave[] Level27Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Spiral(w, 3, c.Bolt, 6, -0.55f, power, true);
            Spiral(w, 8, c.Bolt, 6, 0.55f, power, true);
            // The Driller, alone first.
            w.Add(14, c.Driller, 1, 0f, 0f, 0f, power);
            Spiral(w, 20, c.Bolt, 7, -0.3f, power);
            Spiral(w, 26, c.Bolt, 7, 0.3f, power);
            // The Rocketeer, alone first: outrun the rockets' rings, or shoot them down.
            w.Add(33, c.Rocketeer, 1, 0f, 0f, 0f, power);
            Spiral(w, 42, c.Bolt, 8, 0.6f, wingmen);
            w.Add(48, c.Driller, 2, 1.5f, -0.6f, 1.2f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 55f + i * 18.5f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 10);
                Spiral(w, t, c.Bolt, size, x, i % 2 == 0 ? power : null);
                if (i % 2 == 0) w.Add(t + 2f, c.Rocketeer, i >= 10 ? 2 : 1, 1.5f, -x * 0.8f, x * 1.6f, null, i % 4 == 2);
                else w.Add(t + 2f, c.Driller, i >= 5 ? 2 : 1, 1.5f, -x * 0.8f, x * 1.6f);
                Spiral(w, t + 5f, c.Bolt, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null);
                w.Add(t + 8f, c.Grabber, i >= 7 ? 2 : 1, 1.5f, x * 0.6f, -x * 1.2f);
                Spiral(w, t + 13f, c.Bolt, size - 2, -x * 0.4f, i % 3 == 1 ? power : null, true);
                // Rams and rockets together.
                if (i >= 7) w.Add(t + 15f, i % 2 == 0 ? c.Driller : c.Rocketeer, 1, 0f, x * 0.8f);
            }
            return w.ToArray();
        }
    }
}
