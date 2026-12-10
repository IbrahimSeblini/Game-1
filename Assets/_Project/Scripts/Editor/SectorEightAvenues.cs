using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;

namespace Game.EditorTools
{
    /// <summary>The Guard ships of level 38, the golden avenues: Echo, Lancelet, Crossfire, Halo and Hurler.</summary>
    public static partial class SectorEight
    {
        static readonly string[] LimeBeam = { "#F6FFE4", "#B6FF3A", "#3C7A10" };

        /// <summary>A shot of the sector's lime colours that moves in its own way after it is fired.</summary>
        static Bullet MovingShot<T>(string name, Sprite picture, float radius, ShotMotionConfig motion)
            where T : MonoBehaviour
        {
            Bullet shot = BulletPrefab(name, picture, true, radius);
            // The bullet prefab was just saved: add the motion to the asset itself.
            string path = AssetDatabase.GetAssetPath(shot);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            Set(root.AddComponent<T>(), ("config", motion));
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<Bullet>(path);
        }

        /// <summary>
        /// The Echo: a ghost-flame fighter that flies the ship's own path a moment and a half behind it. Stopping lets
        /// it catch up; a sharp turn makes it cut the corner. It rams and breaks apart.
        /// </summary>
        static Enemy EchoPrefab()
        {
            var config = Data<EnemyConfig>("EnemyEcho", c =>
            {
                c.hitPoints = 12; c.fallSpeed = 6f; c.contactDamage = 2; c.specialCharge = 0.1f; c.gold = 24;
                c.bulletPrefab = null;
            });
            var echo = Data<EchoConfig>("EchoFollow", c =>
            {
                c.delay = 1.5f; c.speed = 6.2f; c.followTime = 8f; c.leaveSpeed = 6f; c.sampleGap = 0.05f;
                c.faceRate = 360f;
            });
            Sprite[] frames = HdFrames("enemy_echo", 8, 1.9f);
            return SectorTwo.Prefab("EnemyEcho", frames[0], config, 0.55f, 1.2f, (go, body, _) =>
            {
                Animate(body, frames, 12f);
                Set(go.AddComponent<EchoFollow>(), ("config", echo));
                go.AddComponent<RamBurst>();
            });
        }

        /// <summary>
        /// The Lancelet: hovers, marks the column under its drill, then fires a lime electro lance down it that burns
        /// everything in it, its own side too.
        /// </summary>
        static Enemy LanceletPrefab()
        {
            var config = Data<EnemyConfig>("EnemyLancelet", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 5f; c.contactDamage = 3; c.specialCharge = 0.15f; c.gold = 38;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("LanceletHover", c =>
            {
                c.stopHeight = new Vector2(6.5f, 9.5f); c.brakeDistance = 3f; c.strafeAmplitude = 0f;
                c.strafeFrequency = 0f; c.maxCentreX = 5.5f; c.stayTime = 8f; c.leaveSpeed = 5f; c.leaveSink = 0.3f;
            });
            var attack = Data<BeamConfig>("LanceletBeam", c =>
            {
                c.firstDelay = 0.6f; c.warnTime = 0.9f; c.fireTime = 0.9f; c.pause = 1.8f;
            });
            const float units = 1.9f;
            Sprite[] frames = HdFrames("enemy_lancelet", 8, units);
            Sprite line = ProceduralArt.WarningColumn("warning_beam", SectorTwo.BeamHitWidth, SectorTwo.ColumnLength,
                SectorTwo.BeamTaper);
            Sprite[] beam = ProceduralArt.Beam("beam_lancelet", SectorTwo.BeamPictureWidth, SectorTwo.ColumnLength, 6,
                SectorTwo.BeamTaper, 0f, LimeBeam);
            // The drill's tip, 52 pixels below the picture's middle.
            const float muzzle = 52f * units / 128f;
            return SectorTwo.Prefab("EnemyLancelet", frames[0], config, 0.6f, 1.4f, (go, body, _) =>
            {
                Animate(body, frames);
                GameObject lance = SectorTwo.BeamObject(go, beam, SectorTwo.BeamHitWidth, muzzle);
                ColumnWarning column = SectorTwo.Column(go, line, SectorTwo.BeamHitWidth / 2f, muzzle, lance);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<BeamAttack>(), ("config", attack), ("column", column));
                Set(go.AddComponent<FriendlyFire>(), ("column", column));
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Crossfire: hovers; an X of two lime beams shows faintly from its four barrels, one arm just behind the
        /// ship, then the beams light and the whole machine turns, sweeping the arm through where the ship was.
        /// </summary>
        static Enemy CrossfirePrefab()
        {
            var config = Data<EnemyConfig>("EnemyCrossfire", c =>
            {
                c.hitPoints = 30; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.17f; c.gold = 46;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("CrossfireHover", c =>
            {
                c.stopHeight = new Vector2(5.5f, 9f); c.brakeDistance = 3f; c.strafeAmplitude = 0.6f;
                c.strafeFrequency = 0.25f; c.maxCentreX = 3.5f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            var cross = Data<CrossfireConfig>("CrossfireBeams", c =>
            {
                c.firstDelay = 1.4f; c.warnTime = 1f; c.fireTime = 2.6f; c.pause = 2.8f; c.length = 7f;
                c.halfWidth = 0.24f; c.turn = 70f; c.lead = 22f;
            });
            const float units = 2.2f;
            Sprite[] frames = HdFrames("enemy_crossfire", 8, units);
            Sprite[] ray = ProceduralArt.BeaconRay(cross.length, cross.halfWidth, 4, "crossfire_ray");
            Sprite glow = ProceduralArt.Glow("glow_throne", 32, Hex("#B6FF3A"));
            // The barrels' muzzles, 44 pixels out from the middle along each diagonal.
            const float muzzle = 44f * 1.414f * units / 128f;
            return SectorTwo.Prefab("EnemyCrossfire", frames[0], config, 0.75f, 1.7f, (go, body, _) =>
            {
                Animate(body, frames);
                GameObject root = Child(go, "Cross");
                var pictures = new SpriteRenderer[4];
                var bodies = new Collider2D[4];
                for (int i = 0; i < 4; i++)
                {
                    GameObject arm = Child(root, $"Arm{i}");
                    arm.transform.localRotation = Quaternion.Euler(0f, 0f, i * 90f);
                    // Each arm has its own body, so that shots do not take it for the Crossfire.
                    GameObject beam = Child(arm, "Ray", new Vector2(muzzle, 0f));
                    beam.layer = EnemyShot;
                    pictures[i] = AddSprite(beam, ray[0], EnemyShotOrder - 2);
                    Set(beam.AddComponent<FrameLoop>(), ("frames", ray), ("framesPerSecond", 16f));
                    var box = beam.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(cross.length - muzzle, cross.halfWidth * 2f);
                    box.offset = new Vector2((cross.length - muzzle) / 2f, 0f);
                    AddKinematicBody(beam);
                    Set(beam.AddComponent<Hazard>(), ("damage", 1));
                    bodies[i] = box;
                    GameObject flare = Child(arm, "Flare", new Vector2(muzzle, 0f));
                    flare.transform.localScale = Vector3.one * 0.9f;
                    AddSprite(flare, glow, EnemyShotOrder - 1).color = new Color(1f, 1f, 1f, 0.8f);
                }
                root.SetActive(false);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<CrossfireBeams>(), ("config", cross), ("cross", root.transform), ("arms", pictures),
                    ("armBodies", bodies), ("hull", body.transform));
            });
        }

        /// <summary>
        /// The Halo: a great ring with a whirling core. The core glows, then a ring of lime orbs appears round the ship
        /// with a gap in it, hangs, and closes in through the middle.
        /// </summary>
        static Enemy HaloPrefab()
        {
            var config = Data<EnemyConfig>("EnemyHalo", c =>
            {
                c.hitPoints = 30; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.17f; c.gold = 46;
                c.bulletPrefab = null;
            });
            var hover = Data<HoverConfig>("HaloHover", c =>
            {
                c.stopHeight = new Vector2(7f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 1f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 4f; c.stayTime = 12f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            HaloConfig ring = Data<HaloConfig>("HaloRing", c =>
            {
                c.firstDelay = 1.6f; c.warnTime = 0.6f; c.holdTime = 0.9f; c.pause = 3.6f; c.radius = 3.4f;
                c.places = 16; c.gap = 2; c.closeSpeed = 3.2f; c.damage = 1;
            });
            // Prefabs are rebuilt every time, so the reference is reassigned even when the numbers are kept.
            ring.orb = BulletPrefab("HaloOrb", ProceduralArt.HaloOrb(), true, 0.2f);
            EditorUtility.SetDirty(ring);
            Sprite[] frames = HdFrames("enemy_halo", 8, 2.3f);
            Sprite glow = ProceduralArt.Glow("glow_throne", 32, Hex("#B6FF3A"));
            return SectorTwo.Prefab("EnemyHalo", frames[0], config, 0.85f, 1.8f, (go, body, _) =>
            {
                Animate(body, frames);
                GameObject charge = Child(go, "Charge");
                charge.transform.localScale = Vector3.one * 2.6f;
                AddSprite(charge, glow, EnemyOrder + 2).color = new Color(1f, 1f, 1f, 0.75f);
                charge.AddComponent<Spin>();
                charge.SetActive(false);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                Set(go.AddComponent<HaloRing>(), ("config", ring), ("glow", charge));
                SectorTwo.Bob(go, body);
            });
        }

        /// <summary>
        /// The Hurler: a heavy mortar that lobs a fan of bronze shells; they leave slowly and speed up to three times
        /// as fast, so they look easier than they are.
        /// </summary>
        static Enemy HurlerPrefab()
        {
            var motion = Data<ShotMotionConfig>("HurlerShellMotion", c => { c.growth = 1.1f; c.maxFactor = 3f; });
            Bullet shell = MovingShot<AcceleratingShot>("HurlerShell", ProceduralArt.HurlerShell(), 0.16f, motion);
            var config = Data<EnemyConfig>("EnemyHurler", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 4f; c.contactDamage = 3; c.specialCharge = 0.16f; c.gold = 42;
                c.firstShotDelay = 1.4f; c.shotInterval = 2.6f; c.telegraphTime = 0.5f;
                c.bulletSpeed = 2.1f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 40f;
                c.pattern = ShotPattern.Aimed;
            });
            config.bulletPrefab = shell;
            EditorUtility.SetDirty(config);
            var hover = Data<HoverConfig>("HurlerHover", c =>
            {
                c.stopHeight = new Vector2(7f, 10f); c.brakeDistance = 3f; c.strafeAmplitude = 1.2f;
                c.strafeFrequency = 0.3f; c.maxCentreX = 4f; c.stayTime = 11f; c.leaveSpeed = 4f; c.leaveSink = 0.3f;
            });
            Sprite[] frames = HdFrames("enemy_hurler", 8, 2.1f);
            return SectorTwo.Prefab("EnemyHurler", frames[0], config, 0.8f, 1.7f, (go, body, warning) =>
            {
                Animate(body, frames);
                // The orb glows at the cannon's mouth.
                warning.transform.localPosition = new Vector3(0f, -0.95f, 0f);
                Set(go.AddComponent<HoverMovement>(), ("config", hover));
                SectorTwo.Shooter(go, warning);
                SectorTwo.Bob(go, body);
            });
        }
    }
}
