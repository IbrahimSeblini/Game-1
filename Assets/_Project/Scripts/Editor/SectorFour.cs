using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;
using Serpent = Game.EditorTools.SectorThree.Serpent;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 4, Red Ghost, the dead planet in the mist (owner pick: bone-white armour, black joints, ghost-green lights;
    /// shots stay magenta). Owner ideas: decoys and illusions, webs that slow you, revenants. Levels 16 and 17 so far.
    /// </summary>
    public static class SectorFour
    {
        const string Art = Root + "/Art";

        /// <summary>The Sector 4 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Wisp, Hound, HoundGhost, Weaver, Mirage;
            public Serpent Drop, Hook, Coil;
            public Bullet Bullet;

            public static Cast Build(Bullet bullet)
            {
                Enemy ghost = HoundGhostPrefab(bullet);
                return new Cast
                {
                    Bullet = bullet,
                    Wisp = WispPrefab(bullet),
                    HoundGhost = ghost,
                    Hound = HoundPrefab(ghost, bullet),
                    Weaver = WeaverPrefab(bullet),
                    Mirage = MiragePrefab(bullet),
                    // Down the middle in wide swings, then out low.
                    Drop = Bone("BoneDrop", bullet, P(-3f, 14.4f), P(-3.5f, 10f), P(3.5f, 7.5f), P(-3.5f, 4.5f),
                        P(3.5f, 1.5f), P(-3f, -1.5f), P(0f, -3.5f), P(9.2f, -3f)),
                    // In high from the side, a hook down and back up, and out the top.
                    Hook = Bone("BoneHook", bullet, P(-9.2f, 8f), P(-2f, 9f), P(3.5f, 7f), P(4.5f, 3f), P(1f, 0.5f),
                        P(-3f, 2f), P(-3.5f, 6f), P(0f, 11f), P(9.2f, 12.5f)),
                    // A coil that winds inward over the upper half, then unwinds out the side it came from.
                    Coil = Bone("BoneCoil", bullet, P(-9.2f, 11f), P(0f, 11.5f), P(5f, 8f), P(3f, 3.5f), P(-2.5f, 4f),
                        P(-3f, 8f), P(0f, 9f), P(1.5f, 6.5f), P(-1f, 5.5f), P(-9.2f, 4.5f))
                };
            }
        }

        static Vector2 P(float x, float y) => SectorThree.P(x, y);

        /// <summary>A bone snake: vertebra wagons behind a horned skull. A little tougher than the crystal snakes.</summary>
        static Serpent Bone(string name, Bullet bullet, params Vector2[] points) =>
            SectorThree.SerpentPrefabs(name, "Bone", "bone", bullet, (12, 20), (4, 4), points);

        static readonly Color GhostOutline = new(0.45f, 1f, 0.7f, 0.85f);

        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>Fodder: bone-masked spirits that drift down in long weaving lines, now and then firing a shot.</summary>
        static Enemy WispPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyWisp", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 3.3f; c.swayAmplitude = 2.2f; c.swayFrequency = 1.9f; c.contactDamage = 2;
                c.specialCharge = 0.04f; c.gold = 7;
                c.firstShotDelay = 0.9f; c.shotInterval = 2f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 5.8f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = bullet;
            });
            return SectorTwo.Prefab("EnemyWisp", SectorTwo.Picture("enemy_wisp"), config, 0.38f, 0.8f,
                (go, body, warning) =>
                {
                    go.AddComponent<EnemyMovement>();
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Bone Hound: drops in, marks the ship and lunges. Destroyed, it rises once more as a faster ghost (the
        /// revenant) that fades in where it fell, takes aim and lunges again.
        /// </summary>
        static Enemy HoundPrefab(Enemy ghost, Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyHound", c =>
            {
                c.hitPoints = 6; c.fallSpeed = 4.4f; c.contactDamage = 3; c.specialCharge = 0.06f; c.gold = 10;
                c.bulletPrefab = null;
            });
            var dive = Data<DiverConfig>("HoundDive", c =>
            {
                c.aimHeight = 5.5f; c.warnTime = 0.6f; c.diveSpeed = 12f;
            });
            SplitConfig rise = SectorTwo.Split("HoundRevenant", ghost, 1, 0f, 0f);
            // Broken, it flings a ring of bone shards; its ghost then rises from the same spot.
            ShardBurstConfig bones = SectorThree.Burst("HoundBones", bullet, 6, 3.6f);
            const float scale = 1.15f;
            return SectorTwo.Prefab("EnemyHound", SectorTwo.Picture("enemy_hound"), config, 0.42f * scale, 1f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
                    Set(go.AddComponent<SplitOnDeath>(), ("config", rise));
                    Set(go.AddComponent<ShardBurst>(), ("config", bones));
                });
        }

        /// <summary>The revenant: the hound's ghost. Fades in (untouchable), aims at once, lunges faster. Never rises again.</summary>
        static Enemy HoundGhostPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyHoundGhost", c =>
            {
                c.hitPoints = 4; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.04f; c.gold = 5;
                c.bulletPrefab = null;
            });
            RevenantConfig revenant = Data<RevenantConfig>("HoundRise", c =>
            {
                c.fadeTime = 0.6f; c.ghostAlpha = 0.8f;
            });
            // Takes aim the moment it appears (any height is below this), and the warning outlasts the fade-in, so it
            // never lunges before it can be seen and hit.
            var dive = Data<DiverConfig>("HoundGhostDive", c =>
            {
                c.aimHeight = 99f; c.warnTime = 1f; c.diveSpeed = 14f;
            });
            // Destroyed, the ghost bursts too, a little smaller.
            ShardBurstConfig wail = SectorThree.Burst("HoundGhostBurst", bullet, 5, 3.4f);
            Sprite art = ProceduralArt.Ghost($"{Art}/Sprites/enemy_hound.png", "enemy_hound_ghost");
            const float scale = 1.15f;
            return SectorTwo.Prefab("EnemyHoundGhost", art, config, 0.42f * scale, 0.9f, (go, body, warning) =>
            {
                body.transform.localScale = new Vector3(scale, scale, 1f);
                SpriteRenderer outline = body.transform.Find("Outline").GetComponent<SpriteRenderer>();
                outline.color = GhostOutline;
                SpriteRenderer[] pictures = { body, outline, go.transform.Find("Shadow").GetComponent<SpriteRenderer>() };
                Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
                Set(go.AddComponent<Materialise>(), ("config", revenant), ("pictures", pictures));
                Set(go.AddComponent<ShardBurst>(), ("config", wail));
            });
        }

        /// <summary>
        /// The Weaver: crosses the screen low down from one side, spinning a strand of ghost web behind it. The ship
        /// caught in a strand moves at half speed; the strand stays a while after the Weaver is gone.
        /// </summary>
        static Enemy WeaverPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyWeaver", c =>
            {
                c.hitPoints = 10; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.1f; c.gold = 18;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.6f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 30f; c.bulletPrefab = bullet;
            });
            CrossConfig cross = Data<CrossConfig>("WeaverCross", c =>
            {
                c.entryX = 9.2f; c.height = new Vector2(-5f, 5f); c.speed = new Vector2(2.4f, 3.1f);
                c.climb = new Vector2(-0.5f, 0.5f); c.waveAmplitude = 0.35f; c.waveFrequency = 0.8f;
            });
            WebConfig web = Data<WebConfig>("WeaverWeb", c =>
            {
                c.lingerTime = 5f; c.fadeTime = 1f; c.halfWidth = 0.35f; c.slowFactor = 0.5f; c.slowTime = 0.8f;
            });
            web.strandPrefab = StrandPrefab();
            EditorUtility.SetDirty(web);
            const float scale = 1.2f;
            return SectorTwo.Prefab("EnemyWeaver", SectorTwo.Picture("enemy_weaver"), config, 0.45f * scale, 1.2f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<CrossMovement>(), ("config", cross));
                    Set(go.AddComponent<WebSpinner>(), ("config", web));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>One strand of web, drawn tiled along its length; it sits under the machines.</summary>
        static WebStrand StrandPrefab()
        {
            var go = new GameObject("WebStrand");
            SpriteRenderer picture = AddSprite(go, ProceduralArt.WebStrand(), EnemyOrder - 4);
            picture.drawMode = SpriteDrawMode.Tiled;
            picture.tileMode = SpriteTileMode.Continuous;
            picture.size = new Vector2(1f, picture.sprite.bounds.size.y);
            picture.color = new Color(1f, 1f, 1f, 0.9f);
            Set(go.AddComponent<WebStrand>(), ("picture", picture));
            return SavePrefab(go, "WebStrand").GetComponent<WebStrand>();
        }

        /// <summary>The web on a caught ship (a child of the player, shown by <see cref="ShipSlow"/>).</summary>
        internal static void Webbed(GameObject player, int order)
        {
            GameObject net = Child(player, "Webbed");
            SpriteRenderer sprite = AddSprite(net, ProceduralArt.WebNet(), order);
            sprite.color = new Color(1f, 1f, 1f, 0.8f);
            net.SetActive(false);
            Set(player.AddComponent<ShipSlow>(), ("webbed", net));
        }

        const float MirageScale = 1.25f;

        /// <summary>
        /// The Mirage: hovers with two flickering copies of itself side by side, all three firing. Only the real one
        /// casts a shadow and can be hit; the copies vanish with it.
        /// </summary>
        static Enemy MiragePrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyMirage", c =>
            {
                c.hitPoints = 14; c.fallSpeed = 3.2f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 26;
                c.firstShotDelay = 1.8f; c.shotInterval = 3f; c.telegraphTime = 0.55f;
                c.bulletSpeed = 4.4f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 30f; c.bulletPrefab = bullet;
            });
            var hover = Data<HoverConfig>("MirageHover", c =>
            {
                c.stopHeight = new Vector2(7f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.7f;
                c.strafeFrequency = 0.5f; c.maxCentreX = 3.2f; c.stayTime = 10f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            MirageConfig mirage = Data<MirageConfig>("MirageCopies", c =>
            {
                c.spacing = 2.4f; c.copyAlpha = 0.6f; c.flicker = 0.35f; c.flickerSpeed = 6f;
            });
            Sprite art = SectorTwo.Picture("enemy_mirage");
            Sprite orb = ProceduralArt.Load($"{Art}/Sprites/bullet_enemy.png");
            return SectorTwo.Prefab("EnemyMirage", art, config, 0.45f * MirageScale, 1.3f, (go, body, warning) =>
            {
                body.transform.localScale = new Vector3(MirageScale, MirageScale, 1f);
                var copies = new Transform[2];
                var pictures = new SpriteRenderer[2];
                var warnings = new GameObject[2];
                for (int i = 0; i < copies.Length; i++)
                {
                    // No collider and no shadow: shots pass through, and the ground shows which one is real.
                    GameObject copy = Child(go, $"Copy{i}");
                    copy.transform.localScale = body.transform.localScale;
                    pictures[i] = AddSprite(copy, art, EnemyOrder);
                    SpriteRenderer outline = Outline(pictures[i], EnemyOrder - 1, EnemyOutline);
                    outline.color = new Color(EnemyOutline.r, EnemyOutline.g, EnemyOutline.b, 0.4f);
                    warnings[i] = Child(copy, "ShotWarning", warning.transform.localPosition / MirageScale);
                    AddSprite(warnings[i], orb, EnemyOrder + 3);
                    warnings[i].SetActive(false);
                    copies[i] = copy.transform;
                }
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                SectorTwo.Shooter(go, warning);
                Set(go.AddComponent<MirageCopies>(), ("config", mirage), ("copies", copies), ("copyPictures", pictures),
                    ("copyWarnings", warnings), ("warning", warning));
                SectorTwo.Bob(go, body);
            });
        }

        // ------------------------------------------------------------------------------------------ levels

        /// <summary>Adds levels 16 and 17 after Sector 3's in the catalog.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            var levels = new[]
            {
                Level("Level16", "LEVEL 16", "Red Ghost - the mist", Hard(2.85f, 1.39f, 1.68f), 2f,
                    Level16Waves(cast, power, wingmen), Pay(3.1f, 5200), Built(3.1f, 1.85f)),
                Level("Level17", "LEVEL 17", "The web fields", Hard(2.95f, 1.41f, 1.7f), 2f,
                    Level17Waves(cast, power, wingmen), Pay(3.2f, 5400), Built(3.25f, 1.9f))
            };
            var stars = new Stars(display);
            Level16Scenery(levels[0], display, stars);
            Level17Scenery(levels[1], display, stars);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            catalog.levels = catalog.levels.Concat(levels).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        // ------------------------------------------------------------------------------------------ scenery

        // Everything behind is dimmed: the magenta shots and the bone-white machines must stay the brightest things.
        static readonly Color MistNebula = new(0.42f, 0.85f, 0.62f);
        static readonly Color BloodNebula = new(0.7f, 0.22f, 0.3f);
        static readonly Color GhostPlanetTint = new(0.5f, 0.42f, 0.44f);
        static readonly Color FarPlanetTint = new(0.46f, 0.46f, 0.52f);
        static readonly Color WreckTint = new(0.44f, 0.46f, 0.46f);

        static Sprite Background(string name) => ProceduralArt.Load($"{Art}/Backgrounds/{name}.png");

        /// <summary>
        /// Red Ghost below in its mist, with other worlds passing far behind and the wrecks of the skull fleet drifting
        /// by: owner wish, more planets and more variety. Each level has its own mix.
        /// </summary>
        static void Level16Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite[] wrecks = Numbered($"{Art}/Backgrounds/derelict_", 4);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                // Red Ghost, big and mostly off the right side; a bone moon and a ringed giant pass far behind.
                Landmark(Background("ghost_planet"), display, 5.4f, 2f, 0.32f, 2.6f, GhostPlanetTint, PlanetOrder),
                Landmark(Background("planet_bone"), display, -5.6f, 70f, 0.42f, 0.9f, FarPlanetTint, PlanetOrder),
                Landmark(Background("planet_ringed"), display, 4.8f, 185f, 0.42f, 1.2f, FarPlanetTint, PlanetOrder),
                Landmark(wrecks[0], display, -3.2f, 30f, 0.75f, 1.7f, WreckTint, LandmarkOrder),
                Landmark(wrecks[2], display, 3.4f, 120f, 0.75f, 1.5f, WreckTint, LandmarkOrder),
                Landmark(wrecks[1], display, -2.6f, 230f, 0.75f, 1.8f, WreckTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(3, 0.24f, MistNebula, 0f),
                Nebula(2, 0.16f, BloodNebula, 60f),
                Rocks(wrecks, false, 5, 0f, Forever, 5f)
            };
            level.sky = Sky("#120A10", "#0C0A0E", "#070809");
        }

        /// <summary>Deeper in: the fissured black moon and an ice world, a field of wrecks, thicker mist.</summary>
        static void Level17Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite[] wrecks = Numbered($"{Art}/Backgrounds/derelict_", 4);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Landmark(Background("ghost_planet"), display, -5.6f, 6f, 0.32f, 2.3f, GhostPlanetTint, PlanetOrder),
                Landmark(Background("planet_fissure"), display, 5.2f, 50f, 0.42f, 1.1f, FarPlanetTint, PlanetOrder),
                Landmark(Background("planet_ice"), display, -4.8f, 150f, 0.42f, 0.95f, FarPlanetTint, PlanetOrder),
                Landmark(Background("planet_bone"), display, 5.4f, 245f, 0.42f, 0.7f, FarPlanetTint, PlanetOrder),
                Landmark(wrecks[3], display, 3f, 20f, 0.75f, 1.8f, WreckTint, LandmarkOrder),
                Landmark(wrecks[1], display, -3.4f, 95f, 0.75f, 1.6f, WreckTint, LandmarkOrder),
                Landmark(wrecks[0], display, 2.8f, 170f, 0.75f, 1.7f, WreckTint, LandmarkOrder),
                Landmark(wrecks[2], display, -3f, 255f, 0.75f, 1.5f, WreckTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(4, 0.28f, MistNebula, 0f),
                Rocks(wrecks, false, 7, 0f, Forever, 5f)
            };
            level.sky = Sky("#0E0C10", "#0A0B0D", "#060808");
        }

        // ------------------------------------------------------------------------------------------ waves

        // Rewards (power, wingmen) drop from waves destroyed completely. Weavers enter from the side their x points to.

        /// <summary>Level 16: Wisp swarms, Bone Hounds that rise again, and the bone snakes.</summary>
        static Wave[] Level16Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Wisp, 5, 0.5f, -0.5f, 0f, power);
            w.Add(9, c.Wisp, 5, 0.5f, 0.5f, 0f);
            // The first hound, alone: it rises once more as a ghost.
            w.Add(15, c.Hound, 1, 0, 0f);
            w.Add(21, c.Wisp, 6, 0.45f, 0f, 0f, power);
            w.Add(28, c.Hound, 2, 1.4f, -0.6f, 1.2f);
            w.Add(36, c.Wisp, 7, 0.4f, 0.6f, 0f, power);
            w.Add(44, c.Hound, 3, 0.9f, 0.6f, -0.6f);
            w.Add(52, c.Wisp, 7, 0.4f, -0.6f, 0f);
            w.Add(60, c.Hound, 3, 0.8f, -0.7f, 0.7f, wingmen);
            w.Add(68, c.Wisp, 8, 0.35f, 0f, 0f, power);
            w.Add(76, c.Hound, 4, 0.7f, -0.8f, 0.5f);
            w.Add(84, c.Wisp, 8, 0.35f, 0.6f, 0f);
            w.Add(90, c.Wisp, 8, 0.35f, -0.6f, 0f, power);
            w.Add(98, c.Hound, 4, 0.6f, 0.8f, -0.5f);
            w.Add(106, c.Wisp, 9, 0.32f, 0f, 0f);
            w.Add(114, c.Hound, 5, 0.55f, -0.8f, 0.4f, power);
            w.Add(122, c.Wisp, 9, 0.32f, 0.6f, 0f);
            w.Add(130, c.Hound, 4, 0.6f, 0.7f, -0.45f);
            w.Add(138, c.Wisp, 8, 0.32f, -0.6f, 0f, wingmen);
            w.Add(146, c.Wisp, 8, 0.32f, 0.6f, 0f);
            w.Add(154, c.Hound, 5, 0.5f, 0.8f, -0.4f, power);
            w.Add(162, c.Wisp, 10, 0.3f, 0f, 0f);
            w.Add(170, c.Hound, 5, 0.5f, -0.8f, 0.4f);
            w.Add(178, c.Wisp, 9, 0.3f, 0.6f, 0f, power);
            w.Add(186, c.Hound, 6, 0.45f, -0.8f, 0.32f);
            w.Add(194, c.Wisp, 9, 0.3f, -0.6f, 0f);
            w.Add(202, c.Wisp, 9, 0.3f, 0.6f, 0f, power);
            w.Add(210, c.Hound, 6, 0.4f, 0.8f, -0.32f);
            w.Add(218, c.Wisp, 10, 0.28f, 0f, 0f);
            w.Add(226, c.Hound, 5, 0.45f, -0.75f, 0.375f, power);
            w.Add(234, c.Wisp, 10, 0.28f, -0.6f, 0f);
            w.Add(242, c.Hound, 6, 0.4f, 0.8f, -0.32f);
            // Finale.
            w.Add(250, c.Wisp, 10, 0.28f, 0.6f, 0f, wingmen);
            w.Add(256, c.Wisp, 10, 0.28f, -0.6f, 0f);
            w.Add(262, c.Hound, 7, 0.35f, -0.8f, 0.27f, power);
            w.Add(270, c.Wisp, 12, 0.25f, 0f, 0f);
            w.Add(278, c.Hound, 7, 0.35f, 0.8f, -0.27f);
            w.Add(286, c.Wisp, 12, 0.25f, 0.6f, 0f);
            // Bone snakes: shoot the wagons as the train goes by.
            SectorThree.Snake(w, 33, c.Drop, -0.5f, power);
            SectorThree.Snake(w, 92, c.Hook, 0.5f);
            SectorThree.Snake(w, 140, c.Coil, -0.5f, power);
            SectorThree.Snake(w, 196, c.Drop, 0.5f);
            SectorThree.Snake(w, 238, c.Hook, -0.5f, power);
            SectorThree.Snake(w, 264, c.Coil, 0.5f);
            return w.ToArray();
        }

        /// <summary>Level 17: the Weaver's webs and the Mirage's copies, among the hounds and swarms.</summary>
        static Wave[] Level17Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Wisp, 6, 0.45f, -0.5f, 0f, power);
            w.Add(9, c.Hound, 2, 1f, 0.6f, -1.2f);
            w.Add(14, c.Wisp, 6, 0.45f, 0.5f, 0f, power);
            // The Weaver, alone first: its web slows the ship down.
            w.Add(20, c.Weaver, 1, 0, -1f);
            w.Add(32, c.Wisp, 7, 0.4f, 0.6f, 0f, power);
            // The Mirage, alone first: find the one with a shadow.
            w.Add(40, c.Mirage, 1, 0, 0f);
            w.Add(54, c.Hound, 3, 0.8f, -0.6f, 0.6f);
            w.Add(60, c.Wisp, 8, 0.35f, 0f, 0f, wingmen);
            w.Add(66, c.Weaver, 1, 0, 1f);
            w.Add(72, c.Wisp, 7, 0.4f, -0.6f, 0f, power);
            w.Add(80, c.Mirage, 1, 0, -0.2f);
            w.Add(88, c.Hound, 4, 0.6f, 0.8f, -0.5f);
            w.Add(96, c.Weaver, 2, 3f, -1f, 2f);
            w.Add(100, c.Wisp, 9, 0.32f, 0.6f, 0f, power);
            w.Add(110, c.Mirage, 1, 0, 0.2f);
            w.Add(112, c.Wisp, 8, 0.35f, -0.6f, 0f);
            w.Add(122, c.Hound, 5, 0.5f, -0.8f, 0.4f, power);
            w.Add(130, c.Weaver, 1, 0, -1f);
            w.Add(134, c.Wisp, 9, 0.32f, 0f, 0f);
            w.Add(142, c.Mirage, 1, 0, 0f, 0f, wingmen);
            w.Add(152, c.Hound, 5, 0.5f, 0.8f, -0.4f);
            w.Add(160, c.Weaver, 2, 2.5f, 1f, -2f);
            w.Add(162, c.Wisp, 10, 0.3f, -0.6f, 0f, power);
            w.Add(172, c.Mirage, 1, 0, -0.2f);
            w.Add(176, c.Wisp, 9, 0.3f, 0.6f, 0f);
            w.Add(184, c.Hound, 6, 0.45f, -0.8f, 0.32f, power);
            w.Add(192, c.Weaver, 1, 0, 1f);
            w.Add(196, c.Wisp, 10, 0.3f, 0f, 0f);
            w.Add(204, c.Mirage, 2, 4f, -0.2f, 0.4f, power);
            w.Add(216, c.Hound, 6, 0.4f, 0.8f, -0.32f);
            w.Add(222, c.Weaver, 2, 2.5f, -1f, 2f);
            w.Add(226, c.Wisp, 10, 0.28f, -0.6f, 0f, power);
            w.Add(236, c.Mirage, 1, 0, 0.2f);
            w.Add(240, c.Wisp, 10, 0.28f, 0.6f, 0f);
            // Finale.
            w.Add(250, c.Hound, 7, 0.35f, -0.8f, 0.27f, wingmen);
            w.Add(256, c.Weaver, 2, 2f, 1f, -2f);
            w.Add(260, c.Wisp, 12, 0.25f, 0f, 0f, power);
            w.Add(268, c.Mirage, 2, 3f, 0.2f, -0.4f);
            w.Add(276, c.Hound, 7, 0.35f, 0.8f, -0.27f);
            w.Add(284, c.Wisp, 12, 0.25f, -0.6f, 0f);
            SectorThree.Snake(w, 26, c.Hook, -0.5f);
            SectorThree.Snake(w, 84, c.Coil, 0.5f, power);
            SectorThree.Snake(w, 126, c.Drop, -0.5f);
            SectorThree.Snake(w, 166, c.Hook, 0.5f, power);
            SectorThree.Snake(w, 210, c.Drop, 0.5f);
            SectorThree.Snake(w, 244, c.Coil, -0.5f);
            SectorThree.Snake(w, 264, c.Drop, -0.5f);
            SectorThree.Snake(w, 270, c.Drop, 0.5f, power);
            return w.ToArray();
        }
    }
}
