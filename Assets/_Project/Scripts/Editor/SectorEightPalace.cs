using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;

namespace Game.EditorTools
{
    /// <summary>The Guard ships of level 37, the palace skies: Aegis, Relay, Comet, Ricochet and Beacon.</summary>
    public static partial class SectorEight
    {
        /// <summary>
        /// The Aegis: hovers and fires fans; every few seconds a bubble of gold hexagons flickers round it and closes,
        /// and while it is closed shots do it no harm. Hit it while the bubble is open.
        /// </summary>
        static Enemy AegisPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyAegis", c =>
            {
                c.hitPoints = 30; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.17f; c.gold = 44;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.6f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 5; c.spreadAngle = 50f; c.bulletPrefab = shot;
            });
            var hover = Data<HoverConfig>("AegisHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.35f; c.maxCentreX = 4f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var shield = Data<PulseShieldConfig>("AegisShield", c =>
            {
                c.firstDelay = 1.5f; c.offTime = 4f; c.warnTime = 0.6f; c.onTime = 2f;
            });
            Sprite[] frames = HdFrames("enemy_aegis", 8, 2.1f);
            Sprite bubbleArt = ProceduralArt.AegisBubble(1.25f);
            return SectorTwo.Prefab("EnemyAegis", frames[0], config, 0.8f, 1.7f, (go, body, warning) =>
            {
                Animate(body, frames);
                GameObject bubble = Child(go, "Shield");
                AddSprite(bubble, bubbleArt, EnemyOrder + 2);
                bubble.SetActive(false);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<PulseShield>(), ("config", shield), ("bubble", bubble.GetComponent<SpriteRenderer>()));
                SectorTwo.Shooter(go, warning);
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Relay: hovers among the others; lightning flickers between it and the ships nearest it, then the links
        /// burn and hurt. Shoot it, or the ships it links, to break them.
        /// </summary>
        static Enemy RelayPrefab()
        {
            var config = Data<EnemyConfig>("EnemyRelay", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 40;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("RelayHover", c =>
            {
                c.stopHeight = new Vector2(5.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 1f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 4f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var relay = Data<RelayConfig>("RelayLinks", c =>
            {
                c.range = 4.8f; c.maxLinks = 3; c.firstDelay = 1.2f; c.warnTime = 0.8f; c.onTime = 2.4f; c.pause = 2.6f;
                c.halfWidth = 0.18f;
            });
            Sprite[] frames = HdFrames("enemy_relay", 8, 2.1f);
            Sprite[] arc = ProceduralArt.ThroneArc("relay_arc", 96, 20, 4, 37);
            float arcLength = arc[0].bounds.size.x;
            return SectorTwo.Prefab("EnemyRelay", frames[0], config, 0.8f, 1.6f, (go, body, _) =>
            {
                Animate(body, frames);
                var links = new Transform[relay.maxLinks];
                for (int i = 0; i < links.Length; i++)
                {
                    // Each link has its own body, so that shots do not take it for the Relay.
                    GameObject link = Child(go, $"Link{i}");
                    link.layer = EnemyShot;
                    AddSprite(link, arc[0], EnemyOrder - 2);
                    Set(link.AddComponent<FrameLoop>(), ("frames", arc), ("framesPerSecond", 18f), ("randomStart", true));
                    var box = link.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(arcLength, relay.halfWidth * 2f);
                    AddKinematicBody(link);
                    Set(link.AddComponent<Hazard>(), ("damage", 1));
                    link.SetActive(false);
                    links[i] = link.transform;
                }
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<RelayLinks>(), ("config", relay), ("links", links));
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Comet: falls, its nose flares, then it dives at the ship, leaving a trail of lime fire that burns for a
        /// moment along its path.
        /// </summary>
        static Enemy CometPrefab()
        {
            var config = Data<EnemyConfig>("EnemyComet", c =>
            {
                c.hitPoints = 8; c.fallSpeed = 4.5f; c.contactDamage = 2; c.specialCharge = 0.07f; c.gold = 16;
                c.bulletPrefab = null;
            });
            var dive = Data<DiverConfig>("CometDive", c => { c.aimHeight = 7f; c.warnTime = 0.6f; c.diveSpeed = 12.5f; });
            CometConfig trail = Data<CometConfig>("CometTrail", c =>
            {
                c.gap = 0.5f; c.life = 2.2f; c.radius = 0.35f; c.onScreen = new Vector2(7.5f, 13.4f); c.prewarm = 220;
            });
            // Prefabs are rebuilt every time, so the reference is reassigned even when the numbers are kept.
            trail.ember = EmberPrefab(trail);
            EditorUtility.SetDirty(trail);
            Sprite[] frames = HdFrames("enemy_comet", 8, 1.75f);
            return SectorTwo.Prefab("EnemyComet", frames[0], config, 0.55f, 1.2f, (go, body, warning) =>
            {
                Animate(body, frames, 14f);
                Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
                Set(go.AddComponent<CometTrail>(), ("config", trail));
            });
        }

        /// <summary>A Comet's burning patch: a looping lime flame that hurts while it burns, pooled.</summary>
        static Ember EmberPrefab(CometConfig sizeFrom)
        {
            Sprite[] flames = ProceduralArt.EmberFlame(40, 4);
            var go = new GameObject("CometEmber") { layer = EnemyShot };
            SpriteRenderer picture = AddSprite(go, flames[0], EnemyShotOrder - 2);
            Set(go.AddComponent<FrameLoop>(), ("frames", flames), ("framesPerSecond", 12f), ("randomStart", true));
            var circle = go.AddComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = sizeFrom.radius;
            AddKinematicBody(go);
            Set(go.AddComponent<Hazard>(), ("damage", 1));
            var ember = go.AddComponent<Ember>();
            Set(ember, ("picture", picture), ("body", circle));
            return SavePrefab(go, "CometEmber").GetComponent<Ember>();
        }

        /// <summary>The Ricochet's diamond shot, which bounces off the sides.</summary>
        static Bullet RicochetShotPrefab()
        {
            Bullet shot = BulletPrefab("RicochetShot", ProceduralArt.RicochetBullet(), true, 0.13f);
            var bounce = Data<BounceConfig>("RicochetBounce", c => { c.halfWidth = 7.2f; c.maxBounces = 2; });
            // The bullet prefab was just saved: add the bounce to the asset itself.
            string path = AssetDatabase.GetAssetPath(shot);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            Set(root.AddComponent<BounceOffSides>(), ("config", bounce));
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<Bullet>(path);
        }

        /// <summary>
        /// The Ricochet: hovers and fires wide fans of diamond shots that bounce off the sides of the screen and come
        /// back at the ship from an angle.
        /// </summary>
        static Enemy RicochetPrefab(Bullet diamond)
        {
            var config = Data<EnemyConfig>("EnemyRicochet", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 40;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.8f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5.6f; c.bulletDamage = 1; c.bulletCount = 4; c.spreadAngle = 110f; c.bulletPrefab = diamond;
            });
            var hover = Data<HoverConfig>("RicochetHover", c =>
            {
                c.stopHeight = new Vector2(6f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 1.4f;
                c.strafeFrequency = 0.4f; c.maxCentreX = 3.5f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            Sprite[] frames = HdFrames("enemy_ricochet", 8, 1.95f);
            return SectorTwo.Prefab("EnemyRicochet", frames[0], config, 0.75f, 1.6f, (go, body, warning) =>
            {
                Animate(body, frames);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                SectorTwo.Shooter(go, warning);
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Beacon: a lighthouse that hovers; the circle its beam reaches is marked, then the lime beam lights and
        /// turns one full circle. Stay outside the circle, or slip round behind the beam.
        /// </summary>
        static Enemy BeaconPrefab()
        {
            var config = Data<EnemyConfig>("EnemyBeacon", c =>
            {
                c.hitPoints = 28; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 42;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("BeaconHover", c =>
            {
                c.stopHeight = new Vector2(4.5f, 8.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0.6f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 3.5f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var light = Data<BeaconConfig>("BeaconLight", c =>
            {
                c.firstDelay = 1.5f; c.warnTime = 1.1f; c.turnTime = 4.2f; c.pause = 3f; c.length = 6.5f;
                c.halfWidth = 0.28f;
            });
            const float units = 2f;
            Sprite[] frames = HdFrames("enemy_beacon", 7, units);
            Sprite[] ray = ProceduralArt.BeaconRay(light.length, light.halfWidth, 4);
            Sprite circle = ProceduralArt.BeaconReach(light.length);
            Sprite glow = ProceduralArt.Glow("glow_throne", 32, Hex("#B6FF3A"));
            // The lamp, at the bottom of the tower (36 pixels below the picture's middle).
            var lamp = new Vector2(0f, -36f * units / 128f);
            return SectorTwo.Prefab("EnemyBeacon", frames[0], config, 0.75f, 1.7f, (go, body, _) =>
            {
                Animate(body, frames);
                GameObject reach = Child(go, "Reach", lamp);
                AddSprite(reach, circle, EnemyOrder - 4);
                reach.SetActive(false);
                GameObject beam = Child(go, "Beam", lamp);
                GameObject flare = Child(beam, "Flare");
                flare.transform.localScale = Vector3.one * 1.6f;
                AddSprite(flare, glow, EnemyShotOrder - 1).color = new Color(1f, 1f, 1f, 0.8f);
                // The ray has its own body, so that shots do not take it for the Beacon.
                GameObject rayObject = Child(beam, "Ray");
                rayObject.layer = EnemyShot;
                SpriteRenderer rayPicture = AddSprite(rayObject, ray[0], EnemyShotOrder - 2);
                Set(rayObject.AddComponent<FrameLoop>(), ("frames", ray), ("framesPerSecond", 16f));
                var box = rayObject.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                // The flare at the lamp does no harm.
                box.size = new Vector2(light.length - 0.4f, light.halfWidth * 2f);
                box.offset = new Vector2(light.length / 2f + 0.2f, 0f);
                AddKinematicBody(rayObject);
                Set(rayObject.AddComponent<Hazard>(), ("damage", 1));
                beam.SetActive(false);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<BeaconBeam>(), ("config", light), ("beam", beam.transform),
                    ("beamPicture", rayPicture), ("beamBody", box), ("reach", reach));
                SectorTwo.Bob(go, body);
            });
        }
    }
}
