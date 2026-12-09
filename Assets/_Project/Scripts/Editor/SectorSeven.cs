using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 7, Admiral Minos's docks (owner: 10 new enemies, Minos's own design, the throne world as big as possible
    /// as we approach). Shots are hot pink. Levels 31 to 34 lead to the Admiral (level 35, SectorSevenBoss). This file
    /// has the six fleet ships (Hornlet, Lasher, Watcher, Reaper, Lodestone, Bellower); the dock machines (Welder, Crane,
    /// Tug, Mimic and its crates, the walls) are in SectorSevenDocks, the levels in SectorSevenLevels.
    /// </summary>
    public static partial class SectorSeven
    {
        const string Art = Root + "/Art";

        /// <summary>The Sector 7 enemies the waves are made of.</summary>
        public struct Cast
        {
            public Enemy Hornlet, Lasher, Watcher, Reaper, Welder, Crane, Tug, Mimic, Crate, Lodestone, Bellower, Wall;
            public Bullet Bullet;

            public static Cast Build(Bullet shot) => new()
            {
                Bullet = shot,
                Hornlet = HornletPrefab(shot),
                Lasher = LasherPrefab(shot),
                Watcher = WatcherPrefab(shot),
                Reaper = ReaperPrefab(),
                Welder = WelderPrefab(),
                Crane = CranePrefab(shot),
                Tug = TugPrefab(shot),
                Mimic = MimicPrefab(shot),
                Crate = CratePrefab(),
                Lodestone = LodestonePrefab(shot),
                Bellower = BellowerPrefab(shot),
                Wall = WallPrefab()
            };
        }

        static Sprite Picture(string name) => SectorTwo.Picture(name);

        // ------------------------------------------------------------------------------------------ fleet

        /// <summary>Fodder: small horned darts that weave down in columns, firing aimed pairs of shots.</summary>
        static Enemy HornletPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyHornlet", c =>
            {
                // Few hit points: the columns that open each level are what the ship powers up on.
                c.hitPoints = 2; c.fallSpeed = 3.3f; c.swayAmplitude = 0.9f; c.swayFrequency = 1.8f;
                c.contactDamage = 2; c.specialCharge = 0.04f; c.gold = 9;
                c.firstShotDelay = 0.8f; c.shotInterval = 3f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 6.2f; c.bulletDamage = 1; c.bulletCount = 1; c.burstCount = 2; c.burstGap = 0.14f;
                c.bulletPrefab = shot;
            });
            const float scale = 0.95f;
            return SectorTwo.Prefab("EnemyHornlet", Picture("enemy_hornlet"), config, 0.4f * scale, 0.8f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    go.AddComponent<EnemyMovement>();
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>
        /// The Lasher: hovers low, the lines at its sides flicker, then its bone-white whips lash out sideways and pull
        /// back. Keep off its flanks; it fires fans between lashes.
        /// </summary>
        static Enemy LasherPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyLasher", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 36;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.6f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 34f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("LasherHover", c =>
            {
                c.stopHeight = new Vector2(3.5f, 7.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.35f; c.maxCentreX = 3.8f; c.stayTime = 10f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var whip = Data<WhipConfig>("LasherWhips", c =>
            {
                c.firstDelay = 1f; c.warnTime = 0.8f; c.outTime = 0.15f; c.holdTime = 0.45f; c.backTime = 0.25f;
                c.pause = 2.2f; c.reach = 4.5f; c.width = 0.35f; c.damage = 1;
            });
            Sprite tendril = ProceduralArt.WhipTendril("whip_tendril", whip.reach, whip.width * 2f);
            const float scale = 1.45f, side = 0.75f;
            return SectorTwo.Prefab("EnemyLasher", Picture("enemy_lasher"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    var roots = new Transform[2];
                    var warnings = new GameObject[2];
                    for (int i = 0; i < 2; i++)
                    {
                        float s = i == 0 ? -1f : 1f;
                        // The marked line: the whip's own picture, red and see-through, where it will lash.
                        GameObject mark = Child(go, i == 0 ? "WarnLeft" : "WarnRight", new Vector2(s * side, 0f));
                        mark.transform.localRotation = Quaternion.Euler(0f, 0f, s < 0f ? 180f : 0f);
                        AddSprite(mark, tendril, EnemyOrder - 2).color = new Color(1f, 0.25f, 0.35f, 0.55f);
                        mark.SetActive(false);
                        warnings[i] = mark;

                        GameObject root = Child(go, i == 0 ? "WhipLeft" : "WhipRight", new Vector2(s * side, 0f));
                        root.transform.localRotation = Quaternion.Euler(0f, 0f, s < 0f ? 180f : 0f);
                        // The lash has its own body, so that shots do not take it for the Lasher.
                        GameObject lash = Child(root, "Lash");
                        lash.layer = EnemyShot;
                        AddSprite(lash, tendril, EnemyOrder + 1);
                        var box = lash.AddComponent<BoxCollider2D>();
                        box.isTrigger = true;
                        box.size = new Vector2(whip.reach, whip.width);
                        box.offset = new Vector2(whip.reach / 2f, 0f);
                        AddKinematicBody(lash);
                        Set(lash.AddComponent<Hazard>(), ("damage", whip.damage));
                        root.SetActive(false);
                        roots[i] = root.transform;
                    }
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<WhipLash>(), ("config", whip), ("whips", roots), ("warnings", warnings));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Watcher: hovers high and sweeps a searchlight below it. If the light rests on the ship the alarm sounds
        /// and every machine above the ship fires at it at once. Shoot it first, or stay out of the light.
        /// </summary>
        static Enemy WatcherPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyWatcher", c =>
            {
                c.hitPoints = 20; c.fallSpeed = 4f; c.contactDamage = 2; c.specialCharge = 0.14f; c.gold = 34;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("WatcherHover", c =>
            {
                c.stopHeight = new Vector2(8.5f, 11f); c.brakeDistance = 3f; c.strafeAmplitude = 1.6f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 4.5f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.2f;
            });
            SearchlightConfig light = Data<SearchlightConfig>("WatcherLight", c =>
            {
                c.halfAngle = 12f; c.length = 18f; c.sweep = 45f; c.sweepPeriod = 4.5f; c.catchTime = 0.5f;
                c.alarmDelay = 0.35f; c.cooldown = 3.5f; c.maxShooters = 10; c.alarmBulletSpeed = 5.5f;
                c.alarmBulletDamage = 1;
            });
            light.alarmBullet = shot;
            EditorUtility.SetDirty(light);
            Sprite cone = ProceduralArt.LightCone(light.halfAngle, light.length);
            const float scale = 1.35f;
            return SectorTwo.Prefab("EnemyWatcher", Picture("enemy_watcher"), config, 0.45f * scale, 1.5f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject beam = Child(go, "Beam", new Vector2(0f, -0.15f));
                    SpriteRenderer picture = AddSprite(beam, cone, EnemyOrder - 3);
                    beam.SetActive(false);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<Searchlight>(), ("config", light), ("beam", beam.transform),
                        ("beamPicture", picture));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Reaper: hovers, its sickle blades glow, then it throws them at the ship: they loop out one to each side
        /// and come back, crossing the ship's path twice.
        /// </summary>
        static Enemy ReaperPrefab()
        {
            var config = Data<EnemyConfig>("EnemyReaper", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 40;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("ReaperHover", c =>
            {
                c.stopHeight = new Vector2(7.5f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 0.6f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var blades = Data<BladeConfig>("ReaperBlades", c =>
            {
                c.firstDelay = 1f; c.warnTime = 0.7f; c.flightTime = 2.4f; c.swing = 2.6f; c.maxReach = 13f;
                c.pause = 2.4f; c.spin = 900f; c.radius = 0.35f;
            });
            Sprite sickle = Picture("reaper_blade");
            Sprite glow = ProceduralArt.Glow("glow_reaper", 32, Hex("#B05AFF"));
            const float scale = 1.5f, bladeScale = 0.9f;
            Vector2[] tips = { new(-0.85f, 0.35f), new(0.85f, 0.35f) };
            return SectorTwo.Prefab("EnemyReaper", Picture("enemy_reaper"), config, 0.42f * scale, 1.7f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    var thrown = new Transform[2];
                    var glows = new GameObject[2];
                    for (int i = 0; i < 2; i++)
                    {
                        GameObject halo = Child(go, $"Glow{i}", tips[i]);
                        halo.transform.localScale = Vector3.one * 1.6f;
                        AddSprite(halo, glow, EnemyOrder - 1).color = new Color(1f, 1f, 1f, 0.8f);
                        halo.SetActive(false);
                        glows[i] = halo;
                        // Each blade has its own body, so that shots do not take it for the Reaper.
                        GameObject blade = Child(go, $"Blade{i}", tips[i]);
                        blade.layer = EnemyShot;
                        blade.transform.localScale = new Vector3(i == 0 ? -bladeScale : bladeScale, bladeScale, 1f);
                        AddSprite(blade, sickle, EnemyOrder + 1);
                        var circle = blade.AddComponent<CircleCollider2D>();
                        circle.isTrigger = true;
                        circle.radius = blades.radius / bladeScale;
                        AddKinematicBody(blade);
                        Set(blade.AddComponent<Hazard>(), ("damage", 1));
                        thrown[i] = blade.transform;
                    }
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<BladeThrower>(), ("config", blades), ("blades", thrown), ("glows", glows));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Lodestone: a magnet that hovers inside a field bending the ship's shots away from it. Shots need to be
        /// fired straight at its middle, or from close in. Fires rings.
        /// </summary>
        static Enemy LodestonePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyLodestone", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 40;
                c.firstShotDelay = 1.5f; c.shotInterval = 3f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4.2f; c.bulletDamage = 1; c.bulletCount = 8; c.bulletPrefab = shot;
                c.pattern = ShotPattern.Ring; c.ringTwist = 22f;
            });
            var hover = Data<HoverConfig>("LodestoneHover", c =>
            {
                c.stopHeight = new Vector2(6f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.4f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var magnet = Data<MagnetConfig>("LodestoneField", c => { c.radius = 3.2f; c.push = 90f; });
            Sprite circle = ProceduralArt.MagnetCircle(magnet.radius);
            const float scale = 1.4f;
            return SectorTwo.Prefab("EnemyLodestone", Picture("enemy_lodestone"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject field = Child(go, "Field");
                    AddSprite(field, circle, EnemyOrder - 3);
                    field.AddComponent<Spin>();
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<MagnetField>(), ("config", magnet));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>
        /// The Bellower: hovers, swells and roars. The roar's ring shoves the ship away as it passes, into whatever is
        /// behind it. Fires wide fans.
        /// </summary>
        static Enemy BellowerPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyBellower", c =>
            {
                c.hitPoints = 30; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.17f; c.gold = 44;
                c.firstShotDelay = 1.8f; c.shotInterval = 3f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4.8f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 60f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("BellowerHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0.8f;
                c.strafeFrequency = 0.35f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var roar = Data<RoarConfig>("BellowerRoar", c =>
            {
                c.firstDelay = 1.2f; c.windUp = 0.9f; c.pause = 4.5f; c.swell = 0.2f; c.ringSpeed = 9f; c.maxRadius = 14f;
                c.pushDistance = 1.8f; c.pushTime = 0.3f;
            });
            Sprite glow = ProceduralArt.Glow("glow_bellower", 48, Hex("#FFB070"));
            Sprite ringArt = ProceduralArt.RoarRing();
            const float scale = 1.5f;
            return SectorTwo.Prefab("EnemyBellower", Picture("enemy_bellower"), config, 0.47f * scale, 1.8f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject windUp = Child(go, "WindUp", new Vector2(0f, -0.3f));
                    windUp.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
                    AddSprite(windUp, glow, EnemyOrder + 2).color = new Color(1f, 1f, 1f, 0.75f);
                    windUp.SetActive(false);
                    GameObject ring = Child(go, "Roar");
                    SpriteRenderer ringPicture = AddSprite(ring, ringArt, EffectOrder);
                    ring.SetActive(false);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<RoarPush>(), ("config", roar), ("body", body.transform), ("warning", windUp),
                        ("ring", ring.transform), ("ringPicture", ringPicture));
                    SectorTwo.Shooter(go, warning);
                });
        }
    }
}
