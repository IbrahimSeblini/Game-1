using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>The other six saucers (Sawblade, Mender, Lander, Flail, Jammer, Pounder) and Levels 28 and 29.</summary>
    public static partial class SectorSix
    {
        // ------------------------------------------------------------------------------------------ enemies

        /// <summary>A spinning saw that flies down on a slant, bounces off the sides and sheds sparks.</summary>
        static Enemy SawbladePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemySawblade", c =>
            {
                c.hitPoints = 12; c.fallSpeed = 0f; c.contactDamage = 2; c.specialCharge = 0.08f; c.gold = 18;
                c.firstShotDelay = 0.8f; c.shotInterval = 2.4f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 4.2f; c.bulletDamage = 1; c.bulletCount = 3; c.bulletPrefab = shot;
                c.pattern = ShotPattern.Ring; c.ringTwist = 40f;
            });
            var bounce = Data<RicochetConfig>("SawbladeBounce", c =>
            {
                c.speed = 7.5f; c.angle = 55f; c.halfWidth = 5.8f; c.bounces = 4;
            });
            const float scale = 1.15f;
            return SectorTwo.Prefab("EnemySawblade", SectorTwo.Picture("enemy_sawblade"), config, 0.45f * scale, 1.2f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    Set(go.AddComponent<RicochetMovement>(), ("config", bounce));
                    SectorTwo.Shooter(go, warning);
                    body.gameObject.AddComponent<Spin>();
                });
        }

        /// <summary>Repairs the most damaged saucer near it with a green beam: shoot it first.</summary>
        static Enemy MenderPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyMender", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 4f; c.contactDamage = 2; c.specialCharge = 0.12f; c.gold = 30;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.8f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4.8f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 44f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("MenderHover", c =>
            {
                c.stopHeight = new Vector2(8f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 1.4f;
                c.strafeFrequency = 0.45f; c.maxCentreX = 4f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.2f;
            });
            var repair = Data<RepairConfig>("MenderRepair", c => { c.range = 8f; c.healShare = 0.1f; });
            Sprite light = ProceduralArt.RepairBeam();
            const float scale = 1.3f;
            return SectorTwo.Prefab("EnemyMender", SectorTwo.Picture("enemy_mender"), config, 0.45f * scale, 1.5f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject beam = Child(go, "RepairBeam");
                    AddSprite(beam, light, EnemyOrder - 1);
                    beam.SetActive(false);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<RepairBeam>(), ("config", repair), ("beam", beam.transform));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>Sets down low on a pad of light and turns into a gun turret, spraying a turning spiral.</summary>
        static Enemy LanderPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyLander", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 40;
                c.firstShotDelay = 0.7f; c.shotInterval = 4.5f; c.telegraphTime = 0.5f;
                c.bulletSpeed = 3.8f; c.bulletDamage = 1; c.bulletCount = 4; c.bulletPrefab = shot;
                c.pattern = ShotPattern.Ring; c.ringTwist = 11f; c.burstCount = 8; c.burstGap = 0.16f;
                c.onlyWhileHolding = true;
            });
            var hover = Data<HoverConfig>("LanderHover", c =>
            {
                c.stopHeight = new Vector2(1.5f, 4.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0f;
                c.strafeFrequency = 0f; c.maxCentreX = 4.5f; c.stayTime = 8f; c.leaveSpeed = 5f; c.leaveSink = 0.1f;
            });
            Sprite glow = ProceduralArt.Glow("glow_lander_pad", 64, Hex("#3C6BFF"));
            const float scale = 1.5f;
            return SectorTwo.Prefab("EnemyLander", SectorTwo.Picture("enemy_lander"), config, 0.45f * scale, 1.8f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject pad = Child(go, "Pad");
                    pad.transform.localScale = new Vector3(1.9f, 1.9f, 1f);
                    AddSprite(pad, glow, EnemyOrder - 2).color = new Color(1f, 1f, 1f, 0.3f);
                    pad.SetActive(false);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<ShowWhileHolding>(), ("shown", pad));
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>Swings a spiked ball round itself on a chain (foreshadows Goda Goda's reach).</summary>
        static Enemy FlailPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyFlail", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 36;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.8f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 30f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("FlailHover", c =>
            {
                c.stopHeight = new Vector2(2f, 6f); c.brakeDistance = 3f; c.strafeAmplitude = 2f;
                c.strafeFrequency = 0.45f; c.maxCentreX = 3.5f; c.stayTime = 10f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var swing = Data<FlailConfig>("FlailSwing", c =>
            {
                c.radius = 2.4f; c.turnSpeed = 150f; c.extendSpeed = 3f;
            });
            Sprite links = ProceduralArt.GrabCable(), spiked = SectorTwo.Picture("flail_ball");
            Sprite halo = ProceduralArt.Glow("glow_flail", 40, Hex("#FF3A2A"));
            const float scale = 1.35f, ballScale = 1.7f;
            return SectorTwo.Prefab("EnemyFlail", SectorTwo.Picture("enemy_flail"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject chain = Child(go, "Chain");
                    AddSprite(chain, links, EnemyOrder - 1);
                    // The ball has its own body, so that shots do not take it for the saucer.
                    GameObject ball = Child(go, "Ball");
                    ball.layer = EnemyShot;
                    ball.transform.localScale = new Vector3(ballScale, ballScale, 1f);
                    AddSprite(ball, spiked, EnemyOrder + 1);
                    AddSprite(Child(ball, "Halo"), halo, EnemyOrder).color = new Color(1f, 1f, 1f, 0.35f);
                    var circle = ball.AddComponent<CircleCollider2D>();
                    circle.isTrigger = true;
                    circle.radius = 0.22f;
                    AddKinematicBody(ball);
                    Set(ball.AddComponent<Hazard>(), ("damage", 2));
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<FlailSwing>(), ("config", swing), ("ball", ball.transform),
                        ("chain", chain.transform));
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>Drifts slowly all the way down inside a circle that stops the ship's guns.</summary>
        static Enemy JammerPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyJammer", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 1.5f; c.swayAmplitude = 1.4f; c.swayFrequency = 0.5f;
                c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 38;
                c.firstShotDelay = 1.5f; c.shotInterval = 3f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 4f; c.bulletDamage = 1; c.bulletCount = 6; c.bulletPrefab = shot;
                c.pattern = ShotPattern.Ring; c.ringTwist = 30f;
            });
            var jam = Data<JamConfig>("JammerField", c => c.radius = 3.6f);
            Sprite circle = ProceduralArt.JamCircle(jam.radius);
            const float scale = 1.35f;
            return SectorTwo.Prefab("EnemyJammer", SectorTwo.Picture("enemy_jammer"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject field = Child(go, "Field");
                    AddSprite(field, circle, EnemyOrder - 3);
                    field.AddComponent<Spin>();
                    go.AddComponent<EnemyMovement>();
                    Set(go.AddComponent<JamField>(), ("config", jam));
                    SectorTwo.Shooter(go, warning);
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>Swells, slams, and sends a ring of shots outwards with one way through.</summary>
        static Enemy PounderPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyPounder", c =>
            {
                c.hitPoints = 28; c.fallSpeed = 4.5f; c.contactDamage = 3; c.specialCharge = 0.17f; c.gold = 44;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("PounderHover", c =>
            {
                c.stopHeight = new Vector2(5f, 8f); c.brakeDistance = 3f; c.strafeAmplitude = 0.5f;
                c.strafeFrequency = 0.35f; c.maxCentreX = 4f; c.stayTime = 10f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var slam = Data<ShockwaveConfig>("PounderSlam", c =>
            {
                c.firstDelay = 0.5f; c.pause = 6f; c.windUp = 0.9f; c.bullets = 40; c.gap = 55f; c.gapOffset = 35f;
                c.bulletSpeed = 3.8f; c.bulletDamage = 1; c.swell = 0.25f;
            });
            slam.bulletPrefab = shot;
            UnityEditor.EditorUtility.SetDirty(slam);
            Sprite glow = ProceduralArt.Glow("glow_pounder", 48, Hex("#FF3A2A"));
            const float scale = 1.55f;
            return SectorTwo.Prefab("EnemyPounder", SectorTwo.Picture("enemy_pounder"), config, 0.45f * scale, 1.9f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject windUp = Child(go, "WindUp");
                    windUp.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
                    AddSprite(windUp, glow, EnemyOrder - 1).color = new Color(1f, 1f, 1f, 0.7f);
                    windUp.SetActive(false);
                    Set(go.AddComponent<HoverMovement>(), ("config", hover));
                    Set(go.AddComponent<ShockwaveSlam>(), ("config", slam), ("body", body.transform),
                        ("warning", windUp));
                });
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>Level 28: the Sawblade, the Mender and the Lander.</summary>
        static Wave[] Level28Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Spiral(w, 3, c.Bolt, 6, -0.55f, power, true);
            Spiral(w, 8, c.Bolt, 6, 0.55f, power, true);
            // The Sawblade, alone first.
            w.Add(14, c.Sawblade, 1, 0f, -0.7f, 0f, power);
            w.Add(19, c.Sawblade, 2, 1.2f, -0.7f, 1.4f, power);
            Spiral(w, 24, c.Bolt, 7, -0.3f, power);
            // The Mender, with someone to mend.
            w.Add(30, c.Mender, 1, 0f, 0.3f, 0f, power);
            w.Add(31, c.Grabber, 1, 0f, -0.4f, 0f, power, true);
            Spiral(w, 40, c.Bolt, 8, 0.6f, wingmen, true);
            // The Lander, alone first.
            w.Add(46, c.Lander, 1, 0f, 0f, 0f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 55f + i * 18.5f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 10);
                Spiral(w, t, c.Bolt, size, x, i % 2 == 0 ? power : null, i % 2 == 0);
                w.Add(t + 2f, i % 2 == 0 ? c.Lander : c.Mender, 1, 0f, -x * 0.8f);
                w.Add(t + 4f, c.Sawblade, i >= 6 ? 3 : 2, 0.9f, x, -x * 0.5f);
                w.Add(t + 7f, i % 2 == 0 ? c.Driller : c.Grabber, i >= 7 ? 2 : 1, 1.5f, x * 0.8f, -x * 1.6f, null,
                    i % 3 == 0);
                Spiral(w, t + 10f, c.Bolt, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null, i % 2 == 1);
                if (i >= 5) w.Add(t + 12f, i % 2 == 0 ? c.Mender : c.Lander, 1, 0f, x * 0.4f);
                Spiral(w, t + 14f, c.Bolt, size - 4, -x * 0.4f, i % 3 == 1 ? power : null);
                if (i >= 8) w.Add(t + 16f, c.Rocketeer, 1, 0f, -x * 0.6f, 0f, null, true);
            }
            return w.ToArray();
        }

        /// <summary>Level 29: the Flail, the Jammer and the Pounder, with the whole fleet behind them.</summary>
        static Wave[] Level29Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Spiral(w, 3, c.Bolt, 6, -0.55f, power, true);
            Spiral(w, 8, c.Bolt, 6, 0.55f, power, true);
            // Each of the three alone first.
            w.Add(14, c.Flail, 1, 0f, 0f, 0f, power);
            Spiral(w, 21, c.Bolt, 7, -0.3f, power);
            w.Add(27, c.Jammer, 1, 0f, 0.35f, 0f, power);
            Spiral(w, 33, c.Bolt, 7, -0.6f, power, true);
            w.Add(38, c.Pounder, 1, 0f, 0f, 0f, power);
            Spiral(w, 45, c.Bolt, 8, 0.6f, wingmen, true);
            w.Add(49, c.Sawblade, 2, 0.9f, -0.7f, 1.4f, power);
            Enemy[] heavy = { c.Flail, c.Pounder, c.Jammer };
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 55f + i * 18.5f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 10);
                Spiral(w, t, c.Bolt, size, x, i % 2 == 0 ? power : null, i % 2 == 1);
                w.Add(t + 2f, heavy[i % 3], 1, 0f, -x * 0.7f);
                w.Add(t + 4f, c.Sawblade, i >= 7 ? 3 : 2, 0.9f, x, -x * 0.5f);
                w.Add(t + 7f, i % 2 == 0 ? c.Grabber : c.Rocketeer, i >= 8 ? 2 : 1, 1.5f, x * 0.8f, -x * 1.6f, null,
                    i % 2 == 0);
                Spiral(w, t + 9f, c.Bolt, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null, i % 2 == 0);
                w.Add(t + 11f, i % 2 == 0 ? c.Lander : c.Mender, 1, 0f, x * 0.5f);
                if (i >= 6) w.Add(t + 13f, heavy[(i + 1) % 3], 1, 0f, x * 0.7f);
                Spiral(w, t + 14f, c.Bolt, size - 4, -x * 0.4f, i % 3 == 1 ? power : null);
            }
            return w.ToArray();
        }
    }
}
