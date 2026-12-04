using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>Builds the in-level interface: progress bar, title, pause menu and level-complete screen.</summary>
    public static class LevelUiBuilder
    {
        static readonly Color Gold = new(0.94f, 0.75f, 0.19f);
        static readonly Color Ink = new(0.95f, 0.95f, 0.94f);
        static readonly Color ButtonBlue = new(0.16f, 0.27f, 0.71f);
        static Font _font;

        public static void Build(LevelDirector director, PlayerHealth player, LevelRestart restart)
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var canvasObject = new GameObject("Interface");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // Progress bar along the top.
            RectTransform bar = Box(canvasObject.transform, "Progress", new Vector2(0.5f, 1f), new Vector2(0, -26),
                new Vector2(520, 14), new Color(0f, 0f, 0f, 0.55f));
            RectTransform fill = Box(bar, "Fill", Vector2.zero, Vector2.zero, Vector2.zero, Gold);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;

            var titleObject = new GameObject("LevelTitle", typeof(RectTransform), typeof(CanvasGroup));
            titleObject.transform.SetParent(canvasObject.transform, false);
            var titleGroup = titleObject.GetComponent<CanvasGroup>();
            titleGroup.blocksRaycasts = false;
            Text title = Label(titleObject.transform, "Title", new Vector2(0, 120), 96, Gold);
            Text subtitle = Label(titleObject.transform, "Subtitle", new Vector2(0, 40), 38, Ink);

            var hud = canvasObject.AddComponent<LevelHud>();
            LevelBuilder.Set(hud, ("director", director), ("progressFill", fill), ("titleGroup", titleGroup),
                ("title", title), ("subtitle", subtitle));

            GameObject pausePanel = Panel(canvasObject.transform, "PausePanel", "PAUSED");
            Button resume = MakeButton(pausePanel.transform, "Resume", 40);
            Button again = MakeButton(pausePanel.transform, "Restart level", -60);
            Button quit = MakeButton(pausePanel.transform, "Quit game", -160);
            Label(pausePanel.transform, "Help", new Vector2(0, -300), 28, Ink).text =
                "Move: WASD, arrows, left stick, or hold the left mouse button";
            var pause = canvasObject.AddComponent<PauseMenu>();
            LevelBuilder.Set(pause, ("panel", pausePanel), ("resumeButton", resume), ("restartButton", again),
                ("quitButton", quit), ("restart", restart), ("director", director), ("player", player));

            GameObject donePanel = Panel(canvasObject.transform, "CompletePanel", "LEVEL COMPLETE");
            Button replay = MakeButton(donePanel.transform, "Play again", 0);
            Button leave = MakeButton(donePanel.transform, "Quit game", -100);
            var done = canvasObject.AddComponent<LevelCompleteScreen>();
            LevelBuilder.Set(done, ("panel", donePanel), ("replayButton", replay), ("quitButton", leave),
                ("director", director), ("restart", restart));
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
            rect.sizeDelta = new Vector2(1600, size * 1.5f);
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
                new Color(0.03f, 0.04f, 0.12f, 0.72f));
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Label(rect, "Heading", new Vector2(0, 200), 84, Gold).text = heading;
            return rect.gameObject;
        }

        static Button MakeButton(Transform parent, string caption, float y)
        {
            RectTransform rect = Box(parent, caption, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(440, 80),
                Color.white);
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
            Label(rect, "Caption", Vector2.zero, 38, Ink).text = caption;
            return button;
        }
    }
}
