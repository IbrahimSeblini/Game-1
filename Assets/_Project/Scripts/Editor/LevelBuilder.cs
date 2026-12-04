using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Creates the data assets, prefabs and scene for Level 1.
    /// Existing data assets are left untouched, so hand-tuned balance survives a rebuild.
    /// </summary>
    public static class LevelBuilder
    {
        const string Root = "Assets/_Project";
        const string ScenePath = Root + "/Scenes/Level.unity";
        const int RefWidth = 960, RefHeight = 540;

        // Physics layers, so that only pairs which can actually hit each other are tested.
        const int PlayerShip = 8, PlayerShot = 9, EnemyShip = 10, EnemyShot = 11;

        static Material _unlit;

        [MenuItem("Game/Build Level 1")]
        public static void Build()
        {
            foreach (string dir in new[] { "Data", "Prefabs", "Scenes" })
                Directory.CreateDirectory($"{Root}/{dir}");
            AssetDatabase.Refresh();
            ConfigureLayers();

            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _unlit = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

            Sprite hero = ProceduralArt.Load($"{Root}/Art/Sprites/hero_saqrion.png");
            Sprite scoutArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_scout.png");
            Sprite diverArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_diver.png");
            Sprite gunshipArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_gunship.png");
            Sprite playerShotArt = ProceduralArt.PlayerBullet();
            Sprite enemyShotArt = ProceduralArt.EnemyBullet();
            Sprite hitDot = ProceduralArt.HitboxMarker();

            Bullet playerBullet = BulletPrefab("PlayerBullet", playerShotArt, false);
            Bullet enemyBullet = BulletPrefab("EnemyBullet", enemyShotArt, true);
            SpriteAnimation smallBlast = EffectPrefab("EnemyExplosion", ProceduralArt.Explosion("blast_small", 96, 10, 3), 24f);
            SpriteAnimation bigBlast = EffectPrefab("PlayerExplosion", ProceduralArt.Explosion("blast_big", 192, 12, 9), 20f);

            var scoutConfig = Data<EnemyConfig>("EnemyScout", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 1.8f; c.swayAmplitude = 1.2f; c.swayFrequency = 1.6f;
                c.firstShotDelay = 1f; c.shotInterval = 2.2f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 4.5f; c.bulletPrefab = enemyBullet;
            });
            var diverConfig = Data<EnemyConfig>("EnemyDiver", c =>
            {
                c.hitPoints = 2; c.fallSpeed = 2.8f;
            });
            var gunshipConfig = Data<EnemyConfig>("EnemyGunship", c =>
            {
                c.hitPoints = 24; c.fallSpeed = 0.75f; c.swayAmplitude = 0.7f; c.swayFrequency = 0.7f;
                c.firstShotDelay = 2.4f; c.shotInterval = 2.6f; c.telegraphTime = 0.6f;
                c.bulletSpeed = 3.8f; c.bulletCount = 5; c.spreadAngle = 60f; c.bulletPrefab = enemyBullet;
            });
            var dive = Data<DiverConfig>("DiverAttack", c =>
            {
                c.aimHeight = 3.2f; c.warnTime = 0.7f; c.diveSpeed = 9f;
            });

            Enemy scout = EnemyPrefab("EnemyScout", scoutArt, enemyShotArt, scoutConfig, 0.5f, new Vector2(0f, 0.2f), 1f);
            Enemy diver = EnemyPrefab("EnemyDiver", diverArt, enemyShotArt, diverConfig, 0.45f, new Vector2(0f, -0.2f), 1f, dive);
            Enemy gunship = EnemyPrefab("EnemyGunship", gunshipArt, enemyShotArt, gunshipConfig, 1.05f,
                new Vector2(0f, 0.33f), 2.2f);

            var playerConfig = Data<PlayerConfig>("Player", c =>
            {
                c.moveSpeed = 9f; c.hitRadius = 0.12f; c.boundsHalfSize = new Vector2(9f, 4.6f);
            });
            var weapon = Data<WeaponConfig>("PlayerWeapon", c =>
            {
                c.shotsPerSecond = 6f; c.bulletSpeed = 16f; c.damage = 1; c.muzzleOffset = 1.15f;
                c.bulletPrefab = playerBullet; c.prewarm = 24;
            });
            var area = Data<SpawnConfig>("LevelSpawns", c =>
            {
                c.spawnHeight = 7.3f; c.spawnHalfWidth = 7.8f; c.despawnHeight = 7.4f; c.bulletPrewarm = 64;
            });
            var config = Data<LevelConfig>("Level", c => { c.restartDelay = 0.7f; c.targetFrameRate = 60; });
            var sounds = Data<SoundBank>("Sounds", FillSounds);

            LevelDefinition level = Data<LevelDefinition>("Level01", c =>
            {
                c.title = "LEVEL 1";
                c.subtitle = "Earth - Skies over the research base";
                c.waves = Level1Waves(scout, diver, gunship);
            });
            // Art is regenerated on every build, so the backdrop is always reassigned.
            level.backdrops = new[]
            {
                new LevelDefinition.Backdrop { sprite = ProceduralArt.EarthGround(), speed = 0.7f, tint = Color.white },
                new LevelDefinition.Backdrop { sprite = ProceduralArt.Clouds(), speed = 1.9f, tint = new Color(1f, 0.93f, 0.9f, 0.65f) }
            };
            EditorUtility.SetDirty(level);

            BuildScene(scene, hero, hitDot, playerConfig, weapon, area, config, level, sounds, smallBlast, bigBlast);
            AssetDatabase.SaveAssets();
            Debug.Log("Level 1 built: " + ScenePath);
        }

        static Wave[] Level1Waves(Enemy scout, Enemy diver, Enemy gunship)
        {
            var waves = new List<Wave>();
            void Add(float time, Enemy enemy, int count, float interval, float x, float xStep = 0f) =>
                waves.Add(new Wave { time = time, enemy = enemy, count = count, interval = interval, x = x, xStep = xStep });

            // Warm up: scouts only.
            Add(3, scout, 1, 0, 0f);
            Add(8, scout, 2, 1.2f, -0.5f, 1f);
            Add(15, scout, 3, 1f, -0.6f, 0.6f);
            Add(23, scout, 4, 0.9f, 0.7f, -0.45f);
            Add(32, scout, 3, 0.6f, -0.7f, 0.15f);
            Add(34, scout, 3, 0.6f, 0.7f, -0.15f);
            Add(44, scout, 5, 0.8f, -0.8f, 0.4f);
            // The diver arrives, alone first.
            Add(56, diver, 1, 0, 0f);
            Add(62, diver, 2, 1.6f, -0.6f, 1.2f);
            Add(70, diver, 3, 1.2f, -0.7f, 0.7f);
            Add(80, scout, 4, 1f, -0.6f, 0.4f);
            Add(83, diver, 2, 2f, 0.5f, -1f);
            Add(94, scout, 6, 0.7f, -0.8f, 0.32f);
            Add(104, diver, 4, 1f, 0.75f, -0.5f);
            Add(112, scout, 3, 0.8f, -0.3f, 0.3f);
            Add(114, diver, 2, 1.5f, -0.8f, 1.6f);
            // The gunship arrives.
            Add(128, gunship, 1, 0, 0f);
            Add(142, scout, 4, 1f, 0.8f, -0.5f);
            Add(152, gunship, 1, 0, -0.45f);
            Add(160, diver, 3, 1.3f, 0.6f, -0.2f);
            Add(170, scout, 6, 0.6f, -0.75f, 0.3f);
            Add(180, gunship, 2, 3f, -0.55f, 1.1f);
            // Everything together.
            Add(196, scout, 5, 0.7f, 0.8f, -0.4f);
            Add(204, diver, 5, 0.9f, -0.8f, 0.4f);
            Add(214, gunship, 1, 0, 0.3f);
            Add(216, scout, 4, 1.2f, -0.8f, 0.15f);
            Add(228, diver, 3, 0.7f, -0.2f, 0.2f);
            Add(232, scout, 6, 0.6f, 0.75f, -0.3f);
            Add(242, gunship, 1, 0, -0.6f);
            Add(245, gunship, 1, 0, 0.6f);
            Add(256, diver, 4, 1.2f, 0.7f, -0.45f);
            // Finale.
            Add(266, scout, 8, 0.5f, -0.85f, 0.24f);
            Add(272, diver, 6, 0.9f, 0.8f, -0.32f);
            Add(278, gunship, 1, 0, 0f);
            Add(284, scout, 8, 0.6f, 0.85f, -0.24f);
            Add(292, gunship, 2, 2f, -0.5f, 1f);
            Add(296, scout, 4, 1f, -0.4f, 0.27f);
            return waves.ToArray();
        }

        static void FillSounds(SoundBank bank)
        {
            SoundBank.Sound Sound(string path, float volume, float minInterval = 0f) => new()
            {
                clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/{path}.wav"),
                volume = volume,
                minInterval = minInterval
            };
            bank.playerShot = Sound("SFX/player_shot", 0.18f, 0.1f);
            bank.enemyShot = Sound("SFX/enemy_shot", 0.4f, 0.08f);
            bank.enemyExplosion = Sound("SFX/enemy_explosion", 0.55f, 0.06f);
            bank.playerExplosion = Sound("SFX/player_explosion", 0.8f);
            bank.levelComplete = Sound("SFX/level_complete", 0.8f);
            bank.music = Sound("Music/level1_loop", 0.35f);
        }

        static void BuildScene(UnityEngine.SceneManagement.Scene scene, Sprite hero, Sprite hitDot,
            PlayerConfig playerConfig, WeaponConfig weapon, SpawnConfig area, LevelConfig config, LevelDefinition level,
            SoundBank sounds, SpriteAnimation smallBlast, SpriteAnimation bigBlast)
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = RefHeight / 2f / ProceduralArt.PixelsPerUnit;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.05f, 0.11f);
            cameraObject.AddComponent<AudioListener>();
            var pixel = cameraObject.AddComponent<PixelPerfectCamera>();
            pixel.assetsPPU = ProceduralArt.PixelsPerUnit;
            pixel.refResolutionX = RefWidth;
            pixel.refResolutionY = RefHeight;
            // Always show exactly the same play area, whatever the window size.
            pixel.cropFrame = PixelPerfectCamera.CropFrame.StretchFill;

            var pools = new GameObject("Pools").AddComponent<Pools>();

            var player = new GameObject("Player") { layer = PlayerShip };
            player.transform.position = new Vector3(0, -3.2f, 0);
            AddSprite(player, hero, 5);
            // Centred on the star emblem.
            var core = new Vector2(0f, 0.08f);
            var dot = new GameObject("HitboxMarker");
            dot.transform.SetParent(player.transform, false);
            dot.transform.localPosition = core;
            AddSprite(dot, hitDot, 6);
            var hitbox = player.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            hitbox.offset = core;
            AddKinematicBody(player);
            var movement = player.AddComponent<PlayerMovement>();
            Set(movement, ("config", playerConfig), ("view", camera));
            var gun = player.AddComponent<PlayerWeapon>();
            Set(gun, ("config", weapon), ("pools", pools));
            var health = player.AddComponent<PlayerHealth>();
            Set(health, ("config", playerConfig), ("hitbox", hitbox));

            var spawner = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
            Set(spawner, ("config", area), ("target", player.transform), ("pools", pools));

            var director = new GameObject("LevelDirector").AddComponent<LevelDirector>();
            Set(director, ("level", level), ("spawner", spawner), ("player", health));

            var backdrop = new GameObject("Backdrop").AddComponent<ScrollingBackdrop>();
            Set(backdrop, ("director", director), ("material", _unlit));

            var effects = new GameObject("LevelEffects").AddComponent<LevelEffects>();
            Set(effects, ("pools", pools), ("spawner", spawner), ("player", health), ("enemyExplosion", smallBlast),
                ("playerExplosion", bigBlast));

            var audioObject = new GameObject("LevelAudio");
            var effectSource = audioObject.AddComponent<AudioSource>();
            effectSource.playOnAwake = false;
            var musicSource = audioObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            var levelAudio = audioObject.AddComponent<LevelAudio>();
            Set(levelAudio, ("bank", sounds), ("effects", effectSource), ("music", musicSource), ("weapon", gun),
                ("player", health), ("spawner", spawner), ("director", director));

            var flow = new GameObject("LevelFlow");
            var restart = flow.AddComponent<LevelRestart>();
            Set(restart, ("config", config), ("player", health));
            Set(flow.AddComponent<FrameRateCap>(), ("config", config));
            Set(flow.AddComponent<PerfProbe>(), ("director", director), ("player", health));

            LevelUiBuilder.Build(director, health, restart);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static Bullet BulletPrefab(string name, Sprite sprite, bool hostile)
        {
            var go = new GameObject(name) { layer = hostile ? EnemyShot : PlayerShot };
            AddSprite(go, sprite, hostile ? 10 : 3);
            if (hostile)
            {
                var circle = go.AddComponent<CircleCollider2D>();
                circle.isTrigger = true;
                circle.radius = 0.15f;
            }
            else
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(0.38f, 0.5f);
            }
            AddKinematicBody(go);
            var bullet = go.AddComponent<Bullet>();
            var serialized = new SerializedObject(bullet);
            serialized.FindProperty("despawnHalfWidth").floatValue = 10.5f;
            serialized.FindProperty("despawnHalfHeight").floatValue = 6.2f;
            serialized.FindProperty("hostile").boolValue = hostile;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<Bullet>();
        }

        static SpriteAnimation EffectPrefab(string name, Sprite[] frames, float framesPerSecond)
        {
            var go = new GameObject(name);
            AddSprite(go, frames[0], 9);
            var animation = go.AddComponent<SpriteAnimation>();
            var serialized = new SerializedObject(animation);
            SerializedProperty list = serialized.FindProperty("frames");
            list.arraySize = frames.Length;
            for (int i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            serialized.FindProperty("framesPerSecond").floatValue = framesPerSecond;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<SpriteAnimation>();
        }

        static Enemy EnemyPrefab(string name, Sprite sprite, Sprite warningSprite, EnemyConfig config, float radius,
            Vector2 warningPosition, float explosionScale, DiverConfig dive = null)
        {
            var go = new GameObject(name) { layer = EnemyShip };
            SpriteRenderer body = AddSprite(go, sprite, 4);
            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = radius;
            AddKinematicBody(go);

            var warning = new GameObject("ShotWarning");
            warning.transform.SetParent(go.transform, false);
            warning.transform.localPosition = warningPosition;
            AddSprite(warning, warningSprite, 7);
            warning.SetActive(false);

            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var serialized = new SerializedObject(enemy);
            serialized.FindProperty("explosionScale").floatValue = explosionScale;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Set(go.AddComponent<HitFlash>(), ("body", body));

            if (dive != null) Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
            else
            {
                go.AddComponent<EnemyMovement>();
                Set(go.AddComponent<EnemyShooter>(), ("warning", warning));
            }
            return SavePrefab(go, name).GetComponent<Enemy>();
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
            renderer.sharedMaterial = _unlit;
            return renderer;
        }

        static void AddKinematicBody(GameObject go)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
        }

        internal static void Set(UnityEngine.Object target, params (string field, UnityEngine.Object value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, UnityEngine.Object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null) throw new ArgumentException($"{target.GetType().Name} has no field '{field}'");
                property.objectReferenceValue = value;
            }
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

        static void ConfigureLayers()
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tags.FindProperty("layers");
            layers.GetArrayElementAtIndex(PlayerShip).stringValue = nameof(PlayerShip);
            layers.GetArrayElementAtIndex(PlayerShot).stringValue = nameof(PlayerShot);
            layers.GetArrayElementAtIndex(EnemyShip).stringValue = nameof(EnemyShip);
            layers.GetArrayElementAtIndex(EnemyShot).stringValue = nameof(EnemyShot);
            tags.ApplyModifiedPropertiesWithoutUndo();

            int[] ours = { PlayerShip, PlayerShot, EnemyShip, EnemyShot };
            foreach (int a in ours)
                foreach (int b in ours)
                {
                    bool hits = Pair(a, b, PlayerShip, EnemyShip) || Pair(a, b, PlayerShip, EnemyShot) ||
                                Pair(a, b, PlayerShot, EnemyShip);
                    Physics2D.IgnoreLayerCollision(a, b, !hits);
                }
        }

        static bool Pair(int a, int b, int x, int y) => (a == x && b == y) || (a == y && b == x);
    }
}
