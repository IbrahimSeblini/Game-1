using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// King Vega (the owner renamed Emperor Zharuun Al-Kabeer, 12e) in the Throne of Zharuun (owner's drawing, boss_b), the last boss, and level 40 that
    /// leads to him. A towering warship, nose down: pale blue hull, purple bands, khaki blade fins, a saucer on his mast,
    /// a porthole in his middle and an electro spike on his nose. His whole hull is the target, but every 20 s a shield
    /// makes him invulnerable for 5 s (owner). Fifteen attacks over three phases (GDD). His pictures are cut from
    /// boss_b (tools/staging/sector8/emperor/cut_emperor.ps1); the saucer, porthole, nose and mine loops are PixelLab
    /// animations (overlays.ps1).
    /// </summary>
    public static partial class SectorEight
    {
        // His picture is 424 x 632 px, drawn at its own size (48 px a unit): about 8.8 by 13.2 units. He hangs with his
        // tail above the screen and his nose a little above the middle. Points are measured on it in pixels from the
        // top left.
        const float EmperorCentreX = 212f, EmperorCentreY = 316f, EmperorHover = 8.2f;
        /// <summary>He arrives after two and a half minutes of the swarm and his last fleet.</summary>
        const float EmperorTime = 152f;
        const float EmperorOverlayFps = 9f;

        static Vector2 OnEmperor(float px, float py) =>
            new Vector2(px - EmperorCentreX, EmperorCentreY - py) / ProceduralArt.PixelsPerUnit;

        static Vector2 Porthole => OnEmperor(215f, 325f);
        static Vector2 MastSaucer => OnEmperor(215f, 215f);
        static Vector2 SpikeTip => OnEmperor(215f, 627f);
        static Vector2[] NoseDisc => new[] { OnEmperor(192f, 547f), OnEmperor(242f, 547f) };
        static Vector2[] BandCentres => new[] { OnEmperor(212f, 178f), OnEmperor(212f, 425f) };
        /// <summary>The rivets at the ends of his two purple bands, left then right, upper then lower.</summary>
        static Vector2[] BandRivets => new[]
        {
            OnEmperor(140f, 178f), OnEmperor(284f, 178f), OnEmperor(140f, 425f), OnEmperor(284f, 425f)
        };
        /// <summary>The hangar pods along his sides, upper and lower on each side.</summary>
        static Vector2[] SidePods => new[]
        {
            OnEmperor(125f, 145f), OnEmperor(300f, 145f), OnEmperor(110f, 395f), OnEmperor(312f, 397f)
        };
        static Vector2[] LowPods => new[] { OnEmperor(110f, 395f), OnEmperor(312f, 397f) };

        static readonly Color ThroneLime = Hex("#B6FF3A");

        // ------------------------------------------------------------------------------------------ shots

        /// <summary>A shot that turns to point along its flight when fired (the long needles).</summary>
        static Bullet FacingShot(string name, Sprite picture, float radius)
        {
            Bullet shot = BulletPrefab(name, picture, true, radius);
            string path = AssetDatabase.GetAssetPath(shot);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            root.AddComponent<FacesFlight>();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<Bullet>(path);
        }

        // ------------------------------------------------------------------------------------------ his parts

        /// <summary>
        /// The loops on his picture (the spinning saucer on his mast, the glowing porthole), his hull as the target, and
        /// every part his attacks need.
        /// </summary>
        static void EmperorKit(GameObject go, Cast c)
        {
            Transform visual = go.transform.Find("Giant/Visual");
            Overlay(visual, "Saucer", "emperor_saucer", OnEmperor(215f, 224f), true);
            Overlay(visual, "Porthole", "emperor_porthole", Porthole, true);

            // His whole hull is the target (GDD), from above the screen to his nose disc.
            var hull = go.AddComponent<CapsuleCollider2D>();
            hull.isTrigger = true;
            hull.direction = CapsuleDirection2D.Vertical;
            hull.offset = OnEmperor(213f, 315f);
            hull.size = new Vector2(157f, 490f) / ProceduralArt.PixelsPerUnit;
            // Touching it hurts: marked as danger, not only his round weak point.
            go.AddComponent<HullDanger>();

            var motion = Data<EmperorMotionConfig>("EmperorMotion", m =>
            {
                m.trackSpeed = 1f; m.sweepSpeed = 4f; m.maxX = 5f; m.returnSpeed = 5f; m.uprightSpeed = 40f;
            });
            EmperorLanceKit(go, visual, motion);
            EmperorPendulumKit(go, motion);
            EmperorRamKit(go);
            EmperorFinsKit(go);
            EmperorBandsKit(go);
            EmperorStormKit(go, c);
            EmperorShieldKit(go);
        }

        /// <summary>An eight-frame loop drawn over his picture, centred on <paramref name="at"/>.</summary>
        static GameObject Overlay(Transform visual, string name, string picture, Vector2 at, bool shown)
        {
            Sprite[] frames = Enumerable.Range(0, 8).Select(i => SectorTwo.Picture($"{picture}_{i}")).ToArray();
            GameObject overlay = Child(visual.gameObject, name, at);
            AddSprite(overlay, frames[0], EnemyOrder + 1);
            Set(overlay.AddComponent<FrameLoop>(), ("frames", frames), ("framesPerSecond", EmperorOverlayFps));
            overlay.SetActive(shown);
            return overlay;
        }

        static GameObject LimeGlow(GameObject parent, string name, Vector2 at, float size, bool spin = false)
        {
            GameObject glow = Child(parent, name, at);
            glow.transform.localScale = Vector3.one * size;
            SpriteRenderer light = AddSprite(glow, ProceduralArt.Glow("glow_throne", 32, ThroneLime), EnemyOrder + 3);
            light.color = new Color(1f, 1f, 1f, 0.8f);
            if (spin) glow.AddComponent<Spin>();
            else Set(glow.AddComponent<Flicker>(), ("targets", new[] { light }));
            return glow;
        }

        /// <summary>
        /// The electro lance: lightning crackles over his nose disc while a wide column under the spike is marked, then
        /// a huge lime beam fires down it, burning his own ships and wiping out every shot in it.
        /// </summary>
        static void EmperorLanceKit(GameObject go, Transform visual, EmperorMotionConfig motion)
        {
            const float hit = 1.6f, picture = 2.6f;
            GameObject lance = Child(go, "Lance", SpikeTip);
            Sprite line = ProceduralArt.WarningColumn("warning_emperor_lance", hit, SectorTwo.ColumnLength,
                SectorTwo.BeamTaper);
            Sprite[] frames = ProceduralArt.Beam("beam_emperor_lance", picture, SectorTwo.ColumnLength, 6,
                SectorTwo.BeamTaper, 0f, LimeBeam);
            GameObject beam = SectorTwo.BeamObject(lance, frames, hit, 0f);
            ColumnWarning column = SectorTwo.Column(lance, line, hit / 2f, 0f, beam);

            // The crackling: PixelLab's lightning loop over his nose disc, and a glow on the spike.
            GameObject charge = Child(visual.gameObject, "LanceCharge");
            Overlay(charge.transform, "Arcs", "emperor_nose", OnEmperor(213f, 504f), true);
            LimeGlow(charge, "SpikeGlow", SpikeTip, 1.8f);
            charge.SetActive(false);

            var lancer = go.AddComponent<EmperorLance>();
            Set(lancer, ("config", motion), ("column", column), ("reach", SectorTwo.ColumnLength), ("charge", charge),
                ("shots", (LayerMask)((1 << PlayerShot) | (1 << EnemyShot))));
            Set(go.AddComponent<FriendlyFire>(), ("column", column), ("reach", 0.6f));
        }

        /// <summary>
        /// The pendulum lance: a short thin bolt from the same spike; he swings about a point high on his hull, so the
        /// bolt sweeps a band below him. Get under it, low on the screen (the full-length bolt covered all of it).
        /// </summary>
        static void EmperorPendulumKit(GameObject go, EmperorMotionConfig motion)
        {
            const float hit = 0.5f, picture = 0.95f, length = 11f, fade = 1.2f;
            GameObject bolt = Child(go, "Bolt", SpikeTip);
            Sprite line = ProceduralArt.WarningColumn("warning_emperor_bolt", hit, length, SectorTwo.BeamTaper);
            Sprite[] frames = ProceduralArt.Beam("beam_emperor_bolt", picture, length, 6, SectorTwo.BeamTaper, fade,
                LimeBeam);
            GameObject beam = SectorTwo.BeamObject(bolt, frames, hit, 0f, length, fade);
            ColumnWarning column = SectorTwo.Column(bolt, line, hit / 2f, 0f, beam, length);
            var pendulum = go.AddComponent<EmperorPendulum>();
            Set(pendulum, ("config", motion), ("bolt", column), ("reach", length - fade / 2f));
            // He swings about his upper band.
            var settings = new SerializedObject(pendulum);
            settings.FindProperty("pivot").vector2Value = OnEmperor(212f, 200f);
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>The ram: the column under his hull is marked (on his root, where the test bot reads it), then he
        /// plunges down it, fires rings from his nose disc and climbs back.</summary>
        static void EmperorRamKit(GameObject go)
        {
            const float width = 3.3f, length = 26f;
            Sprite lane = ProceduralArt.WarningColumn("warning_emperor_ram", width, length);
            ColumnWarning column = SectorTwo.Column(go, lane, width / 2f, 0f, null, length);
            DescentConfig descent = Data<DescentConfig>("EmperorDescent", d =>
            {
                d.crossSpeed = 7f; d.maxCrossTime = 1.4f; d.maxX = 4.5f; d.dropSpeed = 16f; d.climbSpeed = 7f;
            });
            Set(go.AddComponent<BossDescent>(), ("config", descent), ("lane", column));
        }

        /// <summary>
        /// The fin glaives: his khaki blade fins (cut off his picture) sit on his sides; they glow, fly out at the ship
        /// as huge boomerangs on wide loops and come back.
        /// </summary>
        static void EmperorFinsKit(GameObject go)
        {
            BladeConfig blades = Data<BladeConfig>("EmperorFins", b =>
            {
                b.firstDelay = 0f; b.warnTime = 0.9f; b.flightTime = 2.6f; b.swing = 3.2f; b.maxReach = 26f; b.pause = 0f;
                b.spin = 720f; b.radius = 1.1f;
            });
            (string picture, Vector2 at, Vector2 size)[] fins =
            {
                ("emperor_fin_left", OnEmperor(70.5f, 87.5f), new Vector2(2.5f, 0.55f)),
                ("emperor_fin_right", OnEmperor(354f, 81f), new Vector2(2.45f, 0.55f))
            };
            var roots = new Transform[2];
            var glows = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject fin = Child(go, i == 0 ? "FinLeft" : "FinRight", fins[i].at);
                fin.layer = EnemyShot;
                SpriteRenderer blade = AddSprite(fin, SectorTwo.Picture(fins[i].picture), EnemyOrder + 1);
                Outline(blade, EnemyOrder - 1, EnemyOutline);
                var body = fin.AddComponent<CapsuleCollider2D>();
                body.isTrigger = true;
                body.direction = CapsuleDirection2D.Horizontal;
                body.size = fins[i].size;
                body.enabled = false;
                AddKinematicBody(fin);
                Set(fin.AddComponent<Hazard>(), ("damage", 1));
                glows[i] = LimeGlow(fin, "Glow", Vector2.zero, 3f);
                glows[i].SetActive(false);
                roots[i] = fin.transform;
            }
            Set(go.AddComponent<EmperorFins>(), ("config", blades), ("fins", roots), ("glows", glows));
        }

        /// <summary>The band broadsides: the rivets of his purple bands glow, then fire rows of bolts out sideways
        /// that bend down.</summary>
        static void EmperorBandsKit(GameObject go)
        {
            var bend = Data<ShotMotionConfig>("EmperorBoltBend", m => { m.gravity = 3f; m.maxFall = 7f; });
            Bullet bolt = MovingShot<BendingShot>("EmperorBolt", ProceduralArt.EmperorBolt(), 0.13f, bend);
            GameObject rivets = Child(go, "BandGlow");
            foreach (Vector2 at in BandRivets) LimeGlow(rivets, "Rivet", at, 1.3f);
            rivets.SetActive(false);
            Set(go.AddComponent<EmperorBroadside>(), ("shot", bolt), ("glow", rivets), ("damage", 1));
        }

        /// <summary>
        /// The storm attacks: the halo of orbs round the ship, the stasis net, the exhaust embers raining from the top,
        /// and the electro grid of lightning bars sweeping down.
        /// </summary>
        static void EmperorStormKit(GameObject go, Cast c)
        {
            EmperorStormConfig storm = Data<EmperorStormConfig>("EmperorStorm", s =>
            {
                s.fieldHalfWidth = 7.5f; s.topY = 13.8f; s.gapHalfWidth = 1.3f; s.gapMargin = 1.5f;
                s.emberGapDrift = 1.6f; s.emberDamage = 1;
                s.barHalfHeight = 0.28f; s.barGapShift = 3.5f; s.bottomY = -14.5f; s.warnAlpha = 0.3f;
            });

            HaloConfig halo = Data<HaloConfig>("EmperorHalo", h =>
            {
                h.firstDelay = 0f; h.warnTime = 0.8f; h.holdTime = 0.8f; h.pause = 0f; h.radius = 3.6f; h.places = 18;
                h.gap = 3; h.closeSpeed = 3.2f; h.damage = 1;
            });
            halo.orb = BulletPrefab("HaloOrb", ProceduralArt.HaloOrb(), true, 0.2f);
            EditorUtility.SetDirty(halo);
            GameObject haloGlow = LimeGlow(go, "HaloCharge", Porthole, 3.4f, true);
            haloGlow.SetActive(false);
            Set(go.AddComponent<EmperorHalo>(), ("config", halo), ("glow", haloGlow));

            StasisConfig net = Data<StasisConfig>("EmperorStasis", s =>
            {
                s.firstDelay = 0f; s.warnTime = 0.7f; s.count = 10; s.spreadAngle = 360f; s.speed = 4.2f;
                s.travelTime = 0.75f; s.holdTime = 0.9f; s.aimedSpeed = 4.6f; s.pause = 0f; s.damage = 1;
            });
            net.bullet = c.Bullet;
            EditorUtility.SetDirty(net);
            GameObject netGlow = LimeGlow(go, "StasisCharge", MastSaucer, 2.6f, true);
            netGlow.SetActive(false);
            Set(go.AddComponent<EmperorStasis>(), ("config", net), ("glow", netGlow));

            Bullet ember = BulletPrefab("EmperorEmber", ProceduralArt.EmperorEmber(), true, 0.16f);
            // His exhaust blasting at the top of the screen, where his tail is.
            GameObject blast = Child(go, "ExhaustBlast");
            for (int i = 0; i < 3; i++)
            {
                GameObject flame = LimeGlow(blast, $"Flame{i}", OnEmperor(182f + i * 30f, 66f), i == 1 ? 4.2f : 3f);
                flame.GetComponent<SpriteRenderer>().sortingOrder = EnemyOrder + 2;
            }
            blast.SetActive(false);
            Set(go.AddComponent<EmperorEmbers>(), ("config", storm), ("ember", ember), ("blast", blast));

            // Five bars at most on screen; each has two halves of lightning either side of its gap.
            const int bars = 5;
            Sprite[] arc = ProceduralArt.ThroneArc("emperor_grid_arc", 192, 30, 4, 41);
            float arcLength = arc[0].rect.width / ProceduralArt.PixelsPerUnit;
            GameObject grid = Child(go, "Grid");
            var roots = new Transform[bars];
            for (int i = 0; i < bars; i++)
            {
                GameObject bar = Child(grid, $"Bar{i + 1}");
                for (int half = 0; half < 2; half++)
                {
                    GameObject part = Child(bar, half == 0 ? "Left" : "Right");
                    part.layer = EnemyShot;
                    AddSprite(part, arc[(i + half) % arc.Length], EnemyShotOrder - 1);
                    Set(part.AddComponent<FrameLoop>(), ("frames", arc), ("framesPerSecond", 14f), ("randomStart", true));
                    var box = part.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(arcLength, storm.barHalfHeight * 2f);
                    AddKinematicBody(part);
                    Set(part.AddComponent<Hazard>(), ("damage", 1));
                }
                bar.SetActive(false);
                roots[i] = bar.transform;
            }
            Set(go.AddComponent<EmperorGrid>(), ("config", storm), ("bars", roots));
        }

        /// <summary>His shield (owner): every 20 s a bubble flickers round him and closes for 5 s; shots fizzle on it.</summary>
        static void EmperorShieldKit(GameObject go)
        {
            var shield = Data<PulseShieldConfig>("EmperorShield", s =>
            {
                s.firstDelay = 14f; s.offTime = 13.8f; s.warnTime = 1.2f; s.onTime = 5f;
            });
            GameObject bubble = Child(go, "Shield", OnEmperor(212f, 330f));
            bubble.transform.localScale = new Vector3(1f, 1.45f, 1f);
            AddSprite(bubble, ProceduralArt.AegisBubble(4.4f, "emperor_bubble"), EnemyOrder + 4);
            bubble.SetActive(false);
            Set(go.AddComponent<PulseShield>(), ("config", shield), ("bubble", bubble.GetComponent<SpriteRenderer>()));
        }

        /// <summary>
        /// A porthole mine: drops from his porthole and glides out to its place in a line across the screen, then sinks;
        /// lightning links it to the next mine in the line. Shoot a mine to open a gap in the wall.
        /// </summary>
        static Enemy EmperorMinePrefab()
        {
            var config = Data<EnemyConfig>("EnemyEmperorMine", e =>
            {
                e.hitPoints = 6; e.fallSpeed = 0f; e.contactDamage = 2; e.specialCharge = 0.03f; e.gold = 6;
                e.bulletPrefab = null;
            });
            PortholeMineConfig spread = Data<PortholeMineConfig>("PortholeMines", m =>
            {
                m.places = 7; m.halfWidth = 6.3f; m.drop = 3f; m.glideTime = 0.9f; m.sinkSpeed = 1.6f; m.newLineAfter = 1f;
                m.warnTime = 0.7f; m.linkHalfWidth = 0.2f;
            });
            Sprite[] frames = HdFrames("emperor_mine", 8, 1.4f);
            Sprite[] arc = ProceduralArt.ThroneArc("emperor_mine_link", 128, 24, 4, 53);
            return SectorTwo.Prefab("EnemyEmperorMine", frames[0], config, 0.5f, 0.9f, (go, body, _) =>
            {
                Animate(body, frames);
                GameObject link = Child(go, "Link");
                link.layer = EnemyShot;
                AddSprite(link, arc[0], EnemyShotOrder - 1);
                Set(link.AddComponent<FrameLoop>(), ("frames", arc), ("framesPerSecond", 14f), ("randomStart", true));
                var box = link.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(arc[0].rect.width / ProceduralArt.PixelsPerUnit, spread.linkHalfWidth * 2f);
                AddKinematicBody(link);
                Set(link.AddComponent<Hazard>(), ("damage", 1));
                link.SetActive(false);
                Set(go.AddComponent<MineDrift>(), ("config", spread));
                Set(go.AddComponent<MineLinks>(), ("link", link.transform));
            });
        }

        static EnemyConfig EmperorBody() => Data<EnemyConfig>("BossEmperor", e =>
        {
            e.hitPoints = 1400; e.fallSpeed = 0f; e.contactDamage = 3; e.specialCharge = 0f; e.gold = 7000;
            e.bulletPrefab = null;
        });

        /// <summary>
        /// Three phases (GDD). The Emperor: lance, hangars, saucers, needles, broadsides, spiral, mines. Two thirds,
        /// "KING VEGA RISES!": adds fin glaives, the ram, the pendulum, the stasis net, rockets and the grid. Enraged
        /// (under a third): adds the halo and the embers; the lance sweeps across; everything faster.
        /// </summary>
        static BossConfig EmperorAttacks(Cast c)
        {
            Bullet needle = FacingShot("EmperorNeedle", ProceduralArt.EmperorNeedle(), 0.13f);
            Enemy mine = EmperorMinePrefab();
            var porthole = new[] { Porthole };
            var mast = new[] { MastSaucer };

            BossConfig.Attack Lance(float warn, float fire, bool sweep, float pause) => new()
            {
                kind = BossAttackKind.Lance, count = 1, volleys = 1, telegraph = warn, duration = fire,
                sweepTo = sweep ? 1f : 0f, pauseAfter = pause
            };
            BossConfig.Attack Needles(int count, float angle, float speed, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.AimedFan, count = count, angle = angle, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = NoseDisc, telegraph = 0.5f, pauseAfter = pause, bullet = needle
            };
            BossConfig.Attack Summon(Enemy what, Vector2[] from, int volleys, float gap, float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = volleys, volleyGap = gap, muzzles = from,
                telegraph = 0.5f, pauseAfter = pause, summon = what
            };
            // Rows of bolts out sideways from the band rivets, angled down; the gap is divided by fire rate.
            BossConfig.Attack Broadside(int volleys, float gap, float speed, float down, float pause) => new()
            {
                kind = BossAttackKind.Broadside, count = 1, volleys = volleys, volleyGap = gap, bulletSpeed = speed,
                angle = down, muzzles = BandRivets, telegraph = 0.6f, pauseAfter = pause
            };
            // Two arms from each band's middle, turning a little each volley.
            BossConfig.Attack Spiral(int volleys, float twist, float speed, float gap, float pause) => new()
            {
                kind = BossAttackKind.Ring, count = 2, angle = twist, bulletSpeed = speed, volleys = volleys,
                volleyGap = gap, muzzles = BandCentres, telegraph = 0.5f, pauseAfter = pause
            };
            // One line of seven mines a call.
            BossConfig.Attack Mines(float pause) => new()
            {
                kind = BossAttackKind.Summon, count = 1, volleys = 7, volleyGap = 0.2f, muzzles = porthole,
                telegraph = 0.6f, pauseAfter = pause, summon = mine
            };
            BossConfig.Attack Glaives(float warn, float pause) => new()
            {
                kind = BossAttackKind.FinGlaives, count = 1, volleys = 1, telegraph = warn, pauseAfter = pause
            };
            // Down his column to this height (his middle), rings from his nose disc while low.
            BossConfig.Attack Ram(float warn, float height, int ring, int volleys, float pause) => new()
            {
                kind = BossAttackKind.Descend, count = ring, angle = 12f, bulletSpeed = 3.6f, volleys = volleys,
                volleyGap = 0.5f, muzzles = new[] { OnEmperor(217f, 547f) }, telegraph = warn, height = height,
                pauseAfter = pause
            };
            // Swings each way, each taking 'swing' seconds, between 'angle' degrees either side.
            BossConfig.Attack Pendulum(float warn, float angle, int swings, float swing, float pause) => new()
            {
                kind = BossAttackKind.Pendulum, count = 1, angle = angle, volleys = swings, duration = swing,
                telegraph = warn, pauseAfter = pause
            };
            BossConfig.Attack Stasis(int count, float twist, int rings, float gap, float pause) => new()
            {
                kind = BossAttackKind.StasisNet, count = count, angle = twist, volleys = rings, volleyGap = gap,
                muzzles = BandCentres, telegraph = 0.7f, pauseAfter = pause
            };
            BossConfig.Attack Grid(int bars, float gap, float warn, float speed, float pause) => new()
            {
                kind = BossAttackKind.Grid, count = 1, volleys = bars, volleyGap = gap, telegraph = warn,
                bulletSpeed = speed, pauseAfter = pause
            };
            BossConfig.Attack Halo(int rings, float gap, float pause) => new()
            {
                kind = BossAttackKind.StormHalo, count = 1, volleys = rings, volleyGap = gap, telegraph = 0.8f,
                pauseAfter = pause
            };
            BossConfig.Attack Embers(int across, int rows, float gap, float speed, float pause) => new()
            {
                kind = BossAttackKind.Embers, count = across, volleys = rows, volleyGap = gap, bulletSpeed = speed,
                telegraph = 1f, pauseAfter = pause
            };

            return Data<BossConfig>("BossEmperorAttacks", b =>
            {
                b.pilotName = "KING VEGA"; // the owner named him (12e)
                b.machineName = "THRONE OF ZHARUUN";
                b.entryHeight = 22f; b.hoverHeight = EmperorHover; b.entrySpeed = 2.2f;
                b.swayAmplitude = 1.2f; b.swayFrequency = 0.35f;
                b.parts = System.Array.Empty<BossConfig.Part>();
                b.partsArmourCore = false;
                b.bulletPrefab = c.Bullet; b.bulletDamage = 1; b.bulletPrewarm = 500; b.phaseChangePause = 1.6f;
                // Times level 40's fire rate (3.28); pauses between attacks are divided by it.
                b.attackRate = 1.25f;
                b.blasts = 40; b.blastArea = new Vector2(3.4f, 6f); b.finalBlastScale = 8f;
                b.phases = new[]
                {
                    new BossConfig.Phase
                    {
                        fromHealth = 1f, moveScale = 1f, attacks = new[]
                        {
                            Lance(2f, 2.5f, false, 0.6f),
                            Needles(5, 36f, 5.2f, 3, 0.45f, 0.4f),
                            Summon(c.Swarmer, SidePods, 2, 0.6f, 0.4f),
                            Broadside(4, 1.4f, 3.2f, 14f, 0.4f),
                            Spiral(18, 14f, 3.8f, 0.14f, 0.5f),
                            Mines(0.6f),
                            Summon(c.Five.Disklet, mast, 3, 0.5f, 0.4f),
                            Needles(3, 20f, 5.6f, 3, 0.4f, 0.4f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.66f, moveScale = 1.15f, shout = "KING VEGA RISES!", attacks = new[]
                        {
                            Glaives(0.9f, 0.4f),
                            Lance(1.8f, 2.5f, false, 0.5f),
                            Ram(1.1f, 0.5f, 14, 3, 0.5f),
                            Needles(5, 36f, 5.4f, 3, 0.45f, 0.4f),
                            Pendulum(1.4f, 32f, 2, 1.7f, 0.6f),
                            Stasis(10, 18f, 3, 0.3f, 0.5f),
                            Summon(c.Six.Rocket, LowPods, 2, 0.8f, 0.4f),
                            Grid(4, 1.5f, 1f, 4f, 0.5f),
                            Summon(c.Swarmer, SidePods, 2, 0.6f, 0.4f),
                            Broadside(5, 1.3f, 3.4f, 14f, 0.4f),
                            Mines(0.5f),
                            Spiral(20, 14f, 4f, 0.13f, 0.5f)
                        }
                    },
                    new BossConfig.Phase
                    {
                        fromHealth = 0.33f, moveScale = 1.3f, shout = "KING VEGA\nIS ENRAGED!", attacks = new[]
                        {
                            Halo(2, 1.2f, 0.5f),
                            Lance(1.6f, 2.6f, true, 0.5f),
                            Embers(17, 6, 0.7f, 2.6f, 0.5f),
                            Glaives(0.8f, 0.4f),
                            Needles(7, 48f, 5.6f, 3, 0.4f, 0.4f),
                            Pendulum(1.2f, 32f, 3, 1.5f, 0.5f),
                            Grid(5, 1.3f, 0.9f, 4.4f, 0.5f),
                            Stasis(12, 15f, 3, 0.28f, 0.5f),
                            Ram(1f, 0.5f, 16, 3, 0.5f),
                            Summon(c.Six.Rocket, LowPods, 3, 0.7f, 0.4f),
                            Broadside(5, 1.2f, 3.6f, 14f, 0.4f),
                            Mines(0.5f),
                            Spiral(22, 15f, 4.2f, 0.12f, 0.5f),
                            Summon(c.Swarmer, SidePods, 2, 0.5f, 0.4f)
                        }
                    }
                };
            });
        }

        static BossLook EmperorLook(Cast c) => new()
        {
            Sprite = SectorTwo.Picture("boss_emperor_body"),
            Scale = 1f,
            OutlineWidth = 3,
            Core = Porthole,
            CoreRadius = 1.2f,
            GlowAt = Porthole,
            GlowSize = 2.4f,
            CoreColor = ThroneLime,
            // The glows of his built-in attacks: needles from the nose disc, spirals from the bands, his hangars, his
            // mast and his porthole.
            Warnings = NoseDisc.Concat(BandCentres).Concat(SidePods).Append(MastSaucer).Append(Porthole).ToArray(),
            WarningSize = 1.2f,
            ExplosionScale = 8f,
            Extra = go => EmperorKit(go, c)
        };

        static Enemy EmperorPrefab(Cast c) =>
            BossPrefab("BossEmperor", EmperorLook(c), EmperorBody(), EmperorAttacks(c));

        // ------------------------------------------------------------------------------------------ level 40

        static LevelDefinition.Difficulty Level40Difficulty => Hard(5.3f, 1.89f, 3.28f);
        static (float offence, float defence) Level40Strength => Built(6.6f, 3.05f);

        /// <summary>
        /// Level 40: the swarm all the way to the throne (owner), and every Guard ship among it, then a quiet moment
        /// and Emperor Zharuun himself.
        /// </summary>
        static Wave[] Level40Waves(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            SectorFive.Cast five = c.Five;
            SectorSix.Cast six = c.Six;
            var w = new Waves();
            // A ship starts each level at power 1: easy items first, while the swarm builds up (as in level 39).
            w.Add(3, c.Swarmer, 10, 0.12f, -0.85f, 0.19f, power);
            w.Add(7, c.Swarmer, 10, 0.12f, 0.85f, -0.19f, power);
            Chain(w, 11, c.Spark, 7, -0.4f, power);
            // Ends 140 s in: a quiet moment before he comes.
            Swarm(w, c.Swarmer, 16f, 140f, 1.2f, 5, 12);
            Chain(w, 15, c.Spark, 7, 0.4f, power);
            w.Add(21, c.Glaive, 1, 0f, -0.3f, 0f, power);
            w.Add(28, c.Stasis, 1, 0f, 0.3f, 0f, wingmen);
            Chain(w, 33, c.Spark, 8, -0.3f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 6; i++)
            {
                float t = 40f + i * 16f, x = side[i % 2];
                switch (i % 3)
                {
                    case 0: w.Add(t, c.Dreadnought, 1, 0f, x * 0.3f, 0f, power); break;
                    case 1: w.Add(t, c.Carrier, 1, 0f, -x * 0.4f, 0f, power); break;
                    default:
                        w.Add(t, c.Spire, 1, 0f, x * 0.5f, 0f, power);
                        w.Add(t + 1f, c.Serpent, 1, 0f, -x * 0.5f);
                        break;
                }
                w.Add(t + 3f, c.Zealot, 2, 0.6f, x * 0.8f, -x * 0.8f, i % 2 == 1 ? power : null);
                // The rams and beams barely put shots on screen: Hurlers keep the air full of shells.
                if (i >= 1) w.Add(t + 5f, c.Hurler, 2, 0.8f, -x * 0.7f, x * 1.4f);
                // Ships that shoot, more than beams and rams: the bot took too many hits before he came with them.
                switch (i % 4)
                {
                    case 0: w.Add(t + 6f, c.Aegis, 1, 0f, -x * 0.5f); break;
                    case 1: w.Add(t + 6f, c.Crossfire, 1, 0f, x * 0.4f); break;
                    case 2: w.Add(t + 6f, c.Ricochet, 1, 0f, -x * 0.4f); break;
                    default: w.Add(t + 6f, c.Hurler, 1, 0f, x * 0.4f); break;
                }
                if (i % 2 == 1) w.Add(t + 8f, c.Lancelet, 1, 0f, -x * 0.6f);
                if (i % 3 == 1) w.Add(t + 10f, i >= 3 ? six.Flail : five.Orbiter, 1, 0f, x * 0.5f);
                w.Add(t + 12f, c.Echo, 1, 0f, x * 0.8f, 0f,
                    i == 2 ? wingmen : i % 3 == 2 ? power : null);
                if (i >= 3 && i % 2 == 1) w.Add(t + 14f, c.Serpent, 1, 0f, -x * 0.4f);
            }
            w.Add(EmperorTime, boss, 1, 0f, 0f);
            return w.ToArray();
        }

        static LevelDefinition Level40(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            // No parts to break: each new phase drops a power item, a way back for a weak ship.
            BossConfig emperor = boss.GetComponent<BossBrain>().Config;
            emperor.phaseReward = power;
            EditorUtility.SetDirty(emperor);
            return Finale(Level("Level40", "LEVEL 40", "King Vega", Level40Difficulty, FinaleDelay,
                Level40Waves(c, boss, power, wingmen), Pay(5.7f, 16000), Level40Strength));
        }

        /// <summary>
        /// Seconds from King Vega's fall to the ending film: long enough to watch his Guard lift off the planet and flee
        /// (FleetLiftOff; owner, 12e follow-up).
        /// </summary>
        const float FinaleDelay = 7.5f;

        /// <summary>Set on every build, so that levels made before the lift-off get the longer wait too.</summary>
        static LevelDefinition Finale(LevelDefinition level)
        {
            level.completeDelay = FinaleDelay;
            EditorUtility.SetDirty(level);
            return level;
        }

        /// <summary>Developer level (owner request): level 40 from just before the Emperor, powered up. Pays nothing.</summary>
        static LevelDefinition BossTest8(Cast c, Enemy boss, Pickup power, Pickup wingmen)
        {
            LevelDefinition bossTest = Finale(Level("LevelBossTest8", "BOSS TEST 8", "Developer level - King Vega",
                Level40Difficulty, FinaleDelay, Level40Waves(c, boss, power, wingmen), Pay(0f, 0), Level40Strength));
            bossTest.startTime = EmperorTime - 4f;
            bossTest.startPower = 5;
            bossTest.startWingmen = true;
            EditorUtility.SetDirty(bossTest);
            return bossTest;
        }
    }
}
