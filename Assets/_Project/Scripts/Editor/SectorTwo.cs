using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;
using Layer = Game.LevelDefinition.Layer;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 2, Pallas, the asteroid belt: breakable asteroids, six machines of the Zharuun mining fleet (rust-orange
    /// armour, toxic green light) and levels 6 to 9. Each level adds one new idea. Level 10 and its boss come later.
    /// </summary>
    public static class SectorTwo
    {
        const string Art = Root + "/Art";
        /// <summary>Warning lines and beams reach this far down: past the bottom of the screen from anywhere.</summary>
        const float ColumnLength = 28f;
        const float BeamPictureWidth = 1.1f, BeamHitWidth = 0.75f;

        static Sprite _warningOrb;

        /// <summary>The Sector 2 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Rock, RockMedium, Mite, Driller, Sower, Pincer, Warden, Tumbler, Lancer;

            public static Cast Build(Sprite warningOrb, Bullet bullet)
            {
                _warningOrb = warningOrb;
                Enemy small = RockPrefab("EnemyRockSmall", 2, 0.6f, 2, 0.33f, 2.4f, 2, null);
                Enemy medium = RockPrefab("EnemyRockMedium", 1, 1f, 5, 0.62f, 2f, 4,
                    Split("RockSplitMedium", small, 2, 0.45f, 1.9f));
                Enemy big = RockPrefab("EnemyRockBig", 0, 1.5f, 12, 1f, 1.6f, 8,
                    Split("RockSplitBig", medium, 2, 0.75f, 1.4f));
                return new Cast
                {
                    Rock = big, RockMedium = medium, Mite = MitePrefab(bullet), Driller = DrillerPrefab(),
                    Sower = SowerPrefab(bullet), Pincer = PincerPrefab(bullet), Warden = WardenPrefab(bullet),
                    Tumbler = TumblerPrefab(bullet), Lancer = LancerPrefab()
                };
            }
        }

        // ------------------------------------------------------------------------------------------ enemies

        static Sprite Picture(string name) => ProceduralArt.Load($"{Art}/Sprites/{name}.png");

        static SplitConfig Split(string name, Enemy piece, int count, float spread, float push) =>
            Data<SplitConfig>(name, c =>
            {
                c.count = count; c.spread = spread; c.pushSpeed = push;
            }).With(piece);

        // Prefabs are rebuilt every time, so the reference is reassigned even when the numbers are kept.
        static SplitConfig With(this SplitConfig config, Enemy piece)
        {
            config.piece = piece;
            EditorUtility.SetDirty(config);
            return config;
        }

        static Enemy Prefab(string name, Sprite picture, EnemyConfig config, float radius, float explosionScale,
            System.Action<GameObject, SpriteRenderer, GameObject> behaviour) =>
            EnemyPrefab(name, picture, _warningOrb, config, radius, new Vector2(0f, -0.35f), explosionScale,
                behaviour: behaviour);

        /// <summary>The idle bob every flying machine has.</summary>
        static void Bob(GameObject go, SpriteRenderer body) => Set(go.AddComponent<Hover>(), ("visual", body.transform));

        static void Shooter(GameObject go, GameObject warning) =>
            Set(go.AddComponent<EnemyShooter>(), ("warning", warning));

        static Enemy RockPrefab(string name, int picture, float scale, int hitPoints, float radius, float fallSpeed,
            int gold, SplitConfig split)
        {
            var config = Data<EnemyConfig>(name, c =>
            {
                c.hitPoints = hitPoints; c.fallSpeed = fallSpeed; c.contactDamage = 2; c.specialCharge = 0.02f;
                c.gold = gold; c.bulletPrefab = null;
            });
            var drift = Data<RockConfig>("RockDrift", c =>
            {
                c.drift = new Vector2(0.2f, 1.1f); c.spin = 45f;
            });
            Sprite art = ProceduralArt.Load($"{Art}/Backgrounds/asteroid_{picture}.png");
            return Prefab(name, art, config, radius, scale, (go, body, _) =>
            {
                body.transform.localScale = new Vector3(scale, scale, 1f);
                Set(go.AddComponent<RockDrift>(), ("config", drift), ("visual", body.transform));
                if (split != null) Set(go.AddComponent<SplitOnDeath>(), ("config", split));
            });
        }

        /// <summary>The small drone: fodder that drifts down and fires single aimed shots.</summary>
        static Enemy MitePrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyMite", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 2.8f; c.swayAmplitude = 1.1f; c.swayFrequency = 2.2f; c.contactDamage = 2;
                c.specialCharge = 0.04f; c.gold = 6;
                c.firstShotDelay = 1f; c.shotInterval = 2f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 6f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = bullet;
            });
            return Prefab("EnemyMite", Picture("enemy_rockmite"), config, 0.35f, 0.8f, (go, body, warning) =>
            {
                go.AddComponent<EnemyMovement>();
                Shooter(go, warning);
                Bob(go, body);
            });
        }

        /// <summary>Comes down over the player, marks its path and charges.</summary>
        static Enemy DrillerPrefab()
        {
            var config = Data<EnemyConfig>("EnemyDriller", c =>
            {
                c.hitPoints = 9; c.fallSpeed = 6f; c.contactDamage = 3; c.specialCharge = 0.08f; c.gold = 12;
                c.bulletPrefab = null;
            });
            var charge = Data<ChargeConfig>("DrillerCharge", c =>
            {
                c.stopHeight = 8.5f; c.trackSpeed = 3.5f; c.warnTime = 0.8f; c.chargeSpeed = 18f;
            });
            Sprite line = ProceduralArt.WarningColumn("warning_charge", 1f, ColumnLength);
            return Prefab("EnemyDriller", Picture("enemy_driller"), config, 0.5f, 1.2f, (go, _, _) =>
            {
                ColumnWarning column = Column(go, line, 0.5f, 0.5f);
                Set(go.AddComponent<ChargeMovement>(), ("config", charge), ("column", column));
            });
        }

        /// <summary>Crosses the screen dropping mines.</summary>
        static Enemy SowerPrefab(Bullet bullet)
        {
            Enemy mine = MinePrefab(bullet);
            var config = Data<EnemyConfig>("EnemySower", c =>
            {
                c.hitPoints = 10; c.contactDamage = 2; c.specialCharge = 0.1f; c.gold = 15; c.bulletPrefab = null;
            });
            var sweep = Data<SweepConfig>("SowerSweep", c =>
            {
                c.height = new Vector2(4.5f, 9.5f); c.speed = 2.6f; c.bobAmplitude = 0.35f; c.bobFrequency = 2f;
                c.sink = 0.3f;
            });
            var layer = Data<MineLayerConfig>("SowerMines", c =>
            {
                c.interval = 1.2f; c.firstDelay = 0.9f; c.maxX = 6f;
            });
            layer.mine = mine;
            EditorUtility.SetDirty(layer);
            return Prefab("EnemySower", Picture("enemy_sower"), config, 0.55f, 1.3f, (go, body, _) =>
            {
                Set(go.AddComponent<SweepMovement>(), ("config", sweep));
                Set(go.AddComponent<MineLayer>(), ("config", layer));
                Bob(go, body);
            });
        }

        static Enemy MinePrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyMine", c =>
            {
                c.hitPoints = 2; c.fallSpeed = 0.9f; c.swayAmplitude = 0f; c.contactDamage = 2; c.specialCharge = 0.01f;
                c.gold = 1; c.bulletPrefab = null;
            });
            var fuse = Data<MineConfig>("MineFuse", c =>
            {
                c.fuse = 2.8f; c.warnTime = 0.9f; c.blinksPerSecond = 7f; c.bullets = 8; c.bulletSpeed = 3.8f;
                c.bulletDamage = 1;
            });
            fuse.bulletPrefab = bullet;
            EditorUtility.SetDirty(fuse);
            Sprite blink = ProceduralArt.Glow("glow_mine", 32, Hex("#FF5A2E"));
            return Prefab("EnemyMine", Picture("enemy_mine"), config, 0.35f, 0.7f, (go, _, _) =>
            {
                GameObject warning = Child(go, "FuseWarning");
                // A halo behind the mine, so a mine about to burst is never taken for a fireball.
                warning.transform.localScale = Vector3.one * 2.1f;
                AddSprite(warning, blink, EnemyOrder - 2);
                warning.SetActive(false);
                go.AddComponent<EnemyMovement>();
                Set(go.AddComponent<MineFuse>(), ("config", fuse), ("warning", warning));
            });
        }

        /// <summary>Enters from the side and crosses, firing short fans downward.</summary>
        static Enemy PincerPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyPincer", c =>
            {
                c.hitPoints = 8; c.contactDamage = 2; c.specialCharge = 0.08f; c.gold = 12;
                c.firstShotDelay = 0.8f; c.shotInterval = 1.8f; c.telegraphTime = 0.4f;
                c.bulletSpeed = 6f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 34f; c.bulletPrefab = bullet;
                c.pattern = ShotPattern.Aimed; c.burstCount = 1;
            });
            var sweep = Data<SweepConfig>("PincerSweep", c =>
            {
                c.height = new Vector2(3f, 9f); c.speed = 3.4f; c.bobAmplitude = 0.7f; c.bobFrequency = 2.4f; c.sink = 0.35f;
            });
            return Prefab("EnemyPincer", Picture("enemy_pincer"), config, 0.55f, 1.2f, (go, body, warning) =>
            {
                Set(go.AddComponent<SweepMovement>(), ("config", sweep));
                Shooter(go, warning);
                Bob(go, body);
            });
        }

        /// <summary>The shield carrier: hovers, covering the machines around it.</summary>
        static Enemy WardenPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyWarden", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 3f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 25;
                c.firstShotDelay = 2f; c.shotInterval = 3.2f; c.telegraphTime = 0.6f;
                c.bulletSpeed = 4f; c.bulletDamage = 1; c.bulletCount = 8; c.bulletPrefab = bullet;
                c.pattern = ShotPattern.Ring; c.ringTwist = 22f;
            });
            var hover = Data<HoverConfig>("WardenHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 8.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.6f; c.maxCentreX = 4.5f; c.stayTime = 9f; c.leaveSpeed = 3.5f; c.leaveSink = 0.3f;
            });
            var shield = Data<ShieldConfig>("WardenShield", c => c.radius = 3.6f);
            Sprite bubble = ProceduralArt.ShieldBubble(shield.radius);
            return Prefab("EnemyWarden", Picture("enemy_warden"), config, 0.9f, 1.9f, (go, body, warning) =>
            {
                AddSprite(Child(go, "Shield"), bubble, EnemyOrder + 2);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<ShieldAura>(), ("config", shield));
                Shooter(go, warning);
                Bob(go, body);
            });
        }

        /// <summary>Armoured rock shell; breaks into two quick drones.</summary>
        static Enemy TumblerPrefab(Bullet bullet)
        {
            var childConfig = Data<EnemyConfig>("EnemyMiteChild", c =>
            {
                c.hitPoints = 1; c.fallSpeed = 3f; c.contactDamage = 1; c.specialCharge = 0.01f; c.gold = 2;
                c.bulletPrefab = null;
            });
            // Already below its aim height when it appears: it warns at once, then dives.
            var dive = Data<DiverConfig>("MiteDive", c =>
            {
                c.aimHeight = 20f; c.warnTime = 0.55f; c.diveSpeed = 9f;
            });
            Enemy child = EnemyPrefab("EnemyMiteChild", Picture("enemy_rockmite"), _warningOrb, childConfig, 0.35f,
                new Vector2(0f, -0.2f), 0.7f, dive);
            var config = Data<EnemyConfig>("EnemyTumbler", c =>
            {
                c.hitPoints = 28; c.fallSpeed = 1.4f; c.swayAmplitude = 0.8f; c.swayFrequency = 0.8f; c.contactDamage = 3;
                c.specialCharge = 0.18f; c.gold = 28;
                c.firstShotDelay = 1.6f; c.shotInterval = 2.4f; c.telegraphTime = 0.55f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 60f; c.bulletPrefab = bullet;
            });
            SplitConfig split = Split("TumblerSplit", child, 2, 0.8f, 0f);
            return Prefab("EnemyTumbler", Picture("enemy_tumbler"), config, 0.75f, 1.8f, (go, body, warning) =>
            {
                go.AddComponent<EnemyMovement>();
                Shooter(go, warning);
                Set(go.AddComponent<SplitOnDeath>(), ("config", split));
                Bob(go, body);
            });
        }

        /// <summary>Hovers, marks a line below it, then fires a beam down it.</summary>
        static Enemy LancerPrefab()
        {
            var config = Data<EnemyConfig>("EnemyLancer", c =>
            {
                c.hitPoints = 16; c.fallSpeed = 5f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 22;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("LancerHover", c =>
            {
                c.stopHeight = new Vector2(7f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0f;
                c.strafeFrequency = 0f; c.maxCentreX = 5.5f; c.stayTime = 7f; c.leaveSpeed = 6f; c.leaveSink = 0.3f;
            });
            var attack = Data<BeamConfig>("LancerBeam", c =>
            {
                c.firstDelay = 0.4f; c.warnTime = 0.9f; c.fireTime = 0.8f; c.pause = 1.3f;
            });
            Sprite line = ProceduralArt.WarningColumn("warning_beam", BeamHitWidth, ColumnLength);
            Sprite[] frames = ProceduralArt.Beam("beam_lancer", BeamPictureWidth, ColumnLength, 6);
            const float muzzle = 0.45f; // the lens, below the centre
            return Prefab("EnemyLancer", Picture("enemy_lancer"), config, 0.7f, 1.7f, (go, body, _) =>
            {
                ColumnWarning column = Column(go, line, BeamHitWidth / 2f, muzzle);

                // Its own body, so that the ship's bullets hitting the beam are not taken as hits on the Lancer.
                GameObject beam = Child(go, "Beam", new Vector2(0f, -muzzle - ColumnLength / 2f));
                beam.layer = EnemyShot;
                AddSprite(beam, frames[0], EnemyShotOrder - 1);
                Set(beam.AddComponent<FrameLoop>(), ("frames", frames));
                var box = beam.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(BeamHitWidth, ColumnLength);
                AddKinematicBody(beam);
                beam.AddComponent<Hazard>();
                beam.SetActive(false);

                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<BeamAttack>(), ("config", attack), ("column", column), ("beam", beam));
                Bob(go, body);
            });
        }

        /// <summary>A warning line hanging from <paramref name="below"/> units under the enemy.</summary>
        static ColumnWarning Column(GameObject go, Sprite line, float halfWidth, float below)
        {
            GameObject picture = Child(go, "WarningLine", new Vector2(0f, -below - ColumnLength / 2f));
            AddSprite(picture, line, EnemyOrder - 3);
            picture.SetActive(false);
            var column = go.AddComponent<ColumnWarning>();
            Set(column, ("line", picture), ("halfWidth", halfWidth));
            return column;
        }

        // ------------------------------------------------------------------------------------------ levels

        /// <summary>Adds levels 6-9 after Sector 1's in the catalog.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            var levels = new[]
            {
                Level("Level06", "LEVEL 6", "Pallas approach - the asteroid belt", Hard(1.6f, 1.2f, 1.4f), 2f,
                    Level6Waves(cast, power, wingmen), Pay(1.8f, 2000), Built(1.8f, 1.35f)),
                Level("Level07", "LEVEL 7", "The mining lanes", Hard(1.75f, 1.22f, 1.42f), 2f,
                    Level7Waves(cast, power, wingmen), Pay(1.9f, 2200), Built(1.9f, 1.4f)),
                Level("Level08", "LEVEL 8", "The Zharuun mining colony", Hard(1.9f, 1.25f, 1.45f), 2f,
                    Level8Waves(cast, power, wingmen), Pay(2.05f, 2400), Built(2.05f, 1.45f)),
                Level("Level09", "LEVEL 9", "The foundry yards", Hard(2.05f, 1.28f, 1.5f), 2f,
                    Level9Waves(cast, power, wingmen), Pay(2.2f, 2600), Built(2.2f, 1.5f))
            };

            var stars = new Stars(display);
            Scenery(levels[0], display, stars, 0, 7, "#14100F", "#0F0C0D", "#0A090C");
            Scenery(levels[1], display, stars, 1, 8, "#17110D", "#100C0C", "#0A080B");
            Scenery(levels[2], display, stars, 2, 6, "#130F11", "#0E0B0E", "#09070B");
            Scenery(levels[3], display, stars, 3, 9, "#1A100C", "#120B0B", "#0B0709");
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);

            catalog.levels = catalog.levels.Concat(levels).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        static readonly Color DustNebula = new(0.62f, 0.55f, 0.26f);
        static readonly Color WreckTint = new(0.46f, 0.46f, 0.52f);

        /// <summary>
        /// Grey-brown dust and broken mining machinery. The drifting rocks behind are small and dim, so they are not
        /// taken for the asteroids that can be hit.
        /// </summary>
        static void Scenery(LevelDefinition level, DisplayConfig display, Stars stars, int firstWreck, int farRocks,
            params string[] sky)
        {
            Sprite[] wrecks = Numbered($"{Art}/Backgrounds/mining_wreck_", 4);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Landmark(wrecks[firstWreck], display, -3.2f, 25f, 0.7f, 1.8f, WreckTint, LandmarkOrder),
                Landmark(wrecks[(firstWreck + 1) % 4], display, 3f, 110f, 0.7f, 2.2f, WreckTint, LandmarkOrder),
                Landmark(wrecks[(firstWreck + 2) % 4], display, -2f, 200f, 0.7f, 1.6f, WreckTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(3, 0.24f, DustNebula, 0f),
                Rocks(Asteroids, false, farRocks, 0f, Forever, 5f)
            };
            level.sky = Sky(sky);
        }

        // Rewards (power, wingmen) drop from waves destroyed completely. Sweeping enemies (Pincer, Sower) enter from
        // the side their x points to.

        /// <summary>Level 6: breakable asteroids, the drone and the Driller.</summary>
        static Wave[] Level6Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Mite, 4, 0.7f, -0.6f, 0.4f, power);
            w.Add(9, c.Rock, 1, 0, 0f);
            w.Add(15, c.Rock, 2, 1.5f, -0.6f, 1.2f);
            w.Add(21, c.Mite, 5, 0.6f, 0.8f, -0.4f, power);
            // The Driller arrives, alone first.
            w.Add(30, c.Driller, 1, 0, 0f);
            w.Add(36, c.Driller, 2, 1.2f, -0.6f, 1.2f);
            w.Add(42, c.RockMedium, 4, 0.7f, -0.75f, 0.5f);
            w.Add(48, c.Mite, 6, 0.5f, -0.85f, 0.34f, power);
            w.Add(56, c.Rock, 3, 1.2f, 0.7f, -0.7f);
            w.Add(60, c.Driller, 3, 1f, -0.7f, 0.7f, wingmen);
            w.Add(70, c.Mite, 6, 0.5f, 0.85f, -0.34f);
            w.Add(74, c.Rock, 2, 1f, -0.5f, 1f);
            w.Add(82, c.Driller, 4, 0.8f, 0.75f, -0.5f, power);
            w.Add(90, c.RockMedium, 6, 0.5f, -0.85f, 0.34f);
            w.Add(96, c.Mite, 8, 0.4f, -0.85f, 0.24f, power);
            w.Add(106, c.Rock, 3, 1f, -0.7f, 0.7f);
            w.Add(110, c.Driller, 3, 0.9f, 0.6f, -0.6f);
            w.Add(120, c.Mite, 6, 0.5f, 0.85f, -0.34f);
            w.Add(124, c.RockMedium, 5, 0.6f, -0.8f, 0.4f);
            w.Add(132, c.Driller, 5, 0.7f, -0.8f, 0.4f, power);
            w.Add(142, c.Rock, 4, 0.9f, 0.75f, -0.5f);
            w.Add(148, c.Mite, 8, 0.4f, 0.85f, -0.24f, wingmen);
            w.Add(158, c.Driller, 4, 0.8f, -0.75f, 0.5f);
            w.Add(164, c.RockMedium, 6, 0.45f, 0.85f, -0.34f);
            w.Add(172, c.Mite, 7, 0.45f, -0.85f, 0.28f, power);
            w.Add(180, c.Rock, 3, 0.9f, -0.6f, 0.6f);
            w.Add(186, c.Driller, 5, 0.6f, 0.8f, -0.4f);
            w.Add(196, c.Mite, 8, 0.4f, -0.85f, 0.24f);
            w.Add(200, c.Rock, 2, 0.8f, 0.5f, -1f);
            w.Add(210, c.Driller, 4, 0.7f, -0.75f, 0.5f, power);
            w.Add(218, c.RockMedium, 6, 0.4f, -0.85f, 0.34f);
            w.Add(224, c.Mite, 8, 0.35f, 0.85f, -0.24f);
            w.Add(234, c.Rock, 4, 0.8f, -0.75f, 0.5f);
            w.Add(240, c.Driller, 5, 0.6f, -0.8f, 0.4f);
            // Finale.
            w.Add(252, c.Mite, 10, 0.35f, -0.85f, 0.19f, power);
            w.Add(258, c.Rock, 4, 0.6f, 0.75f, -0.5f);
            w.Add(266, c.Driller, 6, 0.5f, 0.8f, -0.32f, wingmen);
            w.Add(274, c.RockMedium, 6, 0.4f, -0.85f, 0.34f);
            w.Add(280, c.Mite, 10, 0.3f, 0.85f, -0.19f);
            w.Add(286, c.Driller, 6, 0.5f, -0.8f, 0.32f);
            return w.ToArray();
        }

        /// <summary>Level 7: the Sower's mines and the Pincer.</summary>
        static Wave[] Level7Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Mite, 5, 0.6f, -0.8f, 0.4f, power);
            w.Add(9, c.Pincer, 1, 0, -1f);
            w.Add(14, c.Pincer, 2, 1.2f, 1f, -2f);
            w.Add(20, c.Rock, 2, 1f, -0.5f, 1f);
            w.Add(23, c.Mite, 6, 0.5f, 0.85f, -0.34f, power);
            // The Sower arrives.
            w.Add(31, c.Sower, 1, 0, -1f, 0f, power);
            w.Add(40, c.Driller, 3, 0.9f, 0.6f, -0.6f);
            w.Add(45, c.Sower, 1, 0, 1f);
            w.Add(48, c.Pincer, 3, 1f, -1f, 0f);
            w.Add(56, c.Mite, 8, 0.4f, -0.85f, 0.24f, power);
            w.Add(64, c.Rock, 3, 1f, 0.7f, -0.7f);
            w.Add(68, c.Sower, 2, 1.5f, -1f, 2f, wingmen);
            w.Add(76, c.Pincer, 4, 0.8f, 1f, -2f);
            w.Add(84, c.Driller, 4, 0.8f, -0.75f, 0.5f, power);
            w.Add(92, c.Mite, 8, 0.4f, 0.85f, -0.24f);
            w.Add(96, c.Sower, 2, 1f, 1f, -2f);
            w.Add(106, c.Pincer, 4, 0.7f, -1f, 0f, power);
            w.Add(112, c.Rock, 3, 0.9f, -0.7f, 0.7f);
            w.Add(120, c.Driller, 4, 0.8f, 0.75f, -0.5f);
            w.Add(126, c.Mite, 8, 0.4f, -0.85f, 0.24f);
            w.Add(132, c.Sower, 2, 1f, -1f, 2f);
            w.Add(138, c.Pincer, 5, 0.7f, 1f, -2f, power);
            w.Add(148, c.RockMedium, 6, 0.5f, -0.85f, 0.34f);
            w.Add(154, c.Mite, 8, 0.35f, 0.85f, -0.24f, wingmen);
            w.Add(162, c.Sower, 2, 0.8f, 1f, -2f);
            w.Add(168, c.Driller, 5, 0.6f, -0.8f, 0.4f);
            w.Add(176, c.Pincer, 4, 0.6f, -1f, 2f);
            w.Add(184, c.Rock, 3, 0.8f, 0.6f, -0.6f);
            w.Add(190, c.Mite, 9, 0.35f, -0.85f, 0.21f, power);
            w.Add(198, c.Sower, 2, 1f, -1f, 2f);
            w.Add(204, c.Pincer, 5, 0.6f, 1f, -2f);
            w.Add(212, c.Driller, 5, 0.6f, 0.8f, -0.4f);
            w.Add(220, c.Mite, 8, 0.35f, 0.85f, -0.24f, power);
            w.Add(228, c.Sower, 2, 0.8f, 1f, -2f);
            w.Add(234, c.Pincer, 4, 0.6f, -1f, 0f);
            w.Add(240, c.Rock, 3, 0.7f, -0.7f, 0.7f);
            // Finale.
            w.Add(250, c.Pincer, 6, 0.6f, 1f, -2f, power);
            w.Add(256, c.Mite, 10, 0.3f, -0.85f, 0.19f);
            w.Add(262, c.Sower, 3, 1.2f, -1f, 2f, wingmen);
            w.Add(270, c.Driller, 6, 0.5f, -0.8f, 0.32f);
            w.Add(278, c.Pincer, 6, 0.5f, -1f, 2f);
            w.Add(286, c.Mite, 10, 0.3f, 0.85f, -0.19f);
            return w.ToArray();
        }

        /// <summary>Level 8: the Warden and the machines it shields.</summary>
        static Wave[] Level8Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Mite, 6, 0.5f, -0.85f, 0.34f, power);
            w.Add(9, c.Pincer, 2, 1f, -1f, 2f);
            w.Add(15, c.Mite, 6, 0.5f, 0.85f, -0.34f, power);
            // The Warden arrives with an escort under its shield.
            w.Add(23, c.Warden, 1, 0, 0f, 0f, power);
            w.Add(25, c.Mite, 4, 0.6f, -0.45f, 0.3f);
            w.Add(36, c.Driller, 3, 0.9f, -0.6f, 0.6f);
            w.Add(41, c.Sower, 1, 0, 1f);
            w.Add(46, c.Warden, 1, 0, -0.45f);
            w.Add(48, c.Mite, 6, 0.4f, -0.8f, 0.15f, power);
            w.Add(58, c.Pincer, 4, 0.7f, 1f, -2f);
            w.Add(64, c.Rock, 3, 0.9f, -0.7f, 0.7f);
            w.Add(70, c.Warden, 2, 1f, -0.55f, 1.1f, wingmen);
            w.Add(72, c.Mite, 8, 0.4f, -0.7f, 0.2f);
            w.Add(86, c.Sower, 2, 1f, -1f, 2f);
            w.Add(92, c.Driller, 4, 0.7f, 0.75f, -0.5f, power);
            w.Add(100, c.Warden, 1, 0, 0.4f);
            w.Add(102, c.Pincer, 4, 0.8f, -1f, 2f);
            w.Add(112, c.Mite, 9, 0.35f, -0.85f, 0.21f, power);
            w.Add(120, c.Rock, 3, 0.8f, 0.7f, -0.7f);
            w.Add(126, c.Warden, 2, 0.8f, -0.55f, 1.1f);
            w.Add(129, c.Driller, 4, 0.8f, -0.75f, 0.5f);
            w.Add(140, c.Sower, 2, 0.8f, 1f, -2f, power);
            w.Add(146, c.Pincer, 5, 0.6f, 1f, -2f);
            w.Add(156, c.Warden, 1, 0, -0.35f, 0f, wingmen);
            w.Add(158, c.Mite, 10, 0.35f, 0.7f, -0.15f);
            w.Add(170, c.Driller, 5, 0.6f, -0.8f, 0.4f, power);
            w.Add(178, c.RockMedium, 6, 0.45f, 0.85f, -0.34f);
            w.Add(184, c.Warden, 2, 0.8f, 0.55f, -1.1f);
            w.Add(186, c.Pincer, 4, 0.7f, -1f, 2f);
            w.Add(198, c.Sower, 2, 0.8f, -1f, 2f);
            w.Add(204, c.Mite, 10, 0.3f, -0.85f, 0.19f, power);
            w.Add(212, c.Warden, 1, 0, 0f);
            w.Add(214, c.Driller, 5, 0.6f, 0.8f, -0.4f);
            w.Add(224, c.Pincer, 5, 0.6f, 1f, -2f);
            w.Add(232, c.Rock, 3, 0.7f, -0.7f, 0.7f);
            w.Add(240, c.Sower, 2, 0.8f, 1f, -2f);
            // Finale.
            w.Add(250, c.Warden, 2, 1f, -0.55f, 1.1f, power);
            w.Add(252, c.Mite, 10, 0.35f, -0.85f, 0.19f);
            w.Add(262, c.Pincer, 6, 0.5f, -1f, 2f, wingmen);
            w.Add(270, c.Driller, 6, 0.5f, 0.8f, -0.32f);
            w.Add(278, c.Warden, 1, 0, 0f);
            w.Add(280, c.Mite, 10, 0.3f, 0.85f, -0.19f);
            w.Add(288, c.Sower, 2, 0.6f, -1f, 2f);
            return w.ToArray();
        }

        /// <summary>Level 9: the Tumbler and the Lancer, with everything before them.</summary>
        static Wave[] Level9Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Mite, 6, 0.5f, -0.85f, 0.34f, power);
            w.Add(9, c.Pincer, 3, 0.8f, -1f, 2f);
            w.Add(15, c.Mite, 6, 0.5f, 0.85f, -0.34f, power);
            // The Tumbler arrives, then the Lancer.
            w.Add(22, c.Tumbler, 1, 0, 0f, 0f, power);
            w.Add(32, c.Driller, 3, 0.8f, -0.6f, 0.6f);
            w.Add(38, c.Lancer, 1, 0, 0.4f, 0f, power);
            w.Add(47, c.Tumbler, 2, 1.2f, -0.55f, 1.1f);
            w.Add(53, c.Sower, 2, 1f, -1f, 2f);
            w.Add(60, c.Lancer, 2, 1.5f, -0.65f, 1.3f, wingmen);
            w.Add(68, c.Mite, 9, 0.35f, -0.85f, 0.21f, power);
            w.Add(76, c.Warden, 1, 0, 0f);
            w.Add(78, c.Tumbler, 2, 1f, -0.4f, 0.8f);
            w.Add(90, c.Pincer, 5, 0.6f, 1f, -2f);
            w.Add(96, c.Driller, 4, 0.7f, 0.75f, -0.5f, power);
            w.Add(104, c.Lancer, 2, 1f, 0.7f, -1.4f);
            w.Add(110, c.Rock, 3, 0.8f, -0.7f, 0.7f);
            w.Add(118, c.Tumbler, 3, 1f, -0.7f, 0.7f, power);
            w.Add(128, c.Sower, 2, 0.8f, 1f, -2f);
            w.Add(134, c.Mite, 10, 0.3f, 0.85f, -0.19f);
            w.Add(140, c.Warden, 1, 0, 0.35f);
            w.Add(142, c.Lancer, 2, 1f, -0.5f, 0.9f, power);
            w.Add(154, c.Pincer, 5, 0.6f, -1f, 2f);
            w.Add(160, c.Driller, 5, 0.6f, -0.8f, 0.4f);
            w.Add(168, c.Tumbler, 2, 0.8f, 0.55f, -1.1f, wingmen);
            w.Add(176, c.Lancer, 3, 1f, -0.75f, 0.75f);
            w.Add(186, c.Mite, 10, 0.3f, -0.85f, 0.19f, power);
            w.Add(192, c.Sower, 2, 0.8f, -1f, 2f);
            w.Add(200, c.Tumbler, 3, 0.8f, 0.7f, -0.7f);
            w.Add(208, c.Warden, 2, 0.8f, -0.55f, 1.1f);
            w.Add(210, c.Pincer, 5, 0.6f, 1f, -2f, power);
            w.Add(222, c.Lancer, 2, 0.8f, 0.7f, -1.4f);
            w.Add(228, c.Driller, 6, 0.5f, 0.8f, -0.32f);
            w.Add(236, c.Tumbler, 3, 0.8f, -0.7f, 0.7f);
            w.Add(244, c.Mite, 10, 0.3f, 0.85f, -0.19f);
            // Finale.
            w.Add(252, c.Lancer, 3, 0.8f, -0.75f, 0.75f, power);
            w.Add(258, c.Pincer, 6, 0.5f, -1f, 2f);
            w.Add(266, c.Warden, 1, 0, 0f, 0f, wingmen);
            w.Add(268, c.Tumbler, 2, 0.6f, -0.45f, 0.9f);
            w.Add(278, c.Driller, 6, 0.5f, -0.8f, 0.32f);
            w.Add(284, c.Lancer, 2, 0.8f, -0.6f, 1.2f);
            w.Add(290, c.Tumbler, 3, 0.8f, 0.7f, -0.7f);
            return w.ToArray();
        }
    }
}
