using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Queen Mireth, the Ghost Widow, the boss of Sector 4, and level 20 that leads to her. Unlike the bosses before her
    /// she does not stay on the top line: she drops on her thread into the ship's space, hides among ghost copies of
    /// herself, and webs the ship in.
    /// </summary>
    public static partial class SectorFour
    {
        // Final art (owner's pick: concept C3 of tools/staging/mireth/concepts.png, redrawn at 512 px). Points are
        // measured on it, in pixels from the top left; drawn MirethScale times its size, about as big as the concept.
        const string MirethPicture = "boss_mireth";
        const float MirethScale = 0.8f, MirethPictureCentre = 256f;
        static Vector2 OnMireth(float px, float py) =>
            new Vector2(px - MirethPictureCentre, MirethPictureCentre - py) * (MirethScale / ProceduralArt.PixelsPerUnit);
        static float MirethPixels(float pixels) => pixels * MirethScale / ProceduralArt.PixelsPerUnit;

        /// <summary>The green hourglass in the glass dome of her abdomen: the weak point.</summary>
        static Vector2 MirethCore => OnMireth(256f, 115f);
        static Vector2 MirethMouth => OnMireth(256f, 378f);
        static Vector2[] MirethFangs => new[] { OnMireth(226f, 418f), OnMireth(286f, 418f) };
        /// <summary>Where her thread is tied on, at the back of the abdomen.</summary>
        static Vector2 MirethSpinneret => OnMireth(256f, 40f);
        /// <summary>The joints of her front legs: spiderlings come from there.</summary>
        static Vector2[] MirethKnees => new[] { OnMireth(108f, 290f), OnMireth(404f, 290f) };
        static Vector2 MirethMiddle => OnMireth(256f, 240f);
        static float MirethCoreRadius => MirethPixels(37f);

        static readonly Color GhostGreen = Hex("#7DFFB0");
        /// <summary>The marked column she drops down: about as wide as her body.</summary>
        const float LaneWidth = 3.2f, LaneLength = 30f;
        /// <summary>Threads are tied above the top of the screen.</summary>
        const float ThreadTop = 16f;
        const float MistSize = 8f;
        const string MirethCoreGlow = "glow_core_BossMireth";

        static BossLook MirethLook(Cast c) => new()
        {
            Sprite = SectorTwo.Picture(MirethPicture),
            Scale = MirethScale,
            Core = MirethCore,
            CoreRadius = MirethCoreRadius,
            Warnings = new[] { MirethMouth, MirethFangs[0], MirethFangs[1] },
            WarningSize = 1.3f,
            ExplosionScale = 4.5f,
            CoreColor = GhostGreen,
            Extra = go => MirethKit(go, c)
        };

        /// <summary>
        /// What makes her different: her thread, the column she drops down, the ghost copies she hides among, the mist
        /// she moves in and the webs she spins.
        /// </summary>
        static void MirethKit(GameObject go, Cast c)
        {
            GameObject warning = go.transform.Find("AttackWarning").gameObject;
            GameObject coreMarker = go.transform.Find("CoreGlow").gameObject;
            Sprite picture = SectorTwo.Picture(MirethPicture);
            Sprite mist = ProceduralArt.Glow("glow_mist", 32, Hex("#BFFFE0"));
            Sprite alarm = ProceduralArt.Glow("glow_boss", 32, Hex("#FF7A1E"));
            Sprite coreArt = ProceduralArt.Glow(MirethCoreGlow, 32, GhostGreen);

            Thread(go);
            var mists = new GameObject[3];
            mists[0] = Mist(go, mist);

            // Two ghost copies: the same picture, see-through and pale, without a shadow or a hitbox; the same glows and
            // warnings.
            var copies = new Transform[2];
            var pictures = new SpriteRenderer[2];
            var warnings = new GameObject[2];
            var cores = new GameObject[2];
            Vector2[] warningSpots = { MirethMouth, MirethFangs[0], MirethFangs[1] };
            for (int i = 0; i < copies.Length; i++)
            {
                GameObject copy = Child(go, $"Copy{i + 1}");
                GameObject giant = Child(copy, "Giant");
                giant.transform.localScale = new Vector3(MirethScale, MirethScale, 1f);
                SpriteRenderer body = AddSprite(Child(giant, "Visual"), picture, EnemyOrder);
                Outline(body, EnemyOrder - 1, EnemyOutline);
                Set(copy.AddComponent<Hover>(), ("visual", body.transform));

                GameObject core = Child(copy, "CoreGlow", MirethCore);
                core.transform.localScale = Vector3.one * (MirethCoreRadius * 3f);
                SpriteRenderer glow = AddSprite(core, coreArt, EnemyOrder + 1);
                glow.color = new Color(1f, 1f, 1f, 0.55f);
                Set(core.AddComponent<Flicker>(), ("targets", new[] { glow }));

                GameObject alarms = Child(copy, "AttackWarning");
                foreach (Vector2 at in warningSpots)
                {
                    GameObject w = Child(alarms, "Glow", at);
                    w.transform.localScale = Vector3.one * 1.3f;
                    AddSprite(w, alarm, EnemyOrder + 3);
                }
                alarms.SetActive(false);

                Thread(copy);
                mists[i + 1] = Mist(copy, mist);
                copy.SetActive(false);
                copies[i] = copy.transform;
                pictures[i] = body;
                warnings[i] = alarms;
                cores[i] = core;
            }
            DecoyConfig decoys = Data<DecoyConfig>("MirethDecoys", d =>
            {
                d.spots = new[] { -4.2f, 0f, 4.2f }; d.mistLinger = 0.5f; d.copyTint = new Color(0.72f, 1f, 0.84f);
                d.copyAlpha = 0.55f; d.flicker = 0.35f; d.flickerSpeed = 6f;
            });
            Set(go.AddComponent<BossDecoys>(), ("config", decoys), ("copies", copies), ("copyPictures", pictures),
                ("copyWarnings", warnings), ("copyCores", cores), ("warning", warning), ("coreMarker", coreMarker),
                ("mists", mists));

            // The column she is about to drop down, from her middle to the bottom of the screen.
            Sprite lane = ProceduralArt.WarningColumn("warning_mireth", LaneWidth, LaneLength);
            ColumnWarning column = SectorTwo.Column(go, lane, LaneWidth / 2f, 0f, null, LaneLength);
            DescentConfig descent = Data<DescentConfig>("MirethDescent", d =>
            {
                d.crossSpeed = 9f; d.maxCrossTime = 1.2f; d.maxX = 4.5f; d.dropSpeed = 13f; d.climbSpeed = 8f;
            });
            Set(go.AddComponent<BossDescent>(), ("config", descent), ("lane", column));

            WebConfig web = Data<WebConfig>("MirethWeb", w =>
            {
                w.lingerTime = 4f; w.fadeTime = 0.8f; w.halfWidth = 0.3f; w.slowFactor = 0.55f; w.slowTime = 0.8f;
            });
            web.strandPrefab = c.Weaver.GetComponent<WebSpinner>().Config.strandPrefab;
            EditorUtility.SetDirty(web);
            BossWebConfig webs = Data<BossWebConfig>("MirethWebs", w => { w.length = 26f; w.prewarm = 30; });
            webs.web = web;
            EditorUtility.SetDirty(webs);
            Set(go.AddComponent<BossWebs>(), ("config", webs));
        }

        /// <summary>Her silk thread, from her back up past the top of the screen.</summary>
        static void Thread(GameObject parent)
        {
            GameObject anchor = Child(parent, "Thread", MirethSpinneret);
            GameObject line = Child(anchor, "Line");
            line.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            SpriteRenderer picture = AddSprite(line, ProceduralArt.WebStrand(), EnemyOrder - 4);
            picture.drawMode = SpriteDrawMode.Tiled;
            picture.tileMode = SpriteTileMode.Continuous;
            picture.size = new Vector2(1f, picture.sprite.bounds.size.y * 1.6f);
            Set(anchor.AddComponent<HangingThread>(), ("thread", picture), ("top", ThreadTop));
        }

        /// <summary>A cloud of ghost mist over her body, shown while she moves between hanging spots.</summary>
        static GameObject Mist(GameObject parent, Sprite art)
        {
            GameObject mist = Child(parent, "Mist", MirethMiddle);
            mist.transform.localScale = Vector3.one * MistSize;
            SpriteRenderer cloud = AddSprite(mist, art, EnemyOrder + 6);
            cloud.color = new Color(1f, 1f, 1f, 0.85f);
            Set(mist.AddComponent<Flicker>(), ("targets", new[] { cloud }), ("amount", 0.2f), ("speed", 4f));
            mist.SetActive(false);
            return mist;
        }

        static EnemyConfig MirethBody() => Data<EnemyConfig>("BossMireth", c =>
        {
            c.hitPoints = 420; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0f; c.gold = 4000;
            c.bulletPrefab = null;
        });

        /// <summary>
        /// Three phases, each adding a trick. The Queen: she webs the ship in, fires fans, and drops down on it once a
        /// cycle (leave the marked column, then hit her while she hangs low). The Mist (two thirds of her health): she
        /// hides among two ghost copies that fire with her; only the real one has a shadow. The Ghost Widow (one third):
        /// enraged, all of it faster, with spirals from all three and deeper drops.
        /// </summary>
        static BossConfig MirethAttacks(Cast c)
        {
            var core = new[] { MirethCore };
            var mouth = new[] { MirethMouth };

            BossConfig.Attack Fan(Vector2[] from, int count, float angle, float speed, int volleys, float gap,
                float pause, bool echo = false) => new()
            {
                kind = BossAttackKind.AimedFan, count = count, angle = angle, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = from, telegraph = 0.55f, pauseAfter = pause, echo = echo
            };
            BossConfig.Attack Ring(int count, float twist, float speed, int volleys, float gap, float pause,
                bool echo = false) => new()
            {
                kind = BossAttackKind.Ring, count = count, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = core, telegraph = 0.55f, pauseAfter = pause, echo = echo
            };
            BossConfig.Attack Web(int count, float spread, float pause, bool echo = false) => new()
            {
                kind = BossAttackKind.Web, count = count, angle = spread, volleys = 1, muzzles = mouth, telegraph = 0.7f,
                pauseAfter = pause, echo = echo
            };
            // Drops to the height, then rings from her core while she hangs there.
            BossConfig.Attack Drop(float height, int count, float speed, int volleys, float gap, float twist,
                float warn, float pause) => new()
            {
                kind = BossAttackKind.Descend, height = height, count = count, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, angle = twist, muzzles = core, telegraph = warn, pauseAfter = pause
            };
            BossConfig.Attack Shuffle(float hidden, float pause) => new()
            {
                kind = BossAttackKind.Shuffle, count = 1, volleys = 1, telegraph = hidden, pauseAfter = pause
            };
            BossConfig.Attack Summon(Enemy what, Vector2[] from, float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = 1, muzzles = from, telegraph = 0.5f, pauseAfter = pause,
                summon = what
            };

            return Data<BossConfig>("BossMirethAttacks", b =>
            {
                b.pilotName = "QUEEN MIRETH";
                b.machineName = "GHOST WIDOW";
                b.entryHeight = 20f; b.hoverHeight = 8.4f; b.entrySpeed = 2.5f;
                b.swayAmplitude = 1f; b.swayFrequency = 0.55f;
                b.bulletPrefab = c.Bullet; b.bulletDamage = 1; b.bulletPrewarm = 500; b.phaseChangePause = 1.4f;
                b.attackRate = 1.15f;
                b.blasts = 22; b.blastArea = new Vector2(3.4f, 3.4f); b.finalBlastScale = 5f;
                b.phases = new[]
                {
                    // The Queen: she webs the ship in and comes down on it.
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, moveScale = 1f, attacks = new[]
                        {
                            Web(4, 64f, 0.5f),
                            Fan(mouth, 7, 60f, 4.4f, 3, 0.45f, 0.8f),
                            Drop(0.5f, 14, 3.6f, 3, 0.7f, 13f, 1.1f, 0.9f),
                            Summon(c.Widowling, MirethKnees, 1.0f),
                            Ring(16, 11f, 3.8f, 2, 0.6f, 0.9f),
                            Fan(MirethFangs, 3, 24f, 5f, 4, 0.35f, 0.9f)
                        }
                    },
                    // The Mist: she hides among her copies; all three fire.
                    new BossConfig.Phase
                    {
                        fromHealth = 0.66f, moveScale = 1.2f,
                        shout = "SHE HIDES AMONG HER GHOSTS!\nSHOOT THE SOLID ONE!",
                        attacks = new[]
                        {
                            Shuffle(0.9f, 0.3f),
                            Fan(mouth, 5, 44f, 4.2f, 2, 0.55f, 0.7f, echo: true),
                            Web(2, 36f, 0.6f, echo: true),
                            Ring(10, 15f, 3.6f, 2, 0.6f, 0.9f, echo: true),
                            Summon(c.Wraith, mouth, 0.8f),
                            Shuffle(0.9f, 0.3f),
                            Fan(mouth, 5, 44f, 4.2f, 2, 0.55f, 0.6f, echo: true),
                            Drop(0.5f, 16, 3.8f, 3, 0.65f, 12f, 1.0f, 0.9f)
                        }
                    },
                    // The Ghost Widow, enraged: spirals from all three, deeper drops, more spiderlings.
                    new BossConfig.Phase
                    {
                        fromHealth = 0.33f, moveScale = 1.45f,
                        shout = "THE GHOST WIDOW\nIS ENRAGED!",
                        attacks = new[]
                        {
                            Shuffle(0.7f, 0.2f),
                            Web(2, 40f, 0.4f, echo: true),
                            Ring(4, 19f, 4f, 10, 0.24f, 0.8f, echo: true),
                            Drop(0f, 18, 4f, 4, 0.55f, 10f, 0.9f, 0.8f),
                            Summon(c.Widowling, MirethKnees, 0.6f),
                            Fan(mouth, 9, 80f, 4.6f, 3, 0.4f, 0.8f),
                            Shuffle(0.7f, 0.2f),
                            Fan(mouth, 5, 40f, 4.4f, 3, 0.45f, 0.8f, echo: true),
                            Summon(c.Wraith, mouth, 0.6f)
                        }
                    }
                };
            });
        }

        static Enemy MirethPrefab(Cast c) => BossPrefab("BossMireth", MirethLook(c), MirethBody(), MirethAttacks(c));

        // ------------------------------------------------------------------------------------------ level 20

        static LevelDefinition.Difficulty Level20Difficulty => Hard(3.4f, 1.6f, 2.3f);
        static (float offence, float defence) Level20Strength => Built(3.7f, 2.05f);
        /// <summary>Mireth arrives at this time, after two and a half minutes of everything the sector has.</summary>
        const float MirethTime = 150f;

        /// <summary>Level 20: every Sector 4 enemy and the bone snakes, thicker than ever, then Queen Mireth.</summary>
        static Wave[] Level20Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            // A first half-minute to power up: two Wisp swarms that drop power, then it thickens.
            w.Add(3, c.Wisp, 9, 0.32f, -0.5f, 0f, power);
            w.Add(9, c.Wisp, 9, 0.32f, 0.5f, 0f, power);
            w.Add(14, c.Hound, 3, 0.8f, -0.6f, 0.6f);
            SectorThree.Snake(w, 18, c.Zig, -0.5f);
            w.Add(22, c.Slinger, 1, 0f, 0.4f, 0f);
            w.Add(26, c.Wisp, 10, 0.3f, -0.5f, 0f, power);
            w.Add(31, c.Banshee, 1, 0f, -0.3f, 0f);
            w.Add(35, c.Widowling, 2, 1.2f, -1.5f, 3f, wingmen);
            SectorThree.Snake(w, 40, c.Low, 0.5f, power);
            w.Add(44, c.Mirage, 1, 0f, 0f, 0f);
            w.Add(48, c.Wisp, 10, 0.3f, 0.5f, 0f, power);
            w.Add(52, c.Hexer, 1, 0f, -0.4f, 0f);
            w.Add(56, c.Derelict, 2, 2f, -2.5f, 5f);
            w.Add(60, c.Hound, 5, 0.5f, -0.8f, 0.4f, power);
            SectorThree.Snake(w, 64, c.Hook, -0.5f);
            w.Add(68, c.Gravecaller, 1, 0f, 0.3f, 0f);
            w.Add(70, c.Wisp, 11, 0.28f, 0f, 0f);
            w.Add(72, c.Banshee, 1, 0f, 0.4f, 0f);
            w.Add(75, c.Harrower, 1, 0f, 1f, 0f);
            w.Add(79, c.Ossuary, 1, 0f, 0f, 0f, power);
            w.Add(82, c.Banshee, 1, 0f, -0.4f, 0f);
            w.Add(84, c.Derelict, 2, 2f, -2.5f, 5f);
            w.Add(86, c.Wisp, 11, 0.28f, 0.5f, 0f);
            w.Add(90, c.Banshee, 2, 3f, -0.8f, 1.6f);
            SectorThree.Snake(w, 92, c.Coil, 0.5f);
            w.Add(96, c.Weaver, 1, 0f, -1f, 0f);
            w.Add(100, c.Wisp, 12, 0.26f, -0.5f, 0f, power);
            w.Add(104, c.Widowling, 3, 1f, -2f, 2f);
            w.Add(108, c.Hexer, 2, 2.5f, 0.6f, -1.2f);
            w.Add(110, c.Banshee, 2, 2.5f, 0.8f, -1.6f);
            SectorThree.Snake(w, 112, c.Drop, -0.5f, wingmen);
            w.Add(116, c.Hound, 6, 0.45f, 0.8f, -0.32f);
            w.Add(118, c.Derelict, 2, 2f, 2.5f, -5f);
            w.Add(120, c.Mirage, 2, 3f, -0.2f, 0.4f);
            w.Add(124, c.Slinger, 1, 0f, -0.5f, 0f);
            w.Add(128, c.Wisp, 12, 0.26f, 0.5f, 0f, power);
            SectorThree.Snake(w, 132, c.Zig, 0.5f, power);
            w.Add(138, c.Wisp, 12, 0.26f, -0.5f, 0f, power);
            w.Add(MirethTime, c.Boss, 1, 0f, 0f, 0f);
            return w.ToArray();
        }

        /// <summary>Level 20, and the developer level that starts just before Mireth.</summary>
        static (LevelDefinition level, LevelDefinition bossTest) Level20(DisplayConfig display, Stars stars, Cast c,
            Pickup power, Pickup wingmen)
        {
            LevelDefinition level = Level("Level20", "LEVEL 20", "The heart of Red Ghost - the Ghost Widow",
                Level20Difficulty, 4f, Level20Waves(c, power, wingmen), Pay(3.6f, 7000), Level20Strength);
            // Developer level (owner request): level 20 from just before Mireth, powered up. Pays nothing.
            LevelDefinition bossTest = Level("LevelBossTest4", "BOSS TEST 4", "Developer level - Mireth",
                Level20Difficulty, 4f, Level20Waves(c, power, wingmen), Pay(0f, 0), Level20Strength);
            bossTest.startTime = MirethTime - 4f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;
            Level20Scenery(level, display, stars);
            Level20Scenery(bossTest, display, stars);

            // Mireth has no parts to break: each new phase drops a power item instead, a way back for a weak ship.
            BossConfig mireth = c.Boss.GetComponent<BossBrain>().Config;
            mireth.phaseReward = power;
            EditorUtility.SetDirty(mireth);
            EditorUtility.SetDirty(level);
            EditorUtility.SetDirty(bossTest);
            return (level, bossTest);
        }

        /// <summary>Into the heart of Red Ghost: the dead planet fills the view, the mist is thickest, wrecks all round.</summary>
        static void Level20Scenery(LevelDefinition level, DisplayConfig display, Stars stars)
        {
            Sprite[] wrecks = Numbered($"{Art}/Backgrounds/derelict_", 4);
            level.layers = new[]
            {
                stars.Far, stars.Near,
                Landmark(Background("ghost_planet"), display, 0f, 2f, 0.3f, 3.6f, GhostPlanetTint, PlanetOrder),
                Landmark(Background("planet_fissure"), display, -5.6f, 90f, 0.42f, 0.9f, FarPlanetTint, PlanetOrder),
                Landmark(wrecks[3], display, 3.2f, 25f, 0.75f, 1.8f, WreckTint, LandmarkOrder),
                Landmark(wrecks[1], display, -3f, 75f, 0.75f, 1.7f, WreckTint, LandmarkOrder),
                Landmark(wrecks[2], display, 2.8f, 125f, 0.75f, 1.6f, WreckTint, LandmarkOrder)
            };
            level.clouds = new[]
            {
                Nebula(4, 0.32f, MistNebula, 0f),
                Nebula(3, 0.22f, BloodNebula, 30f),
                Rocks(wrecks, false, 8, 0f, Forever, 5f)
            };
            level.sky = Sky("#140810", "#0E070C", "#070507");
        }
    }
}
