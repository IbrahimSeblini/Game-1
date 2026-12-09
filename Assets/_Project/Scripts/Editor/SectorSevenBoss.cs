using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Admiral Minos (owner's design, concept R1), the boss of Sector 7, and level 35 that leads to him. A great round
    /// shell, pink with dark spots and a yellow cross, horned on top, a hatch in the middle, a tusked head underneath and
    /// eight green tentacles round it. His tentacles lash out long and sweep the side the ship is on; his spots and tusks
    /// fire fans, his mouth rings and spirals and pulls the ship in; lightning crackles between his horns before his eye
    /// fires its beam; his hatch launches Hornlets. His antennae call thunder down lanes round the ship, his spots drop
    /// spore pods that burst into rings, and his two lowest tentacles whirl round while his mouth pulls. His pictures are cut from R1 (tools/staging/sector7/cut_minos.ps1).
    /// </summary>
    public static partial class SectorSeven
    {
        // His picture is 256 px, drawn MinosScale times its size: his shell is about 7.5 units across. Points are
        // measured on it in pixels from the top left.
        const float MinosScale = 2.1f, MinosCentre = 128f, MinosHover = 6.2f;
        const int MinosOutline = 3;
        /// <summary>He arrives after two and a half minutes of his fleet.</summary>
        const float MinosTime = 152f;

        static Vector2 OnMinos(float px, float py) =>
            new Vector2(px - MinosCentre, MinosCentre - py) * (MinosScale / ProceduralArt.PixelsPerUnit);

        /// <summary>A point on his body picture in its own space (before his scale).</summary>
        static Vector2 OnMinosPicture(float px, float py) => OnMinos(px, py) / MinosScale;

        static Vector2 MinosShell => OnMinos(128f, 128f);
        const float MinosShellRadius = 3.6f;
        static Vector2 MinosDome => OnMinos(128f, 110f);
        static Vector2 MinosEye => OnMinos(128f, 198f);
        static Vector2 MinosMouth => OnMinos(128f, 222f);
        static Vector2[] MinosTusks => new[] { OnMinos(103f, 245f), OnMinos(152f, 245f) };
        /// <summary>The dark spots on his shell: top, side and low on each side.</summary>
        static Vector2[] AllSpots => new[]
        {
            OnMinos(82f, 70f), OnMinos(55f, 113f), OnMinos(71f, 163f), OnMinos(172f, 70f), OnMinos(196f, 113f),
            OnMinos(184f, 163f)
        };
        static Vector2[] LowSpots => new[] { OnMinos(55f, 113f), OnMinos(71f, 163f), OnMinos(196f, 113f), OnMinos(184f, 163f) };

        static readonly Color MinosPink = Hex("#FF3F8E");

        /// <summary>
        /// His eight tentacles, as cut from R1: the picture's box (x, y, width, height) and the base where it meets his
        /// shell, in picture pixels from the top left. Odd ones on his left, even on his right, top to bottom.
        /// </summary>
        static readonly (int x, int y, int w, int h, float baseX, float baseY)[] Tentacles =
        {
            (34, 47, 18, 54, 48f, 94f), (207, 47, 18, 54, 209f, 94f), (16, 81, 24, 47, 39f, 124f),
            (218, 81, 24, 47, 218f, 123f), (11, 123, 30, 41, 40f, 154f), (217, 123, 30, 41, 217f, 154f),
            (30, 178, 25, 64, 52f, 182f), (202, 179, 26, 63, 205f, 182f)
        };

        // ------------------------------------------------------------------------------------------ his parts

        /// <summary>
        /// His tentacles (at rest on his shell, and the long lash each turns into), his tractor from the mouth, and his
        /// eye beam with lightning between his horns.
        /// </summary>
        static void MinosKit(GameObject go)
        {
            MinosTentacleConfig arms = Data<MinosTentacleConfig>("MinosTentacles", c =>
            {
                // Long enough to sweep his whole side down to the bottom of the screen; it ends just past his middle,
                // so the way out is to his other side (or, both sides at once, the gap under him).
                c.swayAngle = 9f; c.swaySpeed = 1.6f; c.reach = 23f; c.width = 0.6f; c.outAngle = 95f; c.inAngle = -3f;
                c.extendTime = 0.15f; c.retractTime = 0.35f; c.flickerPeriod = 0.16f;
                c.warnTint = new Color(1f, 0.35f, 0.35f, 1f);
                // The whirl: his lowest tentacles spin a full circle about this far out, starting level with his side.
                c.whirlReach = 9f; c.whirlTurns = 1f; c.whirlStart = 90f;
            });
            Transform visual = go.transform.Find("Giant/Visual");
            Sprite tile = ProceduralArt.MinosTentacleTile(), tipArt = ProceduralArt.MinosTentacleTip();
            Sprite line = ProceduralArt.WarningColumn("warning_minos_lash", arms.width * 1.4f, arms.reach);
            Sprite ring = ProceduralArt.WhirlRing(arms.whirlReach);
            float tileWidth = tile.rect.width / ProceduralArt.PixelsPerUnit, tileHeight = tile.rect.height / ProceduralArt.PixelsPerUnit;

            int n = Tentacles.Length;
            var roots = new Transform[n];
            var pictures = new SpriteRenderer[n];
            var lashes = new Transform[n];
            var bodies = new SpriteRenderer[n];
            var tips = new Transform[n];
            var warnings = new GameObject[n];
            var whirlMarks = new GameObject[n];
            for (int i = 0; i < n; i++)
            {
                var t = Tentacles[i];
                // At rest: his own picture of it, turning about its base on his shell.
                Vector2 at = OnMinosPicture(t.baseX, t.baseY);
                GameObject root = Child(visual.gameObject, $"Tentacle{i + 1}", at);
                Vector2 middle = OnMinosPicture(t.x + t.w / 2f, t.y + t.h / 2f);
                GameObject picture = Child(root, "Picture", middle - at);
                pictures[i] = AddSprite(picture, SectorTwo.Picture($"minos_tentacle_{i + 1}"), EnemyOrder + 1);
                Outline(pictures[i], EnemyOrder - 3, EnemyOutline, MinosOutline);
                roots[i] = root.transform;

                // The lash: on his body (not his picture, which breathes), turned by code to point where it lashes.
                GameObject lash = Child(go, $"Lash{i + 1}", OnMinos(t.baseX, t.baseY));
                GameObject body = Child(lash, "Body");
                body.layer = EnemyShot;
                body.transform.localScale = new Vector3(MinosScale, MinosScale, 1f);
                bodies[i] = AddSprite(body, tile, EnemyOrder - 2);
                bodies[i].drawMode = SpriteDrawMode.Tiled;
                bodies[i].tileMode = SpriteTileMode.Continuous;
                bodies[i].size = new Vector2(tileWidth, tileHeight);
                var box = body.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(tileWidth, arms.width / MinosScale);
                AddKinematicBody(body);
                Set(body.AddComponent<Hazard>(), ("damage", 1));
                body.SetActive(false);

                GameObject tip = Child(lash, "Tip");
                tip.transform.localScale = new Vector3(MinosScale, MinosScale, 1f);
                AddSprite(tip, tipArt, EnemyOrder - 2);
                tip.SetActive(false);
                tips[i] = tip.transform;

                // The marked line, along the lash (the warning picture hangs down; turned, it runs along +x).
                GameObject mark = Child(lash, "Warning", new Vector2(arms.reach / 2f, 0f));
                mark.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                AddSprite(mark, line, EnemyOrder - 3);
                mark.SetActive(false);
                warnings[i] = mark;
                // The circle it sweeps when it whirls, round its root.
                GameObject circle = Child(lash, "WhirlMark");
                AddSprite(circle, ring, EnemyOrder - 3);
                circle.SetActive(false);
                whirlMarks[i] = circle;
                lashes[i] = lash.transform;
            }
            Set(go.AddComponent<MinosTentacles>(), ("config", arms), ("roots", roots), ("pictures", pictures),
                ("lashes", lashes), ("bodies", bodies), ("tips", tips), ("warnings", warnings),
                ("whirlMarks", whirlMarks));

            // His mouth breathes in: the tractor pulls the ship up towards it.
            TractorConfig pull = Data<TractorConfig>("MinosTractor", c =>
            {
                c.halfWidth = 3.2f; c.length = 24f; c.pullSpeed = 3.45f; c.warnAlpha = 0.35f; c.warnFlicker = 12f;
            });
            Sprite cone = ProceduralArt.TractorCone("tractor_cone_minos", pull.halfWidth, pull.length);
            GameObject conePicture = Child(go, "TractorCone", MinosMouth + new Vector2(0f, -pull.length / 2f));
            SpriteRenderer coneRenderer = AddSprite(conePicture, cone, EnemyOrder - 3);
            coneRenderer.color = new Color(1f, 0.75f, 0.9f, 1f);
            coneRenderer.enabled = false;
            var tractor = go.AddComponent<BossTractor>();
            Set(tractor, ("config", pull), ("cone", coneRenderer));
            var settings = new SerializedObject(tractor);
            settings.FindProperty("emitter").vector2Value = MinosMouth;
            settings.ApplyModifiedPropertiesWithoutUndo();

            // His eye beam, straight down, wider than any before it; lightning between his horns as it charges.
            const float beamPicture = 1.6f, beamHit = 1.1f;
            float below = -MinosEye.y;
            Sprite beamLine = ProceduralArt.WarningColumn("warning_minos_beam", beamHit, SectorTwo.ColumnLength,
                SectorTwo.BeamTaper);
            Sprite[] frames = ProceduralArt.Beam("beam_minos", beamPicture, SectorTwo.ColumnLength, 6, SectorTwo.BeamTaper,
                0f, new[] { "#FFF0FA", "#FF3F8E", "#5A0A3A" });
            GameObject beam = SectorTwo.BeamObject(go, frames, beamHit, below);
            SectorTwo.Column(go, beamLine, beamHit / 2f, below, beam);

            // Between his horn tips (102, 8) and (157, 8).
            Sprite[] bolts = ProceduralArt.MinosLightning(60, 20, 4, 35);
            GameObject lightning = Child(visual.gameObject, "Lightning", OnMinosPicture(129.5f, 12f));
            AddSprite(lightning, bolts[0], EnemyOrder + 2);
            Set(lightning.AddComponent<FrameLoop>(), ("frames", bolts));
            lightning.SetActive(false);
            GameObject eye = Child(go, "EyeGlow", MinosEye);
            eye.transform.localScale = Vector3.one * 1.6f;
            SpriteRenderer eyeLight = AddSprite(eye, ProceduralArt.Glow("glow_minos_eye", 32, MinosPink), EnemyOrder + 3);
            Set(eye.AddComponent<Flicker>(), ("targets", new[] { eyeLight }));
            eye.SetActive(false);
            Set(go.AddComponent<MinosHorns>(), ("lightning", lightning), ("eyeGlow", eye));

            MinosThunderKit(go, visual);
        }

        /// <summary>
        /// His thunder: his antennae glow while lanes are marked round the ship, then pink lightning strikes down them.
        /// Five lanes at most; each is placed on screen by code when marked.
        /// </summary>
        static void MinosThunderKit(GameObject go, Transform visual)
        {
            MinosThunderConfig thunder = Data<MinosThunderConfig>("MinosThunder", c =>
            {
                c.laneHalfWidth = 0.45f; c.laneSpacing = 2.8f; c.fieldHalfWidth = 7.5f; c.edgeMargin = 0.8f;
                c.strikeTime = 0.35f; c.halfHeight = 14f;
            });
            const int lanes = 5;
            float length = thunder.halfHeight * 2f;
            Sprite line = ProceduralArt.WarningColumn("warning_minos_thunder", thunder.laneHalfWidth * 2f, length);
            Sprite[] bolt = ProceduralArt.MinosBolt(56, Mathf.RoundToInt(length * ProceduralArt.PixelsPerUnit), 4, 77);
            var roots = new Transform[lanes];
            var warnings = new GameObject[lanes];
            var bolts = new GameObject[lanes];
            for (int i = 0; i < lanes; i++)
            {
                GameObject lane = Child(go, $"Thunder{i + 1}");
                GameObject mark = Child(lane, "Warning");
                AddSprite(mark, line, EnemyOrder - 3);
                mark.SetActive(false);

                GameObject strike = Child(lane, "Bolt");
                strike.layer = EnemyShot;
                AddSprite(strike, bolt[0], EnemyOrder - 2);
                Set(strike.AddComponent<FrameLoop>(), ("frames", bolt));
                var box = strike.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(thunder.laneHalfWidth * 2f, length);
                AddKinematicBody(strike);
                Set(strike.AddComponent<Hazard>(), ("damage", 1));
                strike.SetActive(false);
                roots[i] = lane.transform;
                warnings[i] = mark;
                bolts[i] = strike;
            }

            // A glow on each antenna, on his picture so it breathes with him.
            Sprite glow = ProceduralArt.Glow("glow_minos_antenna", 32, MinosPink);
            GameObject antennae = Child(visual.gameObject, "AntennaGlow");
            var lights = new SpriteRenderer[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject tip = Child(antennae, $"Glow{i + 1}", OnMinosPicture(i == 0 ? 113f : 142f, 82f));
                tip.transform.localScale = Vector3.one * 0.7f;
                lights[i] = AddSprite(tip, glow, EnemyOrder + 2);
            }
            Set(antennae.AddComponent<Flicker>(), ("targets", lights));
            antennae.SetActive(false);

            Set(go.AddComponent<MinosThunder>(), ("config", thunder), ("lanes", roots), ("warnings", warnings),
                ("bolts", bolts), ("antennaGlow", antennae));
        }

        /// <summary>
        /// His spore pod: a piece of his shell that drifts down, swells and bursts into a ring of shots after its fuse,
        /// or at once if the ship comes close. A few shots break it first.
        /// </summary>
        static Enemy MinosSporePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyMinosSpore", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 1.8f; c.contactDamage = 1; c.specialCharge = 0.02f; c.gold = 6;
                c.bulletPrefab = null;
            });
            SporeBurstConfig burst = Data<SporeBurstConfig>("MinosSporeBurst", c =>
            {
                c.fuse = 3.2f; c.wakeRadius = 2.4f; c.swellTime = 0.5f; c.swell = 0.35f; c.ringBullets = 8;
                c.bulletSpeed = 4f; c.bulletDamage = 1;
            });
            burst.bullet = shot;
            EditorUtility.SetDirty(burst);
            Sprite pod = ProceduralArt.MinosSpore($"{Art}/Sprites/boss_minos_body.png", 82, 70, 14);
            // Drawn at his size: a piece of his shell.
            return SectorTwo.Prefab("EnemyMinosSpore", pod, config, 0.6f, 0.8f, (go, body, _) =>
            {
                body.transform.localScale = new Vector3(MinosScale, MinosScale, 1f);
                GameObject glow = Child(go, "Glow");
                glow.transform.localScale = Vector3.one * 1.3f;
                SpriteRenderer light = AddSprite(glow, ProceduralArt.Glow("glow_minos_spore", 32, MinosPink), EnemyOrder + 2);
                Set(glow.AddComponent<Flicker>(), ("targets", new[] { light }));
                glow.SetActive(false);
                go.AddComponent<EnemyMovement>();
                Set(go.AddComponent<SporeBurst>(), ("config", burst), ("body", body.transform), ("glow", glow));
            });
        }

        static EnemyConfig MinosBody() => Data<EnemyConfig>("BossMinos", c =>
        {
            c.hitPoints = 2400; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0f; c.gold = 5500;
            c.bulletPrefab = null;
        });

        /// <summary>
        /// Three phases. The Admiral: spot and tusk fans, mouth rings, spore pods, one tentacle then two on the ship's
        /// side. The hatch (two thirds): Hornlets from his hatch, his mouth pulls the ship in while it spirals, both sides
        /// lash at once, thunder down three lanes, the eye beam, the whirlpool (his mouth pulls while his lowest
        /// tentacles spin round). Enraged (under a third): faster, two tentacles a side, thunder that chases the ship
        /// three times, spores from all four low spots.
        /// </summary>
        static BossConfig MinosAttacks(Cast c)
        {
            var mouth = new[] { MinosMouth };
            var dome = new[] { MinosDome };

            BossConfig.Attack Fan(int count, float angle, float speed, int volleys, float gap, float pause,
                Vector2[] from) => new()
            {
                kind = BossAttackKind.AimedFan, count = count, angle = angle, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = from, telegraph = 0.5f, pauseAfter = pause
            };
            BossConfig.Attack Ring(int count, float twist, float speed, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Ring, count = count, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = mouth, telegraph = 0.5f, pauseAfter = pause
            };
            // Count: tentacles a side, one after another (gap); both: his two sides at once.
            BossConfig.Attack Lash(int count, bool both, float warn, float sweep, float pause) => new()
            {
                kind = BossAttackKind.Lash, count = count, volleys = both ? 2 : 1, volleyGap = 0.55f, telegraph = warn,
                duration = sweep, pauseAfter = pause
            };
            BossConfig.Attack Hatch(int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = volleys, volleyGap = gap, muzzles = dome,
                telegraph = 0.5f, pauseAfter = pause, summon = c.Hornlet
            };
            BossConfig.Attack Beam(float warn, float fire, float pause) => new()
            {
                kind = BossAttackKind.Beam, count = 1, volleys = 1, telegraph = warn, duration = fire, pauseAfter = pause
            };
            // Runs alongside the attacks after it.
            BossConfig.Attack Tractor(float warn, float pullTime) => new()
            {
                kind = BossAttackKind.Tractor, count = 1, volleys = 1, telegraph = warn, duration = pullTime, overlap = true
            };
            // Lanes round the ship struck by lightning; each wave is aimed anew, so several chase it.
            BossConfig.Attack Thunder(int lanes, int waves, float warn, float gap, float pause) => new()
            {
                kind = BossAttackKind.Thunder, count = lanes, volleys = waves, telegraph = warn, volleyGap = gap,
                pauseAfter = pause
            };
            // His lowest tentacles spin a full circle each.
            BossConfig.Attack Whirl(float warn, float spin, float pause) => new()
            {
                kind = BossAttackKind.Whirl, count = 1, volleys = 1, telegraph = warn, duration = spin, pauseAfter = pause
            };
            // Spore pods from his spots, one from each spot a volley.
            Enemy spore = MinosSporePrefab(c.Bullet);
            BossConfig.Attack Spores(Vector2[] from, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = volleys, volleyGap = gap, muzzles = from,
                telegraph = 0.5f, pauseAfter = pause, summon = spore
            };
            var lowest = new[] { OnMinos(71f, 163f), OnMinos(184f, 163f) };

            return Data<BossConfig>("BossMinosAttacks", b =>
            {
                b.pilotName = "ADMIRAL MINOS";
                b.machineName = "";
                b.entryHeight = 20f; b.hoverHeight = MinosHover; b.entrySpeed = 2.5f;
                b.swayAmplitude = 1f; b.swayFrequency = 0.45f;
                b.parts = System.Array.Empty<BossConfig.Part>();
                b.partsArmourCore = false;
                b.bulletPrefab = c.Bullet; b.bulletDamage = 1; b.bulletPrewarm = 500; b.phaseChangePause = 1.4f;
                // Times level 35's fire rate (3.18); pauses between attacks are divided by it.
                b.attackRate = 1.4f;
                b.blasts = 28; b.blastArea = new Vector2(3.6f, 3.6f); b.finalBlastScale = 6.5f;
                b.phases = new[]
                {
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, moveScale = 1f, attacks = new[]
                        {
                            Fan(3, 20f, 4.8f, 3, 0.4f, 0.3f, LowSpots),
                            Lash(1, false, 1.25f, 1.2f, 0.4f),
                            Spores(lowest, 2, 0.9f, 0.4f),
                            Ring(16, 11f, 3.8f, 2, 0.5f, 0.3f),
                            Fan(3, 18f, 5.2f, 2, 0.4f, 0.3f, MinosTusks),
                            Lash(2, false, 1.25f, 1.2f, 0.6f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.66f, moveScale = 1.15f, shout = "THE HATCH OPENS!\nHE CALLS HIS FLEET!",
                        attacks = new[]
                        {
                            // The hatch after his mouth's pull, so its Hornlets never fall on a ship being dragged.
                            Tractor(0.9f, 2.2f),
                            Ring(4, 19f, 4f, 8, 0.24f, 0.6f),
                            Lash(1, true, 1.25f, 1.2f, 0.5f),
                            Hatch(4, 0.4f, 0.3f),
                            Thunder(3, 1, 1.1f, 0f, 0.4f),
                            Beam(1.1f, 1.4f, 0.5f),
                            // The whirlpool: his mouth pulls while his lowest tentacles spin round.
                            Tractor(0.9f, 3.6f),
                            Whirl(1.2f, 3f, 0.6f),
                            Fan(3, 30f, 4.8f, 2, 0.45f, 0.5f, AllSpots)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.3f, moveScale = 1.3f, shout = "ADMIRAL MINOS\nIS ENRAGED!", attacks = new[]
                        {
                            Lash(2, true, 1.25f, 1.1f, 0.5f),
                            Tractor(0.8f, 3.6f),
                            Whirl(1.1f, 3f, 0.5f),
                            Thunder(3, 3, 0.8f, 0.2f, 0.4f),
                            Ring(4, 19f, 4.2f, 10, 0.22f, 0.6f),
                            Beam(1f, 1.4f, 0.4f),
                            Spores(LowSpots, 1, 0f, 0.4f),
                            Hatch(3, 0.4f, 0.3f),
                            Fan(5, 40f, 5f, 2, 0.4f, 0.4f, MinosTusks),
                            Fan(3, 30f, 4.8f, 2, 0.45f, 0.5f, AllSpots)
                        }
                    }
                };
            });
        }

        static BossLook MinosLook() => new()
        {
            Sprite = SectorTwo.Picture("boss_minos_body"),
            Scale = MinosScale,
            OutlineWidth = MinosOutline,
            Core = MinosShell,
            CoreRadius = MinosShellRadius,
            GlowAt = MinosDome,
            GlowSize = 2.6f,
            Warnings = new[]
            {
                AllSpots[0], AllSpots[1], AllSpots[2], AllSpots[3], AllSpots[4], AllSpots[5], MinosMouth, MinosTusks[0],
                MinosTusks[1]
            },
            WarningSize = 1.3f,
            ExplosionScale = 6f,
            CoreColor = MinosPink,
            Extra = MinosKit
        };

        static Enemy MinosPrefab(Cast c) => BossPrefab("BossMinos", MinosLook(), MinosBody(), MinosAttacks(c));

        // ------------------------------------------------------------------------------------------ level 35

        static LevelDefinition.Difficulty Level35Difficulty => Hard(4.8f, 1.83f, 3.18f);
        static (float offence, float defence) Level35Strength => Built(5.9f, 2.8f);

        /// <summary>Level 35: his whole fleet and every dock machine, then Admiral Minos himself.</summary>
        static Wave[] Level35Waves(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Column(w, 3, c.Hornlet, 7, -0.5f, power);
            Column(w, 7, c.Hornlet, 7, 0.5f, power);
            w.Add(12, c.Lasher, 1, 0f, 0f, 0f, power);
            Column(w, 17, c.Hornlet, 8, -0.3f, power);
            w.Add(21, c.Watcher, 1, 0f, 0.4f);
            w.Add(24, c.Bellower, 1, 0f, -0.4f, 0f, power);
            Column(w, 28, c.Hornlet, 8, 0.4f, wingmen);
            w.Add(32, c.Wall, 1, 0f, -0.3f);
            float[] side = { -0.5f, 0.5f };
            float[] gaps = { 0.5f, -0.4f, 0.2f };
            // Ends by 145 s: a quiet moment before he comes.
            for (int i = 0; i < 6; i++)
            {
                float t = 38f + i * 17.5f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 10);
                Column(w, t, c.Hornlet, size, x, i % 2 == 0 ? power : null);
                switch (i % 3)
                {
                    case 0: w.Add(t + 2f, c.Reaper, 1, 0f, -x * 0.6f); break;
                    case 1: w.Add(t + 2f, c.Lodestone, 1, 0f, -x * 0.6f); break;
                    default: w.Add(t + 2f, c.Crane, 1, 0f, x < 0f ? 1f : -1f); break;
                }
                // A second gunship once the ship is powered up: his last fleet fires more than any before it.
                if (i >= 3 && i % 2 == 1) w.Add(t + 4f, c.Bellower, 1, 0f, x * 0.3f);
                Column(w, t + 5f, c.Hornlet, size, -x, i == 2 ? wingmen : i % 2 == 1 ? power : null);
                w.Add(t + 7f, i % 2 == 0 ? c.Lasher : c.Watcher, 1, 0f, x * 0.5f);
                if (i % 2 == 1) w.Add(t + 9f, c.Wall, 1, 0f, gaps[i / 2]);
                else
                {
                    w.Add(t + 9f, c.Crate, 2, 0.6f, x * 0.8f, -x * 0.6f);
                    w.Add(t + 9.3f, c.Mimic, 1, 0f, -x * 0.1f);
                }
                Column(w, t + 11f, c.Hornlet, size - 2, -x * 0.4f, i % 3 == 1 ? power : null);
                w.Add(t + 13f, (i % 3) switch { 0 => c.Bellower, 1 => c.Tug, _ => c.Welder }, 1, 0f,
                    i % 3 == 2 ? -1f : x * 0.4f);
                if (i >= 1) Column(w, t + 15f, c.Hornlet, size - 3, x * 0.2f);
            }
            w.Add(MinosTime, boss, 1, 0f, 0f);
            return w.ToArray();
        }

        static LevelDefinition Level35(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            // No parts to break: each new phase drops a power item, a way back for a weak ship.
            BossConfig minos = boss.GetComponent<BossBrain>().Config;
            minos.phaseReward = power;
            EditorUtility.SetDirty(minos);
            return Level("Level35", "LEVEL 35", "Admiral Minos", Level35Difficulty, 4f,
                Level35Waves(c, boss, power, wingmen), Pay(5.2f, 13500), Level35Strength);
        }

        /// <summary>Developer level (owner request): level 35 from just before Admiral Minos, powered up. Pays nothing.</summary>
        static LevelDefinition BossTest7(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            LevelDefinition bossTest = Level("LevelBossTest7", "BOSS TEST 7", "Developer level - Admiral Minos",
                Level35Difficulty, 4f, Level35Waves(c, boss, power, wingmen), Pay(0f, 0), Level35Strength);
            bossTest.startTime = MinosTime - 4f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;
            EditorUtility.SetDirty(bossTest);
            return bossTest;
        }
    }
}
