using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the title screen: stars drifting past, Earth below, the falcon crest, the hero's ship and the menu.
    /// </summary>
    internal static class TitleBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Title.unity";
        // The title is a working one: the owner picks the game's name at the end.
        const string GameName = "SAQRION";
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

            Canvas canvas = UiFactory.Canvas("Interface");
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(display.referenceWidth, display.referenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            RectTransform area = ui.PlayArea(canvas.transform, display);
            area.GetComponent<Image>().enabled = true; // black space behind the stars
            area.gameObject.AddComponent<RectMask2D>();

            Scrolling(area, "StarsFar", Backgrounds + "stars_far.png", 12f, new Color(1f, 1f, 1f, 0.8f), display);
            Picture(area, "Nebula", Backgrounds + "nebula_2.png", new Vector2(-170, 120), 4f, new Color(1f, 1f, 1f, 0.45f));
            Scrolling(area, "StarsNear", Backgrounds + "stars_near.png", 34f, Color.white, display);
            Picture(area, "Earth", Backgrounds + "earth_planet.png", new Vector2(0, -500), 2.1f,
                new Color(0.7f, 0.72f, 0.8f));

            // Top to bottom: crest, name, ship, Play, Hangar + Quit side by side, then the six rows of levels.
            UiFactory.Art(area, "Crest", ui.Kit.Emblem, Middle, new Vector2(0, 486), new Vector2(220, 220));
            ui.Heading(area, "GameName", new Vector2(0, 330), 72, UiFactory.Gold).text = GameName;

            Image ship = Picture(area, "Hero", HeroArt.StillPath, new Vector2(0, 150), 1.8f, Color.white);
            ship.gameObject.AddComponent<UiBob>();
            HeroArt.AnimateUi(ship);

            (Button play, TMP_Text hint) = PlayButton(ui, area, new Vector2(0, -40), new Vector2(420, 96));
            var sideButton = new Vector2(204, 72);
            Button hangar = ui.Button(area, "Hangar", Middle, new Vector2(-108, -134), sideButton, 28);
            Button quit = ui.Button(area, "Quit game", Middle, new Vector2(108, -134), sideButton, 28);

            ui.Body(area, "LevelsHeading", new Vector2(0, -200), 28, UiFactory.Gold).text = "LEVELS";
            LevelUiBuilder.LevelPicker(ui, area, new Vector2(0, -384), catalog, null);

            Purse(ui, area);

            var title = canvas.gameObject.AddComponent<TitleScreen>();
            LevelBuilder.Set(title, ("catalog", catalog), ("playButton", play), ("playHint", hint),
                ("hangarButton", hangar), ("quitButton", quit));

            EditorSceneManager.SaveScene(scene, ScenePath);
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
