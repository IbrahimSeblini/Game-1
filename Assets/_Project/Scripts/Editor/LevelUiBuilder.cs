using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the screen: the portrait play area (game picture + HUD + menus) centred on a dark backdrop.
    /// Everything inside the play area is laid out in 720 x 1280 units, on any screen.
    /// </summary>
    public static class LevelUiBuilder
    {
        static readonly Color Gold = new(0.94f, 0.75f, 0.19f);
        static readonly Color Ink = new(0.95f, 0.95f, 0.94f);
        static readonly Color ButtonBlue = new(0.16f, 0.27f, 0.71f);
        static Font _font;

        public static GameScreen Build(DisplayConfig display, Camera gameCamera, LevelDirector director,
            PlayerHealth player, LevelRestart restart, PowerLevel power, SpecialMeter meter, StarLance lance,
            PickupCollector collector)
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var canvasObject = new GameObject("Interface");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasObject.AddComponent<GraphicRaycaster>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // Sides of a landscape screen (PC). Phones in portrait barely show them.
            RectTransform sides = Box(canvasObject.transform, "Sides", Vector2.zero, Vector2.zero, Vector2.zero,
                new Color(0.03f, 0.035f, 0.07f));
            Stretch(sides);

            var size = new Vector2(display.referenceWidth, display.referenceHeight);
            Box(canvasObject.transform, "Frame", new Vector2(0.5f, 0.5f), Vector2.zero, size + new Vector2(8, 8),
                new Color(0.55f, 0.42f, 0.12f));
            RectTransform area = Box(canvasObject.transform, "PlayArea", new Vector2(0.5f, 0.5f), Vector2.zero, size,
                Color.black);
            area.GetComponent<Image>().enabled = false;

            var viewObject = new GameObject("GameView", typeof(RectTransform), typeof(RawImage));
            var viewRect = (RectTransform)viewObject.transform;
            viewRect.SetParent(area, false);
            Stretch(viewRect);
            var view = viewObject.GetComponent<RawImage>();
            view.raycastTarget = false;

            var screen = canvasObject.AddComponent<GameScreen>();
            LevelBuilder.Set(screen, ("config", display), ("gameCamera", gameCamera), ("view", view), ("scaler", scaler));

            // ---- HUD across the top of the play area: health (red) above weapon power (gold).
            PipRow healthPips = Pips(area, "Health", new Vector2(24, -24), new Vector2(230, 30),
                new Color(0.82f, 0.16f, 0.16f));
            LevelBuilder.Set(healthPips.gameObject.AddComponent<HealthBar>(), ("health", player), ("pips", healthPips));
            PipRow powerPips = Pips(area, "Power", new Vector2(24, -58), new Vector2(170, 20), Gold);
            LevelBuilder.Set(powerPips.gameObject.AddComponent<PowerBar>(), ("power", power), ("pips", powerPips));

            // Between the health pips (left) and the pause button (right), with clear gaps.
            RectTransform bar = Box(area, "Progress", new Vector2(0.5f, 1f), new Vector2(70, -39), new Vector2(250, 12),
                new Color(0f, 0f, 0f, 0.55f));
            RectTransform fill = Box(bar, "Fill", Vector2.zero, Vector2.zero, Vector2.zero, Gold);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;

            Button pauseButton = MakeButton(area, "II", new Vector2(1f, 1f), new Vector2(-56, -50), new Vector2(64, 64), 32);

            var titleObject = new GameObject("LevelTitle", typeof(RectTransform), typeof(CanvasGroup));
            titleObject.transform.SetParent(area, false);
            var titleGroup = titleObject.GetComponent<CanvasGroup>();
            titleGroup.blocksRaycasts = false;
            Text title = Label(titleObject.transform, "Title", new Vector2(0, 160), 76, Gold);
            Text subtitle = Label(titleObject.transform, "Subtitle", new Vector2(0, 90), 30, Ink);

            // ---- Star Lance button, bottom right: its fill is the charge; it pulses when ready.
            RectTransform glow = Box(area, "StarLanceGlow", new Vector2(1f, 0f), new Vector2(-84, 84), new Vector2(156, 156),
                new Color(1f, 0.85f, 0.35f, 0f));
            Button lanceButton = MakeButton(area, "", new Vector2(1f, 0f), new Vector2(-84, 84), new Vector2(128, 128), 24);
            lanceButton.name = "StarLanceButton";
            ColorBlock lanceColors = lanceButton.colors;
            lanceColors.normalColor = lanceColors.highlightedColor = lanceColors.selectedColor = new Color(0.55f, 0.12f, 0.12f);
            lanceColors.disabledColor = new Color(0.12f, 0.12f, 0.2f, 0.85f);
            lanceButton.colors = lanceColors;
            RectTransform charge = Box(lanceButton.transform, "Charge", Vector2.zero, Vector2.zero, Vector2.zero,
                new Color(1f, 0.76f, 0.23f, 0.45f));
            charge.anchorMin = Vector2.zero;
            charge.anchorMax = new Vector2(1f, 0f);
            charge.offsetMin = charge.offsetMax = Vector2.zero;
            charge.SetAsFirstSibling();
            Text lanceLabel = Label(lanceButton.transform, "Name", Vector2.zero, 24, Ink);
            lanceLabel.text = "STAR\nLANCE";
            ((RectTransform)lanceLabel.transform).sizeDelta = new Vector2(124, 80);
            LevelBuilder.Set(canvasObject.AddComponent<SpecialHud>(), ("meter", meter), ("lance", lance),
                ("button", lanceButton), ("fill", charge), ("glow", glow.GetComponent<Image>()));

            // ---- Shouted messages (items, Star Lance).
            var calloutObject = new GameObject("Callout", typeof(RectTransform), typeof(CanvasGroup));
            calloutObject.transform.SetParent(area, false);
            ((RectTransform)calloutObject.transform).anchoredPosition = new Vector2(0, 260);
            var calloutGroup = calloutObject.GetComponent<CanvasGroup>();
            calloutGroup.blocksRaycasts = false;
            calloutGroup.alpha = 0f;
            Text callout = Label(calloutObject.transform, "Text", Vector2.zero, 64, Gold);
            LevelBuilder.Set(calloutObject.AddComponent<Callouts>(), ("collector", collector), ("lance", lance),
                ("label", callout), ("group", calloutGroup));

            var hud = canvasObject.AddComponent<LevelHud>();
            LevelBuilder.Set(hud, ("director", director), ("progressFill", fill), ("titleGroup", titleGroup),
                ("title", title), ("subtitle", subtitle));

            // ---- Menus, inside the play area so they work the same on a phone.
            GameObject pausePanel = Panel(area, "PausePanel", "PAUSED");
            Button resume = MakeButton(pausePanel.transform, "Resume", new Vector2(0.5f, 0.5f), new Vector2(0, 40));
            Button again = MakeButton(pausePanel.transform, "Restart level", new Vector2(0.5f, 0.5f), new Vector2(0, -70));
            Button quit = MakeButton(pausePanel.transform, "Quit game", new Vector2(0.5f, 0.5f), new Vector2(0, -180));
            Text help = Label(pausePanel.transform, "Help", new Vector2(0, -330), 24, Ink);
            help.text = "Drag with the mouse or a finger to fly. Keys: WASD or arrows.\n" +
                        "Star Lance: Space, right mouse button or the button. Pause: Esc or P.";
            ((RectTransform)help.transform).sizeDelta = new Vector2(680, 80);
            var pause = canvasObject.AddComponent<PauseMenu>();
            LevelBuilder.Set(pause, ("panel", pausePanel), ("pauseButton", pauseButton), ("resumeButton", resume),
                ("restartButton", again), ("quitButton", quit), ("restart", restart), ("director", director),
                ("player", player));

            GameObject donePanel = Panel(area, "CompletePanel", "LEVEL COMPLETE");
            Button replay = MakeButton(donePanel.transform, "Play again", new Vector2(0.5f, 0.5f), new Vector2(0, 0));
            Button leave = MakeButton(donePanel.transform, "Quit game", new Vector2(0.5f, 0.5f), new Vector2(0, -110));
            var done = canvasObject.AddComponent<LevelCompleteScreen>();
            LevelBuilder.Set(done, ("panel", donePanel), ("replayButton", replay), ("quitButton", leave),
                ("director", director), ("restart", restart));
            return screen;
        }

        /// <summary>A dark strip holding a row of pips, anchored top-left.</summary>
        static PipRow Pips(RectTransform parent, string name, Vector2 position, Vector2 size, Color full)
        {
            RectTransform strip = Box(parent, name, new Vector2(0f, 1f), position, size, new Color(0f, 0f, 0f, 0.45f));
            strip.pivot = new Vector2(0f, 1f);
            var layout = strip.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(5, 5, 5, 5);
            layout.spacing = 5;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = true;
            Image pip = Box(strip, "Pip", Vector2.zero, Vector2.zero, Vector2.zero, Color.white).GetComponent<Image>();
            var row = strip.gameObject.AddComponent<PipRow>();
            LevelBuilder.Set(row, ("pipTemplate", pip));
            var serialized = new UnityEditor.SerializedObject(row);
            serialized.FindProperty("full").colorValue = full;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return row;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size,
            Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        static Text Label(Transform parent, string name, Vector2 position, int size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(680, size * 1.5f);
            var text = go.GetComponent<Text>();
            text.font = _font;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.raycastTarget = false;
            go.GetComponent<Outline>().effectDistance = new Vector2(3, -3);
            return text;
        }

        static GameObject Panel(Transform parent, string name, string heading)
        {
            RectTransform rect = Box(parent, name, Vector2.zero, Vector2.zero, Vector2.zero,
                new Color(0.03f, 0.04f, 0.12f, 0.78f));
            Stretch(rect);
            // Blocks clicks from reaching the game while the menu is open.
            rect.GetComponent<Image>().raycastTarget = true;
            Label(rect, "Heading", new Vector2(0, 220), 62, Gold).text = heading;
            return rect.gameObject;
        }

        static Button MakeButton(Transform parent, string caption, Vector2 anchor, Vector2 position,
            Vector2? size = null, int fontSize = 34)
        {
            RectTransform rect = Box(parent, caption, anchor, position, size ?? new Vector2(420, 88), Color.white);
            var image = rect.GetComponent<Image>();
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = ButtonBlue;
            // Highlight and gamepad selection look the same.
            colors.highlightedColor = colors.selectedColor = new Color(0.82f, 0.16f, 0.16f);
            colors.pressedColor = Gold;
            button.colors = colors;
            Label(rect, "Caption", Vector2.zero, fontSize, Ink).text = caption;
            return button;
        }
    }
}
