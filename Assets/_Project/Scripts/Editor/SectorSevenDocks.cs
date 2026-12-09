using UnityEditor;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;

namespace Game.EditorTools
{
    /// <summary>
    /// The dock machines of Sector 7: the Welder, the Crane, the Tug and its barge, the Mimic and the real crates it
    /// hides among, and the walls of the labyrinth docks. Steel parts (girders, the barge, the walls) stop shots.
    /// </summary>
    public static partial class SectorSeven
    {
        /// <summary>The girder tile's height in units (its picture is 38 pixels tall).</summary>
        const float GirderTile = 38f / ProceduralArt.PixelsPerUnit;

        static Sprite Girder() => ProceduralArt.Load($"{Art}/Sprites/dock_girder.png", true);

        /// <summary>
        /// A steel girder <paramref name="length"/> units long along its local x, tiled, that stops the ship's shots
        /// (and the enemies', if <paramref name="stopsEnemyShots"/>) and hurts the ship that touches it.
        /// </summary>
        static GameObject SteelGirder(GameObject parent, string name, Vector2 at, float length, float halfThickness,
            bool stopsEnemyShots, int damage)
        {
            GameObject girder = Child(parent, name, at);
            girder.layer = EnemyShip;
            SpriteRenderer picture = AddSprite(girder, Girder(), EnemyOrder - 1);
            picture.drawMode = SpriteDrawMode.Tiled;
            picture.size = new Vector2(length, GirderTile);
            girder.transform.localScale = new Vector3(1f, halfThickness * 2f / GirderTile, 1f);
            var box = girder.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(length, GirderTile);
            // A body of its own: shots that hit the girder stop there instead of hitting the machine.
            AddKinematicBody(girder);
            var wall = girder.AddComponent<ShotWall>();
            var serialized = new SerializedObject(wall);
            serialized.FindProperty("stopsEnemyShots").boolValue = stopsEnemyShots;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Set(girder.AddComponent<Hazard>(), ("damage", damage));
            return girder;
        }

        /// <summary>
        /// The Welder: slides in at the screen's edge at the ship's height and follows it slowly up and down; its torch
        /// sputters, then burns a cone of flame across the screen.
        /// </summary>
        static Enemy WelderPrefab()
        {
            var config = Data<EnemyConfig>("EnemyWelder", c =>
            {
                c.hitPoints = 20; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 32;
                c.bulletPrefab = null;
            });
            var edge = Data<EdgeConfig>("WelderEdge", c =>
            {
                c.height = new Vector2(-9f, 6f); c.entryX = 8.8f; c.holdX = 6.4f; c.speed = 4f; c.stayTime = 7f;
                c.followTarget = true; c.trackSpeed = 1.1f;
            });
            var spark = Data<SparkConfig>("WelderTorch", c =>
            {
                c.firstDelay = 0.8f; c.warnTime = 0.9f; c.burnTime = 1.4f; c.pause = 2f; c.length = 6.5f;
                c.halfWidth = 1.1f;
            });
            Sprite flameArt = ProceduralArt.FlameCone(spark.halfWidth, spark.length);
            Sprite glow = ProceduralArt.Glow("glow_welder", 32, Hex("#7FD8FF"));
            const float scale = 1.35f, nozzle = 0.75f, nozzleHalf = 0.15f;
            return SectorTwo.Prefab("EnemyWelder", Picture("enemy_welder"), config, 0.45f * scale, 1.5f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject sputter = Child(go, "Sputter", new Vector2(0f, -nozzle));
                    sputter.transform.localScale = Vector3.one * 1.3f;
                    AddSprite(sputter, glow, EnemyOrder + 2);
                    Set(sputter.AddComponent<Flicker>(), ("targets", new[] { sputter.GetComponent<SpriteRenderer>() }));
                    sputter.SetActive(false);
                    // The flame has its own body, so that shots do not take it for the Welder.
                    GameObject flame = Child(go, "Flame", new Vector2(0f, -nozzle));
                    flame.layer = EnemyShot;
                    AddSprite(flame, flameArt, EnemyOrder + 1);
                    var cone = flame.AddComponent<PolygonCollider2D>();
                    cone.isTrigger = true;
                    cone.points = new[]
                    {
                        new Vector2(-nozzleHalf, 0f), new Vector2(nozzleHalf, 0f),
                        new Vector2(spark.halfWidth, -spark.length), new Vector2(-spark.halfWidth, -spark.length)
                    };
                    AddKinematicBody(flame);
                    Set(flame.AddComponent<Hazard>(), ("damage", 1));
                    flame.SetActive(false);
                    Set(go.AddComponent<EdgeMovement>(), ("config", edge));
                    Set(go.AddComponent<SparkCone>(), ("config", spark), ("flame", flame), ("warning", sputter));
                });
        }

        /// <summary>
        /// The Crane: holds at the screen's edge and sweeps a long steel girder up and down across the screen from its
        /// boom. The girder hurts and stops the ship's shots; shoot the cab, firing single shots.
        /// </summary>
        static Enemy CranePrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyCrane", c =>
            {
                c.hitPoints = 34; c.fallSpeed = 0f; c.contactDamage = 3; c.specialCharge = 0.18f; c.gold = 46;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.6f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5.4f; c.bulletDamage = 1; c.bulletCount = 1; c.bulletPrefab = shot;
            });
            var edge = Data<EdgeConfig>("CraneEdge", c =>
            {
                c.height = new Vector2(1.5f, 9f); c.entryX = 8.8f; c.holdX = 6.4f; c.speed = 3.5f; c.stayTime = 12f;
                c.followTarget = false; c.trackSpeed = 0f;
            });
            var crane = Data<CraneConfig>("CraneGirder", c =>
            {
                c.swingFrom = -50f; c.swingTo = 50f; c.period = 6f; c.length = 7.5f; c.halfWidth = 0.35f;
                c.extendTime = 0.6f; c.boomTip = new Vector2(0.83f, 0.8f);
            });
            const float scale = 1.6f;
            return SectorTwo.Prefab("EnemyCrane", Picture("enemy_crane"), config, 0.5f * scale, 1.9f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject arm = Child(go, "Arm");
                    // The girder runs from the pivot along the arm's local down.
                    GameObject girder = SteelGirder(arm, "Girder", new Vector2(0f, -crane.length / 2f), crane.length,
                        crane.halfWidth, false, 1);
                    girder.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
                    var flipped = new[]
                    {
                        body, body.transform.Find("Outline").GetComponent<SpriteRenderer>(),
                        go.transform.Find("Shadow").GetComponent<SpriteRenderer>()
                    };
                    Set(go.AddComponent<EdgeMovement>(), ("config", edge));
                    Set(go.AddComponent<CraneArm>(), ("config", crane), ("arm", arm.transform),
                        ("picture", body.transform), ("flipped", flipped));
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>
        /// The Tug: flies down the screen towing a steel barge above it. The barge cannot be destroyed and stops both
        /// sides' shots: cover from the shots above, and a wall in the way of yours.
        /// </summary>
        static Enemy TugPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyTug", c =>
            {
                c.hitPoints = 22; c.fallSpeed = 1.9f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 30;
                c.firstShotDelay = 1.2f; c.shotInterval = 2.4f; c.telegraphTime = 0.45f;
                c.bulletSpeed = 5f; c.bulletDamage = 1; c.bulletCount = 3; c.spreadAngle = 40f; c.bulletPrefab = shot;
            });
            var tow = Data<TowConfig>("TugBarge", c => { c.distance = 3.1f; c.halfSize = new Vector2(1.45f, 0.85f); });
            Sprite bargeArt = Picture("dock_barge"), chain = ProceduralArt.GrabCable();
            // The barge's picture is 60 pixels long: scaled to the barge's length.
            float bargeScale = tow.halfSize.x * 2f / (60f / ProceduralArt.PixelsPerUnit);
            const float scale = 1.4f, tugTop = 0.55f;
            return SectorTwo.Prefab("EnemyTug", Picture("enemy_tug"), config, 0.45f * scale, 1.6f,
                (go, body, warning) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    float bargeBottom = tow.distance - tow.halfSize.x;
                    GameObject cable = Child(go, "Cable", new Vector2(0f, (tugTop + bargeBottom) / 2f));
                    cable.transform.localScale = new Vector3(1f, bargeBottom - tugTop, 1f);
                    AddSprite(cable, chain, EnemyOrder - 1);
                    GameObject barge = Child(go, "Barge", new Vector2(0f, tow.distance));
                    barge.layer = EnemyShip;
                    GameObject hull = Child(barge, "Picture");
                    hull.transform.localScale = new Vector3(bargeScale, bargeScale, 1f);
                    AddSprite(hull, bargeArt, EnemyOrder);
                    var box = barge.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(tow.halfSize.y * 2f, tow.halfSize.x * 2f);
                    AddKinematicBody(barge);
                    var wall = barge.AddComponent<ShotWall>();
                    var serialized = new SerializedObject(wall);
                    serialized.FindProperty("stopsEnemyShots").boolValue = true;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    Set(barge.AddComponent<Hazard>(), ("damage", 2));
                    go.AddComponent<EnemyMovement>();
                    Set(go.AddComponent<TugTow>(), ("config", tow), ("barge", barge.transform));
                    SectorTwo.Shooter(go, warning);
                });
        }

        /// <summary>
        /// The Mimic: a cargo crate drifting down with the real ones, until the ship comes close or shoots it; then its
        /// lid opens on teeth and eyes and it fires ring after ring. It breathes a little; real crates do not.
        /// </summary>
        static Enemy MimicPrefab(Bullet shot)
        {
            var config = Data<EnemyConfig>("EnemyMimic", c =>
            {
                c.hitPoints = 18; c.fallSpeed = 1.7f; c.contactDamage = 3; c.specialCharge = 0.14f; c.gold = 30;
                c.bulletPrefab = null;
            });
            MimicConfig bite = Data<MimicConfig>("MimicBite", c =>
            {
                c.wakeRadius = 4.5f; c.firstRingDelay = 0.45f; c.ringInterval = 2.4f; c.ringBullets = 10;
                c.ringTwist = 15f; c.bulletSpeed = 4.2f; c.bulletDamage = 1;
            });
            bite.bullet = shot;
            EditorUtility.SetDirty(bite);
            Sprite closed = Picture("dock_crate"), open = Picture("enemy_mimic");
            Sprite closedEdge = ProceduralArt.Outline(closed), openEdge = ProceduralArt.Outline(open);
            Sprite eyesGlow = ProceduralArt.Glow("glow_mimic_eyes", 32, Hex("#FF4FD0"));
            const float scale = 1.25f;
            return SectorTwo.Prefab("EnemyMimic", closed, config, 0.48f * scale, 1.4f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    GameObject eyes = Child(go, "Eyes", new Vector2(0f, 0.1f));
                    eyes.transform.localScale = new Vector3(1.4f, 0.7f, 1f);
                    SpriteRenderer eyesPicture = AddSprite(eyes, eyesGlow, EnemyOrder + 2);
                    eyesPicture.color = new Color(1f, 1f, 1f, 0.6f);
                    Set(eyes.AddComponent<Flicker>(), ("targets", new[] { eyesPicture }));
                    eyes.SetActive(false);
                    go.AddComponent<EnemyMovement>();
                    Set(go.AddComponent<MimicBite>(), ("config", bite), ("picture", body),
                        ("outline", body.transform.Find("Outline").GetComponent<SpriteRenderer>()),
                        ("closed", closed), ("closedOutline", closedEdge), ("open", open), ("openOutline", openEdge),
                        ("eyes", eyes));
                    SectorTwo.Bob(go, body);
                });
        }

        /// <summary>A real cargo crate: drifts down, harmless but solid, and full of gold.</summary>
        static Enemy CratePrefab()
        {
            var config = Data<EnemyConfig>("EnemyCrate", c =>
            {
                c.hitPoints = 10; c.fallSpeed = 1.7f; c.contactDamage = 2; c.specialCharge = 0.06f; c.gold = 60;
                c.bulletPrefab = null;
            });
            const float scale = 1.25f;
            return SectorTwo.Prefab("EnemyCrate", Picture("dock_crate"), config, 0.48f * scale, 1.4f,
                (go, body, _) =>
                {
                    body.transform.localScale = new Vector3(scale, scale, 1f);
                    go.AddComponent<EnemyMovement>();
                });
        }

        /// <summary>
        /// A wall of the labyrinth docks: two girders across the screen with a gap at the wave's x, drifting down. They
        /// hurt, stop everyone's shots and cannot be destroyed: fly through the gap.
        /// </summary>
        static Enemy WallPrefab()
        {
            var config = Data<EnemyConfig>("EnemyDockWall", c =>
            {
                c.hitPoints = 1; c.fallSpeed = 3.6f; c.contactDamage = 1; c.specialCharge = 0f; c.gold = 0;
                c.bulletPrefab = null;
            });
            var walls = Data<DockWallConfig>("DockWall", c =>
            {
                c.gapHalfWidth = 1.8f; c.halfThickness = 0.45f; c.wallLength = 16f; c.damage = 1;
            });
            Sprite light = ProceduralArt.Glow("glow_dock_light", 24, Hex("#FFC23A"));
            // No round body of its own: only the girders touch anything, so it cannot be shot or rammed.
            var go = new GameObject("EnemyDockWall") { layer = EnemyShip };
            foreach (float side in new[] { -1f, 1f })
            {
                float centre = side * (walls.gapHalfWidth + walls.wallLength / 2f);
                SteelGirder(go, side < 0f ? "WallLeft" : "WallRight", new Vector2(centre, 0f), walls.wallLength,
                    walls.halfThickness, true, walls.damage);
                GameObject lamp = Child(go, side < 0f ? "LightLeft" : "LightRight",
                    new Vector2(side * (walls.gapHalfWidth + 0.15f), 0f));
                lamp.transform.localScale = Vector3.one * 1.2f;
                SpriteRenderer glow = AddSprite(lamp, light, EnemyOrder);
                Set(lamp.AddComponent<Flicker>(), ("targets", new[] { glow }));
            }
            Set(go.AddComponent<Enemy>(), ("config", config));
            go.AddComponent<EnemyMovement>();
            Set(go.AddComponent<DockWall>(), ("config", walls));
            return SavePrefab(go, "EnemyDockWall").GetComponent<Enemy>();
        }
    }
}
