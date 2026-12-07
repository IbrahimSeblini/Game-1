using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;
using Serpent = Game.EditorTools.SectorThree.Serpent;

namespace Game.EditorTools
{
    /// <summary>
    /// The second half of the saucer fleet and its levels: Blinker, Hatcher and Probe (level 23), Bulwark, Orbiter and
    /// the laser Gate (level 24).
    /// </summary>
    public static partial class SectorFive
    {
        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>The Blinker: jumps to a marked spot, fires a ring, jumps again, three times.</summary>
        static Enemy BlinkerPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyBlinker", c =>
            {
                c.hitPoints = 14; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.13f; c.gold = 30;
                c.bulletPrefab = null;
            });
            PhantomConfig blink = Data<PhantomConfig>("BlinkerBlink", c =>
            {
                c.hiddenTime = 0.8f; c.fadeTime = 0.35f; c.solidTime = 2f; c.shotDelay = 0.9f; c.appearances = 3;
                c.maxX = 5.5f; c.height = new Vector2(2f, 9.5f); c.leaveSpeed = 8f;
                // A full ring: twelve shots, 30 degrees apart.
                c.shards = 12; c.spreadAngle = 330f; c.shardSpeed = 4.4f; c.shardDamage = 1;
            });
            blink.shardPrefab = shot;
            EditorUtility.SetDirty(blink);
            Sprite shine = ProceduralArt.Glow("glow_blinker", 32, Hex("#FF9A3C"));
            const float scale = 1.25f;
            return SectorTwo.Prefab("EnemyBlinker", SectorTwo.Picture("enemy_blinker"), config, 0.45f * scale, 1.3f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject glint = Child(go, "Glint");
                    glint.transform.localScale = Vector3.one * 1.6f;
                    SpriteRenderer glintSprite = AddSprite(glint, shine, EnemyOrder + 1);
                    glintSprite.color = new Color(1f, 1f, 1f, 0.7f);
                    Set(glint.AddComponent<Flicker>(), ("targets", new[] { glintSprite }), ("amount", 0.4f),
                        ("speed", 14f));
                    SpriteRenderer[] pictures =
                    {
                        body, body.transform.Find("Outline").GetComponent<SpriteRenderer>(),
                        go.transform.Find("Shadow").GetComponent<SpriteRenderer>()
                    };
                    Set(go.AddComponent<PhantomBlink>(), ("config", blink), ("pictures", pictures), ("glint", glint));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The Hatcher: a fat carrier saucer that breaks open into three Disklets.</summary>
        static Enemy HatcherPrefab(Bullet shot, Enemy disklet, bool escort = false)
        {
            var config = Data<EnemyConfig>("EnemyHatcher", c =>
            {
                c.hitPoints = 20; c.fallSpeed = 3.6f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 26;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.4f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4.8f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 60f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("HatcherHover" + Tag(escort), c =>
            {
                c.stopHeight = new Vector2(6.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 1f;
                c.strafeFrequency = 0.6f; c.maxCentreX = 4.5f; c.stayTime = 9f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
                if (escort) c.stopHeight = EscortStop;
            });
            SplitConfig hatch = SectorTwo.Split("HatcherBrood", disklet, 3, 1.4f, 0f);
            const float scale = 1.5f;
            return SectorTwo.Prefab("EnemyHatcher" + Tag(escort), SectorTwo.Picture("enemy_hatcher"), config, 0.45f * scale, 1.7f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<SplitOnDeath>(), ("config", hatch));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The Probe: drops in, locks on with a warning, then dashes at where the ship was.</summary>
        static Enemy ProbePrefab()
        {
            var config = Data<EnemyConfig>("EnemyProbe", c =>
            {
                c.hitPoints = 5; c.fallSpeed = 4.6f; c.contactDamage = 3; c.specialCharge = 0.05f; c.gold = 11;
                c.bulletPrefab = null;
            });
            var dive = Data<DiverConfig>("ProbeDash", c =>
            {
                c.aimHeight = 5.5f; c.warnTime = 0.6f; c.diveSpeed = 14f;
            });
            const float scale = 1.05f;
            return SectorTwo.Prefab("EnemyProbe", SectorTwo.Picture("enemy_probe"), config, 0.4f * scale, 0.9f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
                });
        }

        /// <summary>The Bulwark: a dome over the saucers near it until it is shot down.</summary>
        static Enemy BulwarkPrefab(Bullet shot, bool escort = false)
        {
            var config = Data<EnemyConfig>("EnemyBulwark", c =>
            {
                c.hitPoints = 20; c.fallSpeed = 3.2f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 30;
                c.firstShotDelay = 1.8f; c.shotInterval = 3f; c.telegraphTime = 0.55f;
                c.bulletSpeed = 4.2f; c.bulletDamage = 1; c.bulletCount = 10; c.bulletPrefab = shot;
                c.pattern = ShotPattern.Ring; c.ringTwist = 22f;
            });
            var hover = Data<HoverConfig>("BulwarkHover" + Tag(escort), c =>
            {
                c.stopHeight = new Vector2(6.5f, 8.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.6f; c.maxCentreX = 4.5f; c.stayTime = 9f; c.leaveSpeed = 3.5f; c.leaveSink = 0.3f;
                if (escort) c.stopHeight = EscortStop;
            });
            var shield = Data<ShieldConfig>("BulwarkShield", c => c.radius = 3.4f);
            Sprite bubble = ProceduralArt.ShieldBubble(shield.radius);
            const float scale = 1.45f;
            return SectorTwo.Prefab("EnemyBulwark" + Tag(escort), SectorTwo.Picture("enemy_bulwark"), config, 0.45f * scale, 1.9f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    AddSprite(Child(go, "Shield"), bubble, EnemyOrder + 2);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<ShieldAura>(), ("config", shield));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>The Orbiter: four drones circle it and take the shots.</summary>
        static Enemy OrbiterPrefab(Bullet shot, bool escort = false)
        {
            var droneConfig = Data<EnemyConfig>("EnemyOrbitDrone", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.02f; c.gold = 4;
                c.bulletPrefab = null;
            });
            const float droneScale = 1.4f;
            Enemy drone = SectorTwo.Prefab("EnemyOrbitDrone", SectorTwo.Picture("enemy_orbit_drone"), droneConfig,
                0.3f * droneScale, 0.6f, (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(droneScale, droneScale, 1f);
                    go.AddComponent<OrbitDrone>();
                    body.gameObject.AddComponent<Spin>();
                });

            var config = Data<EnemyConfig>("EnemyOrbiter", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 3.8f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 30;
                c.firstShotDelay = 1.2f; c.shotInterval = 2f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 52f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("OrbiterHover" + Tag(escort), c =>
            {
                c.stopHeight = new Vector2(5.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 1.4f;
                c.strafeFrequency = 0.5f; c.maxCentreX = 4f; c.stayTime = 10f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
                if (escort) c.stopHeight = EscortStop;
            });
            OrbitConfig orbit = Data<OrbitConfig>("OrbiterGuard", c =>
            {
                c.drones = 4; c.radius = 1.7f; c.degreesPerSecond = 120f; c.scatterSpeed = 6f; c.scatterDrop = 0.5f;
            });
            orbit.drone = drone;
            EditorUtility.SetDirty(orbit);
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemyOrbiter" + Tag(escort), SectorTwo.Picture("enemy_orbiter"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<OrbitGuard>(), ("config", orbit));
                    SectorTwo.Shooter(go, warning);
                });
        }

        const float GateGap = 6f, GateScale = 1.15f;
        /// <summary>How much of the gap the two saucers themselves take up, and the fence's width.</summary>
        const float GateBodies = 0.9f, FenceWidth = 0.6f, FenceHitWidth = 0.3f;

        /// <summary>The Gate: two saucers sinking together with a laser fence between them.</summary>
        static Enemy GatePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyGate", c =>
            {
                c.hitPoints = 12; c.fallSpeed = 1.7f; c.swayAmplitude = 0f; c.contactDamage = 3;
                c.specialCharge = 0.08f; c.gold = 18;
                c.firstShotDelay = 1.8f; c.shotInterval = 2.6f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = shot;
            });
            Sprite picture = SectorTwo.Picture("enemy_gate");
            Enemy twin = SectorTwo.Prefab("EnemyGateTwin", picture, config, 0.45f * GateScale, 1.2f,
                (go, body, warning) => GateBody(go, body, warning));

            GateConfig gate = Data<GateConfig>("GatePair", c =>
            {
                c.gap = GateGap; c.warmUp = 1.2f;
            });
            gate.partner = twin;
            EditorUtility.SetDirty(gate);
            float length = gate.gap - GateBodies;
            Sprite line = ProceduralArt.WarningColumn("warning_gate", FenceHitWidth, length, 0f);
            Sprite[] frames = ProceduralArt.Beam("beam_gate", FenceWidth, length, 6, 0f, 0f,
                new[] { "#FFF1D6", "#FF8A1E", "#8A2A00" });
            return SectorTwo.Prefab("EnemyGate", picture, config, 0.45f * GateScale, 1.2f, (go, body, warning) =>
            {
                GateBody(go, body, warning);
                // The pictures are drawn upright; turned a quarter they reach from one saucer to the other.
                var middle = new Vector2(gate.gap / 2f, 0f);
                Quaternion across = Quaternion.Euler(0f, 0f, 90f);
                GameObject mark = Child(go, "FenceWarning", middle);
                mark.transform.localRotation = across;
                SpriteRenderer marking = AddSprite(mark, line, EnemyOrder - 3);
                marking.enabled = false;
                GameObject fence = Child(go, "Fence", middle);
                fence.transform.localRotation = across;
                fence.layer = EnemyShot;
                AddSprite(fence, frames[0], EnemyShotOrder - 1);
                Set(fence.AddComponent<FrameLoop>(), ("frames", frames));
                var box = fence.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(FenceHitWidth, length);
                AddKinematicBody(fence);
                fence.AddComponent<Hazard>();
                fence.SetActive(false);
                Set(go.AddComponent<GateFence>(), ("config", gate), ("fence", fence), ("warning", marking));
            });
        }

        static void GateBody(GameObject go, SpriteRenderer body, GameObject warning)
        {
            body.transform.localScale = new Vector3(GateScale, GateScale, 1f);
            go.AddComponent<EnemyMovement>();
            SectorTwo.Shooter(go, warning);
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>Level 23 adds the Probe's dashes, the Blinker's rings and the Hatcher's brood.</summary>
        static Wave[] Level23Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Disklet, 7, 0.45f, -0.5f, 0f, power);
            w.Add(9, c.Disklet, 7, 0.45f, 0.5f, 0f, power);
            // Each new saucer comes alone first.
            w.Add(15, c.Probe, 3, 0.7f, -0.5f, 0.5f, power);
            w.Add(22, c.Blinker, 1, 0f, 0f, 0f, power);
            w.Add(31, c.Hatcher, 1, 0f, -0.3f, 0f, power);
            w.Add(40, c.RaptorStrafe, 3, 0.45f, 0.5f, 0f);
            w.Add(48, c.Disklet, 9, 0.38f, 0.4f, 0f, wingmen);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 11; i++)
            {
                float t = 58f + i * 20.5f, x = side[i % 2];
                int size = 8 + i / 3, flight = 3 + i / 5;
                w.Add(t, c.Disklet, size, 0.34f, x, 0f, i % 2 == 0 ? power : null);
                w.Add(t + 3f, c.Probe, 3 + i / 4, 0.5f, -0.7f, 1.4f / (2 + i / 4));
                if (i % 2 == 0) w.Add(t + 6f, c.Blinker, i >= 6 ? 2 : 1, 1.4f, -x, 0f);
                else w.Add(t + 6f, c.Hatcher, 1, 0f, -x * 0.7f);
                Enemy run = (i % 3) switch { 0 => c.RaptorDive, 1 => c.RaptorLoop, _ => c.RaptorStrafe };
                w.Add(t + 11f, run, flight, 0.45f, x, 0f, i == 5 ? wingmen : null);
                if (i >= 3) w.Add(t + 15f, i % 2 == 0 ? c.Tractor : c.Beamer, 1, 0f, x * 0.8f);
            }
            Serpent[] paths = { c.Zig, c.Arc, c.Hook, c.Low };
            for (int i = 0; i < 12; i++)
                SectorThree.Snake(w, 27f + i * 21.5f, paths[i % 4], side[(i + 1) % 2], i % 3 == 1 ? power : null);
            return w.ToArray();
        }

        /// <summary>Level 24 adds the Bulwark's dome, the Orbiter's drones and the laser Gate.</summary>
        static Wave[] Level24Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            w.Add(3, c.Disklet, 7, 0.45f, -0.5f, 0f, power);
            w.Add(9, c.Disklet, 7, 0.45f, 0.5f, 0f, power);
            w.Add(15, c.Gate, 1, 0f, -0.45f, 0f, power);
            w.Add(25, c.Bulwark, 1, 0f, 0f, 0f, power);
            w.Add(26, c.Disklet, 7, 0.4f, 0f, 0f);
            w.Add(36, c.Orbiter, 1, 0f, 0.3f, 0f, power);
            w.Add(46, c.RaptorDive, 3, 0.45f, -0.5f, 0f, wingmen);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 11; i++)
            {
                float t = 56f + i * 21f, x = side[i % 2];
                int size = 8 + i / 3, flight = 3 + i / 5;
                // The dome first, so that the swarm flies in under it.
                if (i % 3 == 0) w.Add(t, c.Bulwark, 1, 0f, -x * 0.5f);
                else if (i % 3 == 1) w.Add(t, c.Orbiter, i >= 7 ? 2 : 1, 1.5f, -x * 0.8f, x * 1.6f);
                else w.Add(t, c.Hatcher, 1, 0f, -x * 0.6f);
                w.Add(t + 2f, c.Disklet, size, 0.34f, x, 0f, i % 2 == 0 ? power : null);
                // Gates are written from their left saucer, so they start on the left half.
                if (i % 2 == 1) w.Add(t + 7f, c.Gate, 1, 0f, i % 4 == 1 ? -0.75f : -0.1f);
                else w.Add(t + 7f, c.Blinker, 1, 0f, x);
                Enemy run = (i % 3) switch { 0 => c.RaptorStrafe, 1 => c.RaptorDive, _ => c.RaptorLoop };
                w.Add(t + 11f, run, flight, 0.45f, -x, 0f, i == 5 ? wingmen : null);
                w.Add(t + 14f, c.Probe, 3 + i / 4, 0.5f, -0.7f, 1.4f / (2 + i / 4));
                if (i >= 5) w.Add(t + 17f, i % 2 == 0 ? c.Beamer : c.Tractor, 1, 0f, x * 0.8f);
            }
            Serpent[] paths = { c.Arc, c.Zig, c.Low, c.Hook };
            for (int i = 0; i < 12; i++)
                SectorThree.Snake(w, 31f + i * 22f, paths[i % 4], side[i % 2], i % 3 == 1 ? power : null);
            return w.ToArray();
        }
    }
}
