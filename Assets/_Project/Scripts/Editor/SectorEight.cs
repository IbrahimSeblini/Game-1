using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 8, Emperor Zharuun's throne world (owner: 20 new enemies, 10 back from Sectors 5 and 6, the Emperor's
    /// warship as the last boss). Shots are electric lime. The Imperial Guard is drawn at 128 pixels (PixelLab Tier 2)
    /// and animated; each picture is imported at the density that gives it its size on screen. This file has the
    /// enemies of levels 36 and 37; the levels are in SectorEightLevels, the skies in SectorEightScenery.
    /// </summary>
    public static partial class SectorEight
    {
        const string Art = Root + "/Art";
        /// <summary>Frames a second of the Guard's idle loops (8 frames).</summary>
        const float IdleFps = 9f;

        /// <summary>The Sector 8 enemies the waves are made of, and those back from Sectors 5 and 6.</summary>
        public struct Cast
        {
            public Enemy Spark, Glaive, Herald, Gale, Stasis;
            public Enemy Aegis, Relay, Comet, Ricochet, Beacon;
            public Enemy Echo, Lancelet, Crossfire, Halo, Hurler;
            public Enemy Dreadnought, Carrier, Serpent, Zealot, Spire;
            /// <summary>The melee swarm drone of levels 39 and 40 (owner: a swarm that overwhelms, but dies easily).</summary>
            public Enemy Swarmer;
            public Bullet Bullet;
            public SectorFive.Cast Five;
            public SectorSix.Cast Six;

            public static Cast Build(Bullet shot, SectorFive.Cast five, SectorSix.Cast six)
            {
                Cast cast = Earlier(shot, five, six);
                cast.Echo = EchoPrefab();
                cast.Lancelet = LanceletPrefab();
                cast.Crossfire = CrossfirePrefab();
                cast.Halo = HaloPrefab();
                cast.Hurler = HurlerPrefab();
                cast.Swarmer = SwarmerPrefab();
                cast.Dreadnought = DreadnoughtPrefab(shot);
                cast.Carrier = CarrierPrefab(cast.Swarmer);
                cast.Serpent = SerpentPrefab();
                cast.Zealot = ZealotPrefab(shot);
                cast.Spire = SpirePrefab(shot);
                return cast;
            }

            static Cast Earlier(Bullet shot, SectorFive.Cast five, SectorSix.Cast six) => new()
            {
                Bullet = shot,
                Five = five,
                Six = six,
                Spark = SparkPrefab(shot),
                Glaive = GlaivePrefab(),
                Herald = HeraldPrefab(shot),
                Gale = GalePrefab(shot),
                Stasis = StasisPrefab(shot),
                Aegis = AegisPrefab(shot),
                Relay = RelayPrefab(),
                Comet = CometPrefab(),
                Ricochet = RicochetPrefab(RicochetShotPrefab()),
                Beacon = BeaconPrefab()
            };
        }

        /// <summary>
        /// A 128-pixel Guard picture, imported so that its whole canvas is <paramref name="units"/> world units across.
        /// </summary>
        static Sprite Hd(string name, float units) =>
            ProceduralArt.Load($"{Art}/Sprites/{name}.png", pixelsPerUnit: 128f / units);

        /// <summary>The frames of a Guard ship's idle loop, at the same size as <see cref="Hd"/>.</summary>
        static Sprite[] HdFrames(string name, int count, float units) =>
            Enumerable.Range(0, count).Select(i => Hd($"{name}_{i}", units)).ToArray();

        /// <summary>
        /// Plays the ship's idle loop on its body, each ship of a squadron from its own frame, and keeps its red edge
        /// on the frame shown.
        /// </summary>
        static void Animate(SpriteRenderer body, Sprite[] frames, float fps = IdleFps)
        {
            Set(body.gameObject.AddComponent<FrameLoop>(), ("frames", frames), ("framesPerSecond", fps),
                ("randomStart", true));
            Transform outline = body.transform.Find("Outline");
            Sprite[] edges = frames.Select(f => ProceduralArt.Outline(f)).ToArray();
            Set(outline.gameObject.AddComponent<OutlineFrames>(), ("source", body), ("frames", frames),
                ("outlines", edges));
        }

        /// <summary>Engine glows that flicker on the ship's exhausts, behind the body.</summary>
        static void Engines(GameObject go, SpriteRenderer body, Sprite glow, float size, params Vector2[] at)
        {
            var glows = new SpriteRenderer[at.Length];
            for (int i = 0; i < at.Length; i++)
            {
                GameObject g = Child(body.gameObject, $"EngineGlow{i}", at[i]);
                g.transform.localScale = new Vector3(size, size * 1.4f, 1f);
                glows[i] = AddSprite(g, glow, EnemyOrder - 1);
                glows[i].color = new Color(1f, 1f, 1f, 0.75f);
            }
            Set(go.AddComponent<Flicker>(), ("targets", glows));
        }

        // ------------------------------------------------------------------------------------------ level 36

        /// <summary>
        /// Fodder: small crackling darts that come down in zigzag chains, one after another, each firing a pair of
        /// aimed shots.
        /// </summary>
        static Enemy SparkPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemySpark", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 3.5f; c.swayAmplitude = 1.6f; c.swayFrequency = 2.6f;
                c.contactDamage = 2; c.specialCharge = 0.04f; c.gold = 10;
                c.firstShotDelay = 0.8f; c.shotInterval = 3f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 6.3f; c.bulletDamage = 1; c.bulletCount = 1; c.burstCount = 2; c.burstGap = 0.14f;
                c.pattern = ShotPattern.Aimed; c.bulletPrefab = shot;
            });
            Sprite[] frames = HdFrames("enemy_spark", 8, 1.45f);
            return SectorTwo.Prefab("EnemySpark", frames[0], config, 0.45f, 0.9f, (go, body, warning) =>
            {
                Animate(body, frames, 12f);
                go.AddComponent<EnemyMovement>();
                SectorTwo.Shooter(go, warning);
            });
        }

        /// <summary>
        /// The Glaive: hovers with a great curved blade on its back; the blade glows, then flies out at the ship on a
        /// wide loop and comes back, crossing the ship's path twice.
        /// </summary>
        static Enemy GlaivePrefab()
        {
            var config = Data<EnemyConfig>("EnemyGlaive", c =>
            {
                c.hitPoints = 28; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 42;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("GlaiveHover", c =>
            {
                c.stopHeight = new Vector2(7f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.8f;
                c.strafeFrequency = 0.35f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var blades = Data<BladeConfig>("GlaiveBlade", c =>
            {
                c.firstDelay = 1.2f; c.warnTime = 0.75f; c.flightTime = 2.2f; c.swing = 2.2f; c.maxReach = 14f;
                c.pause = 2.6f; c.spin = 1000f; c.radius = 0.5f;
            });
            const float units = 2.3f;
            float ppu = 128f / units;
            Sprite ship = Hd("enemy_glaive", units), blade = Hd("glaive_blade", units);
            Sprite glow = ProceduralArt.Glow("glow_throne", 32, Hex("#B6FF3A"));
            Sprite engine = ProceduralArt.Glow("glow_throne_engine", 24, Hex("#5FC8FF"));
            // The blade's middle in the ship's picture (cut from the same drawing), from the picture's middle.
            var rest = new Vector2(1f / ppu, 28.5f / ppu);
            return SectorTwo.Prefab("EnemyGlaive", ship, config, 0.75f, 1.7f, (go, body, _) =>
            {
                Engines(go, body, engine, 0.35f, new Vector2(-19f / ppu, 25f / ppu), new Vector2(17f / ppu, 25f / ppu));
                GameObject halo = Child(go, "BladeGlow", rest);
                halo.transform.localScale = Vector3.one * 2.4f;
                AddSprite(halo, glow, EnemyOrder + 2).color = new Color(1f, 1f, 1f, 0.7f);
                halo.SetActive(false);
                // The blade has its own body, so that shots do not take it for the Glaive.
                GameObject thrown = Child(go, "Blade", rest);
                thrown.layer = EnemyShot;
                SpriteRenderer edge = AddSprite(thrown, blade, EnemyOrder + 1);
                Outline(edge, EnemyOrder, EnemyOutline);
                var circle = thrown.AddComponent<CircleCollider2D>();
                circle.isTrigger = true;
                circle.radius = blades.radius;
                AddKinematicBody(thrown);
                Set(thrown.AddComponent<Hazard>(), ("damage", 1));
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<BladeThrower>(), ("config", blades), ("blades", new[] { thrown.transform }),
                    ("glows", new[] { halo }));
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Herald: hovers high, its horn calling; every enemy inside the gold circle round it fires faster while
        /// it lives. Shoot it first. Fires slow aimed bursts of its own.
        /// </summary>
        static Enemy HeraldPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyHerald", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 4f; c.contactDamage = 2; c.specialCharge = 0.15f; c.gold = 40;
                c.firstShotDelay = 1.6f; c.shotInterval = 3f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5.6f; c.bulletDamage = 1; c.bulletCount = 1; c.burstCount = 3; c.burstGap = 0.16f;
                c.pattern = ShotPattern.Aimed; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("HeraldHover", c =>
            {
                c.stopHeight = new Vector2(8.5f, 10.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 4f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.2f;
            });
            var horn = Data<HeraldConfig>("HeraldHorn", c =>
            {
                c.radius = 4.5f; c.haste = 1.5f; c.pulseInterval = 1.4f; c.pulseTime = 0.7f;
            });
            Sprite[] frames = HdFrames("enemy_herald", 8, 1.95f);
            Sprite ring = ProceduralArt.HornRing(), circle = ProceduralArt.HornReach();
            return SectorTwo.Prefab("EnemyHerald", frames[0], config, 0.7f, 1.6f, (go, body, warning) =>
            {
                Animate(body, frames);
                GameObject reach = Child(go, "Reach");
                AddSprite(reach, circle, EnemyOrder - 4);
                GameObject pulse = Child(go, "Pulse");
                SpriteRenderer pulsePicture = AddSprite(pulse, ring, EnemyOrder - 3);
                pulse.SetActive(false);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<HeraldHorn>(), ("config", horn), ("pulse", pulse.transform),
                    ("pulsePicture", pulsePicture), ("reach", reach.transform));
                SectorTwo.Shooter(go, warning);
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Gale: a turbine that holds at the screen's edge. A lane across the screen at its height is marked, then
        /// a gust blows along it, pushing the ship away from the Gale. Fires single shots across.
        /// </summary>
        static Enemy GalePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyGale", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 38;
                c.firstShotDelay = 1.5f; c.shotInterval = 2.4f; c.telegraphTime = 0.4f;
                c.bulletSpeed = 5.4f; c.bulletDamage = 1; c.bulletCount = 1; c.pattern = ShotPattern.Aimed;
                c.bulletPrefab = shot;
            });
            var edge = Data<EdgeConfig>("GaleEdge", c =>
            {
                c.height = new Vector2(-10f, -2f); c.entryX = 8.8f; c.holdX = 6.3f; c.speed = 4f; c.stayTime = 10f;
                c.followTarget = true; c.trackSpeed = 0.7f;
            });
            var gust = Data<GustConfig>("GaleGust", c =>
            {
                c.firstDelay = 1.2f; c.warnTime = 1f; c.blowTime = 2.2f; c.pause = 3f; c.halfHeight = 1.3f;
                c.pushSpeed = 4.5f; c.halfLength = 8f;
            });
            Sprite[] frames = HdFrames("enemy_gale", 8, 2.05f);
            Sprite[] band = ProceduralArt.GustBand(gust.halfLength * 2f, gust.halfHeight * 2f, 4);
            return SectorTwo.Prefab("EnemyGale", frames[0], config, 0.8f, 1.6f, (go, body, warning) =>
            {
                Animate(body, frames, 14f);
                GameObject lane = Child(go, "Lane");
                SpriteRenderer picture = AddSprite(lane, band[0], EnemyOrder - 4);
                var loop = lane.AddComponent<FrameLoop>();
                Set(loop, ("frames", band), ("framesPerSecond", 14f));
                lane.SetActive(false);
                Set(go.AddComponent<EdgeMovement>(), ("config", edge));
                Set(go.AddComponent<GustLane>(), ("config", gust), ("lane", picture), ("streaks", loop));
                SectorTwo.Shooter(go, warning);
            });
        }

        /// <summary>
        /// The Stasis: its crystal glows, then it fires a fan of shots that fly a little way and stop dead; they hang
        /// there, then every one turns and flies at the ship at once.
        /// </summary>
        static Enemy StasisPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyStasis", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 40;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("StasisHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.35f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            StasisConfig volley = Data<StasisConfig>("StasisVolley", c =>
            {
                c.firstDelay = 1.4f; c.warnTime = 0.5f; c.count = 7; c.spreadAngle = 100f; c.speed = 5f;
                c.travelTime = 0.55f; c.holdTime = 0.8f; c.aimedSpeed = 5.5f; c.pause = 3.2f; c.damage = 1;
            });
            // Prefabs are rebuilt every time, so the reference is reassigned even when the numbers are kept.
            volley.bullet = shot;
            EditorUtility.SetDirty(volley);
            Sprite[] frames = HdFrames("enemy_stasis", 8, 2.05f);
            Sprite glow = ProceduralArt.Glow("glow_throne", 32, Hex("#B6FF3A"));
            return SectorTwo.Prefab("EnemyStasis", frames[0], config, 0.8f, 1.7f, (go, body, _) =>
            {
                Animate(body, frames);
                GameObject charge = Child(go, "Charge");
                charge.transform.localScale = Vector3.one * 2.2f;
                AddSprite(charge, glow, EnemyOrder + 2).color = new Color(1f, 1f, 1f, 0.75f);
                charge.AddComponent<Spin>();
                charge.SetActive(false);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<StasisVolley>(), ("config", volley), ("glow", charge));
                SectorTwo.Bob(go, body);
            });
        }
    }
}
