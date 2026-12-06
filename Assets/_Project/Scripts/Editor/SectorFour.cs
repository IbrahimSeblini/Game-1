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
    /// shots stay magenta). Owner ideas: decoys and illusions, webs that slow you, revenants; after the first playtest,
    /// harder, more moving, two disk throwers and more snakes. Levels 16 to 20; the boss is in SectorFourBoss.
    /// </summary>
    public static partial class SectorFour
    {
        const string Art = Root + "/Art";

        /// <summary>The Sector 4 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Wisp, Hound, HoundGhost, Weaver, Mirage, Slinger, Harrower, Wraith, Gravecaller, Banshee, Derelict,
                Widowling, Hexer, Ossuary, CurseOrb, Boss;
            public Serpent Drop, Hook, Coil, Low, Zig;
            public Bullet Bullet;

            public static Cast Build(Bullet bullet)
            {
                Enemy ghost = HoundGhostPrefab(bullet);
                Bullet disk = DiskPrefab();
                Bullet piece = PiecePrefab();
                Enemy wisp = WispPrefab(bullet), wraith = WraithPrefab(), orb = CurseOrbPrefab(bullet);
                var cast = new Cast
                {
                    Bullet = bullet,
                    Wisp = wisp,
                    Wraith = wraith,
                    CurseOrb = orb,
                    Gravecaller = GravecallerPrefab(wraith, bullet),
                    Banshee = BansheePrefab(bullet),
                    Derelict = DerelictPrefab(bullet),
                    Widowling = WidowlingPrefab(bullet),
                    Hexer = HexerPrefab(orb),
                    Ossuary = OssuaryPrefab(wisp, wraith),
                    HoundGhost = ghost,
                    Hound = HoundPrefab(ghost, bullet),
                    Weaver = WeaverPrefab(bullet),
                    Mirage = MiragePrefab(bullet),
                    Slinger = SlingerPrefab(disk, piece),
                    Harrower = HarrowerPrefab(disk, piece),
                    // Down the middle in wide swings, then out low.
                    Drop = Bone("BoneDrop", bullet, P(-3f, 14.4f), P(-3.5f, 10f), P(3.5f, 7.5f), P(-3.5f, 4.5f),
                        P(3.5f, 1.5f), P(-3f, -1.5f), P(0f, -3.5f), P(9.2f, -3f)),
                    // In high from the side, a hook down and back up, and out the top.
                    Hook = Bone("BoneHook", bullet, P(-9.2f, 8f), P(-2f, 9f), P(3.5f, 7f), P(4.5f, 3f), P(1f, 0.5f),
                        P(-3f, 2f), P(-3.5f, 6f), P(0f, 11f), P(9.2f, 12.5f)),
                    // A coil that winds inward over the upper half, then unwinds out the side it came from.
                    Coil = Bone("BoneCoil", bullet, P(-9.2f, 11f), P(0f, 11.5f), P(5f, 8f), P(3f, 3.5f), P(-2.5f, 4f),
                        P(-3f, 8f), P(0f, 9f), P(1.5f, 6.5f), P(-1f, 5.5f), P(-9.2f, 4.5f)),
                    // In from the side and down through the ship's own space, then out the other side: move out of it.
                    Low = Bone("BoneLow", bullet, P(-9.2f, 1f), P(-5f, -1.5f), P(-2f, -6f), P(1f, -8.5f), P(4f, -7f),
                        P(5.5f, -3.5f), P(9.2f, -1f)),
                    // Down the whole screen in wide zigzags: a wall to slip through between the turns.
                    Zig = Bone("BoneZig", bullet, P(-5f, 14.4f), P(5f, 10f), P(-5f, 5.5f), P(5f, 1f), P(-5f, -3.5f),
                        P(5f, -8f), P(9.2f, -9.5f))
                };
                // Last: the Queen calls on the rest of the cast.
                cast.Boss = MirethPrefab(cast);
                return cast;
            }
        }

        static Vector2 P(float x, float y) => SectorThree.P(x, y);

        /// <summary>
        /// A bone snake: vertebra wagons behind a horned skull. A little tougher than the crystal snakes, and the skull
        /// fires sooner, more often and a wider fan (owner: more snake attacks).
        /// </summary>
        static Serpent Bone(string name, Bullet bullet, params Vector2[] points) =>
            SectorThree.SerpentPrefabs(name, "Bone", "bone", bullet, (12, 20), (4, 4), c =>
            {
                c.firstShotDelay = 0.9f; c.shotInterval = 1.7f; c.bulletSpeed = 5.6f; c.spreadAngle = 40f;
            }, points);

        static readonly Color GhostOutline = new(0.45f, 1f, 0.7f, 0.85f);

        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>Fodder: bone-masked spirits that drift down in long weaving lines, now and then firing a shot.</summary>
        static Enemy WispPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyWisp", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 3.3f; c.swayAmplitude = 2.2f; c.swayFrequency = 1.9f; c.contactDamage = 2;
                c.specialCharge = 0.04f; c.gold = 7;
                c.firstShotDelay = 0.8f; c.shotInterval = 1.7f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 5.8f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = bullet;
                // A quick double shot (owner: harder, keep moving).
                c.burstCount = 2; c.burstGap = 0.18f;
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
                c.aimHeight = 5.5f; c.warnTime = 0.6f; c.diveSpeed = 13f;
            });
            SplitConfig rise = SectorTwo.Split("HoundRevenant", ghost, 1, 0f, 0f);
            // Broken, it flings a ring of bone shards; its ghost then rises from the same spot.
            ShardBurstConfig bones = SectorThree.Burst("HoundBones", bullet, 8, 3.6f);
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
                c.firstShotDelay = 1.8f; c.shotInterval = 2.6f; c.telegraphTime = 0.55f;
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

        /// <summary>
        /// The Slinger: hovers and throws a small spinning disk at the ship. Where the ship was, the disk bursts into four
        /// pieces that fly off in an X: standing still is hit by the disk, and the pieces sweep the space around it.
        /// </summary>
        static Enemy SlingerPrefab(Bullet disk, Bullet piece)
        {
            var config = Data<EnemyConfig>("EnemySlinger", c =>
            {
                c.hitPoints = 16; c.fallSpeed = 3.4f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 24;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("SlingerHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.45f; c.maxCentreX = 4.5f; c.stayTime = 10f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            DiskConfig throwing = DiskData("SlingerDisk", disk, piece, c =>
            {
                c.firstDelay = 0.9f; c.interval = 2.1f; c.telegraphTime = 0.5f; c.aim = DiskAim.AtShip;
                c.diskSpeed = 6.5f; c.minFlight = 3f;
                c.pieces = 4; c.turn = 45f; c.pieceSpeed = 4.4f;
            });
            const float scale = 1.25f;
            return SectorTwo.Prefab("EnemySlinger", SectorTwo.Picture("enemy_slinger"), config, 0.46f * scale, 1.3f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<DiskThrower>(), ("config", throwing), ("warning", warning));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Harrower: a bone bomber that crosses high from one side, dropping disks straight down to the ship's height
        /// as it goes. Each bursts into four pieces flying in a +: a bombing run along its path.
        /// </summary>
        static Enemy HarrowerPrefab(Bullet disk, Bullet piece)
        {
            var config = Data<EnemyConfig>("EnemyHarrower", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 30;
                c.bulletPrefab = null;
            });
            CrossConfig cross = Data<CrossConfig>("HarrowerCross", c =>
            {
                c.entryX = 9.2f; c.height = new Vector2(6f, 9.5f); c.speed = new Vector2(2.6f, 3.2f);
                c.climb = new Vector2(-0.3f, 0.3f); c.waveAmplitude = 0.3f; c.waveFrequency = 0.7f;
            });
            DiskConfig throwing = DiskData("HarrowerDisk", disk, piece, c =>
            {
                c.firstDelay = 0.4f; c.interval = 1.4f; c.telegraphTime = 0.35f; c.aim = DiskAim.DownToShip;
                c.throwWithinX = 6.2f; c.diskSpeed = 7.5f; c.minFlight = 3f;
                c.pieces = 4; c.turn = 0f; c.pieceSpeed = 4.4f;
            });
            const float scale = 1.45f;
            return SectorTwo.Prefab("EnemyHarrower", SectorTwo.Picture("enemy_harrower"), config, 0.5f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<CrossMovement>(), ("config", cross));
                    Set(go.AddComponent<DiskThrower>(), ("config", throwing), ("warning", warning));
                    SectorTwo.Bob(go, body);
                });
        }

        static DiskConfig DiskData(string name, Bullet disk, Bullet piece, System.Action<DiskConfig> init)
        {
            DiskConfig config = Data(name, init);
            // Prefabs are rebuilt every time, so the references are reassigned even when the numbers are kept.
            config.diskPrefab = disk;
            config.piecePrefab = piece;
            EditorUtility.SetDirty(config);
            return config;
        }

        /// <summary>The thrown disk: a hostile bullet that spins and bursts into pieces at the end of its flight.</summary>
        static Bullet DiskPrefab()
        {
            const float scale = 0.8f;
            string path = AssetDatabase.GetAssetPath(BulletPrefab("EnemyDisk", SectorTwo.Picture("bullet_disk"), true,
                0.2f));
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            root.transform.localScale = new Vector3(scale, scale, 1f);
            Set(root.AddComponent<Spin>(), ("degreesPerSecond", -540f));
            root.AddComponent<DiskSplit>();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<Bullet>();
        }

        /// <summary>One piece of a burst: a small spinning bomb that flies off its own way like any shot.</summary>
        static Bullet PiecePrefab()
        {
            const float scale = 0.55f;
            string path = AssetDatabase.GetAssetPath(BulletPrefab("EnemyPiece", SectorTwo.Picture("bomblet"), true, 0.14f));
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            root.transform.localScale = new Vector3(scale, scale, 1f);
            Set(root.AddComponent<Spin>(), ("degreesPerSecond", 360f));
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<Bullet>();
        }

        // ------------------------------------------------------------------------------------------ enemies, levels 18-19

        /// <summary>
        /// The Wraith: the ghost of a fallen machine, risen by a Gravecaller or an Ossuary's pieces. Like the hound's
        /// ghost it fades in untouchable, takes aim and lunges once; it never rises again.
        /// </summary>
        static Enemy WraithPrefab()
        {
            var config = Data<EnemyConfig>("EnemyWraith", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.03f; c.gold = 3;
                c.bulletPrefab = null;
            });
            RevenantConfig revenant = Data<RevenantConfig>("WraithRise", c =>
            {
                c.fadeTime = 0.6f; c.ghostAlpha = 0.8f;
            });
            var dive = Data<DiverConfig>("WraithDive", c =>
            {
                c.aimHeight = 99f; c.warnTime = 1f; c.diveSpeed = 10.5f;
            });
            Sprite art = ProceduralArt.Ghost($"{Art}/Sprites/enemy_wisp.png", "enemy_wisp_ghost");
            const float scale = 1.1f;
            return SectorTwo.Prefab("EnemyWraith", art, config, 0.38f * scale, 0.8f, (go, body, warning) =>
            {
                body.transform.localScale = new Vector3(scale, scale, 1f);
                SpriteRenderer outline = body.transform.Find("Outline").GetComponent<SpriteRenderer>();
                outline.color = GhostOutline;
                SpriteRenderer[] pictures = { body, outline, go.transform.Find("Shadow").GetComponent<SpriteRenderer>() };
                Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
                Set(go.AddComponent<Materialise>(), ("config", revenant), ("pictures", pictures));
            });
        }

        /// <summary>
        /// The Gravecaller: hovers with a faint green ring on the ground around it. While it lives, any enemy destroyed
        /// inside the ring rises once as a Wraith: kill it first, or kill things away from it.
        /// </summary>
        static Enemy GravecallerPrefab(Enemy wraith, Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyGravecaller", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 3.2f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 32;
                c.firstShotDelay = 1.6f; c.shotInterval = 3f; c.telegraphTime = 0.5f;
                c.bulletSpeed = 4.6f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 30f; c.bulletPrefab = bullet;
            });
            var hover = Data<HoverConfig>("GravecallerHover", c =>
            {
                c.stopHeight = new Vector2(7f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.9f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 4.2f; c.stayTime = 13f; c.leaveSpeed = 3.5f; c.leaveSink = 0.3f;
            });
            NecromancyConfig raise = Data<NecromancyConfig>("GravecallerRaise", c =>
            {
                c.radius = 4.5f; c.maxGhosts = 4;
            });
            raise.ghost = wraith;
            EditorUtility.SetDirty(raise);
            const float scale = 1.4f;
            return SectorTwo.Prefab("EnemyGravecaller", SectorTwo.Picture("enemy_gravecaller"), config, 0.5f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    // The reach, on the ground: where the dead will rise.
                    GameObject reach = Child(go, "Reach");
                    reach.transform.localScale = new Vector3(raise.radius * 2f, raise.radius * 2f, 1f);
                    SpriteRenderer ring = AddSprite(reach, ProceduralArt.MarkRing(), EnemyOrder - 6);
                    ring.color = new Color(GhostOutline.r, GhostOutline.g, GhostOutline.b, 0.3f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    SectorTwo.Shooter(go, warning);
                    Set(go.AddComponent<Necromancy>(), ("config", raise));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The Banshee: hovers and wails rings of shots with a gap in them; the first gap opens off to one side of the ship.</summary>
        static Enemy BansheePrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyBanshee", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 3.4f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 28;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("BansheeHover", c =>
            {
                c.stopHeight = new Vector2(7.5f, 10.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.4f;
                c.strafeFrequency = 0.5f; c.maxCentreX = 4.5f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            WailConfig wail = Data<WailConfig>("BansheeWail", c =>
            {
                c.firstDelay = 1.6f; c.interval = 3.4f; c.telegraphTime = 0.6f; c.bullets = 26; c.rings = 2;
                c.ringGap = 0.4f; c.gapDegrees = 44f; c.gapOffset = 32f; c.gapTwist = 20f; c.speed = 4.6f; c.damage = 1;
            });
            wail.bulletPrefab = bullet;
            EditorUtility.SetDirty(wail);
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemyBanshee", SectorTwo.Picture("enemy_banshee"), config, 0.45f * scale, 1.4f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<RingWail>(), ("config", wail), ("warning", warning));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Derelict: a wreck drifting down, dark and silent. The ship coming within reach wakes it (it lights up and
        /// blinks) and it fires three rings of shots. Slipping past without going near leaves it asleep.
        /// </summary>
        static Enemy DerelictPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyDerelict", c =>
            {
                c.hitPoints = 30; c.fallSpeed = 2.2f; c.swayAmplitude = 0f; c.contactDamage = 3; c.specialCharge = 0.12f;
                c.gold = 26; c.bulletPrefab = null;
            });
            WreckConfig wake = Data<WreckConfig>("DerelictWake", c =>
            {
                c.wakeRadius = 5.5f; c.wakeTime = 0.7f; c.volleyGap = 1.2f; c.volleys = 3; c.bullets = 12; c.twist = 15f;
                c.speed = 4.2f; c.damage = 1;
            });
            wake.bulletPrefab = bullet;
            EditorUtility.SetDirty(wake);
            Sprite art = SectorTwo.Picture("enemy_derelict");
            const float scale = 1.35f;
            return SectorTwo.Prefab("EnemyDerelict", art, config, 0.5f * scale, 1.5f, (go, body, warning) =>
            {
                body.transform.localScale = new Vector3(scale, scale, 1f);
                // A dark cover while it sleeps.
                GameObject dim = Child(go, "Dim");
                dim.transform.localScale = new Vector3(scale, scale, 1f);
                AddSprite(dim, art, EnemyOrder + 1).color = new Color(0.02f, 0.03f, 0.04f, 0.62f);
                go.AddComponent<EnemyMovement>();
                Set(go.AddComponent<WreckWake>(), ("config", wake), ("warning", warning), ("dim", dim));
            });
        }

        /// <summary>
        /// The Widowling: drops down a thread to a spot above the ship (the wave's x is added to the ship's), hangs there
        /// firing a fan, then climbs back up the thread.
        /// </summary>
        static Enemy WidowlingPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyWidowling", c =>
            {
                c.hitPoints = 12; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.1f; c.gold = 20;
                c.firstShotDelay = 1.5f; c.shotInterval = 1.3f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 28f; c.bulletPrefab = bullet;
            });
            ThreadConfig thread = Data<ThreadConfig>("WidowDrop", c =>
            {
                c.anchorHeight = 16f; c.maxX = 6.3f; c.stopHeight = new Vector2(3.5f, 7.5f); c.dropSpeed = 9f;
                c.hangTime = 3.6f; c.climbSpeed = 7f;
            });
            Sprite strand = ProceduralArt.WebStrand();
            const float scale = 1.15f;
            return SectorTwo.Prefab("EnemyWidowling", SectorTwo.Picture("enemy_widowling"), config, 0.42f * scale, 1.2f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    // The thread runs along the strand picture's x, turned a quarter so that it hangs.
                    GameObject line = Child(go, "Thread");
                    line.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    SpriteRenderer picture = AddSprite(line, strand, EnemyOrder - 4);
                    picture.drawMode = SpriteDrawMode.Tiled;
                    picture.tileMode = SpriteTileMode.Continuous;
                    picture.size = new Vector2(1f, picture.sprite.bounds.size.y);
                    Set(go.AddComponent<ThreadDrop>(), ("config", thread), ("thread", picture));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The curse orb: follows the ship slowly, bursts into a ring when its fuse runs out. Shoot it down first (3 hits).
        /// </summary>
        static Enemy CurseOrbPrefab(Bullet bullet)
        {
            var config = Data<EnemyConfig>("EnemyCurseOrb", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 0f; c.swayAmplitude = 0f; c.contactDamage = 2; c.specialCharge = 0.02f;
                c.gold = 4; c.bulletPrefab = null;
            });
            HomingConfig homing = Data<HomingConfig>("CurseHoming", c =>
            {
                c.speed = 3.2f; c.turnRate = 70f;
            });
            var fuse = Data<MineConfig>("CurseBurst", c =>
            {
                c.fuse = 5f; c.warnTime = 1.4f; c.blinksPerSecond = 8f; c.bullets = 10; c.bulletSpeed = 4f; c.bulletDamage = 1;
            });
            fuse.bulletPrefab = bullet;
            EditorUtility.SetDirty(fuse);
            Sprite halo = ProceduralArt.Glow("glow_curse", 32, Hex("#FF3CC8"));
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemyCurseOrb", SectorTwo.Picture("enemy_curse"), config, 0.4f * scale, 0.9f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(body.gameObject.AddComponent<Spin>(), ("degreesPerSecond", 70f));
                    GameObject warning = Child(go, "FuseWarning");
                    warning.transform.localScale = Vector3.one * 2.1f;
                    AddSprite(warning, halo, EnemyOrder - 2);
                    warning.SetActive(false);
                    Set(go.AddComponent<HomingMovement>(), ("config", homing));
                    Set(go.AddComponent<MineFuse>(), ("config", fuse), ("warning", warning));
                });
        }

        /// <summary>The Hexer: hovers and sets a curse orb on the ship every few seconds.</summary>
        static Enemy HexerPrefab(Enemy orb)
        {
            var config = Data<EnemyConfig>("EnemyHexer", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 3.4f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 30;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("HexerHover", c =>
            {
                c.stopHeight = new Vector2(7f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.8f;
                c.strafeFrequency = 0.45f; c.maxCentreX = 4f; c.stayTime = 13f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            MineLayerConfig curse = Data<MineLayerConfig>("HexerCurse", c =>
            {
                c.interval = 3.8f; c.firstDelay = 2.2f; c.maxX = 6f;
            });
            curse.mine = orb;
            EditorUtility.SetDirty(curse);
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemyHexer", SectorTwo.Picture("enemy_hexer"), config, 0.45f * scale, 1.5f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<MineLayer>(), ("config", curse));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Ossuary: a big bone carrier that holds high up and launches Wisps from its bay; broken, its pieces rise as
        /// three Wraiths.
        /// </summary>
        static Enemy OssuaryPrefab(Enemy wisp, Enemy wraith)
        {
            var config = Data<EnemyConfig>("EnemyOssuary", c =>
            {
                c.hitPoints = 60; c.fallSpeed = 2.8f; c.contactDamage = 4; c.specialCharge = 0.3f; c.gold = 70;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("OssuaryHover", c =>
            {
                c.stopHeight = new Vector2(8.5f, 10.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0.8f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 3f; c.stayTime = 17f; c.leaveSpeed = 3f; c.leaveSink = 0.3f;
            });
            LauncherConfig launch = Data<LauncherConfig>("OssuaryLaunch", c =>
            {
                c.firstDelay = 1.6f; c.interval = 2.6f; c.telegraphTime = 0.5f; c.perLaunch = 2; c.spacing = 1.2f;
                c.maxAlive = 8; c.bay = new Vector2(0f, -1.2f);
            });
            launch.launched = wisp;
            EditorUtility.SetDirty(launch);
            SplitConfig rise = SectorTwo.Split("OssuaryRise", wraith, 3, 1.4f, 0f);
            return SectorTwo.Prefab("EnemyOssuary", SectorTwo.Picture("enemy_ossuary"), config, 0.95f, 2.6f,
                (go, body, warning) =>
                {
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<Launcher>(), ("config", launch), ("warning", warning));
                    Set(go.AddComponent<SplitOnDeath>(), ("config", rise));
                    SectorTwo.Bob(go, body);
                });
        }

        // ------------------------------------------------------------------------------------------ levels

        /// <summary>Adds levels 16 to 20 after Sector 3's in the catalog, and the Mireth boss test.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            var levels = new[]
            {
                Level("Level16", "LEVEL 16", "Red Ghost - the mist", Hard(3f, 1.5f, 2.1f), 2f,
                    Level16Waves(cast, power, wingmen), Pay(3.1f, 5200), Built(3.1f, 1.85f)),
                Level("Level17", "LEVEL 17", "The web fields", Hard(3.1f, 1.53f, 2.15f), 2f,
                    Level17Waves(cast, power, wingmen), Pay(3.2f, 5400), Built(3.25f, 1.9f)),
                Level("Level18", "LEVEL 18", "The skull fleet's graveyard", Hard(3.2f, 1.56f, 2.2f), 2f,
                    Level18Waves(cast, power, wingmen), Pay(3.3f, 5600), Built(3.4f, 1.95f)),
                Level("Level19", "LEVEL 19", "The bone fields", Hard(3.3f, 1.58f, 2.25f), 2f,
                    Level19Waves(cast, power, wingmen), Pay(3.4f, 5800), Built(3.55f, 2f))
            };
            var stars = new Stars(display);
            Level16Scenery(levels[0], display, stars);
            Level17Scenery(levels[1], display, stars);
            Level18Scenery(levels[2], display, stars);
            Level19Scenery(levels[3], display, stars);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            (LevelDefinition level20, LevelDefinition bossTest) = Level20(display, stars, cast, power, wingmen);
            catalog.levels = catalog.levels.Concat(levels).Append(level20).ToArray();
            catalog.bossTests = catalog.bossTests.Append(bossTest).ToArray();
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

        static readonly Color OutpostTint = new(0.34f, 0.38f, 0.38f);

        /// <summary>
        /// The graveyard of the skull fleet: the dead planet far to one side, a ruined outpost, a field of wrecks and the
        /// thickest mist so far.
        /// </summary>
        static void Level18Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite[] wrecks = Numbered($"{Art}/Backgrounds/derelict_", 4);
            Sprite[] outposts = Numbered($"{Art}/Backgrounds/outpost_", 2);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Landmark(Background("ghost_planet"), display, 5.8f, 4f, 0.32f, 2.8f, GhostPlanetTint, PlanetOrder),
                Landmark(Background("planet_ringed"), display, -5f, 60f, 0.42f, 1.1f, FarPlanetTint, PlanetOrder),
                Landmark(Background("moon"), display, 5.2f, 140f, 0.42f, 0.8f, FarPlanetTint, PlanetOrder),
                Landmark(Background("planet_bone"), display, -5.4f, 225f, 0.42f, 0.8f, FarPlanetTint, PlanetOrder),
                Landmark(outposts[0], display, -3.2f, 25f, 0.75f, 1.5f, OutpostTint, LandmarkOrder),
                Landmark(outposts[1], display, 3.4f, 110f, 0.75f, 1.5f, OutpostTint, LandmarkOrder),
                Landmark(wrecks[2], display, -2.8f, 70f, 0.75f, 1.6f, WreckTint, LandmarkOrder),
                Landmark(wrecks[0], display, 3f, 175f, 0.75f, 1.8f, WreckTint, LandmarkOrder),
                Landmark(outposts[0], display, 3f, 240f, 0.75f, 1.5f, OutpostTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(3, 0.3f, MistNebula, 0f),
                Nebula(3, 0.18f, BloodNebula, 40f),
                Rocks(wrecks, false, 8, 0f, Forever, 5f)
            };
            level.sky = Sky("#0F0B10", "#0A0A0D", "#060707");
        }

        /// <summary>The bone fields: a fissured black moon, an ice world and a red giant far behind, wreck fields in the mist.</summary>
        static void Level19Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite[] wrecks = Numbered($"{Art}/Backgrounds/derelict_", 4);
            Sprite[] mining = Numbered($"{Art}/Backgrounds/mining_wreck_", 4);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Landmark(Background("planet_fissure"), display, -5.4f, 5f, 0.34f, 2.3f, FarPlanetTint, PlanetOrder),
                Landmark(Background("ruby_planet"), display, 5.6f, 70f, 0.42f, 1.2f, GhostPlanetTint, PlanetOrder),
                Landmark(Background("planet_ice"), display, -5f, 150f, 0.42f, 1f, FarPlanetTint, PlanetOrder),
                Landmark(Background("ghost_planet"), display, 5.4f, 230f, 0.32f, 2f, GhostPlanetTint, PlanetOrder),
                Landmark(wrecks[1], display, 3f, 22f, 0.75f, 1.7f, WreckTint, LandmarkOrder),
                Landmark(mining[0], display, -3.2f, 85f, 0.75f, 1.5f, OutpostTint, LandmarkOrder),
                Landmark(wrecks[3], display, 2.8f, 135f, 0.75f, 1.8f, WreckTint, LandmarkOrder),
                Landmark(mining[2], display, -2.8f, 195f, 0.75f, 1.5f, OutpostTint, LandmarkOrder),
                Landmark(wrecks[0], display, 3.2f, 255f, 0.75f, 1.7f, WreckTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(4, 0.3f, MistNebula, 0f),
                Nebula(2, 0.2f, BloodNebula, 80f),
                Rocks(wrecks, false, 9, 0f, Forever, 5f)
            };
            level.sky = Sky("#0D0B10", "#09090C", "#050607");
        }

        // ------------------------------------------------------------------------------------------ waves

        // Rewards (power, wingmen) drop from waves destroyed completely. Weavers enter from the side their x points to.

        /// <summary>Level 16: Wisp swarms, Bone Hounds that rise again, the Slinger's disks, and the bone snakes.</summary>
        static Wave[] Level16Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Wisp, 6, 0.45f, -0.5f, 0f, power);
            w.Add(8, c.Wisp, 6, 0.45f, 0.5f, 0f);
            // The first hound, alone: it rises once more as a ghost.
            w.Add(13, c.Hound, 1, 0, 0f);
            w.Add(17, c.Wisp, 7, 0.4f, 0f, 0f, power);
            w.Add(22, c.Hound, 2, 1.2f, -0.6f, 1.2f);
            // The Slinger, alone first: its disk bursts into four pieces where the ship was.
            w.Add(30, c.Slinger, 1, 0, 0.3f);
            w.Add(36, c.Wisp, 7, 0.4f, -0.6f, 0f, power);
            w.Add(44, c.Hound, 3, 0.8f, 0.6f, -0.6f);
            w.Add(50, c.Wisp, 8, 0.35f, 0.6f, 0f);
            w.Add(56, c.Slinger, 1, 0, -0.4f);
            w.Add(60, c.Hound, 3, 0.7f, -0.7f, 0.7f, wingmen);
            w.Add(66, c.Wisp, 8, 0.35f, 0f, 0f, power);
            w.Add(74, c.Hound, 4, 0.6f, -0.8f, 0.5f);
            w.Add(80, c.Slinger, 2, 3f, -0.5f, 1f);
            w.Add(84, c.Wisp, 8, 0.32f, 0.6f, 0f);
            w.Add(90, c.Wisp, 8, 0.32f, -0.6f, 0f, power);
            w.Add(98, c.Hound, 5, 0.55f, 0.8f, -0.4f);
            w.Add(106, c.Wisp, 9, 0.3f, 0f, 0f);
            w.Add(112, c.Slinger, 1, 0, 0.4f);
            w.Add(114, c.Hound, 5, 0.5f, -0.8f, 0.4f, power);
            w.Add(122, c.Wisp, 9, 0.3f, 0.6f, 0f);
            w.Add(130, c.Hound, 5, 0.5f, 0.7f, -0.35f);
            w.Add(136, c.Slinger, 2, 2.5f, 0.5f, -1f, wingmen);
            w.Add(146, c.Wisp, 9, 0.3f, 0.6f, 0f);
            w.Add(154, c.Hound, 6, 0.45f, 0.8f, -0.32f, power);
            w.Add(162, c.Wisp, 10, 0.28f, 0f, 0f);
            w.Add(168, c.Slinger, 1, 0, -0.3f);
            w.Add(170, c.Hound, 6, 0.45f, -0.8f, 0.32f);
            w.Add(178, c.Wisp, 10, 0.28f, 0.6f, 0f, power);
            w.Add(186, c.Hound, 6, 0.4f, -0.8f, 0.32f);
            w.Add(192, c.Slinger, 2, 2f, -0.5f, 1f);
            w.Add(196, c.Wisp, 10, 0.28f, -0.6f, 0f);
            w.Add(204, c.Wisp, 10, 0.28f, 0.6f, 0f, power);
            w.Add(210, c.Hound, 7, 0.38f, 0.8f, -0.27f);
            w.Add(218, c.Wisp, 11, 0.26f, 0f, 0f);
            w.Add(224, c.Slinger, 2, 2f, 0.5f, -1f, power);
            w.Add(230, c.Hound, 6, 0.4f, -0.75f, 0.3f);
            w.Add(236, c.Wisp, 11, 0.26f, -0.6f, 0f);
            w.Add(244, c.Hound, 7, 0.36f, 0.8f, -0.27f);
            // Finale.
            w.Add(250, c.Wisp, 12, 0.25f, 0.6f, 0f, wingmen);
            w.Add(254, c.Slinger, 2, 2f, -0.6f, 1.2f);
            w.Add(258, c.Wisp, 12, 0.25f, -0.6f, 0f);
            w.Add(262, c.Hound, 8, 0.32f, -0.8f, 0.23f, power);
            w.Add(270, c.Wisp, 12, 0.24f, 0f, 0f);
            w.Add(276, c.Hound, 8, 0.32f, 0.8f, -0.23f);
            w.Add(284, c.Wisp, 12, 0.24f, 0.6f, 0f);
            // Bone snakes (owner: more of them): shoot the wagons as the train goes by; some come down through the
            // ship's space or zigzag down the whole screen, and later two come at once.
            SectorThree.Snake(w, 26, c.Drop, -0.5f, power);
            SectorThree.Snake(w, 48, c.Low, 0.5f);
            SectorThree.Snake(w, 70, c.Hook, -0.5f);
            SectorThree.Snake(w, 94, c.Coil, 0.5f, power);
            SectorThree.Snake(w, 118, c.Zig, -0.5f);
            SectorThree.Snake(w, 140, c.Low, -0.5f, power);
            SectorThree.Snake(w, 158, c.Drop, 0.5f);
            SectorThree.Snake(w, 159, c.Hook, -0.5f);
            SectorThree.Snake(w, 182, c.Zig, 0.5f);
            SectorThree.Snake(w, 200, c.Coil, -0.5f, power);
            SectorThree.Snake(w, 216, c.Low, 0.5f);
            SectorThree.Snake(w, 238, c.Hook, 0.5f);
            SectorThree.Snake(w, 239, c.Drop, -0.5f, power);
            SectorThree.Snake(w, 266, c.Zig, -0.5f);
            SectorThree.Snake(w, 280, c.Low, 0.5f);
            return w.ToArray();
        }

        /// <summary>Level 17: the Weaver's webs, the Mirage's copies and the Harrower's bombing runs, among the rest.</summary>
        static Wave[] Level17Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Wisp, 8, 0.45f, -0.5f, 0f, power);
            w.Add(8, c.Hound, 2, 1f, 0.6f, -1.2f);
            w.Add(12, c.Wisp, 9, 0.4f, 0.5f, 0f, power);
            // The Weaver, alone first: its web slows the ship down.
            w.Add(18, c.Weaver, 1, 0, -1f);
            w.Add(24, c.Slinger, 1, 0, 0.4f);
            w.Add(28, c.Wisp, 9, 0.4f, 0.6f, 0f, power);
            // The Harrower, alone first: a bombing run along its path, down to the ship's height.
            w.Add(36, c.Harrower, 1, 0, -1f);
            // The Mirage, alone first: find the one with a shadow.
            w.Add(46, c.Mirage, 1, 0, 0f);
            w.Add(52, c.Hound, 4, 0.7f, -0.6f, 0.4f);
            w.Add(58, c.Wisp, 10, 0.35f, 0f, 0f, wingmen);
            w.Add(64, c.Weaver, 1, 0, 1f);
            w.Add(72, c.Wisp, 10, 0.35f, -0.6f, 0f, power);
            w.Add(78, c.Harrower, 1, 0, 1f);
            w.Add(84, c.Mirage, 1, 0, -0.2f);
            w.Add(90, c.Hound, 5, 0.55f, 0.8f, -0.4f);
            w.Add(96, c.Weaver, 2, 3f, -1f, 2f);
            w.Add(100, c.Wisp, 11, 0.32f, 0.6f, 0f, power);
            w.Add(108, c.Slinger, 2, 2.5f, -0.5f, 1f);
            w.Add(112, c.Mirage, 1, 0, 0.2f);
            w.Add(116, c.Wisp, 11, 0.32f, -0.6f, 0f);
            w.Add(122, c.Harrower, 1, 0, -1f, 0f, power);
            w.Add(126, c.Hound, 5, 0.5f, -0.8f, 0.4f, power);
            w.Add(134, c.Weaver, 1, 0, -1f);
            w.Add(138, c.Wisp, 12, 0.3f, 0f, 0f);
            w.Add(144, c.Mirage, 1, 0, 0f, 0f, wingmen);
            w.Add(150, c.Slinger, 2, 2f, 0.5f, -1f);
            w.Add(156, c.Hound, 6, 0.45f, 0.8f, -0.32f);
            // Two Harrowers, one from each side.
            w.Add(162, c.Harrower, 2, 4f, 1f, -2f);
            w.Add(166, c.Wisp, 12, 0.3f, -0.6f, 0f, power);
            w.Add(174, c.Mirage, 1, 0, -0.2f);
            w.Add(178, c.Wisp, 12, 0.28f, 0.6f, 0f);
            w.Add(182, c.Weaver, 2, 2.5f, 1f, -2f);
            w.Add(188, c.Hound, 6, 0.42f, -0.8f, 0.32f, power);
            w.Add(196, c.Slinger, 2, 2f, -0.5f, 1f);
            w.Add(200, c.Wisp, 12, 0.28f, 0f, 0f);
            w.Add(206, c.Mirage, 2, 4f, -0.2f, 0.4f, power);
            w.Add(214, c.Harrower, 1, 0, -1f);
            w.Add(220, c.Hound, 7, 0.38f, 0.8f, -0.27f);
            w.Add(226, c.Weaver, 2, 2.5f, -1f, 2f);
            w.Add(230, c.Wisp, 13, 0.26f, -0.6f, 0f, power);
            w.Add(238, c.Mirage, 1, 0, 0.2f);
            w.Add(242, c.Slinger, 2, 2f, 0.5f, -1f);
            w.Add(246, c.Wisp, 13, 0.26f, 0.6f, 0f);
            // Finale.
            w.Add(252, c.Hound, 8, 0.32f, -0.8f, 0.23f, wingmen);
            w.Add(256, c.Harrower, 1, 0f, -1f, 0f);
            w.Add(260, c.Weaver, 1, 0f, 1f, 0f);
            w.Add(264, c.Wisp, 14, 0.24f, 0f, 0f, power);
            w.Add(270, c.Mirage, 1, 0f, 0.2f, 0f);
            w.Add(274, c.Slinger, 1, 0f, -0.5f, 0f);
            w.Add(280, c.Hound, 6, 0.4f, 0.8f, -0.32f);
            w.Add(288, c.Wisp, 14, 0.24f, -0.6f, 0f);
            SectorThree.Snake(w, 22, c.Hook, -0.5f);
            SectorThree.Snake(w, 42, c.Low, 0.5f);
            SectorThree.Snake(w, 68, c.Coil, 0.5f, power);
            SectorThree.Snake(w, 92, c.Zig, -0.5f);
            SectorThree.Snake(w, 118, c.Drop, -0.5f);
            SectorThree.Snake(w, 130, c.Low, -0.5f, power);
            SectorThree.Snake(w, 152, c.Hook, 0.5f);
            SectorThree.Snake(w, 153, c.Coil, -0.5f);
            SectorThree.Snake(w, 170, c.Zig, 0.5f);
            SectorThree.Snake(w, 192, c.Drop, 0.5f, power);
            SectorThree.Snake(w, 210, c.Low, 0.5f);
            SectorThree.Snake(w, 224, c.Coil, -0.5f);
            SectorThree.Snake(w, 248, c.Zig, -0.5f, power);
            SectorThree.Snake(w, 266, c.Drop, -0.5f);
            SectorThree.Snake(w, 267, c.Drop, 0.5f, power);
            SectorThree.Snake(w, 284, c.Low, -0.5f);
            return w.ToArray();
        }

        /// <summary>
        /// Level 18: the Banshee's rings, sleeping Derelicts and the Gravecaller, whose dead rise again, among the
        /// Wisps, hounds and snakes.
        /// </summary>
        static Wave[] Level18Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            // The Banshee, alone first: a ring with a gap, which opens off to one side of the ship.
            w.Add(3, c.Wisp, 7, 0.4f, -0.5f, 0f, power);
            w.Add(9, c.Hound, 2, 1f, 0.6f, -1.2f);
            w.Add(15, c.Banshee, 1, 0f, 0.3f, 0f);
            w.Add(21, c.Wisp, 8, 0.38f, 0.5f, 0f, power);
            // The Derelict, alone first: dark until the ship goes near. Go round it, or wake it on purpose.
            w.Add(28, c.Derelict, 1, 0f, -2f, 0f);
            w.Add(34, c.Hound, 3, 0.8f, -0.6f, 0.6f);
            w.Add(40, c.Wisp, 8, 0.36f, -0.6f, 0f, wingmen);
            // The Gravecaller, alone first, then a swarm: whatever dies inside its ring rises again.
            w.Add(46, c.Gravecaller, 1, 0f, 0f, 0f);
            w.Add(50, c.Wisp, 9, 0.34f, 0.4f, 0f, power);
            w.Add(58, c.Banshee, 1, 0f, -0.5f, 0f);
            w.Add(62, c.Derelict, 2, 2.5f, 2f, -4f);
            w.Add(66, c.Slinger, 1, 0f, 0.4f, 0f);
            w.Add(70, c.Wisp, 9, 0.34f, -0.5f, 0f);
            w.Add(76, c.Hound, 4, 0.6f, -0.7f, 0.5f, power);
            w.Add(82, c.Gravecaller, 1, 0f, 0.5f, 0f);
            w.Add(86, c.Wisp, 10, 0.3f, 0f, 0f);
            w.Add(92, c.Banshee, 2, 3.5f, -0.8f, 1.6f);
            w.Add(98, c.Derelict, 1, 0f, -2.5f, 0f);
            w.Add(102, c.Harrower, 1, 0f, -1f, 0f);
            w.Add(106, c.Wisp, 10, 0.3f, 0.5f, 0f, power);
            w.Add(112, c.Hound, 5, 0.5f, 0.8f, -0.4f);
            w.Add(118, c.Gravecaller, 2, 4f, -0.7f, 1.4f, wingmen);
            w.Add(122, c.Wisp, 10, 0.3f, -0.5f, 0f);
            w.Add(128, c.Weaver, 1, 0f, 1f, 0f);
            w.Add(132, c.Banshee, 1, 0f, 0.4f, 0f);
            w.Add(136, c.Derelict, 2, 2f, -2.5f, 5f);
            w.Add(142, c.Mirage, 1, 0f, -0.2f, 0f);
            w.Add(146, c.Wisp, 11, 0.28f, 0.5f, 0f, power);
            w.Add(152, c.Hound, 5, 0.5f, -0.8f, 0.4f);
            w.Add(158, c.Gravecaller, 1, 0f, -0.5f, 0f);
            w.Add(162, c.Wisp, 11, 0.28f, 0f, 0f);
            w.Add(168, c.Banshee, 1, 0f, 0.8f, 0f, power);
            w.Add(174, c.Derelict, 1, 0f, -2.5f, 0f);
            w.Add(182, c.Wisp, 12, 0.26f, -0.5f, 0f, wingmen);
            w.Add(188, c.Hound, 6, 0.45f, 0.8f, -0.32f);
            w.Add(194, c.Gravecaller, 2, 5f, 0.7f, -1.4f);
            w.Add(198, c.Wisp, 12, 0.26f, 0.5f, 0f, power);
            w.Add(204, c.Harrower, 1, 0f, 1f, 0f);
            w.Add(212, c.Mirage, 1, 0f, 0.2f, 0f);
            w.Add(216, c.Derelict, 1, 0f, 2.5f, 0f);
            w.Add(220, c.Wisp, 12, 0.25f, 0f, 0f);
            w.Add(226, c.Hound, 6, 0.4f, -0.8f, 0.32f, power);
            w.Add(232, c.Gravecaller, 1, 0f, 0f, 0f);
            w.Add(236, c.Wisp, 13, 0.25f, -0.6f, 0f);
            w.Add(242, c.Banshee, 1, 0f, 0.8f, 0f);
            w.Add(248, c.Weaver, 2, 2.5f, -1f, 2f);
            w.Add(252, c.Derelict, 2, 2f, -2.5f, 5f, wingmen);
            // Finale.
            w.Add(258, c.Wisp, 14, 0.24f, 0.6f, 0f);
            w.Add(262, c.Gravecaller, 2, 3f, -0.8f, 1.6f);
            w.Add(266, c.Hound, 8, 0.32f, -0.8f, 0.23f, power);
            w.Add(270, c.Banshee, 1, 0f, -1f, 0f);
            w.Add(276, c.Wisp, 14, 0.24f, -0.6f, 0f);
            w.Add(282, c.Slinger, 2, 1.5f, -0.5f, 1f);
            w.Add(288, c.Hound, 8, 0.32f, 0.8f, -0.23f);
            SectorThree.Snake(w, 22, c.Zig, -0.5f);
            SectorThree.Snake(w, 44, c.Low, 0.5f);
            SectorThree.Snake(w, 66, c.Hook, -0.5f, power);
            SectorThree.Snake(w, 88, c.Coil, 0.5f);
            SectorThree.Snake(w, 110, c.Drop, -0.5f);
            SectorThree.Snake(w, 132, c.Low, -0.5f, power);
            SectorThree.Snake(w, 148, c.Zig, 0.5f);
            SectorThree.Snake(w, 164, c.Hook, 0.5f);
            SectorThree.Snake(w, 165, c.Coil, -0.5f);
            SectorThree.Snake(w, 184, c.Drop, 0.5f, power);
            SectorThree.Snake(w, 202, c.Low, 0.5f);
            SectorThree.Snake(w, 218, c.Zig, -0.5f);
            SectorThree.Snake(w, 234, c.Hook, -0.5f, power);
            SectorThree.Snake(w, 250, c.Coil, 0.5f);
            SectorThree.Snake(w, 268, c.Drop, -0.5f);
            SectorThree.Snake(w, 269, c.Drop, 0.5f);
            SectorThree.Snake(w, 284, c.Low, -0.5f);
            return w.ToArray();
        }

        /// <summary>
        /// Level 19: the Widowling's thread drops, the Hexer's curse orbs and the Ossuary's launched Wisps, among
        /// everything from the levels before.
        /// </summary>
        static Wave[] Level19Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Wisp, 8, 0.4f, -0.5f, 0f, power);
            w.Add(9, c.Wisp, 8, 0.36f, 0.5f, 0f, power);
            // The Widowling, alone first: it drops on a thread over the ship, fires, and climbs back.
            w.Add(15, c.Widowling, 1, 0f, 0f, 0f);
            w.Add(22, c.Wisp, 9, 0.36f, 0.5f, 0f, power);
            w.Add(28, c.Hound, 3, 0.8f, -0.6f, 0.6f);
            // The Hexer, alone first: its curse orb follows the ship; shoot it down or lead it away.
            w.Add(34, c.Hexer, 1, 0f, 0.3f, 0f);
            w.Add(42, c.Wisp, 9, 0.34f, -0.5f, 0f);
            w.Add(48, c.Widowling, 2, 1.5f, -1.5f, 3f);
            w.Add(54, c.Derelict, 2, 2.5f, -2f, 4f, wingmen);
            // The Ossuary, alone first: it launches Wisps; broken, it lets three Wraiths rise.
            w.Add(58, c.Ossuary, 1, 0f, 0f, 0f);
            w.Add(72, c.Wisp, 11, 0.32f, 0.5f, 0f, power);
            w.Add(78, c.Gravecaller, 1, 0f, -0.4f, 0f);
            w.Add(82, c.Wisp, 11, 0.3f, 0.4f, 0f);
            w.Add(88, c.Hexer, 1, 0f, -0.4f, 0f);
            w.Add(92, c.Banshee, 2, 3.5f, 0.8f, -1.6f);
            w.Add(98, c.Hound, 5, 0.5f, -0.8f, 0.4f, power);
            w.Add(104, c.Widowling, 3, 1.2f, -2f, 2f);
            w.Add(110, c.Slinger, 2, 2.5f, 0.4f, -0.8f);
            w.Add(114, c.Wisp, 12, 0.3f, -0.5f, 0f);
            w.Add(120, c.Ossuary, 1, 0f, 0.4f, 0f, wingmen);
            w.Add(136, c.Wisp, 12, 0.28f, 0.5f, 0f, power);
            w.Add(142, c.Mirage, 1, 0f, 0f, 0f);
            w.Add(146, c.Hexer, 2, 3f, 0.6f, -1.2f);
            w.Add(152, c.Derelict, 2, 2f, -2.5f, 5f);
            w.Add(156, c.Gravecaller, 1, 0f, -0.7f, 0f);
            w.Add(160, c.Wisp, 14, 0.26f, 0.5f, 0f, power);
            w.Add(166, c.Widowling, 1, 0f, -1.5f, 0f);
            w.Add(172, c.Harrower, 1, 0f, -1f, 0f);
            w.Add(176, c.Hound, 7, 0.45f, 0.8f, -0.32f);
            w.Add(182, c.Banshee, 2, 3f, -0.8f, 1.6f, power);
            w.Add(188, c.Wisp, 14, 0.26f, -0.5f, 0f);
            w.Add(194, c.Weaver, 1, 0f, 1f, 0f);
            w.Add(204, c.Banshee, 2, 3f, 0.8f, -1.6f);
            w.Add(198, c.Ossuary, 1, 0f, -0.5f, 0f);
            w.Add(216, c.Wisp, 14, 0.25f, 0.5f, 0f, wingmen);
            w.Add(226, c.Widowling, 3, 1.1f, -2.2f, 2.2f);
            w.Add(232, c.Hound, 8, 0.4f, -0.8f, 0.27f, power);
            w.Add(238, c.Gravecaller, 1, 0f, 0.5f, 0f);
            w.Add(242, c.Derelict, 2, 2f, 2.5f, -5f);
            w.Add(246, c.Wisp, 15, 0.25f, 0f, 0f);
            w.Add(252, c.Banshee, 2, 2f, -1f, 2f);
            w.Add(258, c.Mirage, 2, 3f, -0.2f, 0.4f);
            // Finale.
            w.Add(262, c.Ossuary, 1, 0f, 0.5f, 0f, power);
            w.Add(266, c.Widowling, 3, 1f, -2.5f, 2.5f);
            w.Add(272, c.Hexer, 2, 2f, -0.8f, 1.6f);
            w.Add(278, c.Wisp, 12, 0.28f, 0.6f, 0f);
            w.Add(284, c.Hound, 7, 0.4f, -0.8f, 0.27f);
            SectorThree.Snake(w, 20, c.Coil, 0.5f);
            SectorThree.Snake(w, 40, c.Hook, -0.5f);
            SectorThree.Snake(w, 64, c.Low, 0.5f, power);
            SectorThree.Snake(w, 86, c.Zig, -0.5f);
            SectorThree.Snake(w, 108, c.Drop, 0.5f);
            SectorThree.Snake(w, 130, c.Hook, 0.5f, power);
            SectorThree.Snake(w, 150, c.Low, -0.5f);
            SectorThree.Snake(w, 168, c.Coil, -0.5f);
            SectorThree.Snake(w, 169, c.Zig, 0.5f);
            SectorThree.Snake(w, 190, c.Drop, -0.5f, power);
            SectorThree.Snake(w, 208, c.Hook, -0.5f);
            SectorThree.Snake(w, 228, c.Low, 0.5f);
            SectorThree.Snake(w, 248, c.Zig, 0.5f, power);
            SectorThree.Snake(w, 264, c.Coil, -0.5f);
            SectorThree.Snake(w, 265, c.Hook, 0.5f);
            SectorThree.Snake(w, 282, c.Drop, -0.5f);
            SectorThree.Snake(w, 292, c.Low, 0.5f);
            return w.ToArray();
        }
    }
}
