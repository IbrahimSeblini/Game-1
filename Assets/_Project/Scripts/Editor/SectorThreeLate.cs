using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// The second half of Sector 3: the crystal snakes, Bladewing, Spinner, Phantom, mirror pylons, Geode and Mortar,
    /// and the waves of levels 13 and 14.
    /// </summary>
    public static partial class SectorThree
    {
        const float SnakeSpeed = 5.5f;
        /// <summary>Distance between the head and the first wagon, and between wagons.</summary>
        const float NeckSpacing = 1.05f, LinkSpacing = 0.85f;
        const int SnakeLinks = 14;

        // ------------------------------------------------------------------------------------------ snakes

        /// <summary>A snake is a head and a train of wagons, all following one path.</summary>
        public struct Serpent
        {
            public Enemy Head, Link;
        }

        internal static Vector2 P(float x, float y) => new(x, y);

        /// <summary>A crystal snake on its own path. Paths are written coming in on the left.</summary>
        static Serpent SerpentPrefabs(string name, Bullet shard, params Vector2[] points) =>
            SerpentPrefabs(name, "Serpent", "serpent", shard, (10, 18), (3, 3), points);

        /// <summary>
        /// A snake of one <paramref name="kind"/> (its data and prefab names) and <paramref name="picture"/> (its art) on
        /// its own path: head and wagon hit points and gold as given (used when the data is first made or reset).
        /// <paramref name="tuneHead"/>, if given, changes the head's other numbers when they are first made or reset.
        /// </summary>
        internal static Serpent SerpentPrefabs(string name, string kind, string picture, Bullet bullet,
            (int hitPoints, int gold) headStats, (int hitPoints, int gold) linkStats, params Vector2[] points) =>
            SerpentPrefabs(name, kind, picture, bullet, headStats, linkStats, null, points);

        internal static Serpent SerpentPrefabs(string name, string kind, string picture, Bullet bullet,
            (int hitPoints, int gold) headStats, (int hitPoints, int gold) linkStats, System.Action<EnemyConfig> tuneHead,
            params Vector2[] points)
        {
            SnakePathConfig path = Data<SnakePathConfig>($"SnakePath{name}", c =>
            {
                c.points = points;
                c.speed = SnakeSpeed;
            });
            var head = Data<EnemyConfig>($"Enemy{kind}Head", c =>
            {
                c.hitPoints = headStats.hitPoints; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.1f;
                c.gold = headStats.gold;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.2f; c.telegraphTime = 0.4f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 36f; c.bulletPrefab = bullet;
                tuneHead?.Invoke(c);
            });
            var link = Data<EnemyConfig>($"Enemy{kind}Link", c =>
            {
                c.hitPoints = linkStats.hitPoints; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.015f;
                c.gold = linkStats.gold;
                c.bulletPrefab = null;
            });
            const float linkScale = 0.8f;
            return new Serpent
            {
                Head = SectorTwo.Prefab($"Enemy{kind}Head{name}", SectorTwo.Picture($"enemy_{picture}_head"), head, 0.5f,
                    1.2f, (go, _, warning) =>
                    {
                        Set(go.AddComponent<SnakeMovement>(), ("path", path));
                        SectorTwo.Shooter(go, warning);
                    }),
                Link = SectorTwo.Prefab($"Enemy{kind}Link{name}", SectorTwo.Picture($"enemy_{picture}_link"), link, 0.4f,
                    0.6f, (go, body, _) =>
                    {
                        body.transform.localScale = new Vector3(linkScale, linkScale, 1f);
                        Set(go.AddComponent<SnakeMovement>(), ("path", path));
                    })
            };
        }

        /// <summary>
        /// One whole snake at <paramref name="time"/>: the head, then its wagons one behind the other. A negative x comes
        /// in on the left. The reward drops if (almost) every wagon is destroyed.
        /// </summary>
        internal static void Snake(Waves w, float time, Serpent serpent, float x, Pickup reward = null)
        {
            w.Add(time, serpent.Head, 1, 0, x);
            w.Add(time + NeckSpacing / SnakeSpeed, serpent.Link, SnakeLinks, LinkSpacing / SnakeSpeed, x, 0f, reward);
        }

        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>The Bladewing: dashes across the screen at your height, leaving shards behind.</summary>
        static Enemy BladewingPrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyBladewing", c =>
            {
                c.hitPoints = 14; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.12f; c.gold = 22;
                c.bulletPrefab = null;
            });
            DashConfig dash = Data<DashConfig>("BladewingDash", c =>
            {
                c.entryX = 9.2f; c.holdX = 6.4f; c.enterSpeed = 6f; c.warnTime = 0.8f; c.dashSpeed = 15f; c.dashes = 2;
                c.height = new Vector2(-7f, 6f); c.shardEvery = 2.6f; c.shardSpeed = 3.4f; c.shardDamage = 1;
            });
            dash.shardPrefab = shard;
            EditorUtility.SetDirty(dash);
            const float scale = 1.25f, muzzle = 0.7f, length = 14f, width = 1.1f;
            Sprite line = ProceduralArt.WarningColumn("warning_dash", width, length, 0.8f);
            return SectorTwo.Prefab("EnemyBladewing", SectorTwo.Picture("enemy_bladewing"), config, 0.5f * scale, 1.4f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    ColumnWarning column = SectorTwo.Column(go, line, width / 2f, muzzle, null, length);
                    Set(go.AddComponent<DashMovement>(), ("config", dash), ("column", column));
                });
        }

        /// <summary>The Spinner: a turning crystal that sprays a spiral of shards.</summary>
        static Enemy SpinnerPrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemySpinner", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 3.5f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 26;
                c.firstShotDelay = 1.6f; c.shotInterval = 3.4f; c.telegraphTime = 0.6f;
                c.bulletSpeed = 3.6f; c.bulletDamage = 1; c.bulletCount = 3; c.bulletPrefab = shard;
                c.pattern = ShotPattern.Ring; c.burstCount = 14; c.burstGap = 0.13f; c.ringTwist = 11f;
            });
            var hover = Data<HoverConfig>("SpinnerHover", c =>
            {
                c.stopHeight = new Vector2(5.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 0.8f;
                c.strafeFrequency = 0.6f; c.maxCentreX = 5f; c.stayTime = 9f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemySpinner", SectorTwo.Picture("enemy_spinner"), config, 0.45f * scale, 1.5f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    body.gameObject.AddComponent<Spin>();
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>The Phantom: fades out and reappears somewhere else; hit it while it is there.</summary>
        static Enemy PhantomPrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyPhantom", c =>
            {
                c.hitPoints = 16; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 28;
                c.bulletPrefab = null;
            });
            PhantomConfig phantom = Data<PhantomConfig>("PhantomBlink", c =>
            {
                c.hiddenTime = 0.9f; c.fadeTime = 0.35f; c.solidTime = 2.2f; c.shotDelay = 0.7f; c.appearances = 4;
                c.maxX = 5.5f; c.height = new Vector2(2.5f, 10f); c.leaveSpeed = 8f;
                c.shards = 5; c.spreadAngle = 56f; c.shardSpeed = 4.6f; c.shardDamage = 1;
            });
            phantom.shardPrefab = shard;
            EditorUtility.SetDirty(phantom);
            Sprite shine = ProceduralArt.Glow("glow_phantom", 32, Hex("#FF7AD8"));
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemyPhantom", SectorTwo.Picture("enemy_phantom"), config, 0.45f * scale, 1.4f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject glint = Child(go, "Glint");
                    glint.transform.localScale = Vector3.one * 1.6f;
                    SpriteRenderer glintSprite = AddSprite(glint, shine, EnemyOrder + 1);
                    glintSprite.color = new Color(1f, 1f, 1f, 0.7f);
                    Set(glint.AddComponent<Flicker>(), ("targets", new[] { glintSprite }), ("amount", 0.4f),
                        ("speed", 14f));
                    // The body, its outline and its shadow fade together.
                    SpriteRenderer[] pictures =
                    {
                        body, body.transform.Find("Outline").GetComponent<SpriteRenderer>(),
                        go.transform.Find("Shadow").GetComponent<SpriteRenderer>()
                    };
                    Set(go.AddComponent<PhantomBlink>(), ("config", phantom), ("pictures", pictures), ("glint", glint));
                    SectorTwo.Bob(go, body);
                });
        }

        const float PylonGap = 5.5f, PylonScale = 1.15f;
        /// <summary>How much of the gap the pylons themselves take up.</summary>
        const float PylonWidth = 1.1f;

        static MirrorConfig PylonMirror(Bullet shard)
        {
            MirrorConfig mirror = Data<MirrorConfig>("PylonMirror", c =>
            {
                c.shardSpeed = 5f; c.shardDamage = 1; c.reflectCooldown = 0.35f; c.openBefore = 0f; c.openAfter = 0f;
            });
            mirror.shardPrefab = shard;
            EditorUtility.SetDirty(mirror);
            return mirror;
        }

        /// <summary>
        /// Mirror pylons: two pylons sink down the screen with a mirror wall between them that sends your shots back.
        /// Destroy either one to drop the wall. Returns the left pylon, which brings the right one with it.
        /// </summary>
        static Enemy PylonPrefabs(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyPylon", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 1.5f; c.swayAmplitude = 0f; c.swayFrequency = 0f; c.contactDamage = 3;
                c.specialCharge = 0.1f; c.gold = 18;
                c.firstShotDelay = 2f; c.shotInterval = 3f; c.telegraphTime = 0.5f;
                c.bulletSpeed = 4.8f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = shard;
            });
            MirrorConfig mirror = PylonMirror(shard);
            Sprite art = SectorTwo.Picture("enemy_pylon"), pane = ProceduralArt.MirrorWall(PylonGap - PylonWidth);

            Enemy Pylon(string name, System.Action<GameObject> extra) =>
                SectorTwo.Prefab(name, art, config, 0.45f * PylonScale, 1.4f, (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(PylonScale, PylonScale, 1f);
                    go.AddComponent<EnemyMovement>();
                    SectorTwo.Shooter(go, warning);
                    extra?.Invoke(go);
                });

            Enemy right = Pylon("EnemyPylonRight", null);
            PylonConfig pair = Data<PylonConfig>("PylonPair", c => c.gap = PylonGap);
            pair.partner = right;
            EditorUtility.SetDirty(pair);
            return Pylon("EnemyPylon", go =>
            {
                GameObject wall = Child(go, "Wall", new Vector2(pair.gap / 2f, 0f));
                wall.layer = EnemyShip;
                var box = wall.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(pair.gap - PylonWidth, 0.3f);
                AddKinematicBody(wall);
                var surface = wall.AddComponent<MirrorSurface>();
                SpriteRenderer paneSprite = AddSprite(wall, pane, EnemyOrder - 2);
                Set(wall.AddComponent<Flicker>(), ("targets", new[] { paneSprite }), ("amount", 0.12f), ("speed", 5f));
                Set(go.AddComponent<PylonPair>(), ("config", pair), ("mirror", mirror), ("wall", surface));
            });
        }

        /// <summary>The Geode: grows crystals and fires bigger rings the longer it is left alive.</summary>
        static Enemy GeodePrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyGeode", c =>
            {
                c.hitPoints = 36; c.fallSpeed = 0.9f; c.swayAmplitude = 0.5f; c.swayFrequency = 0.7f;
                c.contactDamage = 3; c.specialCharge = 0.2f; c.gold = 36; c.bulletPrefab = null;
            });
            GeodeConfig grow = Data<GeodeConfig>("GeodeGrowth", c =>
            {
                c.growEvery = 3.5f; c.maxStage = 3; c.scalePerStage = 0.12f; c.shards = 5; c.shardsPerStage = 3;
                c.firstDelay = 1.8f; c.interval = 2.8f; c.telegraphTime = 0.5f; c.shardSpeed = 3.6f; c.shardDamage = 1;
            });
            grow.shardPrefab = shard;
            EditorUtility.SetDirty(grow);
            Sprite crystal = SectorTwo.Picture("hazard_crystal");
            const float scale = 1.4f;
            return SectorTwo.Prefab("EnemyGeode", SectorTwo.Picture("enemy_geode"), config, 0.48f * scale, 1.9f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Vector2[] spots = { new(-0.42f, 0.3f), new(0.44f, 0.12f), new(0f, -0.46f) };
                    var growths = new GameObject[spots.Length];
                    for (int i = 0; i < spots.Length; i++)
                    {
                        growths[i] = Child(body.gameObject, $"Growth{i + 1}", spots[i]);
                        growths[i].transform.localScale = new Vector3(0.45f, 0.45f, 1f);
                        AddSprite(growths[i], crystal, EnemyOrder + 1);
                        growths[i].SetActive(false);
                    }
                    go.AddComponent<EnemyMovement>();
                    Set(go.AddComponent<GeodeAttack>(), ("config", grow), ("shell", body.transform),
                        ("growths", growths), ("warning", warning));
                });
        }

        /// <summary>The Mortar: marks the spot under you and drops a crystal bomb on it.</summary>
        static Enemy MortarPrefab(Bullet shard)
        {
            var config = Data<EnemyConfig>("EnemyMortar", c =>
            {
                c.hitPoints = 20; c.fallSpeed = 3.5f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 30;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("MortarHover", c =>
            {
                c.stopHeight = new Vector2(7.5f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.6f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 5f; c.stayTime = 11f; c.leaveSpeed = 3.5f; c.leaveSink = 0.3f;
            });
            MortarConfig attack = Data<MortarConfig>("MortarBomb", c =>
            {
                c.firstDelay = 0.8f; c.flightTime = 1.4f; c.pause = 1.6f; c.radius = 1.5f; c.blastTime = 0.18f;
                c.shards = 8; c.shardSpeed = 3.8f; c.shardDamage = 1;
            });
            attack.shardPrefab = shard;
            EditorUtility.SetDirty(attack);
            Sprite rim = ProceduralArt.MarkRing(), disc = ProceduralArt.MarkFill();
            Sprite crystal = SectorTwo.Picture("hazard_crystal");
            Sprite flash = ProceduralArt.Glow("glow_blast", 32, Hex("#FF3CC8"));
            float flashScale = attack.radius * 2f / (32f / ProceduralArt.PixelsPerUnit);
            const float scale = 1.35f;
            return SectorTwo.Prefab("EnemyMortar", SectorTwo.Picture("enemy_mortar"), config, 0.48f * scale, 1.6f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject ring = Child(go, "Mark");
                    AddSprite(ring, rim, EnemyOrder - 4);
                    ring.SetActive(false);
                    GameObject fill = Child(go, "MarkFill");
                    AddSprite(fill, disc, EnemyOrder - 5);
                    fill.SetActive(false);
                    GameObject bomb = Child(go, "Bomb");
                    bomb.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                    AddSprite(bomb, crystal, EnemyOrder + 4);
                    bomb.SetActive(false);
                    // The blast hurts while it shows; it has its own body so that shots do not take it for the enemy.
                    GameObject blast = Child(go, "Blast");
                    blast.layer = EnemyShot;
                    blast.transform.localScale = new Vector3(flashScale, flashScale, 1f);
                    AddSprite(blast, flash, EnemyShotOrder - 1);
                    var circle = blast.AddComponent<CircleCollider2D>();
                    circle.isTrigger = true;
                    circle.radius = attack.radius / flashScale;
                    AddKinematicBody(blast);
                    blast.AddComponent<Hazard>();
                    blast.SetActive(false);

                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<DangerCircle>(), ("ring", ring.transform), ("fill", fill.transform));
                    Set(go.AddComponent<MortarAttack>(), ("config", attack), ("bomb", bomb.transform),
                        ("blast", blast.transform));
                    SectorTwo.Bob(go, body);
                });
        }

        // ------------------------------------------------------------------------------------------ levels 13-14

        /// <summary>Level 13: Bladewings and Spinners, and the Phantom among the snakes.</summary>
        static Wave[] Level13Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Glint, 6, 0.45f, -0.5f, 0f, power);
            Snake(w, 10, c.Weave, -0.5f, power);
            // The Bladewing arrives, alone first: leave its lane.
            w.Add(22, c.Bladewing, 1, 0, -1f);
            w.Add(28, c.Glint, 7, 0.4f, 0.6f, 0f, power);
            // The Spinner, alone first: weave through the spiral.
            w.Add(36, c.Spinner, 1, 0, 0f);
            Snake(w, 46, c.Zigzag, -0.5f);
            // The Phantom, alone first: hit it while it is there.
            w.Add(56, c.Phantom, 1, 0, 0f);
            w.Add(62, c.GlintDiver, 5, 0.45f, -0.7f, 0.35f, wingmen);
            w.Add(70, c.Bladewing, 2, 1.8f, -1f, 2f);
            Snake(w, 78, c.Loop, 0.5f, power);
            w.Add(88, c.Spinner, 2, 1.2f, -0.55f, 1.1f);
            w.Add(96, c.Crystal, 3, 0.8f, 0.7f, -0.7f);
            w.Add(102, c.Phantom, 2, 1.4f, 0f);
            Snake(w, 110, c.Weave, 0.5f, power);
            Snake(w, 114, c.Weave, -0.5f);
            w.Add(126, c.Bladewing, 3, 1.4f, -1f, 1f);
            w.Add(134, c.Spinner, 1, 0, 0f);
            w.Add(136, c.Glint, 9, 0.32f, -0.6f, 0f, power);
            w.Add(144, c.Phantom, 2, 1.2f, 0f);
            Snake(w, 152, c.Zigzag, 0.5f, wingmen);
            w.Add(160, c.Needler, 2, 0.8f, -0.6f, 1.2f);
            w.Add(168, c.Bladewing, 2, 1.2f, 1f, -2f);
            w.Add(172, c.Spinner, 2, 1f, -0.55f, 1.1f, power);
            Snake(w, 182, c.Loop, -0.5f);
            w.Add(192, c.Mirrorback, 1, 0, 0f);
            w.Add(194, c.Phantom, 2, 1f, 0f, 0f, power);
            Snake(w, 204, c.Weave, -0.5f, power);
            w.Add(210, c.Bladewing, 3, 1.1f, 1f, -1f);
            w.Add(218, c.Spinner, 2, 1f, -0.6f, 1.2f);
            Snake(w, 226, c.Zigzag, -0.5f);
            Snake(w, 229, c.Zigzag, 0.5f, power);
            w.Add(240, c.Phantom, 3, 1f, 0f);
            // Finale.
            w.Add(250, c.Spinner, 3, 0.9f, -0.65f, 0.65f, wingmen);
            Snake(w, 256, c.Loop, 0.5f);
            w.Add(262, c.Bladewing, 4, 1f, -1f, 0.66f);
            Snake(w, 270, c.Weave, -0.5f, power);
            Snake(w, 274, c.Weave, 0.5f);
            w.Add(282, c.Phantom, 3, 0.8f, 0f);
            // Extra spirals through the middle and late level (it must throw more than level 12).
            w.Add(66, c.Spinner, 1, 0, -0.55f);
            w.Add(120, c.Spinner, 2, 1.2f, -0.6f, 1.2f);
            w.Add(198, c.Spinner, 2, 1.2f, -0.6f, 1.2f);
            w.Add(236, c.Spinner, 2, 1f, -0.5f, 1f);
            Drift(w, c, 66f, 270f, 12f, 16f);
            return w.ToArray();
        }

        /// <summary>Level 14: mirror pylons and Geodes, with the Mortar's bombs between them.</summary>
        static Wave[] Level14Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Glint, 7, 0.4f, -0.5f, 0f, power);
            Snake(w, 9, c.Zigzag, 0.5f, power);
            // The pylons arrive, alone first: destroy one and the wall falls. (x: the left pylon's.)
            w.Add(20, c.Pylon, 1, 0, -0.45f);
            w.Add(32, c.GlintDiver, 4, 0.5f, -0.7f, 0.45f, power);
            // The Geode, alone first: break it before it grows.
            w.Add(40, c.Geode, 1, 0, 0f);
            Snake(w, 50, c.Weave, -0.5f);
            // The Mortar, alone first: get out of the circle.
            w.Add(60, c.Mortar, 1, 0, 0.3f);
            w.Add(68, c.Glint, 8, 0.35f, 0.6f, 0f, wingmen);
            w.Add(76, c.Pylon, 1, 0, -0.75f);
            w.Add(80, c.Spinner, 1, 0, 0.5f);
            Snake(w, 88, c.Loop, -0.5f, power);
            w.Add(98, c.Geode, 2, 1.4f, -0.55f, 1.1f);
            w.Add(106, c.Mortar, 2, 1.2f, -0.5f, 1f);
            w.Add(112, c.Bladewing, 2, 1.4f, -1f, 2f);
            w.Add(120, c.Pylon, 1, 0, -0.2f, 0f, power);
            Snake(w, 128, c.Weave, 0.5f);
            Snake(w, 132, c.Weave, -0.5f, power);
            w.Add(142, c.Phantom, 2, 1.2f, 0f);
            w.Add(148, c.Geode, 1, 0, 0f);
            w.Add(150, c.Mortar, 2, 1f, -0.7f, 1.4f, wingmen);
            Snake(w, 160, c.Zigzag, -0.5f);
            w.Add(170, c.Pylon, 2, 4f, -0.8f, 0.6f, power);
            w.Add(180, c.Spinner, 2, 1f, -0.6f, 1.2f);
            w.Add(188, c.Geode, 2, 1.2f, 0.55f, -1.1f);
            Snake(w, 196, c.Loop, 0.5f, power);
            w.Add(204, c.Mortar, 2, 1f, -0.5f, 1f);
            w.Add(208, c.Bladewing, 2, 1.4f, 1f, -1f);
            w.Add(216, c.Pylon, 1, 0, -0.5f);
            Snake(w, 224, c.Weave, -0.5f, power);
            w.Add(232, c.Geode, 2, 1f, -0.6f, 1.2f);
            w.Add(240, c.Phantom, 2, 1f, 0f);
            // Finale.
            w.Add(248, c.Pylon, 1, 0, -0.75f, 0f, wingmen);
            Snake(w, 256, c.Zigzag, -0.5f);
            Snake(w, 259, c.Zigzag, 0.5f, power);
            w.Add(266, c.Mortar, 2, 0.8f, -0.6f, 1.2f);
            w.Add(274, c.Geode, 2, 1.2f, -0.55f, 1.1f);
            Snake(w, 282, c.Loop, -0.5f, power);
            // Extra spirals (it must throw more than level 13).
            w.Add(56, c.Spinner, 1, 0, -0.5f);
            w.Add(94, c.Spinner, 2, 1.2f, -0.6f, 1.2f, power);
            w.Add(138, c.Spinner, 2, 1f, -0.6f, 1.2f);
            w.Add(164, c.Spinner, 2, 1.2f, -0.6f, 1.2f, power);
            // Two easy files of moths to build the weapon back up before the end.
            w.Add(212, c.Glint, 8, 0.35f, 0f, 0f, power);
            w.Add(252, c.Glint, 8, 0.35f, 0f, 0f, power);
            Drift(w, c, 66f, 270f, 12f, 17f);
            return w.ToArray();
        }
    }
}
