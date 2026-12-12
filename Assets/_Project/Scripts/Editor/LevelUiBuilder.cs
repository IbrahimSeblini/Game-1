using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the level's screen: the portrait play area (game picture, HUD and menus) centred on a dark backdrop.
    /// Everything inside the play area is laid out in 720 x 1280 units, on any screen.
    /// </summary>
    internal static class LevelUiBuilder
    {
        static UiTheme Theme => UiFactory.Theme;
        static readonly Vector2 Top = new(0.5f, 1f), TopLeft = new(0f, 1f), TopRight = new(1f, 1f);
        static readonly Vector2 BottomRight = new(1f, 0f), Middle = new(0.5f, 0.5f);

        public static GameScreen Build(UiFactory ui, DisplayConfig display, Camera gameCamera, LevelDirector director,
            PlayerHealth player, LevelRestart restart, PowerLevel power, SpecialMeter meter, StarLance lance,
            PlaneLoadout loadout, PickupCollector collector, EnemySpawner spawner, LevelGold gold, HullRepair repair, Wingmen wingmen,
            WingmanRecall recall)
        {
            UiArt.Kit kit = ui.Kit;
            Canvas canvas = UiFactory.Canvas("Interface");
            GameObject canvasObject = canvas.gameObject;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; // GameScreen sets the factor
            RectTransform area = ui.PlayArea(canvas.transform, display);

            var viewObject = new GameObject("GameView", typeof(RectTransform), typeof(RawImage));
            var viewRect = (RectTransform)viewObject.transform;
            viewRect.SetParent(area, false);
            UiFactory.Stretch(viewRect);
            var view = viewObject.GetComponent<RawImage>();
            view.raycastTarget = false;

            var screen = canvasObject.AddComponent<GameScreen>();
            LevelBuilder.Set(screen, ("config", display), ("gameCamera", gameCamera), ("view", view), ("scaler", scaler));

            // ---- Top of the screen: armour (health) and weapon power on the left, level progress, pause button, gold.
            // The plates widen when upgrades add pips (up to 8 health and 7 power).
            Image healthPlate = Gauge(ui, area, "HealthPlate", new Vector2(14, -14), new Vector2(236, 56), kit.IconHealth,
                48);
            PipRow healthPips = Pips(area, "Health", new Vector2(72, -30), kit.PipHealth, -6, Theme.health,
                healthPlate.rectTransform);
            LevelBuilder.Set(healthPips.gameObject.AddComponent<HealthBar>(), ("health", player), ("pips", healthPips));

            Image powerPlate = Gauge(ui, area, "PowerPlate", new Vector2(14, -74), new Vector2(190, 38), kit.IconPower, 32);
            PipRow powerPips = Pips(area, "Power", new Vector2(60, -86), kit.PipPower, -3, UiFactory.Gold,
                powerPlate.rectTransform);
            LevelBuilder.Set(powerPips.gameObject.AddComponent<PowerBar>(), ("power", power), ("pips", powerPips));

            // Right of the widest health plate, left of the pause button.
            Image track = UiFactory.Sliced(area, "Progress", kit.Track, Top, new Vector2(110, -42), new Vector2(240, 18));
            RectTransform fill = Bar(kit, track.rectTransform, UiFactory.Gold);
            fill.anchorMax = new Vector2(0f, 1f);
            // The hero's falcon rides the tip of the bar.
            UiFactory.Art(fill, "Marker", kit.IconHero, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(40, 40));
            track.gameObject.SetActive(false); // owner 2026-12-12: no progress bar in the levels

            Button pauseButton = ui.Button(area, "Pause", TopRight, new Vector2(-48, -44), new Vector2(64, 64));
            Object.DestroyImmediate(pauseButton.transform.Find("Caption").gameObject);
            UiFactory.Art(pauseButton.transform, "Icon", kit.PauseIcon, Middle, Vector2.zero);

            // Gold earned in this level, under the pause button.
            Image goldPlate = UiFactory.Sliced(area, "GoldPlate", kit.Plate, TopRight, new Vector2(-14, -86),
                new Vector2(150, 38));
            goldPlate.rectTransform.pivot = TopRight;
            GoldLine(ui, goldPlate.transform, gold, 28, 24);

            var titleObject = new GameObject("LevelTitle", typeof(RectTransform), typeof(CanvasGroup));
            titleObject.transform.SetParent(area, false);
            var titleGroup = titleObject.GetComponent<CanvasGroup>();
            titleGroup.blocksRaycasts = false;
            TMP_Text title = ui.Heading(titleObject.transform, "Title", new Vector2(0, 160), 56, UiFactory.Gold);
            TMP_Text subtitle = ui.Body(titleObject.transform, "Subtitle", new Vector2(0, 90), 28, UiFactory.Ink);

            // ---- Star Lance button, bottom right: a gold socket that fills as the charge builds, and glows when ready.
            Vector2 corner = new(-90, 90);
            Image glow = UiFactory.Art(area, "StarLanceGlow", kit.LanceGlow, BottomRight, corner);
            glow.color = Theme.lanceGlow;
            Image socket = UiFactory.Art(area, "StarLanceButton", kit.LanceFrame, BottomRight, corner);
            socket.raycastTarget = true;
            var lanceButton = socket.gameObject.AddComponent<Button>();
            lanceButton.targetGraphic = socket;
            ColorBlock lanceColors = lanceButton.colors;
            lanceColors.highlightedColor = lanceColors.selectedColor = new Color(1f, 0.92f, 0.8f);
            lanceColors.disabledColor = new Color(0.72f, 0.72f, 0.8f, 0.92f);
            lanceButton.colors = lanceColors;
            Image charge = UiFactory.Art(socket.transform, "Charge", kit.LanceCharge, Middle, Vector2.zero);
            charge.color = Theme.lanceCharge; // so the lance icon stands out
            charge.type = Image.Type.Filled;
            charge.fillMethod = Image.FillMethod.Radial360;
            charge.fillOrigin = (int)Image.Origin360.Top;
            charge.fillAmount = 0f;
            UiFactory.Art(socket.transform, "Icon", kit.IconLance, Middle, new Vector2(0, 14), new Vector2(64, 64));
            ui.Body(socket.transform, "Name", new Vector2(0, -34), 20, UiFactory.Ink).text = "LANCE";
            LevelBuilder.Set(canvasObject.AddComponent<SpecialHud>(), ("meter", meter), ("lance", lance),
                ("button", lanceButton), ("fill", charge), ("glow", glow));

            // ---- The plane's special (Disc Laser, Dash...), above the Star Lance: the same socket in cyan; it refills as
            // the cooldown ends. Its icon and word are the flown plane's.
            Vector2 laserCorner = corner + new Vector2(0, 150);
            Image laserGlow = UiFactory.Art(area, "DiscLaserGlow", kit.LanceGlow, BottomRight, laserCorner);
            laserGlow.color = Theme.laserGlow;
            Image laserSocket = UiFactory.Art(area, "DiscLaserButton", kit.LanceFrame, BottomRight, laserCorner);
            laserSocket.raycastTarget = true;
            var laserButton = laserSocket.gameObject.AddComponent<Button>();
            laserButton.targetGraphic = laserSocket;
            laserButton.colors = lanceColors;
            Image cooldown = UiFactory.Art(laserSocket.transform, "Charge", kit.LanceCharge, Middle, Vector2.zero);
            cooldown.color = Theme.laserCharge; // so the cyan beams stand out
            cooldown.type = Image.Type.Filled;
            cooldown.fillMethod = Image.FillMethod.Radial360;
            cooldown.fillOrigin = (int)Image.Origin360.Top;
            cooldown.fillAmount = 1f;
            Image specialIcon = UiFactory.Art(laserSocket.transform, "Icon", kit.IconLaser, Middle, new Vector2(0, 14),
                new Vector2(64, 64));
            specialIcon.preserveAspect = true;
            TMP_Text specialWord = ui.Body(laserSocket.transform, "Name", new Vector2(0, -34), 20, UiFactory.Ink);
            specialWord.text = "LASER";
            LevelBuilder.Set(canvasObject.AddComponent<AbilityHud>(), ("loadout", loadout), ("button", laserButton),
                ("fill", cooldown), ("glow", laserGlow), ("icon", specialIcon), ("label", specialWord));

            // ---- Shouted messages (items, Star Lance, the boss).
            var calloutObject = new GameObject("Callout", typeof(RectTransform), typeof(CanvasGroup));
            calloutObject.transform.SetParent(area, false);
            ((RectTransform)calloutObject.transform).anchoredPosition = new Vector2(0, 260);
            var calloutGroup = calloutObject.GetComponent<CanvasGroup>();
            calloutGroup.blocksRaycasts = false;
            calloutGroup.alpha = 0f;
            TMP_Text callout = ui.Heading(calloutObject.transform, "Text", Vector2.zero, 40, UiFactory.Gold);
            callout.lineSpacing = 20f; // boss messages take two lines
            var callouts = calloutObject.AddComponent<Callouts>();
            LevelBuilder.Set(callouts, ("collector", collector), ("lance", lance), ("health", player), ("repair", repair),
                ("wingmen", wingmen), ("recall", recall), ("power", power), ("label", callout), ("group", calloutGroup),
                ("loadout", loadout),
                ("weapon", power.GetComponent<PlayerWeapon>()));
            LevelBuilder.Set(canvasObject.AddComponent<BossCallouts>(), ("director", director), ("spawner", spawner),
                ("callouts", callouts));

            // ---- Boss name and health, under the gauges and the gold while a boss fights.
            RectTransform bossPanel = UiFactory.Box(area, "BossBar", Top, new Vector2(0, -166), new Vector2(640, 64),
                Color.clear);
            // A dark plate so the name reads over the boss itself.
            UiFactory.Sliced(bossPanel, "NamePlate", kit.Plate, Middle, new Vector2(24, 18), new Vector2(460, 40));
            ui.Body(bossPanel, "Name", new Vector2(20, 18), 24, UiFactory.Alarm);
            Image bossTrack = UiFactory.Sliced(bossPanel, "Track", kit.Track, Middle, new Vector2(24, -12),
                new Vector2(580, 24));
            RectTransform bossFill = Bar(kit, bossTrack.rectTransform, Theme.bossFill);
            UiFactory.Art(bossPanel, "Skull", kit.IconBoss, Middle, new Vector2(-290, -4), new Vector2(64, 64));
            LevelBuilder.Set(canvasObject.AddComponent<BossHealthBar>(), ("director", director),
                ("panel", bossPanel.gameObject), ("title", bossPanel.Find("Name").GetComponent<TMP_Text>()),
                ("fill", bossFill));

            var hud = canvasObject.AddComponent<LevelHud>();
            LevelBuilder.Set(hud, ("director", director), ("progressFill", fill), ("titleGroup", titleGroup),
                ("title", title), ("subtitle", subtitle));

            // ---- Menus, inside the play area so they work the same on a phone.
            GameObject pausePanel = Menu(ui, area, "PausePanel", new Vector2(0, 10), new Vector2(640, 960),
                "PAUSED", new Vector2(0, 418));
            Transform pause = pausePanel.transform;
            Button resume = ui.Button(pause, "Resume", Middle, new Vector2(0, 316));
            Button again = ui.Button(pause, "Restart level", Middle, new Vector2(0, 232));
            Button toTitle = ui.Button(pause, "Main menu", Middle, new Vector2(-108, 148), new Vector2(204, 80), 26);
            Button quit = ui.Button(pause, "Quit game", Middle, new Vector2(108, 148), new Vector2(204, 80), 26);
            Button settings = ui.Button(pause, "Settings", Middle, new Vector2(0, 64));

            // Six rows of levels (330 tall) between the heading and the controls help.
            ui.Body(pause, "LevelsHeading", new Vector2(0, 4), 28, UiFactory.Gold).text = "LEVELS";
            LevelPicker(ui, pause, new Vector2(0, -189), null, director);

            TMP_Text help = ui.Body(pause, "Help", new Vector2(0, -400), 18, UiFactory.Dim);
            help.text = "Fly: drag, WASD or arrows   |   Pause: Esc or P\n" +
                        "Star Lance: Space or right click   |   Disc Laser: E or Shift";
            help.lineSpacing = 15f;
            ((RectTransform)help.transform).sizeDelta = new Vector2(600, 64);

            var pauseMenu = canvasObject.AddComponent<PauseMenu>();
            LevelBuilder.Set(pauseMenu, ("panel", pausePanel), ("pauseButton", pauseButton), ("resumeButton", resume),
                ("restartButton", again), ("menuButton", toTitle), ("quitButton", quit), ("restart", restart),
                ("director", director), ("player", player));

            // Settings over the pause menu; it closes with it. The ship buzzes on phones when hit.
            SettingsBuilder.Window(ui, area, canvasObject, settings, pausePanel);
            LevelBuilder.Set(player.gameObject.AddComponent<PlayerVibration>(), ("health", player));

            GameObject donePanel = Menu(ui, area, "CompletePanel", new Vector2(0, 0), new Vector2(660, 900),
                "LEVEL COMPLETE", new Vector2(0, 230));
            Transform completed = donePanel.transform;
            UiFactory.Art(completed, "Medal", kit.IconMedal, Middle, new Vector2(0, 356), new Vector2(128, 128));
            TMP_Text goldTotal = ui.Heading(completed, "GoldTotal", new Vector2(0, 152), 34, UiFactory.Gold);
            TMP_Text goldDetail = ui.Body(completed, "GoldDetail", new Vector2(0, 112), 20, UiFactory.Dim);
            LevelBuilder.Set(canvasObject.AddComponent<GoldSummary>(), ("gold", gold), ("total", goldTotal),
                ("detail", goldDetail));
            Button next = ui.Button(completed, "Next level", Middle, new Vector2(0, 40));
            Button hangar = ui.Button(completed, "Hangar", Middle, new Vector2(0, -52));
            Button replay = ui.Button(completed, "Play again", Middle, new Vector2(0, -144));
            Button leaveToTitle = ui.Button(completed, "Main menu", Middle, new Vector2(0, -236));
            Button leave = ui.Button(completed, "Quit game", Middle, new Vector2(0, -328));
            var done = canvasObject.AddComponent<LevelCompleteScreen>();
            LevelBuilder.Set(done, ("panel", donePanel), ("heading", completed.Find("Heading").GetComponent<TMP_Text>()),
                ("nextButton", next), ("hangarButton", hangar), ("replayButton", replay), ("menuButton", leaveToTitle),
                ("quitButton", leave), ("director", director), ("restart", restart));
            return screen;
        }

        /// <summary>
        /// A coin and an amount of gold, left-aligned in <paramref name="parent"/>: the level's earnings when
        /// <paramref name="level"/> is given, otherwise the saved purse.
        /// </summary>
        public static TMP_Text GoldLine(UiFactory ui, Transform parent, LevelGold level, float coinSize, int fontSize)
        {
            UiFactory.Art(parent, "Coin", ui.Kit.IconGold, new Vector2(0f, 0.5f), new Vector2(6 + coinSize / 2f, 0),
                new Vector2(coinSize, coinSize));
            TMP_Text amount = ui.Heading(parent, "Gold", Vector2.zero, fontSize, UiFactory.Gold);
            amount.alignment = TextAlignmentOptions.Left;
            // From just right of the coin to the plate's right edge.
            RectTransform rect = amount.rectTransform;
            float height = rect.sizeDelta.y;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.sizeDelta = new Vector2(-(coinSize + 20), height);
            rect.anchoredPosition = new Vector2(coinSize + 14, 1);
            amount.text = "0";
            LevelBuilder.Set(amount.gameObject.AddComponent<GoldLabel>(), ("label", amount), ("level", level));
            return amount;
        }

        /// <summary>
        /// Level buttons, eight to a row (five rows of levels, then the developer boss tests): six rows. Give the catalog on the
        /// title screen; in a level, the director (to mark the level being played).
        /// </summary>
        public static void LevelPicker(UiFactory ui, Transform parent, Vector2 position, LevelCatalog catalog,
            LevelDirector director)
        {
            // Six rows of 50 with 6 between.
            RectTransform rows = UiFactory.Box(parent, "Levels", Middle, position, new Vector2(600, 330), Color.clear);
            var layout = rows.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(68, 50);
            layout.spacing = new Vector2(8, 6);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 8;
            Button template = ui.Button(rows, "1", Middle, Vector2.zero, layout.cellSize, 32);
            LevelBuilder.Set(rows.gameObject.AddComponent<LevelSelect>(), ("buttonTemplate", template),
                ("catalog", catalog), ("director", director), ("currentSprite", ui.Kit.ButtonCurrent));
        }

        /// <summary>A dimmed screen with a framed window and its heading. The dimming also blocks clicks.</summary>
        internal static GameObject Menu(UiFactory ui, Transform parent, string name, Vector2 frameCentre, Vector2 frameSize,
            string heading, Vector2 headingPosition)
        {
            RectTransform dim = UiFactory.Box(parent, name, Vector2.zero, Vector2.zero, Vector2.zero,
                Theme.menuDim);
            UiFactory.Stretch(dim);
            dim.GetComponent<Image>().raycastTarget = true;
            UiFactory.Sliced(dim, "Window", ui.Kit.Panel, Middle, frameCentre, frameSize);
            UiFactory.Sliced(dim, "Banner", ui.Kit.HeadingPlate, Middle, headingPosition, new Vector2(600, 96));
            ui.Heading(dim, "Heading", headingPosition, 32, UiFactory.Gold).text = heading;
            return dim.gameObject;
        }

        /// <summary>A small plate with an icon, behind a row of pips.</summary>
        static Image Gauge(UiFactory ui, Transform parent, string name, Vector2 position, Vector2 size, Sprite icon,
            float iconSize)
        {
            Image plate = UiFactory.Sliced(parent, name, ui.Kit.Plate, TopLeft, position, size);
            plate.rectTransform.pivot = TopLeft;
            UiFactory.Art(plate.transform, "Icon", icon, new Vector2(0f, 0.5f), new Vector2(6 + iconSize / 2f, 0),
                new Vector2(iconSize, iconSize));
            return plate;
        }

        /// <summary>
        /// A row of slanted segments, anchored top-left; the first segment is copied for the rest. The plate given
        /// widens when the row needs more room.
        /// </summary>
        internal static PipRow Pips(RectTransform parent, string name, Vector2 position, Sprite segment, float spacing,
            Color full, RectTransform plate = null)
        {
            Vector2 size = segment.rect.size;
            RectTransform strip = UiFactory.Box(parent, name, TopLeft, position, new Vector2(170, size.y), Color.clear);
            strip.pivot = TopLeft;
            var layout = strip.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            Image pip = UiFactory.Art(strip, "Pip", segment, Vector2.zero, Vector2.zero);
            var row = strip.gameObject.AddComponent<PipRow>();
            LevelBuilder.Set(row, ("pipTemplate", pip));
            var serialized = new UnityEditor.SerializedObject(row);
            serialized.FindProperty("full").colorValue = full;
            serialized.FindProperty("empty").colorValue = Theme.emptyPip;
            serialized.FindProperty("frame").objectReferenceValue = plate;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return row;
        }

        /// <summary>The coloured part of a bar, sized by its right anchor.</summary>
        static RectTransform Bar(UiArt.Kit kit, RectTransform track, Color color)
        {
            Image fill = UiFactory.Sliced(track, "Fill", kit.Fill, Vector2.zero, Vector2.zero, Vector2.zero, color);
            RectTransform rect = fill.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(4, 4);
            rect.offsetMax = new Vector2(-4, -4);
            return rect;
        }
    }
}
