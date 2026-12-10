using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the ending film's scene (owner, 12e): King Vega's wreck and his fleeing fleets, the throne world blowing
    /// up, the flight home to Earth, and the hero setting out to rebuild Najmara. See <see cref="EndingDirector"/>.
    /// Drawn like a level: the game camera into the portrait play area, with bloom.
    /// </summary>
    internal static class EndingBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Ending.unity";
        const string Art = LevelBuilder.Root + "/Art";
        static readonly Vector2 Middle = new(0.5f, 0.5f);

        // Drawing order, back to front.
        const int StarsOrder = -200, StreakOrder = -180, LandmarkOrder = -150, PlanetOrder = -120, WorldOrder = -100,
            WreckOrder = 20, HeroOrder = 120, RingOrder = 170;

        public static void Build(SpriteAnimation pop)
        {
            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var display = TitleBuilder.Data<DisplayConfig>("Display");
            var ui = new UiFactory(UiArt.Build());
            Material additive = ShatterKit.Additive();
            EndingConfig config = Config();

            var setup = new GameObject("Setup");
            setup.AddComponent<NativeResolution>();
            LevelBuilder.Set(setup.AddComponent<FramePacing>(), ("config", TitleBuilder.Data<LevelConfig>("Level")));

            // ---- Cameras, as in the levels
            var cameraObject = new GameObject("GameCamera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0, 0, -10);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = display.WorldHeight / 2f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            var shake = cameraObject.AddComponent<CameraShake>();
            // The world blowing up shakes far harder than anything in a level.
            LevelBuilder.Set(shake, ("maxStrength", 1.2f), ("decay", 3.5f));
            var screenCamera = new GameObject("ScreenCamera").AddComponent<Camera>();
            screenCamera.cullingMask = 0;
            screenCamera.clearFlags = CameraClearFlags.SolidColor;
            screenCamera.backgroundColor = Color.black;
            screenCamera.depth = -10;
            var volume = new GameObject("PostEffects").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = LevelBuilder.PostEffects();
            var pools = new GameObject("Pools").AddComponent<Pools>();

            // ---- Space
            StarStream stars = Stars(display, additive);

            // The throne world, low on the screen, with its cracked self and the glow of its cracks over it.
            var world = new GameObject("ThroneWorld");
            world.transform.position = new Vector3(0f, -7.2f);
            const float worldScale = 1.55f;
            SpriteRenderer throne = Sprite(world, "Throne", Load("Backgrounds/throne_world.png"), WorldOrder, worldScale);
            Sprite cracked = Load("Backgrounds/throne_cracked.png");
            SpriteRenderer throneCracked = Sprite(world, "Cracked", cracked, WorldOrder + 1, worldScale);
            SpriteRenderer cracksGlow = Sprite(world, "CracksGlow",
                ProceduralArt.CracksGlow($"{Art}/Backgrounds/throne_cracked.png"), WorldOrder + 2, worldScale);
            cracksGlow.sharedMaterial = additive;
            cracksGlow.color = new Color(1f, 0.85f, 0.6f, 0f);

            // King Vega's warship as it fell, high over the world: it breaks up as the film opens.
            var wreck = new GameObject("KingVegaWreck");
            wreck.transform.SetPositionAndRotation(new Vector3(0.8f, 5.5f), Quaternion.Euler(0f, 0f, 14f));
            wreck.transform.localScale = Vector3.one * 0.8f;
            SpriteRenderer hull = LevelBuilder.AddSprite(LevelBuilder.Child(wreck, "Visual"),
                Load("Sprites/boss_emperor_body.png"), WreckOrder);
            SpriteRenderer edge = LevelBuilder.AddSprite(LevelBuilder.Child(hull.gameObject, "Outline"),
                Load("Sprites/boss_emperor_body_outline.png"), WreckOrder - 1);
            edge.color = LevelBuilder.EnemyOutline;

            FleetExodus fleet = Fleet(additive);

            // ---- The hero
            GameObject hero = Hero(additive);

            // ---- The way home: the worlds of the earlier sectors, then Earth and Najmara.
            Transform[] landmarks =
            {
                Landmark("DarkMoon", "Backgrounds/dark_moon.png", -3.6f, 2.2f),
                Landmark("RedGhost", "Backgrounds/ghost_planet.png", 4f, 2.6f),
                Landmark("Ruby", "Backgrounds/ruby_planet.png", -4.2f, 2.4f),
                Landmark("Asteroid", "Backgrounds/asteroid_1.png", 3.6f, 2f),
                Landmark("Moon", "Backgrounds/moon.png", -3.8f, 1.6f)
            };
            var earthObject = new GameObject("Earth");
            Sprite(earthObject, "Globe", Load("Backgrounds/earth_globe.png"), PlanetOrder, 1.25f);
            var najmaraObject = new GameObject("Najmara");
            // Big: the film's last picture, where the green comes back.
            const float najmaraScale = 1.6f;
            Sprite(najmaraObject, "Burned", Load("Backgrounds/najmara_burned.png"), PlanetOrder, najmaraScale);
            SpriteRenderer reborn = Sprite(najmaraObject, "Reborn", Load("Backgrounds/najmara_reborn.png"), PlanetOrder + 1,
                najmaraScale);
            // On the golden point of light in the green (picture pixel 185, 183 of 512, the planet's centre at 256).
            var lightAt = new Vector2(-71f, 73f) / reborn.sprite.pixelsPerUnit * najmaraScale;
            SpriteRenderer rebirth = Sprite(najmaraObject, "RebirthGlow",
                ProceduralArt.SoftGlow("glow_rebirth", LevelBuilder.Hex("#FFD27A")), PlanetOrder + 2, 2f);
            rebirth.transform.localPosition = lightAt;
            rebirth.sharedMaterial = additive;
            rebirth.color = new Color(1f, 0.9f, 0.6f, 0f);

            // ---- Effects
            Shatter shatter = ShatterKit.Make(ShatterKit.BossConfig(), pools, pop);
            var blastFrames = new Sprite[15];
            for (int i = 0; i < blastFrames.Length; i++) blastFrames[i] = ProceduralArt.Load($"{Art}/VFX/blast_huge_{i:D2}.png");
            SpriteAnimation blast = LevelBuilder.EffectPrefab("HugeExplosion", blastFrames, 13f);
            var ringObject = new GameObject("ShockRing");
            SpriteRenderer ring = LevelBuilder.AddSprite(ringObject, ProceduralArt.ShockRing(), RingOrder);
            ring.sharedMaterial = additive;
            ring.color = new Color(1f, 0.9f, 0.75f, 0.95f);

            var audioObject = new GameObject("Sound");
            var sound = audioObject.AddComponent<AudioSource>();
            sound.playOnAwake = false;
            var blastSound = AssetDatabase.LoadAssetAtPath<AudioClip>($"{LevelBuilder.Root}/Audio/SFX/player_explosion.wav");

            // ---- Screen: the game picture, the words, the fades and THE END
            (CinematicCaptions captions, ScreenFade fade, CanvasGroup theEnd) = Screen(ui, display, camera);

            var director = new GameObject("EndingDirector").AddComponent<EndingDirector>();
            LevelBuilder.Set(director, ("config", config), ("world", world.transform), ("throne", throne),
                ("throneCracked", throneCracked), ("cracksGlow", cracksGlow), ("wreck", wreck), ("fleet", fleet),
                ("ring", ring), ("hero", hero.transform), ("stars", stars), ("landmarks", landmarks),
                ("earth", earthObject.transform), ("najmara", najmaraObject.transform), ("najmaraReborn", reborn),
                ("rebirthGlow", rebirth), ("shake", shake), ("shatter", shatter), ("wreckBreak", WreckBreak()),
                ("worldBreak", WorldBreak()), ("pools", pools), ("blast", blast), ("sound", sound),
                ("blastSound", blastSound), ("captions", captions), ("fade", fade), ("theEnd", theEnd));
            LevelBuilder.Set(director.gameObject.AddComponent<EndingSkip>(), ("director", director));
            // Frame times of the film in a build ("Game.exe -ending -perftest ..."); idle otherwise.
            new GameObject("PerfProbe").AddComponent<PerfProbe>();

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static EndingConfig Config() => LevelBuilder.Data<EndingConfig>("Ending", c =>
        {
            c.captions = new[]
            {
                Caption(2.2f, 3.8f, "KING VEGA HAS FALLEN", true),
                Caption(5.4f, 4.2f, "His fleets flee the throne world of Zharuun."),
                Caption(10.4f, 3.4f, "The throne world is tearing itself apart..."),
                Caption(15.6f, 2.4f, "ZHARUUN IS NO MORE", true),
                Caption(19.8f, 3.4f, "The long road home..."),
                Caption(24.2f, 4.4f, "Siblini President returns to Earth."),
                Caption(29.4f, 4.6f, "But Najmara, his own world, still lies in ashes."),
                Caption(34.6f, 4f, "So he sets out once more,"),
                Caption(40.2f, 5.2f, "to bring his homeworld back to life.")
            };
        });

        static EndingConfig.Caption Caption(float time, float duration, string text, bool heading = false) =>
            new() { time = time, duration = duration, text = text, heading = heading };

        /// <summary>King Vega's wreck: big slow pieces tumbling away, burning, for most of the first scene.</summary>
        static ShatterConfig WreckBreak() => LevelBuilder.Data<ShatterConfig>("WreckShatter", c =>
        {
            c.piecesPerArea = 0.45f; c.minPieces = 3; c.maxPieces = 36; c.minPixels = 20;
            c.holdTime = 0f; c.crackOpen = 0f; c.shake = 0f;
            c.minSpeed = 0.5f; c.maxSpeed = 2.2f; c.drag = 0.05f; c.maxSpin = 50f; c.flyTime = 11f; c.fadeFrom = 0.7f;
            c.heatSize = 1.1f; c.heatTime = 3f; c.popShare = 0.35f; c.popScale = 1.2f; c.prewarm = 0;
        });

        /// <summary>The throne world: huge chunks flung out fast in every direction.</summary>
        static ShatterConfig WorldBreak() => LevelBuilder.Data<ShatterConfig>("WorldShatter", c =>
        {
            c.piecesPerArea = 0.35f; c.minPieces = 20; c.maxPieces = 80; c.minPixels = 20;
            c.holdTime = 0f; c.crackOpen = 0f; c.shake = 0f;
            c.minSpeed = 3f; c.maxSpeed = 11f; c.drag = 0.35f; c.maxSpin = 120f; c.flyTime = 4.5f; c.fadeFrom = 0.6f;
            c.heatSize = 1.1f; c.heatTime = 2.5f; c.popShare = 0.45f; c.popScale = 1.5f; c.prewarm = 0;
        });

        /// <summary>Far and near stars, and the warp streaks over them, each a screen-high picture twice over.</summary>
        static StarStream Stars(DisplayConfig display, Material additive)
        {
            var root = new GameObject("Stars");
            float height = display.WorldHeight, width = display.WorldWidth;
            Transform far = StarLayer(root, "Far", Load("Backgrounds/stars_far.png"), StarsOrder, width, height,
                new Color(1f, 1f, 1f, 0.8f), out _);
            Transform near = StarLayer(root, "Near", Load("Backgrounds/stars_near.png"), StarsOrder + 1, width, height,
                Color.white, out _);
            Transform streaks = StarLayer(root, "Streaks", ProceduralArt.WarpStreaks(), StreakOrder, width, height,
                new Color(1f, 1f, 1f, 0f), out SpriteRenderer[] copies);
            foreach (SpriteRenderer copy in copies) copy.sharedMaterial = additive;
            var stream = root.AddComponent<StarStream>();
            LevelBuilder.Set(stream, ("layers", new[] { far, near }), ("height", height), ("streakLayer", streaks),
                ("streakCopies", copies));
            var serialized = new SerializedObject(stream);
            SerializedProperty depth = serialized.FindProperty("depth");
            depth.arraySize = 2;
            depth.GetArrayElementAtIndex(0).floatValue = 0.35f;
            depth.GetArrayElementAtIndex(1).floatValue = 1f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return stream;
        }

        static Transform StarLayer(GameObject root, string name, Sprite sprite, int order, float width, float height,
            Color tint, out SpriteRenderer[] copies)
        {
            GameObject layer = LevelBuilder.Child(root, name);
            copies = new SpriteRenderer[2];
            Vector2 size = sprite.bounds.size;
            for (int i = 0; i < 2; i++)
            {
                GameObject copy = LevelBuilder.Child(layer, $"Copy{i}", new Vector2(0f, height * i));
                copy.transform.localScale = new Vector3(width / size.x, height / size.y, 1f);
                copies[i] = LevelBuilder.AddSprite(copy, sprite, order);
                copies[i].color = tint;
            }
            return layer.transform;
        }

        /// <summary>The Guard ships of Sector 8 (first frames of their animations), Swarmers most of all.</summary>
        static FleetExodus Fleet(Material additive)
        {
            string[] names =
            {
                "swarmer", "swarmer", "swarmer", "spark", "spark", "glaive", "herald", "gale", "stasis", "aegis", "relay",
                "comet", "ricochet", "beacon", "echo", "lancelet", "crossfire", "halo", "hurler", "zealot", "serpent",
                "spire", "carrier", "dreadnought"
            };
            var ships = new Sprite[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                string animated = $"{Art}/Sprites/enemy_{names[i]}_0.png", still = $"{Art}/Sprites/enemy_{names[i]}.png";
                ships[i] = AssetDatabase.LoadAssetAtPath<Sprite>(File.Exists(animated) ? animated : still);
            }
            var config = LevelBuilder.Data<FleetConfig>("EndingFleet", c =>
            {
                c.count = 56; c.halfWidth = 6.5f; c.launchY = -3.2f; c.launchSpread = 2.5f; c.minSpeed = 2.5f;
                c.maxSpeed = 6f; c.acceleration = 3.5f; c.startScale = 0.25f; c.endScale = 0.75f; c.growTime = 2.2f;
                c.maxLean = 14f; c.exitY = 15f;
            });
            config.ships = ships;
            EditorUtility.SetDirty(config);

            var prefab = new GameObject("FleeingShip");
            LevelBuilder.AddSprite(prefab, ships[0], 10);
            GameObject engine = LevelBuilder.Child(prefab, "Engine");
            engine.transform.localScale = Vector3.one * 1.4f;
            SpriteRenderer glow = LevelBuilder.AddSprite(engine, Load("VFX/glow_throne_engine.png"), 9);
            glow.sharedMaterial = additive;
            SpriteRenderer saved = LevelBuilder.SavePrefab(prefab, "FleeingShip").GetComponent<SpriteRenderer>();

            var fleet = new GameObject("Fleet").AddComponent<FleetExodus>();
            LevelBuilder.Set(fleet, ("config", config), ("shipPrefab", saved));
            return fleet;
        }

        /// <summary>Saqrion with its outline and flickering cyan engines, as in the levels.</summary>
        static GameObject Hero(Material additive)
        {
            var hero = new GameObject("Hero");
            SpriteRenderer body = LevelBuilder.AddSprite(LevelBuilder.Child(hero, "Visual"), Load("Sprites/hero_saqrion.png"),
                HeroOrder);
            SpriteRenderer outline = LevelBuilder.AddSprite(LevelBuilder.Child(body.gameObject, "Outline"),
                Load("Sprites/hero_saqrion_outline.png"), HeroOrder - 2);
            outline.color = new Color(0.62f, 0.95f, 1f, 0.9f);
            Sprite engineGlow = Load("VFX/glow_cyan.png");
            var glows = new SpriteRenderer[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject g = LevelBuilder.Child(body.gameObject, "EngineGlow", new Vector2(i == 0 ? -0.42f : 0.42f, -1.02f));
                g.transform.localScale = new Vector3(1.3f, 2.2f, 1f);
                glows[i] = LevelBuilder.AddSprite(g, engineGlow, HeroOrder - 1);
                glows[i].sharedMaterial = additive;
            }
            LevelBuilder.Set(hero.AddComponent<Flicker>(), ("targets", glows));
            LevelBuilder.Set(hero.AddComponent<Hover>(), ("visual", body.transform));
            return hero;
        }

        static Transform Landmark(string name, string path, float x, float scale)
        {
            var go = new GameObject(name);
            go.transform.position = new Vector3(x, 22f);
            Sprite(go, "Picture", Load(path), LandmarkOrder, scale);
            go.SetActive(false);
            return go.transform;
        }

        static (CinematicCaptions, ScreenFade, CanvasGroup) Screen(UiFactory ui, DisplayConfig display, Camera camera)
        {
            Canvas canvas = UiFactory.Canvas("Interface");
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; // GameScreen sets the factor
            RectTransform area = ui.PlayArea(canvas.transform, display);
            area.gameObject.AddComponent<RectMask2D>();

            var viewObject = new GameObject("GameView", typeof(RectTransform), typeof(RawImage));
            var viewRect = (RectTransform)viewObject.transform;
            viewRect.SetParent(area, false);
            UiFactory.Stretch(viewRect);
            var view = viewObject.GetComponent<RawImage>();
            view.raycastTarget = false;
            LevelBuilder.Set(canvas.gameObject.AddComponent<GameScreen>(), ("config", display), ("gameCamera", camera),
                ("view", view), ("scaler", scaler));

            // Words: a gold heading high up, plain lines low down, clear of the action in the middle.
            CanvasGroup headingGroup = Group(area, "HeadingCaption", new Vector2(0, 420));
            TMP_Text heading = ui.Heading(headingGroup.transform, "Text", Vector2.zero, 52, UiFactory.Gold);
            CanvasGroup lineGroup = Group(area, "LineCaption", new Vector2(0, -470));
            TMP_Text line = ui.Body(lineGroup.transform, "Text", Vector2.zero, 32, Color.white);
            line.textWrappingMode = TextWrappingModes.Normal;
            line.rectTransform.sizeDelta = new Vector2(620, 120);
            var captions = area.gameObject.AddComponent<CinematicCaptions>();
            LevelBuilder.Set(captions, ("heading", heading), ("headingGroup", headingGroup), ("line", line),
                ("lineGroup", lineGroup));

            RectTransform cover = UiFactory.Box(area, "Fade", Vector2.zero, Vector2.zero, Vector2.zero, Color.clear);
            UiFactory.Stretch(cover);
            var fade = cover.gameObject.AddComponent<ScreenFade>();

            CanvasGroup theEnd = Group(area, "TheEnd", Vector2.zero);
            ui.Heading(theEnd.transform, "Title", new Vector2(0, 40), 72, UiFactory.Gold).text = "THE END";
            ui.Body(theEnd.transform, "Hint", new Vector2(0, -60), 24, new Color(1f, 1f, 1f, 0.7f)).text =
                "Press any key";
            return (captions, fade, theEnd);
        }

        static CanvasGroup Group(Transform parent, string name, Vector2 position)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            var group = go.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            return group;
        }

        static SpriteRenderer Sprite(GameObject parent, string name, Sprite sprite, int order, float scale)
        {
            GameObject go = LevelBuilder.Child(parent, name);
            go.transform.localScale = Vector3.one * scale;
            return LevelBuilder.AddSprite(go, sprite, order);
        }

        static Sprite Load(string path)
        {
            string full = $"{Art}/{path}";
            if (!File.Exists(full)) return null;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(full);
            return sprite != null ? sprite : ProceduralArt.Load(full);
        }
    }
}
