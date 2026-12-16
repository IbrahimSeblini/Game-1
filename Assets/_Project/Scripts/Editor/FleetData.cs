using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The Fleet's data (owner, 2026-12-11): the plane catalog (larva2000 first, then the five planes to buy with
    /// gold), each plane's main gun and its special's settings. Balance values are written only when an asset is first
    /// made (the owner tunes them in Data/Planes); pictures, shots and names are refreshed on every build.
    /// </summary>
    internal static class FleetData
    {
        internal const string CatalogPath = LevelBuilder.Root + "/Data/Planes/PlaneCatalog.asset";
        // Shot pictures drawn a little larger on screen; hit boxes match what is drawn.
        const float SlugScale = 1.2f;

        internal sealed class Set
        {
            public PlaneCatalog catalog;
            public PlaneDefinition hero, comet, hog, anvil, hive, prism;
            public AfterburnerConfig dash;
            public SlamConfig slam;
            public ChargeCannonConfig cannon;
            public DroneBayConfig drones;
            public CrystalOrbitConfig crystals;
        }

        static WeaponConfig.Barrel B(float x, float y, float angle = 0f) => new() { offset = new Vector2(x, y), angle = angle };
        static WeaponConfig.Stage S(params WeaponConfig.Barrel[] barrels) => new() { barrels = barrels };

        static T Data<T>(string name, System.Action<T> init) where T : ScriptableObject
        {
            if (!AssetDatabase.IsValidFolder(LevelBuilder.Root + "/Data/Planes"))
                AssetDatabase.CreateFolder(LevelBuilder.Root + "/Data", "Planes");
            return LevelBuilder.Data("Planes/" + name, init);
        }

        internal static Set Build(HeroArt.Frames hero, Sprite laserIcon)
        {
            var set = new Set();

            // ---- Shots
            Bullet needle = LevelBuilder.BulletPrefab("PlayerCometNeedle", FleetArt.Needle(), false, box: new Vector2(0.14f, 0.6f));
            Bullet pellet = LevelBuilder.BulletPrefab("PlayerHogPellet", FleetArt.Pellet(), false, box: new Vector2(0.28f, 0.28f));
            Bullet bolt = LevelBuilder.BulletPrefab("PlayerHiveBolt", FleetArt.Bolt(), false, box: new Vector2(0.18f, 0.38f));
            Sprite shardArt = FleetArt.Shard();
            Bullet shard = LevelBuilder.BulletPrefab("PlayerPrismShard", shardArt, false, box: new Vector2(0.24f, 0.44f));
            Bullet homingShard = LevelBuilder.BulletPrefab("PlayerPrismHoming", shardArt, false, box: new Vector2(0.24f, 0.44f),
                extra: go => go.AddComponent<SeekerMissile>());
            Bullet slug = LevelBuilder.BulletPrefab("PlayerAnvilSlug", FleetArt.Slug(), false,
                box: new Vector2(0.4f, 0.75f), scale: SlugScale);
            Bullet mini = LevelBuilder.BulletPrefab("PlayerHiveMini", FleetArt.Part("drone_mini"), false,
                box: new Vector2(0.5f, 0.5f), scale: 0.45f, extra: go => go.AddComponent<SeekerMissile>());
            Bullet heroBullet = AssetDatabase.LoadAssetAtPath<Bullet>(LevelBuilder.Root + "/Prefabs/PlayerBullet.prefab");

            // ---- Guns (the Weapon tab of the hangar boosts every one)
            WeaponConfig cometGun = Data<WeaponConfig>("GunComet", c =>
            {
                // Fast needles in tight lines: aim matters; each needle goes through one enemy.
                c.shotsPerSecond = 12f; c.bulletSpeed = 30f; c.damage = 1; c.muzzleOffset = 1.4f; c.prewarm = 120;
                c.pierce = 1; c.range = 0f; c.standardLevels = 5; c.criticalMultiplier = 2f;
                c.stages = new[]
                {
                    S(B(0f, 0f)), S(B(-0.2f, 0f), B(0.2f, 0f)), S(B(-0.3f, 0f), B(0f, 0.1f), B(0.3f, 0f)),
                    S(B(-0.35f, 0f, -3f), B(0f, 0.1f), B(0.35f, 0f, 3f)),
                    S(B(-0.45f, 0f, -3f), B(-0.15f, 0.1f), B(0.15f, 0.1f), B(0.45f, 0f, 3f)),
                    S(B(-0.5f, 0f, -4f), B(-0.2f, 0.1f), B(0.2f, 0.1f), B(0.5f, 0f, 4f), B(0f, 0.15f)),
                    S(B(-0.6f, 0f, -5f), B(-0.3f, 0.1f, -2f), B(0f, 0.15f), B(0.3f, 0.1f, 2f), B(0.6f, 0f, 5f),
                        B(-0.15f, 0.1f), B(0.15f, 0.1f))
                };
            });
            WeaponConfig hogGun = Data<WeaponConfig>("GunHog", c =>
            {
                // Wide blasts of heavy pellets that fade after a short reach: get close.
                // Balanced by the fleet bot (2026-12-11): tighter fans and harder pellets, so it can kill up close.
                c.shotsPerSecond = 4.5f; c.bulletSpeed = 17f; c.damage = 3; c.muzzleOffset = 1.2f; c.prewarm = 90;
                c.pierce = 0; c.range = 10f; c.standardLevels = 5; c.criticalMultiplier = 2f;
                c.stages = new[] { Fan(4, 24f), Fan(5, 28f), Fan(6, 32f), Fan(7, 36f), Fan(8, 40f), Fan(9, 44f), Fan(10, 48f) };
            });
            WeaponConfig anvilGun = Data<WeaponConfig>("GunAnvil", c =>
            {
                // The pilot's small gun between cannon shots.
                c.shotsPerSecond = 5f; c.bulletSpeed = 22f; c.damage = 1; c.muzzleOffset = 1f; c.prewarm = 60;
                c.standardLevels = 5; c.criticalMultiplier = 2f;
                c.stages = new[]
                {
                    S(B(0f, 0f)), S(B(0f, 0f)), S(B(-0.25f, 0f), B(0.25f, 0f)), S(B(-0.25f, 0f), B(0.25f, 0f)),
                    S(B(-0.3f, 0f, -4f), B(0f, 0.1f), B(0.3f, 0f, 4f)), S(B(-0.3f, 0f, -4f), B(0f, 0.1f), B(0.3f, 0f, 4f)),
                    S(B(-0.45f, 0f, -6f), B(-0.15f, 0.1f), B(0.15f, 0.1f), B(0.45f, 0f, 6f))
                };
            });
            WeaponConfig hiveGun = Data<WeaponConfig>("GunHive", c =>
            {
                // A weak twin gun: the drones do the real work.
                c.shotsPerSecond = 6f; c.bulletSpeed = 22f; c.damage = 1; c.muzzleOffset = 1.1f; c.prewarm = 80;
                c.standardLevels = 5; c.criticalMultiplier = 2f;
                c.stages = new[]
                {
                    S(B(-0.25f, 0f), B(0.25f, 0f)), S(B(-0.25f, 0f), B(0.25f, 0f)),
                    S(B(-0.3f, 0f), B(0f, 0.1f), B(0.3f, 0f)), S(B(-0.3f, 0f), B(0f, 0.1f), B(0.3f, 0f)),
                    S(B(-0.45f, 0f, -4f), B(-0.15f, 0.1f), B(0.15f, 0.1f), B(0.45f, 0f, 4f)),
                    S(B(-0.45f, 0f, -4f), B(-0.15f, 0.1f), B(0.15f, 0.1f), B(0.45f, 0f, 4f)),
                    S(B(-0.6f, 0f, -6f), B(-0.3f, 0.1f), B(0f, 0.15f), B(0.3f, 0.1f), B(0.6f, 0f, 6f))
                };
            });
            WeaponConfig prismGun = Data<WeaponConfig>("GunPrism", c =>
            {
                // A fan of crystal shards: covers the screen, softer on one target.
                c.shotsPerSecond = 6f; c.bulletSpeed = 20f; c.damage = 1; c.muzzleOffset = 1.1f; c.prewarm = 140;
                c.standardLevels = 5; c.criticalMultiplier = 2f;
                c.stages = new[] { Fan(3, 30f), Fan(3, 24f), Fan(5, 44f), Fan(5, 36f), Fan(7, 54f), Fan(7, 48f), Fan(9, 64f) };
            });
            Assign(cometGun, needle);
            Assign(hogGun, pellet);
            Assign(anvilGun, heroBullet);
            Assign(hiveGun, bolt);
            Assign(prismGun, shard);

            // ---- Specials
            set.dash = Data<AfterburnerConfig>("SpecialAfterburner", c =>
            {
                c.distance = 5f; c.duration = 0.2f; c.cooldown = 4f; c.damage = 10f; c.hitRadius = 0.9f;
                c.minimumSpeed = 0.5f; c.afterimageLife = 0.3f; c.afterimageAlpha = 0.6f;
            });
            set.slam = Data<SlamConfig>("SpecialSlam", c =>
            {
                c.radius = 5f; c.damage = 12f; c.cooldown = 12f; c.ringTime = 0.35f; c.shake = 0.25f;
            });
            set.cannon = Data<ChargeCannonConfig>("SpecialChargeCannon", c =>
            {
                c.prewarm = 8; c.chargeTime = 1.4f; c.stillChargeScale = 2f; c.stillSpeed = 0.5f; c.damage = 12f;
                c.damagePerPower = 0.1f; c.pierce = 99; c.speed = 15f; c.muzzleOffset = 1.3f; c.glowScale = 1.4f;
                c.surgeDuration = 4f; c.surgeInterval = 0.3f; c.surgeCooldown = 20f;
            });
            set.drones = Data<DroneBayConfig>("SpecialDroneBay", c =>
            {
                c.minDrones = 2; c.maxDrones = 4; c.powerPerDrone = 2; c.orbitRadius = 1.95f; c.orbitSpeed = 120f;
                c.attackRange = 7f; c.flySpeed = 16f; c.damage = 4f; c.strikeDistance = 0.4f; c.rest = 0.55f; c.spin = 180f;
                c.prewarm = 24; c.swarmCount = 12; c.swarmDamage = 6f; c.swarmSpeed = 11f; c.swarmTurnRate = 420f;
                c.swarmCooldown = 18f; c.targetArea = new Vector2(7.5f, 13.3f);
            });
            set.crystals = Data<CrystalOrbitConfig>("SpecialCrystalOrbit", c =>
            {
                c.crystals = 3; c.orbitRadius = 1.95f; c.orbitSpeed = 150f; c.catchRadius = 0.4f; c.maxStored = 60; c.spin = 90f;
                c.prewarm = 60; c.burstMinimum = 8; c.shardDamage = 3f; c.shardSpeed = 13f; c.shardTurnRate = 360f;
                c.burstCooldown = 8f; c.targetArea = new Vector2(7.5f, 13.3f);
            });
            set.cannon.slugPrefab = slug;
            set.drones.miniPrefab = mini;
            set.crystals.shardPrefab = homingShard;
            foreach (Object o in new Object[] { set.cannon, set.drones, set.crystals }) EditorUtility.SetDirty(o);

            // ---- Planes (owner's pilots and art picks; prices are tunable)
            set.hero = Plane("larva2000", p =>
            {
                p.price = 0; p.speedScale = 1f; p.health = 0; p.hitboxScale = 1f;
                p.speedBar = 3; p.armourBar = 3; p.firepowerBar = 4;
            });
            Name(set.hero, "larva2000", "", "The last guardian machine of Planet Fleed: Falcon Beam, Crescent Cutters and tail missiles.",
                "Disc Laser", "Twin beams from the side discs for a few seconds.", "LASER", laserIcon);
            set.hero.gun = null;
            set.hero.level = hero.level;
            Pictures(set.hero, null);

            set.comet = Plane("comet", p =>
            {
                p.price = 15000; p.speedScale = 1.35f; p.health = -1; p.hitboxScale = 0.75f;
                p.speedBar = 5; p.armourBar = 1; p.firepowerBar = 3;
            });
            Name(set.comet, "Red Comet", "Ibrahim", "The fastest ship, with the smallest hitbox and the least armour. Rapid needles go through an enemy.",
                "Afterburner Dash", "Dash the way you're flying. Nothing can hit you, and you burn every enemy you pass through.", "DASH",
                FleetArt.Part("icon_dash"));

            set.hog = Plane("hog", p =>
            {
                p.price = 20000; p.speedScale = 0.8f; p.health = 2; p.hitboxScale = 1.15f;
                p.speedBar = 2; p.armourBar = 5; p.firepowerBar = 4;
            });
            Name(set.hog, "Thunder Hog", "Abou Hmed", "Slow and heavily armoured. Wide blasts of heavy pellets, strongest up close and short in reach.",
                "Shockwave Slam", "A shock ring that hits every enemy near you and wipes their bullets away.", "SLAM",
                FleetArt.Part("icon_slam"));

            set.prism = Plane("prism", p =>
            {
                p.price = 30000; p.speedScale = 1f; p.health = 0; p.hitboxScale = 1f;
                p.speedBar = 3; p.armourBar = 3; p.firepowerBar = 3;
            });
            Name(set.prism, "Ruby Prism", "Bariaa", "A fan of crystal shards. Three crystals circle the ship and catch the enemy bullets they touch.",
                "Prism Burst", "Every caught bullet flies back as a homing shard (needs 8).", "BURST",
                FleetArt.Part("icon_burst"));

            set.anvil = Plane("anvil", p =>
            {
                p.price = 40000; p.speedScale = 0.85f; p.health = 1; p.hitboxScale = 1f;
                p.speedBar = 2; p.armourBar = 4; p.firepowerBar = 5;
            });
            Name(set.anvil, "Iron Anvil", "Abou el Wiss", "A heavy cannon charges by itself (twice as fast when you hold still) and its slug goes through a whole line.",
                "Overcharge", "For a few seconds the cannon fires slug after slug.", "SURGE",
                FleetArt.Part("icon_surge"));

            set.hive = Plane("hive", p =>
            {
                p.price = 50000; p.speedScale = 1f; p.health = 0; p.hitboxScale = 1f;
                p.speedBar = 3; p.armourBar = 3; p.firepowerBar = 3;
            });
            Name(set.hive, "Hive", "Aryss", "A weak twin gun, but 2 to 4 drones (more with power) dart at enemies and come back.",
                "Swarm", "A dozen mini-drones burst out, each hunting a different enemy.", "SWARM",
                FleetArt.Part("icon_swarm"));

            set.comet.gun = cometGun;
            set.hog.gun = hogGun;
            set.prism.gun = prismGun;
            set.anvil.gun = anvilGun;
            set.hive.gun = hiveGun;
            foreach (PlaneDefinition p in new[] { set.comet, set.hog, set.prism, set.anvil, set.hive })
                Pictures(p, FleetArt.Load(p.id));
            // Owner 2026-12-16: the Red Comet's "left" pictures lean its nose right (drawn the other way from the
            // rest), so it turned the wrong way. Its left and right poses are swapped.
            (set.comet.halfLeft, set.comet.halfRight) = (set.comet.halfRight, set.comet.halfLeft);
            (set.comet.fullLeft, set.comet.fullRight) = (set.comet.fullRight, set.comet.fullLeft);

            set.catalog = Data<PlaneCatalog>("PlaneCatalog", c => { });
            set.catalog.planes = new[] { set.hero, set.comet, set.hog, set.prism, set.anvil, set.hive };
            EditorUtility.SetDirty(set.catalog);
            return set;
        }

        /// <summary>Shots spread evenly over <paramref name="spread"/> degrees.</summary>
        static WeaponConfig.Stage Fan(int count, float spread)
        {
            var barrels = new WeaponConfig.Barrel[count];
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : i / (count - 1f);
                barrels[i] = B(Mathf.Lerp(-0.4f, 0.4f, t), 0f, Mathf.Lerp(-spread / 2f, spread / 2f, t));
            }
            return S(barrels);
        }

        static void Assign(WeaponConfig gun, Bullet shot)
        {
            gun.bulletPrefab = shot;
            EditorUtility.SetDirty(gun);
        }

        static PlaneDefinition Plane(string id, System.Action<PlaneDefinition> balance)
        {
            PlaneDefinition plane = Data<PlaneDefinition>("Plane_" + id, balance);
            plane.id = id;
            return plane;
        }

        static void Name(PlaneDefinition p, string title, string pilot, string style, string special, string specialText,
            string label, Sprite icon)
        {
            p.title = title; p.pilot = pilot; p.style = style; p.specialName = special; p.specialText = specialText;
            p.specialLabel = label; p.specialIcon = icon;
        }

        static void Pictures(PlaneDefinition p, FleetArt.Frames frames)
        {
            if (frames != null)
            {
                p.level = frames.level; p.halfLeft = frames.halfLeft; p.fullLeft = frames.fullLeft;
                p.halfRight = frames.halfRight; p.fullRight = frames.fullRight;
                p.allFrames = frames.All; p.outlines = frames.outlines;
            }
            else
            {
                p.halfLeft = p.fullLeft = p.halfRight = p.fullRight = p.allFrames = p.outlines = new Sprite[0];
            }
            EditorUtility.SetDirty(p);
        }
    }
}
