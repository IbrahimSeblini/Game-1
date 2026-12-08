using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Al-Sahn Goda Goda (owner's drawing), the boss of Sector 6, and level 30 that leads to him. A round steel-blue
    /// war machine with two stacked heads, four arms (three open hands and a drill) and a red dome underneath. His hands
    /// fly out on their arms to grab the ship and squeeze and throw it; his drill rushes at it and flies back; his heads
    /// fly off as rockets that blow up near it, and two new heads grow back. Hands and drill can be shot while out:
    /// they are knocked limp and regrow. His body is what takes him down. No other enemies in his fight (owner).
    /// His pictures are cut from his final art, concept C2 (tools/staging/sector6/cut_godc.ps1).
    /// </summary>
    public static partial class SectorSix
    {
        // His size (owner: bigger) is GodaSize times concept G3 (160 px). His final pictures, cut from concept C2
        // (512 px), are drawn GodaArt times their size, which makes him as big; points are measured on C2 in pixels
        // from the top left.
        const float GodaSize = 3.7f, GodaArt = 1f, GodaPictureCentre = 256f, GodaHover = 4.4f;
        /// <summary>Sizes on him grow with his size: this many times what they were at a size of 3.</summary>
        const float GodaGrowth = GodaSize / 3f;
        /// <summary>His red glow, in C2 pixels: as wide as it was round the smaller concept drawn bigger (owner: keep it).</summary>
        const int GodaOutline = 7;
        /// <summary>He arrives after two and a half minutes of his fleet.</summary>
        const float GodaTime = 155f;

        static Vector2 OnGoda(float px, float py) =>
            new Vector2(px - GodaPictureCentre, GodaPictureCentre - py) * (GodaArt / ProceduralArt.PixelsPerUnit);

        /// <summary>A point on his body picture in its own space (before the giant's scale).</summary>
        static Vector2 OnGodaPicture(float px, float py) => OnGoda(px, py) / GodaArt;

        /// <summary>A distance in C2 pixels, in a picture's own space.</summary>
        static float GodaPixels(float px) => px / ProceduralArt.PixelsPerUnit;

        static Vector2 GodaBody => OnGoda(255.5f, 252.9f);
        const float GodaBodyRadius = 2.4f * GodaGrowth;
        static Vector2 GodaDome => OnGoda(256f, 459f);
        static Vector2[] BandLights => new[] { OnGoda(183.5f, 241.7f), OnGoda(327.5f, 241.7f) };
        static Vector2[] AllBandLights => new[]
            { OnGoda(116.5f, 251.4f), OnGoda(183.5f, 241.7f), OnGoda(327.5f, 241.7f), OnGoda(394.8f, 251.6f) };

        static readonly Color GodaRed = Hex("#FF3B3B");

        // ------------------------------------------------------------------------------------------ his parts

        /// <summary>
        /// One limb: its hand (or drill) with a hitbox that is on only while it is out, a glow and a warning lane for
        /// its attacks. A hand has an arm that stretches out of its tube on his body; the drill flies free, with a jet
        /// behind it (owner).
        /// </summary>
        static Enemy LimbPrefab(string name, Sprite[] pictures, Sprite closed, float pictureAngle, int stunHealth,
            int contactDamage, float hitRadius, float laneHalfWidth, GodaLimbConfig limb, bool withArm)
        {
            var config = Data<EnemyConfig>(name, c =>
            {
                c.hitPoints = stunHealth; c.fallSpeed = 0f; c.contactDamage = contactDamage; c.specialCharge = 0.03f;
                c.gold = 0; c.bulletPrefab = null;
            });
            var go = new GameObject(name) { layer = EnemyShip };
            var circle = go.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = hitRadius;
            circle.enabled = false;
            AddKinematicBody(go);
            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var settings = new SerializedObject(enemy);
            settings.FindProperty("explosionScale").floatValue = 1.6f;
            settings.ApplyModifiedPropertiesWithoutUndo();

            GameObject arm = null, shoulder = null;
            SpriteRenderer segments = null;
            if (withArm)
            {
                arm = Child(go, "Arm");
                GameObject armPicture = Child(arm, "Segments");
                armPicture.transform.localScale = new Vector3(GodaSize, GodaSize, 1f);
                segments = AddSprite(armPicture, ProceduralArt.GodaArmSegment(), EnemyOrder - 2);
                segments.drawMode = SpriteDrawMode.Tiled;
                segments.tileMode = SpriteTileMode.Continuous;
                segments.size = new Vector2(12f / ProceduralArt.PixelsPerUnit, 1f);
            }
            // It comes out of its tube on his body (GodaKit), as in concept G3 (owner).

            // The hand is turned by code; its picture below it carries the giant's scale.
            GameObject hand = Child(go, "Hand");
            GameObject handPicture = Child(hand, "Picture");
            handPicture.transform.localScale = new Vector3(GodaArt, GodaArt, 1f);
            SpriteRenderer picture = AddSprite(handPicture, pictures[0], EnemyOrder + 4);
            // Its red glow under every picture of his, so it joins his body's glow instead of crossing the tube.
            SpriteRenderer outline = Outline(picture, EnemyOrder - 4, EnemyOutline, GodaOutline);
            Sprite closedOutline = closed != null ? ProceduralArt.Outline(closed, GodaOutline) : null;
            if (pictures.Length > 1) Set(handPicture.AddComponent<FrameLoop>(), ("frames", pictures));
            Set(go.AddComponent<HitFlash>(), ("body", picture));
            GameObject jet = null;
            if (!withArm)
            {
                // Behind the drill, which points along the picture angle.
                Vector2 behind = -new Vector2(Mathf.Cos(pictureAngle * Mathf.Deg2Rad), Mathf.Sin(pictureAngle * Mathf.Deg2Rad));
                jet = Child(hand, "Jet", behind * GodaPixels(88f) * GodaArt);
                jet.transform.localScale = Vector3.one * (0.9f * GodaGrowth);
                SpriteRenderer burn = AddSprite(jet, ProceduralArt.Glow("glow_goda_flame", 24, Hex("#FF8A1E")), EnemyOrder + 3);
                Set(jet.AddComponent<Flicker>(), ("targets", new[] { burn }));
                jet.SetActive(false);
            }

            GameObject glow = Child(go, "Glow");
            glow.transform.localScale = Vector3.one * (2.6f * GodaGrowth);
            AddSprite(glow, ProceduralArt.Glow("glow_goda_hand", 32, GodaRed), EnemyOrder + 5).color =
                new Color(1f, 1f, 1f, 0.6f);
            glow.SetActive(false);

            Sprite line = ProceduralArt.WarningColumn($"warning_{name}", laneHalfWidth * 2f, 24f, 0f);
            ColumnWarning column = SectorTwo.Column(go, line, laneHalfWidth, 0.6f, null, 24f);
            Set(go.AddComponent<GodaLimb>(), ("config", limb), ("hand", hand.transform), ("picture", picture),
                ("closed", closed), ("outline", outline), ("closedOutline", closedOutline),
                ("arm", arm != null ? arm.transform : null), ("armSegments", segments),
                ("shoulderJoint", shoulder != null ? shoulder.transform : null), ("glow", glow), ("trail", jet),
                ("pictureAngle", pictureAngle));
            _ = column;
            return SavePrefab(go, name).GetComponent<Enemy>();
        }

        /// <summary>A head on its rocket: flies after the ship, stops close to it, marks a ring and blows up.</summary>
        static Enemy HeadRocketPrefab(Sprite head)
        {
            var config = Data<EnemyConfig>("GodaHeadRocket", c =>
            {
                c.hitPoints = 5; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.04f; c.gold = 20;
                c.bulletPrefab = null;
            });
            var homing = Data<HomingConfig>("GodaHeadHoming", c => { c.speed = 6f; c.turnRate = 110f; });
            RocketConfig fuse = Data<RocketConfig>("GodaHeadFuse", c =>
            {
                c.triggerDistance = 1.8f; c.fuseTime = 4.5f; c.armTime = 0.8f; c.radius = 2.2f; c.blastTime = 0.2f;
            });
            Sprite rim = ProceduralArt.MarkRing(), disc = ProceduralArt.MarkFill();
            Sprite flash = ProceduralArt.Glow("glow_rocket_blast", 32, Hex("#FF3A2A"));
            Sprite flame = ProceduralArt.Glow("glow_goda_flame", 24, Hex("#FF8A1E"));
            float flashScale = fuse.radius * 2f / (32f / ProceduralArt.PixelsPerUnit);
            return SectorTwo.Prefab("GodaHeadRocket", head, config, 0.55f, 1.6f, (go, body, _) =>
            {
                body.transform.localScale = new Vector3(GodaArt, GodaArt, 1f);
                GameObject jet = Child(body.gameObject, "Flame", new Vector2(0f, -GodaPixels(52f)));
                jet.transform.localScale = Vector3.one * (0.5f * GodaSize / GodaArt);
                AddSprite(jet, flame, EnemyOrder - 1);
                Set(jet.AddComponent<Flicker>(), ("targets", new[] { jet.GetComponent<SpriteRenderer>() }));
                GameObject ring = Child(go, "Mark");
                AddSprite(ring, rim, EnemyOrder - 4);
                ring.SetActive(false);
                GameObject fill = Child(go, "MarkFill");
                AddSprite(fill, disc, EnemyOrder - 5);
                fill.SetActive(false);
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

        /// <summary>His arms, hands, drill, grab, clap, piercer and rocket heads, added to the boss.</summary>
        static System.Action<GameObject> GodaKit(Cast c)
        {
            GodaLimbConfig limb = Data<GodaLimbConfig>("GodaLimb", l =>
            {
                l.limpSpeed = 7f; l.limpSpin = 400f; l.limpTint = new Color(0.45f, 0.45f, 0.55f, 1f); l.stunTime = 3.5f;
                l.regrowTime = 0.6f; l.stunnedScale = 0.55f; l.idleSway = 0f; l.idleSpeed = 1.6f; l.turnHome = 540f;
                l.launchTime = 0.14f; l.launchStart = 0.3f; l.settleRate = 6f; l.settleSpeed = 2.5f; l.dockShare = 0.2f;
            });
            // Each hand points out along its tube (angles measured on C2); its fist points the same way.
            const float handRadius = 0.85f * GodaGrowth, handLane = 0.75f * GodaGrowth;
            const float angleTL = 138.7f, angleTR = 41.4f, angleBL = -131.2f, angleDrill = -48.7f;
            Enemy handTL = LimbPrefab("GodaHandTL", new[] { SectorTwo.Picture("goda_hand_tl") }, SectorTwo.Picture("goda_fist"),
                angleTL, 10, 0, handRadius, handLane, limb, true);
            Enemy handTR = LimbPrefab("GodaHandTR", new[] { SectorTwo.Picture("goda_hand_tr") }, SectorTwo.Picture("goda_fist_tr"),
                angleTR, 10, 0, handRadius, handLane, limb, true);
            Enemy handBL = LimbPrefab("GodaHandBL", new[] { SectorTwo.Picture("goda_hand_bl") }, SectorTwo.Picture("goda_fist_bl"),
                angleBL, 10, 0, handRadius, handLane, limb, true);
            // The drill spins: its grooves run down it (tools/staging/sector6/drill_frames.ps1).
            Sprite[] drillFrames = new Sprite[4];
            for (int i = 0; i < drillFrames.Length; i++) drillFrames[i] = SectorTwo.Picture($"goda_drill_{i}");
            Enemy drill = LimbPrefab("GodaDrill", drillFrames, null, angleDrill, 14, 2, 0.75f * GodaGrowth,
                0.6f * GodaGrowth, limb, false);

            GodaArmsConfig arms = Data<GodaArmsConfig>("GodaArms", _ => { });
            arms.limbs = new[]
            {
                // At rest each hand is where concept C2 has it, on the end of its tube (owner); the arm comes out of
                // the tube's end, just inside it.
                new GodaArmsConfig.Limb { prefab = handTL, shoulder = OnGoda(121.8f, 135.4f), home = OnGoda(69f, 88f), restAngle = angleTL },
                new GodaArmsConfig.Limb { prefab = handTR, shoulder = OnGoda(389f, 135.1f), home = OnGoda(442.5f, 88f), restAngle = angleTR },
                new GodaArmsConfig.Limb { prefab = handBL, shoulder = OnGoda(138.2f, 386.8f), home = OnGoda(73f, 424f), restAngle = angleBL },
                // The drill has no arm: it sits on the end of the fourth tube and leaves it to fly (owner).
                new GodaArmsConfig.Limb { prefab = drill, shoulder = OnGoda(362.6f, 385f), home = OnGoda(434f, 426.5f), restAngle = angleDrill, drill = true }
            };
            EditorUtility.SetDirty(arms);
            GodaGrabConfig grab = Data<GodaGrabConfig>("GodaGrab", g =>
            {
                g.lockTime = 0.35f; g.pullBack = 0.8f; g.shootSpeed = 20f; g.reach = 24f; g.catchRadius = 0.7f; g.damage = 1;
                g.squeezeTime = 0.6f; g.shake = 0.08f; g.lift = 0.6f; g.throwDistance = 8f; g.throwTime = 0.75f;
                g.reelSpeed = 25f; g.stagger = 0.28f;
                g.throwDrop = 0.7f; g.followShare = 0.35f; g.throwBounds = new Vector2(6.4f, 11.8f); g.bounds = new Vector2(7.5f, 13.5f);
            });
            GodaPierceConfig pierce = Data<GodaPierceConfig>("GodaPierce", p =>
            {
                p.lockTime = 0.3f; p.pullBack = 1f; p.rushSpeed = 24f; p.reach = 26f; p.bounds = new Vector2(7.5f, 13.5f);
                p.stuckTime = 0.14f; p.returnSpeed = 22f; p.returnBend = 0.45f; p.waitForDrill = 3f;
            });
            GodaClapConfig clap = Data<GodaClapConfig>("GodaClap", k =>
            {
                k.sideX = 6.2f; k.gatherSpeed = 27f; k.trackSpeed = 5f; k.lockTime = 0.35f; k.lowest = -11f;
                k.slamSpeed = 16f; k.hitRadius = 1f; k.damage = 1; k.shots = 10; k.shotSpeed = 4f; k.shotDamage = 1;
                k.rest = 0.1f; k.returnSpeed = 25f; k.waitForHands = 2f;
            });
            clap.bulletPrefab = c.Bullet;
            EditorUtility.SetDirty(clap);
            Sprite headA = SectorTwo.Picture("goda_head_a"), headB = SectorTwo.Picture("goda_head_b");
            GodaHeadsConfig headsConfig = Data<GodaHeadsConfig>("GodaHeads", h =>
            {
                h.shake = 0.05f; h.launchGap = 0.21f; h.regrowDelay = 2.5f; h.regrowTime = 0.8f;
            });
            headsConfig.rocket = HeadRocketPrefab(headA);
            EditorUtility.SetDirty(headsConfig);
            Sprite flame = ProceduralArt.Glow("glow_goda_flame", 24, Hex("#FF8A1E"));
            WingFlapConfig wings = Data<WingFlapConfig>("GodaWings", w =>
            {
                w.angle = 7f; w.beatsPerSecond = 1.6f; w.squash = 0.08f;
            });

            return go =>
            {
                Set(go.AddComponent<GodaArms>(), ("config", arms), ("body", go.transform.Find("Giant/Visual")));
                Set(go.AddComponent<GodaGrab>(), ("config", grab));
                Set(go.AddComponent<GodaPierce>(), ("config", pierce));
                Set(go.AddComponent<GodaClap>(), ("config", clap));
                // The heads sit on his body picture, so they bob with it; points are in the picture's own space.
                Transform visual = go.transform.Find("Giant/Visual");
                var heads = new Transform[2];
                var flames = new GameObject[2];
                Vector2[] at = { OnGodaPicture(256f, 187f), OnGodaPicture(257f, 300f) };
                Vector2[] under = { OnGodaPicture(256f, 232f), OnGodaPicture(257f, 342f) };
                Sprite[] pictures = { headA, headB };
                for (int i = 0; i < 2; i++)
                {
                    GameObject fire = Child(visual.gameObject, $"Flame{i + 1}", under[i]);
                    fire.transform.localScale = Vector3.one * (0.5f * GodaSize / GodaArt);
                    SpriteRenderer burn = AddSprite(fire, flame, EnemyOrder + 1);
                    Set(fire.AddComponent<Flicker>(), ("targets", new[] { burn }));
                    fire.SetActive(false);
                    flames[i] = fire;
                    GameObject head = Child(visual.gameObject, $"Head{i + 1}", at[i]);
                    AddSprite(head, pictures[i], EnemyOrder + 2);
                    heads[i] = head.transform;
                }
                Set(go.AddComponent<GodaHeads>(), ("config", headsConfig), ("heads", heads), ("flames", flames));
                // His four arm tubes, cut from concept C2, on his body (owner: the hands must look attached to him).
                string[] tubes = { "tl", "tr", "bl", "br" };
                Vector2[] tubeAt =
                {
                    OnGodaPicture(121.5f, 142f), OnGodaPicture(391f, 142f), OnGodaPicture(124f, 369f),
                    OnGodaPicture(386f, 365f)
                };
                for (int i = 0; i < tubes.Length; i++)
                {
                    // On the body's order but a hair behind it: over his body's red glow, under his body.
                    GameObject tube = Child(visual.gameObject, $"Tube_{tubes[i]}", tubeAt[i]);
                    tube.transform.localPosition += new Vector3(0f, 0f, 0.01f);
                    SpriteRenderer tubePicture = AddSprite(tube, SectorTwo.Picture($"goda_sleeve_{tubes[i]}"), EnemyOrder);
                    Outline(tubePicture, EnemyOrder - 3, EnemyOutline, GodaOutline);
                }
                // His wings beat (10e): each turns about its root, hidden under his upper head; over his body.
                var roots = new Transform[2];
                string[] sides = { "l", "r" };
                Vector2[] rootAt = { OnGodaPicture(228f, 185f), OnGodaPicture(284f, 185f) };
                Vector2[] wingAt = { OnGodaPicture(178.5f, 127f), OnGodaPicture(334f, 127f) };
                for (int i = 0; i < 2; i++)
                {
                    GameObject root = Child(visual.gameObject, $"Wing_{sides[i]}", rootAt[i]);
                    GameObject wing = Child(root, "Picture", wingAt[i] - rootAt[i]);
                    SpriteRenderer wingPicture = AddSprite(wing, SectorTwo.Picture($"goda_wing_{sides[i]}"), EnemyOrder + 1);
                    Outline(wingPicture, EnemyOrder - 3, EnemyOutline, GodaOutline);
                    roots[i] = root.transform;
                }
                Set(go.AddComponent<WingFlap>(), ("config", wings), ("left", roots[0]), ("right", roots[1]));
            };
        }

        static EnemyConfig GodaBodyConfig() => Data<EnemyConfig>("BossGoda", c =>
        {
            // About 100 s against a level-30 ship (700 lasted 34 s in the bot runs).
            c.hitPoints = 2200; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0f; c.gold = 5000;
            c.bulletPrefab = null;
        });

        /// <summary>
        /// Three phases. His grip: band-light fans, dome rings, one hand at a time, the drill. Rocket heads (two thirds):
        /// his heads fly off as rockets and regrow, the clap, two hands at once, the drill twice. Enraged (under a
        /// third): faster, hands grab while the dome spirals.
        /// </summary>
        static BossConfig GodaAttacks(Cast c)
        {
            var dome = new[] { GodaDome };

            BossConfig.Attack Fan(int count, float angle, float speed, int volleys, float gap, float pause,
                Vector2[] from) => new()
            {
                kind = BossAttackKind.AimedFan, count = count, angle = angle, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = from, telegraph = 0.5f, pauseAfter = pause
            };
            BossConfig.Attack Ring(int count, float twist, float speed, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Ring, count = count, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = dome, telegraph = 0.5f, pauseAfter = pause
            };
            BossConfig.Attack Grab(int hands, float warn, float pause, bool overlap = false) => new()
            {
                kind = BossAttackKind.Grab, count = hands, volleys = 1, telegraph = warn, pauseAfter = pause,
                overlap = overlap
            };
            BossConfig.Attack Pierce(int rushes, float warn, float pause) => new()
            {
                kind = BossAttackKind.Pierce, count = rushes, volleys = 1, telegraph = warn, pauseAfter = pause
            };
            BossConfig.Attack Clap(float warn, float pause) => new()
            {
                kind = BossAttackKind.Clap, count = 2, volleys = 1, telegraph = warn, pauseAfter = pause
            };
            // Runs alongside the attacks after it; the heads regrow on their own.
            BossConfig.Attack Heads(float warn) => new()
            {
                kind = BossAttackKind.HeadRockets, count = 2, volleys = 1, telegraph = warn, overlap = true
            };

            return Data<BossConfig>("BossGodaAttacks", b =>
            {
                b.pilotName = "AL-SAHN GODA GODA";
                // His name alone on the boss bar (owner).
                b.machineName = "";
                b.entryHeight = 20f; b.hoverHeight = GodaHover; b.entrySpeed = 2.5f;
                b.swayAmplitude = 1.2f; b.swayFrequency = 0.45f;
                b.parts = System.Array.Empty<BossConfig.Part>();
                b.partsArmourCore = false;
                b.bulletPrefab = c.Bullet; b.bulletDamage = 1; b.bulletPrewarm = 500; b.phaseChangePause = 1.4f;
                // Times level 30's fire rate (3.1): a little faster than Blaki (2.95 x 0.95).
                // Pauses between attacks are divided by this: 1.2 -> 1.7 makes them 30 % shorter (owner).
                b.attackRate = 1.7f;
                b.blasts = 26; b.blastArea = new Vector2(3.7f, 3.7f); b.finalBlastScale = 6.5f;
                b.phases = new[]
                {
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, moveScale = 1f, attacks = new[]
                        {
                            Fan(3, 24f, 4.8f, 3, 0.4f, 0f, BandLights),
                            Grab(1, 0.8f, 0f),
                            Ring(16, 11f, 3.8f, 2, 0.5f, 0f),
                            Pierce(1, 0.75f, 0f),
                            Fan(5, 50f, 4.8f, 2, 0.45f, 0f, AllBandLights),
                            Grab(1, 0.8f, 0f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.66f, moveScale = 1.15f, shout = "ROCKET HEADS!\nSHOOT THEM DOWN!", attacks = new[]
                        {
                            Heads(0.8f),
                            Fan(3, 24f, 4.8f, 3, 0.4f, 0.4f, BandLights),
                            Clap(0.9f, 0.25f),
                            Grab(2, 0.8f, 0.25f),
                            Ring(18, 12f, 3.9f, 2, 0.5f, 0.6f),
                            Pierce(2, 0.7f, 0.25f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.3f, moveScale = 1.3f, shout = "AL-SAHN GODA GODA\nIS ENRAGED!", attacks = new[]
                        {
                            Heads(0.7f),
                            Grab(2, 0.75f, 0f, true),
                            Ring(4, 19f, 4f, 10, 0.24f, 0.6f),
                            Clap(0.8f, 0.2f),
                            Pierce(2, 0.65f, 0.2f),
                            Fan(5, 50f, 5f, 3, 0.4f, 0.6f, AllBandLights)
                        }
                    }
                };
            });
        }

        static BossLook GodaLook(Cast c) => new()
        {
            Sprite = SectorTwo.Picture("boss_goda_body"),
            Scale = GodaArt,
            OutlineWidth = GodaOutline,
            Core = GodaBody,
            CoreRadius = GodaBodyRadius,
            GlowAt = GodaDome,
            GlowSize = 1.8f * GodaGrowth,
            Warnings = new[] { AllBandLights[0], AllBandLights[1], AllBandLights[2], AllBandLights[3], GodaDome },
            WarningSize = 1.2f * GodaGrowth,
            ExplosionScale = 6f,
            CoreColor = GodaRed,
            Extra = GodaKit(c)
        };

        static Enemy GodaPrefab(Cast c) => BossPrefab("BossGoda", GodaLook(c), GodaBodyConfig(), GodaAttacks(c));

        // ------------------------------------------------------------------------------------------ level 30

        static LevelDefinition.Difficulty Level30Difficulty => Hard(4.3f, 1.78f, 3.1f);
        static (float offence, float defence) Level30Strength => Built(5.1f, 2.55f);

        /// <summary>Level 30: his whole fleet, many of them rising from the moon, then Al-Sahn Goda Goda himself.</summary>
        static Wave[] Level30Waves(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Spiral(w, 3, c.Bolt, 6, -0.55f, power, true);
            Spiral(w, 8, c.Bolt, 6, 0.55f, power, true);
            Spiral(w, 13, c.Bolt, 7, -0.2f, power);
            w.Add(18, c.Grabber, 1, 0f, 0.3f, 0f, power);
            Spiral(w, 22, c.Bolt, 7, 0.3f, power, true);
            w.Add(26, c.Sawblade, 2, 0.9f, -0.7f, 1.4f);
            w.Add(30, c.Driller, 1, 0f, -0.3f, 0f, power);
            Spiral(w, 34, c.Bolt, 8, -0.6f, wingmen, true);
            w.Add(38, c.Mender, 1, 0f, 0.4f);
            w.Add(39, c.Rocketeer, 1, 0f, -0.4f, 0f, null, true);
            w.Add(43, c.Lander, 1, 0f, 0f, 0f, power);
            Enemy[] heavy = { c.Flail, c.Jammer, c.Pounder, c.Lander, c.Rocketeer, c.Mender };
            float[] side = { -0.5f, 0.5f };
            // Ends by 145 s: a quiet moment before he comes.
            for (int i = 0; i < 6; i++)
            {
                float t = 48f + i * 16f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 10);
                Spiral(w, t, c.Bolt, size, x, i % 2 == 0 ? power : null, i % 2 == 0);
                w.Add(t + 3f, heavy[i], 1, 0f, -x * 0.7f);
                w.Add(t + 5f, c.Sawblade, 2, 0.9f, x, -x * 0.5f);
                w.Add(t + 8f, i % 2 == 0 ? c.Grabber : c.Driller, i >= 3 ? 2 : 1, 1.5f, x * 0.8f, -x * 1.6f, null,
                    i % 3 == 0);
                Spiral(w, t + 10f, c.Bolt, size, -x, i == 3 ? wingmen : i % 2 == 1 ? power : null, i % 2 == 1);
                Spiral(w, t + 13f, c.Bolt, size - 3, -x * 0.4f, i % 3 == 1 ? power : null);
            }
            w.Add(GodaTime, boss, 1, 0f, 0f);
            return w.ToArray();
        }

        static LevelDefinition Level30(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            // No parts to break: each new phase drops a power item, a way back for a weak ship.
            BossConfig goda = boss.GetComponent<BossBrain>().Config;
            goda.phaseReward = power;
            EditorUtility.SetDirty(goda);
            return Level("Level30", "LEVEL 30", "Al-Sahn Goda Goda", Level30Difficulty, 4f,
                Level30Waves(c, boss, power, wingmen), Pay(4.6f, 11500), Level30Strength);
        }

        /// <summary>Developer level (owner request): level 30 from just before Goda Goda, powered up. Pays nothing.</summary>
        static LevelDefinition BossTest6(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            LevelDefinition bossTest = Level("LevelBossTest6", "BOSS TEST 6", "Developer level - Al-Sahn Goda Goda",
                Level30Difficulty, 4f, Level30Waves(c, boss, power, wingmen), Pay(0f, 0), Level30Strength);
            bossTest.startTime = GodaTime - 4f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;
            EditorUtility.SetDirty(bossTest);
            return bossTest;
        }

        /// <summary>His own sky: the throne world filling the top of the screen, the Dark Moon right below.</summary>
        static void Level30Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(2.4f, 7.2f), 1.4f, new Vector2(-2.2f, -9.8f), 1.48f, 15,
                Sky("#0A0820", "#0B0822", "#070512"), new[]
                {
                    s.Far(s.GiantB, -4.8f, -60f, 0.12f, 2f),
                    s.Far(s.Ice[0], 5.1f, 20f, 0.2f, 1.2f),
                    s.Far(s.Ice[3], -5.2f, 70f, 0.18f, 1f),
                    s.Far(s.GiantA, 4.7f, 110f, 0.12f, 1.8f),
                    s.Far(s.Ice[1], -5f, 170f, 0.2f, 1.1f),
                    s.Far(s.Ice[2], 5.2f, 220f, 0.18f, 0.9f),
                    s.Near(s.FortA, -4.4f, -12f, 0.9f, 1.9f),
                    s.Near(s.Warship, 3.1f, 6f, 0.6f, 2.3f),
                    s.Near(s.Radar, -5f, 26f, 0.85f, 1.4f),
                    s.Near(s.RailB, 4.2f, 42f, 0.8f, 1.8f),
                    s.Near(s.FortB, -4.4f, 60f, 0.9f, 1.9f),
                    s.Near(s.Warship, -3f, 78f, 0.6f, 2.1f),
                    s.Near(s.Radar, 4.9f, 98f, 0.85f, 1.3f),
                    s.Near(s.FortA, 4.4f, 114f, 0.9f, 1.8f),
                    s.Near(s.RailA, -4.2f, 132f, 0.8f, 1.7f)
                });
    }
}
