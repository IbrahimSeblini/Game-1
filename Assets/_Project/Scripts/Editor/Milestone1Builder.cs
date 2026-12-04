using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>
    /// Creates the Milestone 1 placeholder sprites, data assets, prefabs and scene.
    /// Existing data assets are left untouched, so hand-tuned balance survives a rebuild.
    /// </summary>
    public static class Milestone1Builder
    {
        const string Root = "Assets/_Project";
        const string ScenePath = Root + "/Scenes/Level.unity";
        const int PixelsPerUnit = 32;
        const int RefWidth = 640, RefHeight = 360;

        [MenuItem("Game/Build Milestone 1 Level")]
        public static void Build()
        {
            foreach (string dir in new[] { "Data", "Prefabs", "Scenes", "Art/Sprites" })
                Directory.CreateDirectory($"{Root}/{dir}");
            AssetDatabase.Refresh();

            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Sprite player = MakeSprite("ph_player", 48, 48, (x, y) =>
                Mathf.Abs(x) <= (1f - y) * 0.5f && y > -0.8f ? (Mathf.Abs(x) < 0.15f ? Hex("#D22A2A") : Hex("#F2F2F0")) : Color.clear);
            Sprite enemy = MakeSprite("ph_enemy", 32, 32, (x, y) =>
                Mathf.Abs(x) <= (1f + y) * 0.5f ? (Mathf.Abs(x) < 0.25f && y > 0f ? Hex("#FF3CC8") : Hex("#5A3CA0")) : Color.clear);
            Sprite playerShot = MakeSprite("ph_player_bullet", 6, 12, (x, y) => Mathf.Abs(x) < 0.4f ? Color.white : Hex("#5FE6FF"));
            Sprite enemyShot = MakeSprite("ph_enemy_bullet", 10, 10, (x, y) =>
                x * x + y * y > 1f ? Color.clear : x * x + y * y < 0.25f ? Color.white : Hex("#FF3CC8"));
            Sprite hitDot = MakeSprite("ph_hitbox", 8, 8, (x, y) =>
                x * x + y * y > 1f ? Color.clear : x * x + y * y < 0.3f ? Color.white : Hex("#14141E"));

            Bullet playerBullet = BulletPrefab("PlayerBullet", playerShot, 0.09f, false);
            Bullet enemyBullet = BulletPrefab("EnemyBullet", enemyShot, 0.12f, true);

            var playerConfig = Data<PlayerConfig>("Player", c =>
            {
                c.moveSpeed = 9f; c.hitRadius = 0.12f; c.boundsHalfSize = new Vector2(9.4f, 5.1f);
            });
            var weapon = Data<WeaponConfig>("PlayerWeapon", c =>
            {
                c.shotsPerSecond = 6f; c.bulletSpeed = 16f; c.damage = 1; c.muzzleOffset = 0.7f;
                c.bulletPrefab = playerBullet; c.prewarm = 24;
            });
            var enemyConfig = Data<EnemyConfig>("EnemyScout", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 1.8f; c.swayAmplitude = 1.2f; c.swayFrequency = 1.6f;
                c.firstShotDelay = 1f; c.shotInterval = 2.2f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 4.5f; c.bulletPrefab = enemyBullet;
            });
            Enemy enemyPrefab = EnemyPrefab(enemy, enemyShot, enemyConfig);
            var spawn = Data<SpawnConfig>("LevelSpawns", c =>
            {
                c.enemyPrefab = enemyPrefab; c.startDelay = 1f; c.interval = 1.1f; c.spawnHeight = 6.4f;
                c.spawnHalfWidth = 7.8f; c.despawnHeight = 6.6f; c.prewarm = 12; c.bulletPrewarm = 32;
            });
            var level = Data<LevelConfig>("Level", c => { c.restartDelay = 0.7f; c.targetFrameRate = 60; });

            BuildScene(scene, player, hitDot, playerConfig, weapon, spawn, level);
            AssetDatabase.SaveAssets();
            Debug.Log("Milestone 1 level built: " + ScenePath);
        }

        static void BuildScene(UnityEngine.SceneManagement.Scene scene, Sprite ship, Sprite hitDot, PlayerConfig playerConfig, WeaponConfig weapon,
            SpawnConfig spawn, LevelConfig level)
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = RefHeight / 2f / PixelsPerUnit;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex("#0A0C1C");
            cameraObject.AddComponent<AudioListener>();
            var pixel = cameraObject.AddComponent<PixelPerfectCamera>();
            pixel.assetsPPU = PixelsPerUnit;
            pixel.refResolutionX = RefWidth;
            pixel.refResolutionY = RefHeight;

            var player = new GameObject("Player");
            player.transform.position = new Vector3(0, -3.5f, 0);
            AddSprite(player, ship, 5);
            var dot = new GameObject("HitboxMarker");
            dot.transform.SetParent(player.transform, false);
            AddSprite(dot, hitDot, 6);
            var hitbox = player.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            AddKinematicBody(player);
            var movement = player.AddComponent<PlayerMovement>();
            Set(movement, "config", playerConfig);
            Set(movement, "view", camera);
            Set(player.AddComponent<PlayerWeapon>(), "config", weapon);
            var health = player.AddComponent<PlayerHealth>();
            Set(health, "config", playerConfig);
            Set(health, "hitbox", hitbox);

            var spawner = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
            Set(spawner, "config", spawn);
            Set(spawner, "target", player.transform);

            var restart = new GameObject("LevelRestart").AddComponent<LevelRestart>();
            Set(restart, "config", level);
            Set(restart, "player", health);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static Bullet BulletPrefab(string name, Sprite sprite, float radius, bool hostile)
        {
            var go = new GameObject(name);
            AddSprite(go, sprite, hostile ? 8 : 3);
            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = radius;
            AddKinematicBody(go);
            var bullet = go.AddComponent<Bullet>();
            var serialized = new SerializedObject(bullet);
            serialized.FindProperty("despawnHalfWidth").floatValue = 10.5f;
            serialized.FindProperty("despawnHalfHeight").floatValue = 6.2f;
            serialized.FindProperty("hostile").boolValue = hostile;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<Bullet>();
        }

        static Enemy EnemyPrefab(Sprite sprite, Sprite warningSprite, EnemyConfig config)
        {
            var go = new GameObject("EnemyScout");
            AddSprite(go, sprite, 4);
            var warning = new GameObject("ShotWarning");
            warning.transform.SetParent(go.transform, false);
            warning.transform.localPosition = new Vector3(0f, -0.55f, 0f);
            warning.transform.localScale = Vector3.one * 1.5f;
            AddSprite(warning, warningSprite, 7);
            warning.SetActive(false);
            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.4f;
            AddKinematicBody(go);
            var enemy = go.AddComponent<Enemy>();
            Set(enemy, "config", config);
            go.AddComponent<EnemyMovement>();
            Set(go.AddComponent<EnemyShooter>(), "warning", warning);
            return SavePrefab(go, "EnemyScout").GetComponent<Enemy>();
        }

        static GameObject SavePrefab(GameObject go, string name)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/{name}.prefab");
            UnityEngine.Object.DestroyImmediate(go);
            return prefab;
        }

        static SpriteRenderer AddSprite(GameObject go, Sprite sprite, int order)
        {
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            // Unlit: the scene has no 2D lights.
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");
            return renderer;
        }

        static void AddKinematicBody(GameObject go)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
        }

        static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static T Data<T>(string name, Action<T> init) where T : ScriptableObject
        {
            string path = $"{Root}/Data/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            init(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>Draws a sprite from a function of coordinates in -1..1.</summary>
        static Sprite MakeSprite(string name, int width, int height, Func<float, float, Color> paint)
        {
            string path = $"{Root}/Art/Sprites/{name}.png";
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    texture.SetPixel(x, y, paint((x + 0.5f) / width * 2f - 1f, (y + 0.5f) / height * 2f - 1f));
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
    }
}
