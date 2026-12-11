using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the Fleet screen (owner, 2026-12-11): the purse, the plane shown (animated) with arrows either side, its
    /// name, pilot, how it fights, three bars, its special, the Buy / Fly button, a row of small ships, and the ways out.
    /// </summary>
    internal static class FleetBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Fleet.unity";
        static readonly Vector2 Middle = new(0.5f, 0.5f);
        static readonly string[] BarNames = { "SPEED", "ARMOUR", "FIREPOWER" };
        const float PreviewScale = 1.6f, ThumbStep = 108f;

        public static void Build()
        {
            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var display = TitleBuilder.Data<DisplayConfig>("Display");
            var economy = TitleBuilder.Data<EconomyConfig>("Economy");
            var catalog = TitleBuilder.Data<PlaneCatalog>("Planes/PlaneCatalog");
            var ui = new UiFactory(UiArt.Build());
            UiArt.Kit kit = ui.Kit;

            var setup = new GameObject("Setup");
            setup.AddComponent<NativeResolution>();
            LevelBuilder.Set(setup.AddComponent<FramePacing>(), ("config", TitleBuilder.Data<LevelConfig>("Level")));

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
            area.GetComponent<Image>().enabled = true;
            area.gameObject.AddComponent<RectMask2D>();

            TitleBuilder.Scrolling(area, "StarsFar", TitleBuilder.Backgrounds + "stars_far.png", 8f,
                new Color(1f, 1f, 1f, 0.7f), display);
            TitleBuilder.Picture(area, "Nebula", TitleBuilder.Backgrounds + "nebula_2.png", new Vector2(-150, 300), 3.4f,
                new Color(1f, 1f, 1f, 0.25f));
            TitleBuilder.Scrolling(area, "StarsNear", TitleBuilder.Backgrounds + "stars_near.png", 20f,
                new Color(1f, 1f, 1f, 0.8f), display);

            UiFactory.Sliced(area, "Banner", kit.HeadingPlate, Middle, new Vector2(0, 572), new Vector2(600, 96));
            ui.Heading(area, "Heading", new Vector2(0, 572), 40, UiFactory.Gold).text = "FLEET";
            Image purse = UiFactory.Sliced(area, "Purse", kit.Plate, Middle, new Vector2(0, 478), new Vector2(240, 54));
            LevelUiBuilder.GoldLine(ui, purse.transform, null, 40, 30);
            HangarBuilder.DeveloperGold(ui, area, economy);

            // ---- The plane shown, between the arrows.
            Sprite still = catalog.planes[0].level[0];
            Image ship = UiFactory.Art(area, "Ship", still, Middle, new Vector2(0, 300), still.rect.size * PreviewScale);
            ship.preserveAspect = true;
            ship.gameObject.AddComponent<UiBob>();
            var loop = ship.gameObject.AddComponent<UiFrameLoop>();
            LevelBuilder.Set(loop, ("config", HeroArt.Config()), ("frames", catalog.planes[0].level));
            Button previous = ui.Button(area, "<", Middle, new Vector2(-280, 300), new Vector2(92, 92), 44);
            Button next = ui.Button(area, ">", Middle, new Vector2(280, 300), new Vector2(92, 92), 44);

            TMP_Text title = ui.Heading(area, "Title", new Vector2(0, 142), 44, UiFactory.Gold);
            TMP_Text pilot = ui.Body(area, "Pilot", new Vector2(0, 100), 24, UiFactory.Ink);
            TMP_Text style = Wrapped(ui.Body(area, "Style", new Vector2(0, 40), 20, UiFactory.Dim), new Vector2(640, 70));

            // ---- Bars.
            Image barsPlate = UiFactory.Sliced(area, "Bars", kit.Card, Middle, new Vector2(0, -88), new Vector2(660, 150));
            var bars = new PipRow[BarNames.Length];
            for (int i = 0; i < bars.Length; i++)
            {
                float y = 44f - i * 44f;
                HangarBuilder.Left(ui.Body(barsPlate.transform, BarNames[i], Vector2.zero, 22, UiFactory.Ink),
                    new Vector2(-300, y), 220).text = BarNames[i];
                bars[i] = LevelUiBuilder.Pips((RectTransform)barsPlate.transform, BarNames[i] + "Pips",
                    new Vector2(300, -21 - i * 44f), kit.PipPower, -3, UiFactory.Gold);
            }

            // ---- The special.
            Image specialPlate = UiFactory.Sliced(area, "Special", kit.Card, Middle, new Vector2(0, -250), new Vector2(660, 124));
            Image icon = UiFactory.Art(specialPlate.transform, "Icon", kit.IconLaser, Middle, new Vector2(-268, 0),
                new Vector2(88, 88));
            icon.preserveAspect = true;
            TMP_Text specialName = HangarBuilder.Left(ui.Heading(specialPlate.transform, "Name", Vector2.zero, 26, UiFactory.Gold),
                new Vector2(-206, 34), 500);
            TMP_Text specialText = HangarBuilder.Left(ui.Body(specialPlate.transform, "Text", Vector2.zero, 18, UiFactory.Dim),
                new Vector2(-206, -14), 500);
            Wrapped(specialText, new Vector2(500, 60));

            // ---- Buy / fly.
            Button action = ui.Button(area, "Action", Middle, new Vector2(0, -382), new Vector2(420, 90), 34);
            var caption = action.transform.Find("Caption").GetComponent<TMP_Text>();
            Image coin = UiFactory.Art(action.transform, "Coin", kit.IconGold, Middle, new Vector2(-96, 0), new Vector2(36, 36));
            TMP_Text status = ui.Body(area, "Status", new Vector2(0, -446), 20, UiFactory.Gold);

            // ---- Small ships, one per plane.
            var thumbs = new Button[catalog.planes.Length];
            float first = -ThumbStep * (thumbs.Length - 1) / 2f;
            for (int i = 0; i < thumbs.Length; i++)
            {
                thumbs[i] = ui.Button(area, $"Plane{i + 1}", Middle, new Vector2(first + i * ThumbStep, -512),
                    new Vector2(ThumbStep - 10f, 96));
                Object.DestroyImmediate(thumbs[i].transform.Find("Caption").gameObject);
                Image small = UiFactory.Art(thumbs[i].transform, "Ship", catalog.planes[i].level[0], Middle, Vector2.zero,
                    new Vector2(80, 80));
                small.preserveAspect = true;
                small.transform.SetAsFirstSibling();
            }

            Button menu = ui.Button(area, "Main menu", Middle, new Vector2(-170, -598), new Vector2(300, 72), 28);
            Button hangar = ui.Button(area, "Hangar", Middle, new Vector2(170, -598), new Vector2(300, 72), 28);

            LevelBuilder.Set(canvas.gameObject.AddComponent<FleetScreen>(), ("catalog", catalog), ("preview", loop),
                ("title", title), ("pilot", pilot), ("style", style), ("speedBar", bars[0]), ("armourBar", bars[1]),
                ("firepowerBar", bars[2]), ("specialIcon", icon), ("specialName", specialName),
                ("specialText", specialText), ("previousButton", previous), ("nextButton", next), ("actionButton", action),
                ("actionCaption", caption), ("actionCoin", coin.gameObject), ("status", status), ("thumbs", thumbs),
                ("thumbSprite", kit.Button), ("currentThumbSprite", kit.ButtonCurrent), ("menuButton", menu),
                ("hangarButton", hangar), ("affordable", UiFactory.Ink), ("tooDear", UiFactory.Dim),
                ("gold", UiFactory.Gold));

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static TMP_Text Wrapped(TMP_Text text, Vector2 size)
        {
            text.textWrappingMode = TextWrappingModes.Normal;
            text.rectTransform.sizeDelta = size;
            return text;
        }
    }
}
