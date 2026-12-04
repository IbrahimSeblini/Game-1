using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Wave = Game.LevelDefinition.Wave;
using Layer = Game.LevelDefinition.Layer;
using CloudLayer = Game.LevelDefinition.CloudLayer;

namespace Game.EditorTools
{
    /// <summary>
    /// Creates the data assets, prefabs and scene for Level 1 (portrait).
    /// Existing data assets are kept unless the "reset balance" menu is used, so hand-tuned values survive.
    /// </summary>
    public static class LevelBuilder
    {
        const string Root = "Assets/_Project";
        const string ScenePath = Root + "/Scenes/Level.unity";

        // Physics layers, so that only pairs which can actually hit each other are tested.
        const int PlayerShip = 8, PlayerShot = 9, EnemyShip = 10, EnemyShot = 11;

        // Drawing order, back to front.
        const int FarStarsOrder = -120, NebulaOrder = -115, NearStarsOrder = -110, PlanetOrder = -105,
            FarRockOrder = -100, LandmarkOrder = -95, ShadowOrder = -90, NearRockOrder = -60, PlayerShotOrder = 3,
            EnemyOrder = 10, PlayerOrder = 20, EffectOrder = 30, EnemyShotOrder = 40;

        // Ship outlines: friend and foe read at a glance on any background.
        static readonly Color HeroOutline = new(0.62f, 0.95f, 1f, 0.9f);
        static readonly Color EnemyOutline = new(1f, 0.36f, 0.22f, 0.85f);

        // Scenery is kept darker than the ships.
        static readonly Color SceneryTint = new(0.62f, 0.66f, 0.76f);
        static readonly Color ShadowColor = new(0.02f, 0.03f, 0.1f, 0.45f);

        static Material _unlit;
        static bool _resetData;

        [MenuItem("Game/Build Level 1")]
        public static void Build() => Build(false);

        [MenuItem("Game/Build Level 1 (reset balance data)")]
        public static void BuildAndReset() => Build(true);

        static void Build(bool resetData)
        {
            _resetData = resetData;
            foreach (string dir in new[] { "Data", "Prefabs", "Scenes", "Settings" })
                Directory.CreateDirectory($"{Root}/{dir}");
            AssetDatabase.Refresh();
            ConfigureLayers();

            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _unlit = AssetDatabase.LoadAssetAtPath<Material>(
                "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

            var display = Data<DisplayConfig>("Display", c =>
            {
                c.referenceWidth = 720; c.referenceHeight = 1280; c.pixelsPerUnit = ProceduralArt.PixelsPerUnit;
                c.maxSupersample = 3;
            });

            Sprite hero = ProceduralArt.Load($"{Root}/Art/Sprites/hero_saqrion.png");
            Sprite scoutArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_scout.png");
            Sprite diverArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_diver.png");
            Sprite gunshipArt = ProceduralArt.Load($"{Root}/Art/Sprites/enemy_gunship.png");
            Sprite enemyShotArt = ProceduralArt.EnemyBullet();

            Bullet playerBullet = BulletPrefab("PlayerBullet", ProceduralArt.PlayerBullet(), false);
            Bullet enemyBullet = BulletPrefab("EnemyBullet", enemyShotArt, true);
            SpriteAnimation smallBlast = EffectPrefab("EnemyExplosion", ProceduralArt.Explosion("blast_small", 96, 10, 3), 24f);
            SpriteAnimation bigBlast = EffectPrefab("PlayerExplosion", ProceduralArt.Explosion("blast_big", 192, 12, 9), 20f);
            SpriteAnimation spark = EffectPrefab("HitSpark", ProceduralArt.HitSpark(), 30f);

            // Portrait play area: 15 x 26.7 world units. Enemies are more aggressive since the player has health.
            var scoutConfig = Data<EnemyConfig>("EnemyScout", c =>
            {
                c.hitPoints = 3; c.fallSpeed = 2.6f; c.swayAmplitude = 1.4f; c.swayFrequency = 1.6f; c.contactDamage = 2;
                c.firstShotDelay = 0.9f; c.shotInterval = 1.8f; c.telegraphTime = 0.35f;
                c.bulletSpeed = 6f; c.bulletDamage = 1; c.bulletCount = 1; c.spreadAngle = 0f; c.bulletPrefab = enemyBullet;
            });
            var diverConfig = Data<EnemyConfig>("EnemyDiver", c =>
            {
                c.hitPoints = 2; c.fallSpeed = 4.5f; c.swayAmplitude = 0f; c.swayFrequency = 0f; c.contactDamage = 2;
                c.bulletPrefab = null;
            });
            var gunshipConfig = Data<EnemyConfig>("EnemyGunship", c =>
            {
                c.hitPoints = 26; c.fallSpeed = 1.1f; c.swayAmplitude = 0.8f; c.swayFrequency = 0.7f; c.contactDamage = 3;
                c.firstShotDelay = 2f; c.shotInterval = 2.3f; c.telegraphTime = 0.6f;
                c.bulletSpeed = 5.2f; c.bulletDamage = 1; c.bulletCount = 7; c.spreadAngle = 70f; c.bulletPrefab = enemyBullet;
            });
            var dive = Data<DiverConfig>("DiverAttack", c =>
            {
                c.aimHeight = 6f; c.warnTime = 0.65f; c.diveSpeed = 12f;
            });

            Enemy scout = EnemyPrefab("EnemyScout", scoutArt, enemyShotArt, scoutConfig, 0.5f, new Vector2(0f, 0.2f), 1f);
            Enemy diver = EnemyPrefab("EnemyDiver", diverArt, enemyShotArt, diverConfig, 0.45f, new Vector2(0f, -0.2f), 1f, dive);
            Enemy gunship = EnemyPrefab("EnemyGunship", gunshipArt, enemyShotArt, gunshipConfig, 1.05f,
                new Vector2(0f, 0.33f), 2.2f);

            var playerConfig = Data<PlayerConfig>("Player", c =>
            {
                c.moveSpeed = 11f; c.dragSensitivity = 1f; c.boundsHalfSize = new Vector2(6.9f, 12.4f);
                c.maxHealth = 5; c.recoveryTime = 1.2f; c.blinksPerSecond = 12f; c.hitRadius = 0.14f;
            });
            var weapon = Data<WeaponConfig>("PlayerWeapon", c =>
            {
                c.shotsPerSecond = 7f; c.bulletSpeed = 24f; c.damage = 1; c.muzzleOffset = 1.2f;
                c.bulletPrefab = playerBullet; c.prewarm = 40;
            });
            var area = Data<SpawnConfig>("LevelSpawns", c =>
            {
                c.spawnHeight = 14.6f; c.spawnHalfWidth = 6f; c.despawnHeight = 14.8f; c.despawnHalfWidth = 9.5f;
                c.bulletPrewarm = 80;
            });
            var config = Data<LevelConfig>("Level", c => { c.restartDelay = 0.7f; c.targetFrameRate = 60; });
            var sounds = Data<SoundBank>("Sounds", FillSounds);

            LevelDefinition level = Data<LevelDefinition>("Level01", c =>
            {
                c.title = "LEVEL 1";
                c.subtitle = "Earth orbit - to the Moon";
                c.waves = Level1Waves(scout, diver, gunship);
            });
            // Scenery art is regenerated on every build, so it is always reassigned.
            Level1Scenery(level, display);
            EditorUtility.SetDirty(level);

            BuildScene(scene, display, hero, playerConfig, weapon, area, config, level, sounds, smallBlast, bigBlast, spark);
            AssetDatabase.SaveAssets();
            Debug.Log("Level 1 built: " + ScenePath);
        }

        static void Level1Scenery(LevelDefinition level, DisplayConfig display)
        {
            int w = display.referenceWidth, h = display.referenceHeight;
            Sprite farStars = ProceduralArt.Stars("stars_far", w, h, 520, 0.55f, false, 42);
            Sprite nearStars = ProceduralArt.Stars("stars_near", w, h, 2600, 1f, false, 77);
            Sprite earth = ProceduralArt.CutOutSky($"{Root}/Art/Backgrounds/earth_orbit.png", "earth_planet");
            Sprite station = ProceduralArt.Load($"{Root}/Art/Sprites/orbital_station.png");
            Sprite moon = ProceduralArt.Load($"{Root}/Art/Backgrounds/moon.png");
            Sprite[] nebulae = Numbered($"{Root}/Art/Backgrounds/nebula_", 4);
            Sprite[] asteroids = Numbered($"{Root}/Art/Backgrounds/asteroid_", 4);

            const float forever = 100000f;
            float bottom = -display.WorldHeight / 2f;
            const float earthSpeed = 0.12f, moonSpeed = 0.16f, stationSpeed = 1.1f;
            level.layers = new[]
            {
                new Layer { sprite = farStars, repeat = true, speed = 0.25f, scale = 1f, tint = Color.white,
                    sortingOrder = FarStarsOrder, visibleFrom = 0f, visibleUntil = forever, fadeTime = 1f },
                new Layer { sprite = nearStars, repeat = true, speed = 0.7f, scale = 1f, tint = Color.white,
                    sortingOrder = NearStarsOrder, visibleFrom = 0f, visibleUntil = forever, fadeTime = 1f },
                // The ship launches over Earth, which slowly sinks out of view.
                new Layer { sprite = earth, start = new Vector2(0f, bottom + 3.2f), speed = earthSpeed, scale = 2.4f,
                    tint = SceneryTint, sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = forever, fadeTime = 1f },
                // The orbital station the ship takes off from.
                new Layer { sprite = station, start = new Vector2(0f, -7.4f), speed = stationSpeed, scale = 1.6f,
                    tint = SceneryTint, sortingOrder = LandmarkOrder, visibleFrom = 0f, visibleUntil = 40f, fadeTime = 1f },
                // The Moon rises over the last part of the level.
                new Layer { sprite = moon, start = new Vector2(2.5f, 3f + moonSpeed * 300f), speed = moonSpeed, scale = 2.6f,
                    tint = new Color(0.5f, 0.52f, 0.6f), sortingOrder = PlanetOrder, visibleFrom = 170f, visibleUntil = forever, fadeTime = 1f }
            };
            level.clouds = new[]
            {
                // Dim and bluish so they stay far back and enemy bullets stand out against them.
                new CloudLayer { sprites = nebulae, count = 2, speed = 0.3f, alpha = 0.32f, sortingOrder = NebulaOrder,
                    scaleRange = new Vector2(3f, 4f), tint = new Color(0.5f, 0.52f, 0.78f), visibleFrom = 30f, visibleUntil = forever,
                    fadeTime = 25f },
                // An asteroid belt in the middle of the level: a dim far layer and a near layer.
                new CloudLayer { sprites = asteroids, count = 6, speed = 1.3f, alpha = 1f, sortingOrder = FarRockOrder,
                    scaleRange = new Vector2(0.45f, 0.7f), tint = new Color(0.32f, 0.34f, 0.44f), spin = 12f,
                    visibleFrom = 85f, visibleUntil = 215f, fadeTime = 15f },
                new CloudLayer { sprites = asteroids, count = 4, speed = 2.6f, alpha = 1f, sortingOrder = NearRockOrder,
                    scaleRange = new Vector2(0.9f, 1.3f), tint = new Color(0.55f, 0.57f, 0.66f), spin = 20f,
                    visibleFrom = 110f, visibleUntil = 200f, fadeTime = 10f }
            };

            // Deep blue lit by Earth at the start, darkening to violet-black near the Moon.
            var sky = new Gradient();
            sky.SetKeys(new[]
            {
                new GradientColorKey(Hex("#0C1636"), 0f), new GradientColorKey(Hex("#080D24"), 0.3f),
                new GradientColorKey(Hex("#0A0820"), 0.6f), new GradientColorKey(Hex("#050410"), 1f)
            }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            level.sky = sky;
        }

        static Sprite[] Numbered(string prefix, int count)
        {
            var sprites = new Sprite[count];
            for (int i = 0; i < count; i++) sprites[i] = ProceduralArt.Load($"{prefix}{i}.png");
            return sprites;
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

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

        static void BuildScene(UnityEngine.SceneManagement.Scene scene, DisplayConfig display, Sprite hero,
            PlayerConfig playerConfig, WeaponConfig weapon, SpawnConfig area, LevelConfig config, LevelDefinition level,
            SoundBank sounds, SpriteAnimation smallBlast, SpriteAnimation bigBlast, SpriteAnimation spark)
        {
            // Draws the game into a texture (see GameScreen).
            var cameraObject = new GameObject("GameCamera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = display.WorldHeight / 2f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            var shake = cameraObject.AddComponent<CameraShake>();

            // Clears the real screen; the interface (with the game picture) is drawn on top.
            var screenCamera = new GameObject("ScreenCamera").AddComponent<Camera>();
            screenCamera.cullingMask = 0;
            screenCamera.clearFlags = CameraClearFlags.SolidColor;
            screenCamera.backgroundColor = Color.black;
            screenCamera.depth = -10;

            var volume = new GameObject("PostEffects").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = PostEffects();

            var pools = new GameObject("Pools").AddComponent<Pools>();

            // ---- Player
            var player = new GameObject("Player") { layer = PlayerShip };
            player.transform.position = new Vector3(0, -9f, 0);
            SpriteRenderer body = AddSprite(Child(player, "Visual"), hero, PlayerOrder);
            SpriteRenderer shadow = Shadow(player, body);
            SpriteRenderer heroOutline = Outline(body, PlayerOrder - 2, HeroOutline);

            // Engine glows sit on the baked-in flames; they lean and flicker with the ship.
            Sprite engineGlow = ProceduralArt.Glow("glow_cyan", 24, Hex("#5FE6FF"));
            var glows = new List<SpriteRenderer>();
            foreach (float x in new[] { -0.42f, 0.42f })
            {
                GameObject g = Child(body.gameObject, "EngineGlow", new Vector2(x, -1.02f));
                g.transform.localScale = new Vector3(1f, 1.5f, 1f);
                glows.Add(AddSprite(g, engineGlow, PlayerOrder - 1));
            }
            Set(player.AddComponent<Flicker>(), ("targets", glows.ToArray()));

            GameObject flash = Child(body.gameObject, "MuzzleFlash", new Vector2(0f, 1.25f));
            AddSprite(flash, ProceduralArt.MuzzleFlash(), PlayerOrder + 1);

            // Centred on the star emblem.
            var core = new Vector2(0f, 0.08f);
            AddSprite(Child(player, "HitboxMarker", core), ProceduralArt.HitboxMarker(), PlayerOrder + 1);
            var hitbox = player.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            hitbox.offset = core;
            AddKinematicBody(player);

            var movement = player.AddComponent<PlayerMovement>();
            var gun = player.AddComponent<PlayerWeapon>();
            Set(gun, ("config", weapon), ("pools", pools));
            Set(player.AddComponent<MuzzleFlash>(), ("weapon", gun), ("flash", flash));
            var health = player.AddComponent<PlayerHealth>();
            Set(health, ("config", playerConfig), ("hitbox", hitbox));
            var blinking = new List<SpriteRenderer>(glows) { body, shadow, heroOutline };
            Set(player.AddComponent<DamageBlink>(), ("health", health), ("config", playerConfig),
                ("renderers", blinking.ToArray()));
            Set(player.AddComponent<ShipBank>(), ("visual", body.transform));
            Set(player.AddComponent<DropShadow>(), ("source", body), ("shadow", shadow));

            // ---- Level
            var spawner = new GameObject("EnemySpawner").AddComponent<EnemySpawner>();
            Set(spawner, ("config", area), ("target", player.transform), ("pools", pools));

            var director = new GameObject("LevelDirector").AddComponent<LevelDirector>();
            Set(director, ("level", level), ("spawner", spawner), ("player", health));

            var backdrop = new GameObject("Backdrop").AddComponent<ScrollingBackdrop>();
            Set(backdrop, ("director", director), ("display", display), ("material", _unlit), ("view", camera));
            var cloudField = new GameObject("Clouds").AddComponent<CloudField>();
            Set(cloudField, ("director", director), ("display", display), ("material", _unlit));

            var effects = new GameObject("LevelEffects").AddComponent<LevelEffects>();
            Set(effects, ("pools", pools), ("spawner", spawner), ("player", health), ("shake", shake),
                ("enemyExplosion", smallBlast), ("playerExplosion", bigBlast), ("hitSpark", spark));

            var audioObject = new GameObject("LevelAudio");
            var effectSource = audioObject.AddComponent<AudioSource>();
            effectSource.playOnAwake = false;
            var musicSource = audioObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            Set(audioObject.AddComponent<LevelAudio>(), ("bank", sounds), ("effects", effectSource),
                ("music", musicSource), ("weapon", gun), ("player", health), ("spawner", spawner), ("director", director));

            var flow = new GameObject("LevelFlow");
            var restart = flow.AddComponent<LevelRestart>();
            Set(restart, ("config", config), ("player", health));
            Set(flow.AddComponent<FrameRateCap>(), ("config", config));
            Set(flow.AddComponent<PerfProbe>(), ("director", director), ("player", health));

            GameScreen screen = LevelUiBuilder.Build(display, camera, director, health, restart);
            Set(movement, ("config", playerConfig), ("screen", screen));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        /// <summary>Soft bloom so bullets, engines and explosions glow, plus a light vignette to frame the action.</summary>
        static VolumeProfile PostEffects()
        {
            string path = $"{Root}/Settings/LevelPostEffects.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile != null && !_resetData) return profile;
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            foreach (VolumeComponent existing in profile.components.ToArray())
            {
                profile.Remove(existing.GetType());
                UnityEngine.Object.DestroyImmediate(existing, true);
            }

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.75f);
            bloom.intensity.Override(0.9f);
            bloom.scatter.Override(0.6f);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.5f);
            var grade = profile.Add<ColorAdjustments>(true);
            grade.contrast.Override(8f);
            grade.saturation.Override(10f);
            foreach (VolumeComponent component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            return profile;
        }

        static GameObject Child(GameObject parent, string name, Vector2 position = default)
        {
            var go = new GameObject(name) { layer = parent.layer };
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = position;
            return go;
        }

        /// <summary>A coloured edge drawn just behind the ship, moving with its visual.</summary>
        static SpriteRenderer Outline(SpriteRenderer body, int order, Color color)
        {
            SpriteRenderer outline = AddSprite(Child(body.gameObject, "Outline"), ProceduralArt.Outline(body.sprite), order);
            outline.color = color;
            return outline;
        }

        static SpriteRenderer Shadow(GameObject owner, SpriteRenderer source)
        {
            SpriteRenderer shadow = AddSprite(Child(owner, "Shadow"), source.sprite, ShadowOrder);
            shadow.color = ShadowColor;
            return shadow;
        }

        static Bullet BulletPrefab(string name, Sprite sprite, bool hostile)
        {
            var go = new GameObject(name) { layer = hostile ? EnemyShot : PlayerShot };
            AddSprite(go, sprite, hostile ? EnemyShotOrder : PlayerShotOrder);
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
            serialized.FindProperty("despawnHalfWidth").floatValue = 8.5f;
            serialized.FindProperty("despawnHalfHeight").floatValue = 14.2f;
            serialized.FindProperty("hostile").boolValue = hostile;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return SavePrefab(go, name).GetComponent<Bullet>();
        }

        static SpriteAnimation EffectPrefab(string name, Sprite[] frames, float framesPerSecond)
        {
            var go = new GameObject(name);
            AddSprite(go, frames[0], EffectOrder);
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
            SpriteRenderer body = AddSprite(Child(go, "Visual"), sprite, EnemyOrder);
            SpriteRenderer shadow = Shadow(go, body);
            Outline(body, EnemyOrder - 1, EnemyOutline);
            var collider = go.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = radius;
            AddKinematicBody(go);

            GameObject warning = Child(go, "ShotWarning", warningPosition);
            AddSprite(warning, warningSprite, EnemyOrder + 3);
            warning.SetActive(false);

            var enemy = go.AddComponent<Enemy>();
            Set(enemy, ("config", config));
            var serialized = new SerializedObject(enemy);
            serialized.FindProperty("explosionScale").floatValue = explosionScale;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            Set(go.AddComponent<HitFlash>(), ("body", body));
            Set(go.AddComponent<DropShadow>(), ("source", body), ("shadow", shadow));

            if (dive != null) Set(go.AddComponent<DiverMovement>(), ("config", dive), ("warning", warning));
            else
            {
                go.AddComponent<EnemyMovement>();
                Set(go.AddComponent<EnemyShooter>(), ("warning", warning));
                Set(go.AddComponent<Hover>(), ("visual", body.transform));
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

        internal static void Set(UnityEngine.Object target, params (string field, object value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null) throw new ArgumentException($"{target.GetType().Name} has no field '{field}'");
                if (value is Array array)
                {
                    property.arraySize = array.Length;
                    for (int i = 0; i < array.Length; i++)
                        property.GetArrayElementAtIndex(i).objectReferenceValue = (UnityEngine.Object)array.GetValue(i);
                }
                else property.objectReferenceValue = (UnityEngine.Object)value;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static T Data<T>(string name, Action<T> init) where T : ScriptableObject
        {
            string path = $"{Root}/Data/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null && !_resetData) return asset;
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            init(asset);
            EditorUtility.SetDirty(asset);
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
