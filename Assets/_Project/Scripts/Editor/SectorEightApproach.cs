using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;

namespace Game.EditorTools
{
    /// <summary>
    /// The Guard ships of level 39, the throne approach: Dreadnought, Carrier, Serpent, Zealot and Spire, and the
    /// Swarmer, the melee drone of the swarm that fills levels 39 and 40 (owner).
    /// </summary>
    public static partial class SectorEight
    {
        /// <summary>
        /// The Swarmer: a small ram drone. Swarms of them dive at the ship, turning only so fast, and fly on past;
        /// one that rams the ship hurts it a little and breaks. One hit or two destroys it.
        /// </summary>
        static Enemy SwarmerPrefab()
        {
            var config = Data<EnemyConfig>("EnemySwarmer", c =>
            {
                c.hitPoints = 1; c.fallSpeed = 4.6f; c.contactDamage = 1; c.specialCharge = 0.02f; c.gold = 3;
                c.bulletPrefab = null;
            });
            var swarm = Data<SwarmConfig>("SwarmerDive", c =>
            {
                c.speed = 4.6f; c.speedSpread = 0.18f; c.turnRate = 75f; c.commitHeight = 2.2f; c.prewarm = 45;
            });
            Sprite[] frames = HdFrames("enemy_swarmer", 8, 1.3f);
            return SectorTwo.Prefab("EnemySwarmer", frames[0], config, 0.36f, 0.8f, (go, body, _) =>
            {
                Animate(body, frames, 12f);
                Set(go.AddComponent<SwarmDive>(), ("config", swarm));
                go.AddComponent<RamBurst>();
            });
        }

        /// <summary>
        /// The Zealot: falls in, a line locks from its ram spike onto the ship, then it rams down the line and breaks
        /// on whatever it hits. Shot down close to the ship, it bursts into a ring of shots.
        /// </summary>
        static Enemy ZealotPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyZealot", c =>
            {
                c.hitPoints = 10; c.fallSpeed = 4.5f; c.contactDamage = 2; c.specialCharge = 0.08f; c.gold = 18;
                c.bulletPrefab = null;
            });
            var dive = Data<DiverConfig>("ZealotDive", c => { c.aimHeight = 6.5f; c.warnTime = 0.7f; c.diveSpeed = 13f; });
            ShardBurstConfig burst = Data<ShardBurstConfig>("ZealotBurst", c =>
            {
                c.shards = 8; c.shardSpeed = 4.2f; c.shardDamage = 1; c.onlyWithin = 3.5f;
            });
            burst.bulletPrefab = shot;
            EditorUtility.SetDirty(burst);
            const float units = 1.8f, lockLength = 16f;
            Sprite[] frames = HdFrames("enemy_zealot", 8, units);
            Sprite line = ProceduralArt.WarningColumn("warning_lock", 0.3f, lockLength);
            // The ram spike's tip, 56 pixels below the picture's middle.
            const float tip = 56f * units / 128f;
            return SectorTwo.Prefab("EnemyZealot", frames[0], config, 0.5f, 1.2f, (go, body, _) =>
            {
                Animate(body, frames, 12f);
                // The lock-on line hangs from its spike; it turns with the Zealot, so it points down the ram.
                GameObject lockOn = Child(go, "LockLine", new Vector2(0f, -tip - lockLength / 2f));
                AddSprite(lockOn, line, EnemyOrder - 3);
                lockOn.SetActive(false);
                Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", lockOn));
                Set(go.AddComponent<ShardBurst>(), ("config", burst));
                go.AddComponent<RamBurst>();
            });
        }

        /// <summary>
        /// The Dreadnought: a heavy cruiser. Its three turret pods are machines of their own that turn and fire fans;
        /// the hull is armoured until all three are shot off (a burnt crater is left), then its spine can be hit.
        /// </summary>
        static Enemy DreadnoughtPrefab(Bullet shot)
        {
            // 256-pixel pictures, 40 pixels to a unit: the hull is about 2.9 units wide and 4.5 long.
            const float ppu = 40f, units = 128f / ppu;
            var podConfig = Data<EnemyConfig>("EnemyDreadPod", c =>
            {
                c.hitPoints = 14; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.08f; c.gold = 20;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.8f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 30f;
                c.pattern = ShotPattern.Aimed; c.bulletPrefab = shot;
            });
            podConfig.bulletPrefab = shot;
            EditorUtility.SetDirty(podConfig);
            Sprite podPicture = ProceduralArt.Load($"{Art}/Sprites/dread_pod.png", pixelsPerUnit: ppu);
            Sprite crater = ProceduralArt.Load($"{Art}/Sprites/dread_socket.png", pixelsPerUnit: ppu);
            Enemy pod = SectorTwo.Prefab("EnemyDreadPod", podPicture, podConfig, 0.42f, 1f, (go, body, warning) =>
            {
                // Over the hull, its edge too.
                body.sortingOrder = EnemyOrder + 3;
                Transform edge = body.transform.Find("Outline");
                if (edge != null) edge.GetComponent<SpriteRenderer>().sortingOrder = EnemyOrder + 2;
                warning.transform.localPosition = new Vector3(0f, -0.55f, 0f);
                Set(go.AddComponent<AimTurret>(), ("turret", body.transform));
                SectorTwo.Shooter(go, warning);
            });
            var hull = Data<EnemyConfig>("EnemyDreadnought", c =>
            {
                c.hitPoints = 80; c.fallSpeed = 3f; c.contactDamage = 4; c.specialCharge = 0.3f; c.gold = 90;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("DreadnoughtHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9f); c.brakeDistance = 3.5f; c.strafeAmplitude = 0.5f;
                c.strafeFrequency = 0.2f; c.maxCentreX = 3f; c.stayTime = 16f; c.leaveSpeed = 3f; c.leaveSink = 0.3f;
            });
            TurretMountConfig mounts = Data<TurretMountConfig>("DreadnoughtPods", c => c.armouredWhilePods = true);
            // Tied to the picture: the pods' middles at x 128, y 77, 121 and 165 of the 256-pixel hull.
            mounts.mounts = new[] { new Vector2(0f, 51f / ppu), new Vector2(0f, 7f / ppu), new Vector2(0f, -37f / ppu) };
            mounts.pod = pod;
            EditorUtility.SetDirty(mounts);
            Sprite[] frames = HdFrames("enemy_dreadnought", 8, units);
            return SectorTwo.Prefab("EnemyDreadnought", frames[0], hull, 0.6f, 2.6f, (go, body, _) =>
            {
                Animate(body, frames, 8f);
                var sockets = new GameObject[mounts.mounts.Length];
                for (int i = 0; i < sockets.Length; i++)
                {
                    sockets[i] = Child(go, $"Crater{i}", mounts.mounts[i]);
                    AddSprite(sockets[i], crater, EnemyOrder + 1);
                    sockets[i].SetActive(false);
                }
                // Its spine (under the pods) is hit only once they are gone; its flanks always take the shots.
                var core = go.GetComponent<CircleCollider2D>();
                var spine = go.AddComponent<BoxCollider2D>();
                spine.isTrigger = true;
                spine.size = new Vector2(0.85f, 3.2f);
                spine.offset = new Vector2(0f, 0.15f);
                foreach (float side in new[] { -1f, 1f })
                {
                    var flank = go.AddComponent<BoxCollider2D>();
                    flank.isTrigger = true;
                    flank.size = new Vector2(1f, 4f);
                    flank.offset = new Vector2(side * 0.95f, -0.1f);
                }
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<TurretMounts>(), ("config", mounts), ("sockets", sockets),
                    ("spine", new Collider2D[] { core, spine }));
            });
        }

        /// <summary>
        /// The Carrier: holds high and launches Swarmers from the hangar decks on its sides, one deck then the other;
        /// the deck's lights flash before each launch. Destroy it to stop the flow. It holds back while 30 Swarmers (its
        /// own and the level's) are already out.
        /// </summary>
        static Enemy CarrierPrefab(Enemy swarmer)
        {
            const float ppu = 40f, units = 128f / ppu;
            var config = Data<EnemyConfig>("EnemyCarrier", c =>
            {
                c.hitPoints = 60; c.fallSpeed = 3f; c.contactDamage = 4; c.specialCharge = 0.25f; c.gold = 70;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("CarrierHover", c =>
            {
                c.stopHeight = new Vector2(8.5f, 10.5f); c.brakeDistance = 3.5f; c.strafeAmplitude = 0.6f;
                c.strafeFrequency = 0.2f; c.maxCentreX = 3f; c.stayTime = 15f; c.leaveSpeed = 3f; c.leaveSink = 0.3f;
            });
            // The hangar decks, 40 pixels either side of the middle of the 256-pixel picture.
            var bays = new[] { new Vector2(-40f / ppu, -0.1f), new Vector2(40f / ppu, -0.1f) };
            var launchers = new LauncherConfig[2];
            for (int i = 0; i < 2; i++)
            {
                int side = i;
                launchers[i] = Data<LauncherConfig>(i == 0 ? "CarrierDeckLeft" : "CarrierDeckRight", c =>
                {
                    c.firstDelay = 1.2f + side * 1.1f; c.interval = 2.2f; c.telegraphTime = 0.5f; c.perLaunch = 3;
                    c.spacing = 0.45f; c.maxAlive = 30;
                });
                launchers[i].launched = swarmer;
                launchers[i].bay = bays[i];
                EditorUtility.SetDirty(launchers[i]);
            }
            Sprite[] frames = HdFrames("enemy_carrier", 8, units);
            Sprite glow = ProceduralArt.Glow("glow_throne", 32, Hex("#B6FF3A"));
            return SectorTwo.Prefab("EnemyCarrier", frames[0], config, 1.5f, 2.4f, (go, body, _) =>
            {
                Animate(body, frames, 8f);
                for (int i = 0; i < 2; i++)
                {
                    GameObject lights = Child(go, $"DeckLights{i}", bays[i]);
                    lights.transform.localScale = Vector3.one * 1.6f;
                    AddSprite(lights, glow, EnemyOrder + 2).color = new Color(1f, 1f, 1f, 0.8f);
                    lights.SetActive(false);
                    Set(go.AddComponent<Launcher>(), ("config", launchers[i]), ("warning", lights));
                }
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>The Serpent: a coiled machine-snake that spits two streams of lime shots that weave as they fly.</summary>
        static Enemy SerpentPrefab()
        {
            var motion = Data<ShotMotionConfig>("SerpentShotMotion", c => { c.amplitude = 0.8f; c.frequency = 1.2f; });
            Bullet wavy = MovingShot<WavyShot>("SerpentShot", ProceduralArt.ThroneBullet(), 0.12f, motion);
            var config = Data<EnemyConfig>("EnemySerpent", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 42;
                c.firstShotDelay = 1.2f; c.shotInterval = 3f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4.4f; c.bulletDamage = 1; c.bulletCount = 2; c.spreadAngle = 50f;
                c.burstCount = 6; c.burstGap = 0.12f; c.pattern = ShotPattern.Aimed;
            });
            config.bulletPrefab = wavy;
            EditorUtility.SetDirty(config);
            var hover = Data<HoverConfig>("SerpentHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 1.4f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            const float units = 2.1f;
            Sprite[] frames = HdFrames("enemy_serpent", 8, units);
            return SectorTwo.Prefab("EnemySerpent", frames[0], config, 0.7f, 1.7f, (go, body, warning) =>
            {
                Animate(body, frames);
                // The orb glows in its jaws, at the bottom of the coil.
                warning.transform.localPosition = new Vector3(0f, -44f * units / 128f, 0f);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                SectorTwo.Shooter(go, warning);
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Spire: a palace turret on a crystal rock, risen from the city below; it holds low and turns, spraying a
        /// turning ring of shots.
        /// </summary>
        static Enemy SpirePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemySpire", c =>
            {
                c.hitPoints = 34; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.18f; c.gold = 48;
                c.firstShotDelay = 1.2f; c.shotInterval = 1.7f; c.telegraphTime = 0.3f;
                c.bulletSpeed = 3.1f; c.bulletDamage = 1; c.bulletCount = 6; c.ringTwist = 13f;
                c.pattern = ShotPattern.Ring; c.bulletPrefab = shot;
            });
            config.bulletPrefab = shot;
            EditorUtility.SetDirty(config);
            var hover = Data<HoverConfig>("SpireHover", c =>
            {
                c.stopHeight = new Vector2(4.5f, 7.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0.4f;
                c.strafeFrequency = 0.2f; c.maxCentreX = 4.5f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            Sprite[] frames = HdFrames("enemy_spire", 8, 2f);
            return SectorTwo.Prefab("EnemySpire", frames[0], config, 0.7f, 1.7f, (go, body, warning) =>
            {
                Animate(body, frames);
                warning.transform.localPosition = new Vector3(0f, 0.2f, 0f);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                SectorTwo.Shooter(go, warning);
                SectorTwo.Bob(go, body);
            });
        }
    }
}
