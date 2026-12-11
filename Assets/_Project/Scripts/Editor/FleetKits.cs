using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds every Fleet plane's own parts onto the player ship (the dash, the slam ring, the cannon, the drones, the
    /// crystals...) and the <see cref="PlaneLoadout"/> that switches on only the flown plane's parts as a level starts.
    /// </summary>
    internal static class FleetKits
    {
        // Picture sizes, not balance.
        const int Afterimages = 4;
        const float DroneScale = 0.6f, CrystalScale = 0.55f;
        // Drawn over the energy shield's dome (the ship + 3), under the effects.
        const int OverShield = LevelBuilder.PlayerOrder + 4;
        static readonly Color AfterimageTint = new(1f, 0.45f, 0.3f, 0.6f);
        static readonly Color SlamTint = new(1f, 1f, 1f, 1f);

        internal sealed class Ship
        {
            public GameObject player;
            public SpriteRenderer body, outline;
            public GameObject[] heroOnly;
            public HeroWeapons.Kit hero;
            public Pools pools;
            public PlayerWeapon gun;
            public PowerLevel power;
            public PlayerHealth health;
            public PlayerMovement movement;
            public EnemySpawner spawner;
            public CameraShake shake;
            public UpgradeCatalog upgrades;
        }

        /// <summary>The most an upgrade can add (its top level), for parts that need room built for it.</summary>
        static int MostAdded(UpgradeCatalog upgrades, UpgradeStat stat)
        {
            UpgradeCatalog.Upgrade upgrade = upgrades.Find(stat);
            return upgrade == null ? 0 : Mathf.RoundToInt(upgrade.ValueAt(upgrade.MaxLevel));
        }

        struct Kit
        {
            public PlaneDefinition plane;
            public Behaviour[] parts;
            public GameObject[] objects;
            public MonoBehaviour special;
        }

        internal static PlaneLoadout Add(Ship s, FleetData.Set fleet)
        {
            GameObject player = s.player;
            var enemies = (LayerMask)(1 << LevelBuilder.EnemyShip);
            var shots = (LayerMask)(1 << LevelBuilder.EnemyShot);
            var motion = player.AddComponent<ShipVelocity>();
            var kits = new List<Kit>
            {
                new() { plane = fleet.hero, parts = new Behaviour[] { s.hero.cutters, s.hero.tail, s.hero.laser },
                    objects = s.heroOnly, special = s.hero.laser }
            };

            // ---- Red Comet: the Afterburner dash leaves fading copies of the ship (outside it, so they stay put).
            var trail = new GameObject("DashTrail");
            var images = new SpriteRenderer[Afterimages];
            for (int i = 0; i < images.Length; i++)
            {
                images[i] = LevelBuilder.AddSprite(LevelBuilder.Child(trail, "Afterimage"), s.body.sprite,
                    LevelBuilder.PlayerOrder - 5);
                images[i].color = AfterimageTint;
            }
            var dash = player.AddComponent<AfterburnerDash>();
            LevelBuilder.Set(dash, ("health", s.health), ("config", fleet.dash), ("movement", s.movement), ("weapon", s.gun),
                ("motion", motion), ("body", s.body), ("afterimages", images), ("enemies", enemies));
            kits.Add(new Kit { plane = fleet.comet, parts = new Behaviour[] { dash }, objects = new GameObject[0], special = dash });

            // ---- Thunder Hog: the slam's shock ring.
            SpriteRenderer ring = LevelBuilder.AddSprite(LevelBuilder.Child(player, "SlamRing"),
                FleetArt.SlamRing(fleet.slam.radius), LevelBuilder.EffectOrder);
            ring.color = SlamTint;
            var slam = player.AddComponent<ThunderSlam>();
            LevelBuilder.Set(slam, ("health", s.health), ("config", fleet.slam), ("weapon", s.gun), ("shake", s.shake),
                ("ring", ring), ("enemies", enemies), ("enemyShots", shots));
            kits.Add(new Kit { plane = fleet.hog, parts = new Behaviour[] { slam }, objects = new GameObject[0], special = slam });

            // ---- Iron Anvil: the cannon's glow on the nose, growing as it charges.
            GameObject glowObject = LevelBuilder.Child(player, "CannonGlow", new Vector2(0f, fleet.cannon.muzzleOffset - 0.2f));
            SpriteRenderer glow = LevelBuilder.AddSprite(glowObject,
                ProceduralArt.Glow("glow_anvil_cannon", 32, LevelBuilder.Hex("#5FE6FF")), LevelBuilder.PlayerOrder + 1);
            var cannon = player.AddComponent<ChargeCannon>();
            LevelBuilder.Set(cannon, ("config", fleet.cannon), ("pools", s.pools), ("weapon", s.gun), ("power", s.power),
                ("motion", motion), ("glow", glow));
            var surge = player.AddComponent<CannonSurge>();
            LevelBuilder.Set(surge, ("health", s.health), ("cannon", cannon));
            kits.Add(new Kit
            {
                plane = fleet.anvil, parts = new Behaviour[] { cannon, surge }, objects = new[] { glowObject }, special = surge
            });

            // ---- Hive: its drones fly on their own (outside the ship); the bay shows as many as it flies.
            var droneRoot = new GameObject("HiveDrones");
            Sprite droneArt = FleetArt.Part("drone");
            var drones = new Transform[fleet.drones.maxDrones + MostAdded(s.upgrades, UpgradeStat.DroneCount)];
            for (int i = 0; i < drones.Length; i++)
            {
                GameObject drone = LevelBuilder.Child(droneRoot, "Drone");
                drone.transform.localScale = Vector3.one * DroneScale;
                LevelBuilder.AddSprite(drone, droneArt, OverShield);
                drone.SetActive(false);
                drones[i] = drone.transform;
            }
            var bay = player.AddComponent<DroneBay>();
            LevelBuilder.Set(bay, ("config", fleet.drones), ("weapon", s.gun), ("power", s.power), ("spawner", s.spawner),
                ("drones", drones));
            var swarm = player.AddComponent<DroneSwarm>();
            LevelBuilder.Set(swarm, ("health", s.health), ("config", fleet.drones), ("pools", s.pools), ("weapon", s.gun),
                ("spawner", s.spawner));
            kits.Add(new Kit { plane = fleet.hive, parts = new Behaviour[] { bay, swarm }, objects = new GameObject[0], special = swarm });

            // ---- Ruby Prism: three crystals circling the ship.
            Sprite crystalArt = FleetArt.Part("crystal");
            var crystals = new Transform[fleet.crystals.crystals + MostAdded(s.upgrades, UpgradeStat.CrystalCount)];
            var crystalObjects = new GameObject[crystals.Length];
            for (int i = 0; i < crystals.Length; i++)
            {
                GameObject crystal = LevelBuilder.Child(player, "Crystal");
                crystal.transform.localScale = Vector3.one * CrystalScale;
                LevelBuilder.AddSprite(crystal, crystalArt, OverShield);
                crystals[i] = crystal.transform;
                crystalObjects[i] = crystal;
            }
            var orbit = player.AddComponent<CrystalOrbit>();
            LevelBuilder.Set(orbit, ("config", fleet.crystals), ("crystals", crystals), ("enemyShots", shots));
            var burst = player.AddComponent<PrismBurst>();
            LevelBuilder.Set(burst, ("health", s.health), ("orbit", orbit), ("pools", s.pools), ("weapon", s.gun),
                ("spawner", s.spawner));
            kits.Add(new Kit { plane = fleet.prism, parts = new Behaviour[] { orbit, burst }, objects = crystalObjects, special = burst });

            // ---- Each ship's own upgrades, given to its parts as a level starts.
            LevelBuilder.Set(player.AddComponent<PlaneUpgrades>(), ("catalog", s.upgrades), ("weapon", s.gun),
                ("laser", s.hero.laser), ("cutters", s.hero.cutters), ("tail", s.hero.tail), ("dash", dash),
                ("slam", slam), ("cannon", cannon), ("bay", bay), ("swarm", swarm), ("orbit", orbit), ("burst", burst));

            // ---- The loadout: first of all the ship's parts to wake.
            var loadout = player.AddComponent<PlaneLoadout>();
            LevelBuilder.Set(loadout, ("catalog", fleet.catalog), ("frames", player.GetComponent<HeroFrames>()),
                ("outline", s.outline.GetComponent<OutlineFrames>()), ("gun", s.gun), ("power", s.power), ("health", s.health));
            var serialized = new SerializedObject(loadout);
            SerializedProperty list = serialized.FindProperty("kits");
            list.arraySize = kits.Count;
            for (int i = 0; i < kits.Count; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("plane").objectReferenceValue = kits[i].plane;
                entry.FindPropertyRelative("special").objectReferenceValue = kits[i].special;
                Fill(entry.FindPropertyRelative("parts"), kits[i].parts);
                Fill(entry.FindPropertyRelative("objects"), kits[i].objects);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return loadout;
        }

        static void Fill(SerializedProperty array, Object[] items)
        {
            array.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
