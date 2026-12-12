using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the hangar: the purse, the hero, a tab per kind of upgrade, five upgrade cards, Play and Main menu.
    /// </summary>
    internal static class HangarBuilder
    {
        public const string ScenePath = LevelBuilder.Root + "/Scenes/Hangar.unity";
        // Six fit (owner 2026-12-12: the Lance tab also sells the Star Lance and the Disc Laser themselves).
        const int CardCount = 6;
        const float FirstCardY = 30f, CardStep = 92f;
        static readonly Vector2 Middle = new(0.5f, 0.5f);
        static readonly Vector2 CardSize = new(660, 88);

        public static void Build()
        {
            // Must come first: opening a scene unloads assets, which would null references loaded earlier.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var display = TitleBuilder.Data<DisplayConfig>("Display");
            var levels = TitleBuilder.Data<LevelCatalog>("Levels");
            var upgrades = TitleBuilder.Data<UpgradeCatalog>("Upgrades");
            var economy = TitleBuilder.Data<EconomyConfig>("Economy");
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
            AudioKits.AddPurchaseSound(camera.gameObject);
            AudioKits.AddMenuMusic();

            Canvas canvas = UiFactory.Canvas("Interface");
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(display.referenceWidth, display.referenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            RectTransform area = ui.PlayArea(canvas.transform, display);
            area.GetComponent<Image>().enabled = true;
            area.gameObject.AddComponent<RectMask2D>();

            // The title's painted sky, darker so the cards stay the brightest things.
            TitleBuilder.Backdrop(area, display, new Color(0.42f, 0.42f, 0.48f));
            TitleBuilder.Scrolling(area, "StarsNear", TitleBuilder.Backgrounds + "stars_near.png", 20f,
                new Color(1f, 1f, 1f, 0.5f), display);

            UiFactory.Sliced(area, "Banner", kit.HeadingPlate, Middle, new Vector2(0, 572), new Vector2(600, 96));
            ui.Heading(area, "Heading", new Vector2(0, 572), 40, UiFactory.Gold).text = "HANGAR";

            Image purse = UiFactory.Sliced(area, "Purse", kit.Plate, Middle, new Vector2(0, 478), new Vector2(240, 54));
            LevelUiBuilder.GoldLine(ui, purse.transform, null, 40, 30);
            DeveloperGold(ui, area, economy);

            // The ship flown, its name, and arrows to switch to another ship owned (each has its own upgrades).
            Image ship = TitleBuilder.Picture(area, "Hero", HeroArt.StillPath, new Vector2(0, 356), 1f, Color.white);
            ship.preserveAspect = true;
            ship.gameObject.AddComponent<UiBob>();
            HeroArt.AnimateUi(ship);
            TMP_Text shipName = ui.Heading(area, "ShipName", new Vector2(0, 266), 26, UiFactory.Gold);
            Button previousShip = ui.Button(area, "<", Middle, new Vector2(-170, 356), new Vector2(84, 84), 40);
            Button nextShip = ui.Button(area, ">", Middle, new Vector2(170, 356), new Vector2(84, 84), 40);
            var planes = TitleBuilder.Data<PlaneCatalog>("Planes/PlaneCatalog");

            // ---- Tabs: one per kind of upgrade, the current one in gold.
            // As many tabs as one ship has: the shared ones and its own (the icons are set by the hangar).
            var tabs = new Button[upgrades.TabsFor(Profile.HeroShip).Count];
            // Six tabs fit the width of the cards; fewer keep the roomier spacing.
            float tabStep = Mathf.Min(136f, 672f / tabs.Length), firstTab = -tabStep * (tabs.Length - 1) / 2f;
            for (int i = 0; i < tabs.Length; i++)
            {
                UpgradeCatalog.Category category = upgrades.TabsFor(Profile.HeroShip)[i];
                tabs[i] = ui.Button(area, $"Tab{i + 1}", Middle, new Vector2(firstTab + i * tabStep, 212),
                    new Vector2(tabStep - 12f, 84));
                Object.DestroyImmediate(tabs[i].transform.Find("Caption").gameObject);
                UiFactory.Art(tabs[i].transform, "Icon", category.icon, Middle, Vector2.zero, new Vector2(60, 60));
            }
            TMP_Text categoryTitle = ui.Heading(area, "Category", new Vector2(0, 138), 30, UiFactory.Gold);
            TMP_Text categoryTagline = ui.Body(area, "Tagline", new Vector2(0, 102), 18, UiFactory.Dim);

            SquadPanel squads = Squads(ui, area, SquadKits.Build().catalog);

            var cards = new UpgradeCard[CardCount];
            for (int i = 0; i < CardCount; i++)
                cards[i] = Card(ui, area, i, new Vector2(0, FirstCardY - i * CardStep), economy);

            // ---- Back into the game.
            (Button play, TMP_Text hint) = TitleBuilder.PlayButton(ui, area, new Vector2(-170, -526), new Vector2(330, 96));
            Button menu = ui.Button(area, "Main menu", Middle, new Vector2(172, -526), new Vector2(300, 80));

            LevelBuilder.Set(canvas.gameObject.AddComponent<HangarScreen>(), ("catalog", upgrades), ("levels", levels),
                ("tabs", tabs), ("tabSprite", kit.Button), ("currentTabSprite", kit.ButtonCurrent),
                ("categoryTitle", categoryTitle), ("categoryTagline", categoryTagline), ("cards", cards),
                ("playButton", play), ("playHint", hint), ("menuButton", menu), ("planes", planes),
                ("shipPicture", ship.GetComponent<UiFrameLoop>()), ("shipName", shipName), ("previousShip", previousShip),
                ("nextShip", nextShip), ("squadPanel", squads));

            AudioKits.AddClickSounds();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        /// <summary>
        /// A dark plate: name and level pips on top, what it does, its effect now and next, and on the right the button
        /// with the price of the next level, and under it the small refund button.
        /// </summary>
        static UpgradeCard Card(UiFactory ui, RectTransform parent, int index, Vector2 position, EconomyConfig economy)
        {
            Image plate = UiFactory.Sliced(parent, $"Card{index + 1}", ui.Kit.Card, Middle, position, CardSize);
            var card = (RectTransform)plate.transform;
            float left = -CardSize.x / 2f + 20f;

            TMP_Text title = Left(ui.Heading(card, "Title", Vector2.zero, 26, UiFactory.Gold), new Vector2(left, 30), 300);
            PipRow levels = LevelUiBuilder.Pips(card, "Levels", new Vector2(290, -24), ui.Kit.PipPower, -3,
                UiFactory.Gold);
            TMP_Text description = Left(ui.Body(card, "Description", Vector2.zero, 18, UiFactory.Dim), new Vector2(left, 0),
                450);
            TMP_Text effect = Left(ui.Body(card, "Effect", Vector2.zero, 20, UiFactory.Ink), new Vector2(left, -30), 450);

            Button buy = ui.Button(card, "Buy", Middle, new Vector2(232, 14), new Vector2(170, 46), 26);
            var price = buy.transform.Find("Caption").GetComponent<TMP_Text>();
            price.rectTransform.anchoredPosition = new Vector2(14, 0);
            Image coin = UiFactory.Art(buy.transform, "Coin", ui.Kit.IconGold, Middle, new Vector2(-52, 0),
                new Vector2(30, 30));

            Button refund = ui.Button(card, "Refund", Middle, new Vector2(232, -26), new Vector2(170, 30), 16);
            var refundLabel = refund.transform.Find("Caption").GetComponent<TMP_Text>();

            var upgradeCard = plate.gameObject.AddComponent<UpgradeCard>();
            LevelBuilder.Set(upgradeCard, ("title", title), ("description", description), ("effect", effect),
                ("levels", levels), ("buyButton", buy), ("price", price), ("priceCoin", coin.gameObject),
                ("refundButton", refund), ("refundLabel", refundLabel), ("economy", economy),
                ("nextColor", UiFactory.Gold), ("complete", UiFactory.Gold), ("affordable", UiFactory.Ink),
                ("tooDear", UiFactory.Dim), ("effectFit", 40));
            return upgradeCard;
        }

        /// <summary>
        /// The Wingmen tab's header, in place of its title: one squad (picture, name, what it does) with arrows to the
        /// others, and the button that buys it or chooses it.
        /// </summary>
        static SquadPanel Squads(UiFactory ui, RectTransform parent, SquadCatalog catalog)
        {
            Image plate = UiFactory.Sliced(parent, "Squads", ui.Kit.Card, Middle, new Vector2(0, 122),
                new Vector2(CardSize.x, 92));
            var panel = (RectTransform)plate.transform;
            Button previous = ui.Button(panel, "<", Middle, new Vector2(-296, 0), new Vector2(52, 72), 32);
            Button next = ui.Button(panel, ">", Middle, new Vector2(296, 0), new Vector2(52, 72), 32);
            Image picture = UiFactory.Art(panel, "Picture", catalog.Default.picture, Middle, new Vector2(-228, 0),
                new Vector2(64, 64));
            picture.preserveAspect = true;
            TMP_Text title = Left(ui.Heading(panel, "Title", Vector2.zero, 24, UiFactory.Gold), new Vector2(-188, 24), 300);
            TMP_Text description = Left(ui.Body(panel, "Description", Vector2.zero, 16, UiFactory.Dim),
                new Vector2(-188, -14), 310);
            description.textWrappingMode = TextWrappingModes.Normal;
            description.rectTransform.sizeDelta = new Vector2(310, 48);
            TMP_Text status = ui.Body(panel, "Status", new Vector2(200, 30), 16, UiFactory.Gold);
            status.rectTransform.sizeDelta = new Vector2(140, 24);

            Button action = ui.Button(panel, "Act", Middle, new Vector2(200, -10), new Vector2(140, 56), 22);
            var caption = action.transform.Find("Caption").GetComponent<TMP_Text>();
            caption.rectTransform.anchoredPosition = new Vector2(12, 0);
            Image coin = UiFactory.Art(action.transform, "Coin", ui.Kit.IconGold, Middle, new Vector2(-46, 0),
                new Vector2(24, 24));

            var squads = plate.gameObject.AddComponent<SquadPanel>();
            LevelBuilder.Set(squads, ("catalog", catalog), ("picture", picture), ("title", title),
                ("description", description), ("status", status), ("actionButton", action), ("actionCaption", caption),
                ("actionCoin", coin.gameObject), ("previous", previous), ("next", next), ("affordable", UiFactory.Ink),
                ("tooDear", UiFactory.Dim), ("chosen", UiFactory.Gold));
            plate.gameObject.SetActive(false);
            return squads;
        }

        /// <summary>Developer button beside the purse (owner request): each press adds gold, to try the upgrades.</summary>
        internal static void DeveloperGold(UiFactory ui, RectTransform parent, EconomyConfig economy)
        {
            Button button = ui.Button(parent, "Developer gold", Middle, new Vector2(222, 478), new Vector2(150, 58), 24);
            var caption = button.transform.Find("Caption").GetComponent<TMP_Text>();
            caption.text = "+" + GoldLabel.Format(economy.developerGold);
            caption.rectTransform.anchoredPosition = new Vector2(12, 0);
            UiFactory.Art(button.transform, "Coin", ui.Kit.IconGold, Middle, new Vector2(-44, 0), new Vector2(26, 26));
            LevelBuilder.Set(button.gameObject.AddComponent<DeveloperGold>(), ("economy", economy), ("button", button));
        }

        /// <summary>Text starting at <paramref name="position"/>, reading rightwards, <paramref name="width"/> wide.</summary>
        internal static TMP_Text Left(TMP_Text text, Vector2 position, float width)
        {
            RectTransform rect = text.rectTransform;
            rect.pivot = new Vector2(0f, 0.5f);
            rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
            rect.anchoredPosition = position;
            text.alignment = TextAlignmentOptions.Left;
            return text;
        }
    }
}
