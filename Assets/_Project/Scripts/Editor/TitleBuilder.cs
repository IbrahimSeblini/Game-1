using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the title screen: the painted sky with stars drifting past, the falcon crest, the hero's ship and the menu.
    /// </summary>
    internal static class TitleBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Title.unity";
        // The game's name (owner) is wider than the screen on one line: "Dad !" goes on the second.
        static string GameName => GameInfo.Title.Replace(" Dad", "\nDad");
        internal const string Backgrounds = LevelBuilder.Root + "/Art/Backgrounds/";
        internal const string Sprites = LevelBuilder.Root + "/Art/Sprites/";
        static readonly Vector2 Middle = new(0.5f, 0.5f);

        public static void Build()
        {
            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var display = Data<DisplayConfig>("Display");
            var catalog = Data<LevelCatalog>("Levels");
            var ui = new UiFactory(UiArt.Build());

            // The same screen setup as in the levels: the game starts here.
            var setup = new GameObject("Setup");
            setup.AddComponent<NativeResolution>();
            LevelBuilder.Set(setup.AddComponent<FramePacing>(), ("config", Data<LevelConfig>("Level")));

            // The interface draws everything; this camera only clears the screen.
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 0;
            camera.gameObject.AddComponent<AudioListener>();
            AudioKits.AddMenuMusic();

            Canvas canvas = UiFactory.Canvas("Interface");
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(display.referenceWidth, display.referenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            RectTransform area = ui.PlayArea(canvas.transform, display);
            area.GetComponent<Image>().enabled = true; // black space behind the stars
            area.gameObject.AddComponent<RectMask2D>();

            Backdrop(area, display, Color.white);
            Scrolling(area, "StarsNear", Backgrounds + "stars_near.png", 34f, new Color(1f, 1f, 1f, 0.55f), display);
            // Soft dark beds keep the name and the menu readable over the painting.
            Shade(area, "NameShade", new Vector2(0, 420), new Vector2(720, 420), 0.55f);
            Shade(area, "MenuShade", new Vector2(0, -200), new Vector2(720, 420), 0.6f);

            // Top to bottom: crest, the two-line name, ship, Play, Campaign, Fleet + Hangar side by side, Quit.
            UiFactory.Art(area, "Crest", ui.Kit.Emblem, Middle, new Vector2(0, 530), new Vector2(170, 170));
            TMP_Text name = ui.Heading(area, "GameName", new Vector2(0, 350), 60, UiFactory.Gold);
            name.text = GameName;
            name.rectTransform.sizeDelta = new Vector2(700, 180);

            Halo(area, new Vector2(0, 130));
            Image ship = Picture(area, "Hero", HeroArt.StillPath, new Vector2(0, 140), 1.6f, Color.white);
            ship.gameObject.AddComponent<UiBob>();
            HeroArt.AnimateUi(ship);
            ShowFlownPlane(ship);

            (Button play, TMP_Text hint) = PlayButton(ui, area, new Vector2(0, -60), new Vector2(420, 96));
            Button campaign = ui.Button(area, "Campaign", Middle, new Vector2(0, -160), new Vector2(420, 80), 34);
            var sideButton = new Vector2(204, 72);
            Button fleet = ui.Button(area, "Fleet", Middle, new Vector2(-108, -252), sideButton, 28);
            Button hangar = ui.Button(area, "Hangar", Middle, new Vector2(108, -252), sideButton, 28);
            // Normal or Easy (owner 2026-12-12: Easy has 40% fewer enemies), then Settings beside Quit.
            SettingsBuilder.Row(ui, area, SettingButton.Kind.Difficulty, "Difficulty", new Vector2(0, -340),
                new Vector2(420, 72), 28);
            Button settings = ui.Button(area, "Settings", Middle, new Vector2(-108, -428), sideButton, 28);
            Button quit = ui.Button(area, "Quit game", Middle, new Vector2(108, -428), sideButton, 28);

            Purse(ui, area);
            CampaignWindow(ui, canvas.gameObject, area, catalog, campaign);
            SettingsBuilder.Window(ui, area, canvas.gameObject, settings, null);

            var title = canvas.gameObject.AddComponent<TitleScreen>();
            LevelBuilder.Set(title, ("catalog", catalog), ("playButton", play), ("playHint", hint),
                ("hangarButton", hangar), ("fleetButton", fleet), ("quitButton", quit));

            AudioKits.AddClickSounds();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        /// <summary>
        /// The Campaign window over the title: the 40 levels in five rows (then the developer boss tests while every
        /// level is open), a line saying how levels open, and Back.
        /// </summary>
        static void CampaignWindow(UiFactory ui, GameObject canvas, RectTransform area, LevelCatalog catalog,
            Button campaign)
        {
            GameObject window = LevelUiBuilder.Menu(ui, area, "CampaignPanel", new Vector2(0, 20),
                new Vector2(660, 700), "CAMPAIGN", new Vector2(0, 330));
            Transform panel = window.transform;
            LevelUiBuilder.LevelPicker(ui, panel, new Vector2(0, 60), catalog, null);
            TMP_Text note = ui.Body(panel, "Note", new Vector2(0, -150), 22, UiFactory.Dim);
            Button back = ui.Button(panel, "Back", Middle, new Vector2(0, -240), new Vector2(300, 80), 30);
            LevelBuilder.Set(canvas.AddComponent<CampaignPanel>(), ("panel", window), ("openButton", campaign),
                ("backButton", back), ("catalog", catalog), ("note", note));
        }

        /// <summary>A menu picture of the hero that shows the plane chosen in the Fleet instead, when it is another.</summary>
        internal static void ShowFlownPlane(Image ship)
        {
            ship.preserveAspect = true;
            LevelBuilder.Set(ship.gameObject.AddComponent<FlownPlanePicture>(),
                ("catalog", Data<PlaneCatalog>("Planes/PlaneCatalog")));
        }

        /// <summary>The big Play button, with the level it starts written under its caption.</summary>
        internal static (Button play, TMP_Text hint) PlayButton(UiFactory ui, Transform parent, Vector2 position, Vector2 size)
        {
            Button play = ui.Button(parent, "Play", Middle, position, size, 40);
            var caption = (RectTransform)play.transform.Find("Caption");
            caption.anchoredPosition = new Vector2(0, 14);
            TMP_Text hint = ui.Body(play.transform, "Hint", new Vector2(0, -24), 20, UiFactory.Gold);
            return (play, hint);
        }

        /// <summary>The saved gold, on a plate in the top right corner.</summary>
        internal static void Purse(UiFactory ui, RectTransform area)
        {
            var corner = new Vector2(1f, 1f);
            Image plate = UiFactory.Sliced(area, "Purse", ui.Kit.Plate, corner, new Vector2(-16, -16),
                new Vector2(190, 48));
            plate.rectTransform.pivot = corner;
            LevelUiBuilder.GoldLine(ui, plate.transform, null, 36, 28);
        }

        internal static T Data<T>(string name) where T : ScriptableObject =>
            AssetDatabase.LoadAssetAtPath<T>($"{LevelBuilder.Root}/Data/{name}.asset");

        // The level build has already set up these pictures' import settings.
        static Sprite Load(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        internal static Image Picture(Transform parent, string name, string path, Vector2 position, float scale,
            Color tint)
        {
            Sprite sprite = Load(path);
            Image image = UiFactory.Art(parent, name, sprite, Middle, position, sprite.rect.size * scale);
            image.color = tint;
            return image;
        }

        /// <summary>
        /// The painted title sky (owner pick, 2026-12-11), filling the play area: galaxy at the top, the sunrise over
        /// Earth under the menu. The Hangar and Fleet use it darker, so every menu shares one sky.
        /// </summary>
        internal static void Backdrop(RectTransform area, DisplayConfig display, Color tint)
        {
            Sprite sky = ProceduralArt.Load(Backgrounds + "title_backdrop.png", true);
            float scale = Mathf.Max(display.referenceWidth / sky.rect.width, display.referenceHeight / sky.rect.height);
            UiFactory.Art(area, "Backdrop", sky, Middle, Vector2.zero, sky.rect.size * scale).color = tint;
        }

        /// <summary>A soft dark oval that fades out to its edges, laid under text.</summary>
        internal static void Shade(Transform parent, string name, Vector2 position, Vector2 size, float darkness)
        {
            Sprite shade = ProceduralArt.Paint("ui_shade", 64, 64, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y) / 32f;
                return new Color(0f, 0f, 0.02f, Mathf.SmoothStep(1f, 0f, r));
            }, fullRect: true);
            UiFactory.Art(parent, name, shade, Middle, position, size).color = new Color(1f, 1f, 1f, darkness);
        }

        /// <summary>The sunrise's warm light around the hero's ship, so it sits in the painting.</summary>
        static void Halo(Transform parent, Vector2 position)
        {
            Sprite halo = ProceduralArt.Paint("ui_halo", 96, 96, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y) / 48f;
                float glow = Mathf.Pow(Mathf.Clamp01(1f - r), 2.2f);
                return new Color(1f, 0.62f, 0.3f, glow);
            }, fullRect: true);
            UiFactory.Art(parent, "Halo", halo, Middle, position, new Vector2(440, 440)).color =
                new Color(1f, 1f, 1f, 0.45f);
        }

        /// <summary>A screen-high star picture, twice over, that drifts down forever.</summary>
        internal static void Scrolling(Transform parent, string name, string path, float speed, Color tint,
            DisplayConfig display)
        {
            Sprite sprite = Load(path);
            var size = new Vector2(display.referenceWidth, display.referenceHeight);
            RectTransform holder = UiFactory.Box(parent, name, Middle, Vector2.zero, size, Color.clear);
            for (int i = 0; i < 2; i++)
                UiFactory.Art(holder, $"Copy{i}", sprite, Middle, new Vector2(0, size.y * i), size).color = tint;
            LevelBuilder.Set(holder.gameObject.AddComponent<TitleScroll>(), ("speed", speed), ("height", size.y));
        }
    }
}
