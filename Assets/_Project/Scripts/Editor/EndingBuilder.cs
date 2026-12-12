using System.IO;
using System.Linq;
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
    /// Builds the ending film's scene (owner, 12e): King Vega's fleets leaving Planet Vega, seen from space, the planet
    /// blowing up, the flight home to Earth, and the hero setting out to rebuild Planet Fleed. See
    /// <see cref="EndingDirector"/>. Drawn like a level: the game camera into the portrait play area, with bloom.
    /// </summary>
    internal static class EndingBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Ending.unity";
        const string Art = LevelBuilder.Root + "/Art";

        // Drawing order, back to front. The fleeing ships draw between the planet and the hero (FleetExodus).
        const int StarsOrder = -200, StreakOrder = -180, LandmarkOrder = -150, PlanetOrder = -120, WorldOrder = -100,
            FleetNearestOrder = 96, HeroOrder = 120, RingOrder = 170;

        // Planet Vega (planet_vega.png, 512 px): its globe is 211 px in radius round the picture's centre.
        const float VegaRadiusPixels = 211f, VegaScale = 1.45f;
        static readonly Vector2 VegaPlace = new(0f, -6.6f);
        const int CrackFrames = 12;

        public static void Build(SpriteAnimation pop)
        {
            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var display = TitleBuilder.Data<DisplayConfig>("Display");
            var ui = new UiFactory(UiArt.Build());
            Material additive = ShatterKit.Additive();
            EndingConfig config = Config();

            (Camera camera, CameraShake shake, Pools pools) = Stage(display);

            // ---- Space
            StarStream stars = Stars(display, additive);

            // Planet Vega seen from space, low on the screen, with the glow of its air round it and its cracks over it.
            var world = new GameObject("PlanetVega");
            world.transform.position = VegaPlace;
            string vegaPath = $"{Art}/Backgrounds/planet_vega.png";
            // Alone on its object: the blast cuts every picture under it.
            SpriteRenderer planet = Sprite(world, "Globe", ProceduralArt.Load(vegaPath), WorldOrder, VegaScale);
            float radius = VegaRadiusPixels / planet.sprite.pixelsPerUnit * VegaScale;
            Sprite air = ProceduralArt.PlanetAtmosphere();
            SpriteRenderer atmosphere = Sprite(world, "Atmosphere", air, WorldOrder + 1,
                radius / (ProceduralArt.AtmosphereRadius / air.pixelsPerUnit));
            atmosphere.sharedMaterial = additive;
            Sprite[] crackFrames = ProceduralArt.PlanetCracks(vegaPath, "planet_vega_cracks", CrackFrames, VegaRadiusPixels);
            SpriteRenderer cracks = Sprite(world, "Cracks", crackFrames[0], WorldOrder + 2, VegaScale);
            cracks.sharedMaterial = additive;
            cracks.color = new Color(1f, 1f, 1f, 0f);

            FleetExodus fleet = Fleet(additive, planet.transform, radius);

            // ---- The hero
            GameObject hero = Hero(additive);

            // ---- The way home: the worlds of the earlier sectors, then Earth and Planet Fleed.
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
            // Planet Fleed (its pictures keep their first name, najmara_*).
            var fleedObject = new GameObject("PlanetFleed");
            // Big: the film's last picture, where the green comes back.
            const float fleedScale = 1.6f;
            Sprite(fleedObject, "Burned", Load("Backgrounds/najmara_burned.png"), PlanetOrder, fleedScale);
            SpriteRenderer reborn = Sprite(fleedObject, "Reborn", Load("Backgrounds/najmara_reborn.png"), PlanetOrder + 1,
                fleedScale);
            // On the golden point of light in the green (picture pixel 185, 183 of 512, the planet's centre at 256).
            var lightAt = new Vector2(-71f, 73f) / reborn.sprite.pixelsPerUnit * fleedScale;
            SpriteRenderer rebirth = Sprite(fleedObject, "RebirthGlow",
                ProceduralArt.SoftGlow("glow_rebirth", LevelBuilder.Hex("#FFD27A")), PlanetOrder + 2, 2f);
            rebirth.transform.localPosition = lightAt;
            rebirth.sharedMaterial = additive;
            rebirth.color = new Color(1f, 0.9f, 0.6f, 0f);

            // ---- Effects
            Shatter shatter = ShatterKit.Make(ShatterKit.BossConfig(), pools, pop);
            SpriteAnimation blast = HugeBlast();
            var ringObject = new GameObject("ShockRing");
            SpriteRenderer ring = LevelBuilder.AddSprite(ringObject, ProceduralArt.ShockRing(), RingOrder);
            ring.sharedMaterial = additive;
            ring.color = new Color(1f, 0.9f, 0.75f, 0.95f);

            var audioObject = new GameObject("Sound");
            var sound = audioObject.AddComponent<AudioSource>();
            sound.playOnAwake = false;
            var blastSound = AssetDatabase.LoadAssetAtPath<AudioClip>($"{LevelBuilder.Root}/Audio/SFX/player_explosion.wav");

            // ---- Screen: the game picture, the words, the fades and THE END
            (CinematicCaptions captions, ScreenFade fade, RectTransform area) = Screen(ui, display, camera);
            CanvasGroup theEnd = Group(area, "TheEnd", Vector2.zero);
            // Owner 2026-12-12: instead of THE END.
            TMP_Text madeBy = ui.Heading(theEnd.transform, "Title", new Vector2(0, 40), 48, UiFactory.Gold);
            madeBy.text = "A Game Made By\nYour Lucky Son";
            madeBy.rectTransform.sizeDelta = new Vector2(640, 220);
            CreditsRoll credits = Credits(ui, area);
            ui.Body(theEnd.transform, "Hint", new Vector2(0, -60), 24, new Color(1f, 1f, 1f, 0.7f)).text =
                "Press any key";

            var director = new GameObject("EndingDirector").AddComponent<EndingDirector>();
            LevelBuilder.Set(director, ("credits", credits));
            LevelBuilder.Set(director, ("config", config), ("world", world.transform), ("planet", planet),
                ("atmosphere", atmosphere), ("cracks", cracks), ("crackFrames", crackFrames), ("fleet", fleet),
                ("ring", ring), ("hero", hero.transform), ("stars", stars), ("landmarks", landmarks),
                ("earth", earthObject.transform), ("fleed", fleedObject.transform), ("fleedReborn", reborn),
                ("rebirthGlow", rebirth), ("shake", shake), ("shatter", shatter),
                ("worldBreak", WorldBreak()), ("pools", pools), ("blast", blast), ("sound", sound),
                ("blastSound", blastSound), ("captions", captions), ("fade", fade), ("theEnd", theEnd));
            LevelBuilder.Set(director.gameObject.AddComponent<FilmSkip>(), ("film", director));
            AudioKits.AddFilmMusic(director, FilmMusic.Score.Ending);
            // Frame times of the film in a build ("Game.exe -ending -perftest ..."); idle otherwise.
            new GameObject("PerfProbe").AddComponent<PerfProbe>();

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static EndingConfig Config() => LevelBuilder.Data<EndingConfig>("Ending", c =>
        {
            c.captions = new[]
            {
                Caption(2.2f, 3.8f, "VEGA HAS FALLEN", true),
                Caption(5.4f, 4.2f, "His fleets flee Planet Vega."),
                Caption(10.4f, 3.4f, "Planet Vega is tearing itself apart..."),
                Caption(15.6f, 2.4f, "PLANET VEGA IS NO MORE", true),
                Caption(19.8f, 3.4f, "The long road home..."),
                Caption(24.2f, 4.4f, "Siblini President returns to Earth."),
                Caption(29.4f, 4.6f, "But Planet Fleed, his own world, still lies in ashes."),
                Caption(34.6f, 4f, "So he sets out once more,"),
                Caption(40.2f, 5.2f, "to bring his homeworld back to life.")
            };
        });

        internal static EndingConfig.Caption Caption(float time, float duration, string text, bool heading = false) =>
            new() { time = time, duration = duration, text = text, heading = heading };

        /// <summary>Planet Vega: huge chunks flung out fast in every direction.</summary>
        static ShatterConfig WorldBreak() => LevelBuilder.Data<ShatterConfig>("WorldShatter", c =>
        {
            c.piecesPerArea = 0.35f; c.minPieces = 20; c.maxPieces = 80; c.minPixels = 20;
            c.holdTime = 0f; c.crackOpen = 0f; c.shake = 0f;
            c.minSpeed = 3f; c.maxSpeed = 11f; c.drag = 0.35f; c.maxSpin = 120f; c.flyTime = 4.5f; c.fadeFrom = 0.6f;
            c.heatSize = 1.1f; c.heatTime = 2.5f; c.popShare = 0.45f; c.popScale = 1.5f; c.prewarm = 0;
        });

        /// <summary>
        /// What every film scene starts with, as in the levels: frame pacing, the game camera (shaking harder than in
        /// a level: worlds blow up here) into the portrait play area, the black screen camera behind, bloom, pools.
        /// </summary>
        internal static (Camera, CameraShake, Pools) Stage(DisplayConfig display)
        {
            var setup = new GameObject("Setup");
            setup.AddComponent<NativeResolution>();
            LevelBuilder.Set(setup.AddComponent<FramePacing>(), ("config", TitleBuilder.Data<LevelConfig>("Level")));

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
            return (camera, shake, pools);
        }

        /// <summary>The huge explosion, as an effect played from a pool.</summary>
        internal static SpriteAnimation HugeBlast()
        {
            var frames = new Sprite[15];
            for (int i = 0; i < frames.Length; i++) frames[i] = ProceduralArt.Load($"{Art}/VFX/blast_huge_{i:D2}.png");
            return LevelBuilder.EffectPrefab("HugeExplosion", frames, 13f);
        }

        /// <summary>Far and near stars, and the warp streaks over them, each a screen-high picture twice over.</summary>
        internal static StarStream Stars(DisplayConfig display, Material additive)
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

        /// <summary>
        /// The Guard ships of Sector 8 (first frames of their animations), Swarmers most of all: the ships that flee
        /// Planet Vega, in the ending and at the end of level 40.
        /// </summary>
        internal static Sprite[] GuardShips()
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
            return ships;
        }

        /// <summary>The fleets leaving <paramref name="planet"/> in convoys, engines lit, trails behind them.</summary>
        static FleetExodus Fleet(Material additive, Transform planet, float planetRadius)
        {
            Sprite[] ships = GuardShips();
            var config = LevelBuilder.Data<FleetConfig>("EndingFleet", c =>
            {
                c.sites = 7; c.convoySize = 8; c.abreast = 2; c.rowGap = 0.55f; c.spacing = 1.3f;
                c.maxSiteAngle = 68f; c.siteDepth = new Vector2(0.35f, 0.85f); c.upBias = 0.9f;
                c.startSpeed = 0.35f; c.acceleration = 2.4f; c.startScale = 0.06f; c.endScale = 0.7f; c.growTime = 3.4f;
                c.farTint = new Color(0.55f, 0.58f, 0.85f, 1f);
                c.engineScale = new Vector2(5f, 1.4f); c.ignitionFlash = 1.6f; c.ignitionTime = 0.4f;
                c.trailScale = new Vector2(0.9f, 1.6f); c.trailAlpha = 0.75f; c.trailFullSpeed = 6f;
                c.exit = new Vector2(9.5f, 15f);
            });
            config.ships = ships;
            EditorUtility.SetDirty(config);

            var prefab = new GameObject("FleeingShip");
            LevelBuilder.AddSprite(prefab, ships[0], FleetNearestOrder);
            GameObject engine = LevelBuilder.Child(prefab, "Engine");
            SpriteRenderer glow = LevelBuilder.AddSprite(engine, Load("VFX/glow_throne_engine.png"), FleetNearestOrder - 1);
            glow.sharedMaterial = additive;
            GameObject trail = LevelBuilder.Child(prefab, "Trail");
            SpriteRenderer streak = LevelBuilder.AddSprite(trail, ProceduralArt.EngineTrail(), FleetNearestOrder - 2);
            streak.sharedMaterial = additive;
            SpriteRenderer saved = LevelBuilder.SavePrefab(prefab, "FleeingShip").GetComponent<SpriteRenderer>();

            var fleet = new GameObject("Fleet").AddComponent<FleetExodus>();
            LevelBuilder.Set(fleet, ("config", config), ("shipPrefab", saved), ("planet", planet),
                ("planetRadius", planetRadius), ("nearestOrder", FleetNearestOrder));
            return fleet;
        }

        /// <summary>larva2000 with its outline, engine loop and flickering cyan engines, as in the levels.</summary>
        internal static GameObject Hero(Material additive)
        {
            var hero = new GameObject("Hero");
            HeroArt.Frames frames = HeroArt.Load();
            SpriteRenderer body = LevelBuilder.AddSprite(LevelBuilder.Child(hero, "Visual"), frames.Still, HeroOrder);
            HeroArt.Animate(hero, body, frames, null, HeroOrder - 2, new Color(0.62f, 0.95f, 1f, 0.9f));
            Sprite engineGlow = Load("VFX/glow_cyan.png");
            var glows = new SpriteRenderer[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject g = LevelBuilder.Child(body.gameObject, "EngineGlow", new Vector2(i == 0 ? -0.37f : 0.37f, -0.92f));
                g.transform.localScale = new Vector3(1.1f, 1.6f, 1f);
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

        /// <summary>The game picture in the play area, the words over it and the fade cover.</summary>
        internal static (CinematicCaptions, ScreenFade, RectTransform) Screen(UiFactory ui, DisplayConfig display,
            Camera camera)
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
            // Long headings ("SECTOR 5: PLANET VEGA'S FRONTIER") shrink to stay inside the play area.
            heading.rectTransform.sizeDelta = new Vector2(660, 90);
            heading.textWrappingMode = TextWrappingModes.NoWrap;
            heading.enableAutoSizing = true;
            heading.fontSizeMin = 26;
            heading.fontSizeMax = 52;
            CanvasGroup lineGroup = Group(area, "LineCaption", new Vector2(0, -470));
            // A soft dark oval under the line, so it reads over a world as well as over space.
            TitleBuilder.Shade(lineGroup.transform, "Shade", Vector2.zero, new Vector2(760, 230), 0.75f);
            TMP_Text line = ui.Body(lineGroup.transform, "Text", Vector2.zero, 32, Color.white);
            line.textWrappingMode = TextWrappingModes.Normal;
            line.rectTransform.sizeDelta = new Vector2(620, 120);
            var captions = area.gameObject.AddComponent<CinematicCaptions>();
            LevelBuilder.Set(captions, ("heading", heading), ("headingGroup", headingGroup), ("line", line),
                ("lineGroup", lineGroup));

            RectTransform cover = UiFactory.Box(area, "Fade", Vector2.zero, Vector2.zero, Vector2.zero, Color.clear);
            UiFactory.Stretch(cover);
            var fade = cover.gameObject.AddComponent<ScreenFade>();
            return (captions, fade, area);
        }

        // Owner 2026-12-12: 30 cards of 3 s, crediting the owner, the time taken and the ideas.
        static readonly string[] CreditLines =
        {
            "A Game Made By Your Lucky Son", "Created, directed and designed by Ibrahim Seblini",
            "Made as a birthday gift for Dad", "Built in 9 days: 4 to 12 December 2026",
            "107 saved versions along the way", "40 levels across 8 sectors", "8 bosses, one tyrant: Vega",
            "The hero ship larva2000: Ibrahim's own design", "Story and world by Ibrahim",
            "Every level played and tuned by Ibrahim", "The idea: a classic arcade shooter, made personal",
            "The Star Lance: lightning from the horns", "The Disc Laser: two blue beams",
            "Six ships in the Fleet", "Four wingman squads", "63 upgrades in the hangar",
            "Planet Vega: the last frontier", "Pixel art made with PixelLab, chosen by Ibrahim",
            "Music and sounds made with PixelLab", "Built with Unity 6",
            "Code written with Claude Code, directed by Ibrahim", "Countless playtests, deaths and retries",
            "A robot pilot beat it in 43 tries. Can you do better?", "Easy mode, for relaxed evenings",
            "These worlds were made for the game but never shown", "Special thanks: Dad, for the inspiration",
            "Every enemy here was made to be beaten by you", "Thank you for playing",
            "Happy Birthday, Dad!", "With love, your son Ibrahim"
        };

        /// <summary>The outro: the 30 biggest pictures of the universe's art, each with a credit line.</summary>
        static CreditsRoll Credits(UiFactory ui, RectTransform area)
        {
            CanvasGroup group = Group(area, "Credits", Vector2.zero);
            Image picture = UiFactory.Art(group.transform, "Picture", null, new Vector2(0.5f, 0.5f), new Vector2(0, 120),
                new Vector2(600, 600));
            picture.preserveAspect = true;
            TMP_Text caption = ui.Heading(group.transform, "Caption", new Vector2(0, -300), 32, UiFactory.Gold);
            caption.rectTransform.sizeDelta = new Vector2(620, 160);
            string folder = $"{LevelBuilder.Root}/Art/Backgrounds";
            Sprite[] slides = System.IO.Directory.GetFiles(folder, "*.png")
                .OrderByDescending(f => new System.IO.FileInfo(f).Length).Take(CreditLines.Length)
                .Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/'))).Where(s => s != null).ToArray();
            var music = group.gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{LevelBuilder.Root}/Audio/Music/Interlude/interlude_theme.mp3");
            var roll = group.gameObject.AddComponent<CreditsRoll>();
            LevelBuilder.Set(roll, ("group", group), ("picture", picture), ("caption", caption), ("slides", slides),
                ("music", music));
            var so = new SerializedObject(roll);
            SerializedProperty linesProp = so.FindProperty("lines");
            linesProp.arraySize = CreditLines.Length;
            for (int i = 0; i < CreditLines.Length; i++) linesProp.GetArrayElementAtIndex(i).stringValue = CreditLines[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            group.alpha = 0f;
            return roll;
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

        internal static SpriteRenderer Sprite(GameObject parent, string name, Sprite sprite, int order, float scale)
        {
            GameObject go = LevelBuilder.Child(parent, name);
            go.transform.localScale = Vector3.one * scale;
            return LevelBuilder.AddSprite(go, sprite, order);
        }

        internal static Sprite Load(string path)
        {
            string full = $"{Art}/{path}";
            if (!File.Exists(full)) return null;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(full);
            return sprite != null ? sprite : ProceduralArt.Load(full);
        }
    }
}
