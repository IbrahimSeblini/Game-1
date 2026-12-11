using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Makes the pieces every screen is built from, in the active <see cref="UiTheme"/>: the portrait play area, texts,
    /// pictures, plates and buttons. Layouts are in 720 x 1280 units.
    /// </summary>
    internal sealed class UiFactory
    {
        /// <summary>Set by <see cref="UiArt.Build"/>: the theme the kit was drawn in.</summary>
        public static UiTheme Theme;
        /// <summary>Set by <see cref="UiArt.Build"/>: the fonts the kit was loaded with.</summary>
        public static UiFontSet Fonts;

        /// <summary>The theme's accent: headings, titles, power pips, progress.</summary>
        public static Color Gold => Theme.accent;
        public static Color Ink => Theme.ink;
        public static Color Dim => Theme.dim;
        public static Color Alarm => Theme.alarm;

        public readonly UiArt.Kit Kit;

        public UiFactory(UiArt.Kit kit) => Kit = kit;

        public static Canvas Canvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            return canvas;
        }

        /// <summary>
        /// Dark sides (visible on a landscape screen), a gold-edged frame, and in it the portrait play area, which is
        /// returned.
        /// </summary>
        public RectTransform PlayArea(Transform canvas, DisplayConfig display)
        {
            RectTransform sides = Box(canvas, "Sides", Vector2.zero, Vector2.zero, Vector2.zero, Theme.backdrop);
            Stretch(sides);

            var size = new Vector2(display.referenceWidth, display.referenceHeight);
            Sliced(canvas, "Frame", Kit.Panel, new Vector2(0.5f, 0.5f), Vector2.zero, size + new Vector2(18, 18));
            RectTransform area = Box(canvas, "PlayArea", new Vector2(0.5f, 0.5f), Vector2.zero, size, Color.black);
            area.GetComponent<Image>().enabled = false;
            return area;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        /// <summary>A flat coloured rectangle (or an empty holder when the colour is clear).</summary>
        public static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size,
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

        /// <summary>A picture at <paramref name="size"/> (its own pixel size when not given).</summary>
        public static Image Art(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position,
            Vector2? size = null)
        {
            RectTransform rect = Box(parent, name, anchor, position, size ?? sprite.rect.size, Color.white);
            var image = rect.GetComponent<Image>();
            image.sprite = sprite;
            return image;
        }

        /// <summary>A picture whose border keeps its shape at any size.</summary>
        public static Image Sliced(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position,
            Vector2 size, Color? tint = null)
        {
            Image image = Art(parent, name, sprite, anchor, position, size);
            image.type = Image.Type.Sliced;
            image.color = tint ?? Color.white;
            return image;
        }

        /// <summary>Regular text (menus, hints).</summary>
        public TMP_Text Body(Transform parent, string name, Vector2 position, int size, Color color) =>
            Label(parent, name, position, size, color, Kit.Body, Fonts.bodyScale);

        /// <summary>Bold text (headings and shouts).</summary>
        public TMP_Text Heading(Transform parent, string name, Vector2 position, int size, Color color) =>
            Label(parent, name, position, size, color, Kit.Heading, Fonts.headingScale);

        /// <summary>
        /// Sharp text; its soft dark edge comes from the font's material (see <see cref="UiFonts"/>). Each font is set
        /// <paramref name="typeScale"/> times the size the layout asks for (narrow, low fonts need more).
        /// </summary>
        static TMP_Text Label(Transform parent, string name, Vector2 position, int size, Color color, TMP_FontAsset font,
            float typeScale)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(700, size * 1.6f);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = Mathf.Round(size * typeScale);
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>
        /// A metal plate button: blue, red when highlighted or selected (mouse and gamepad look the same), darker when
        /// pressed, grey when it can't be used.
        /// </summary>
        public Button Button(Transform parent, string caption, Vector2 anchor, Vector2 position, Vector2? size = null,
            int fontSize = 32)
        {
            Image image = Sliced(parent, caption, Kit.Button, anchor, position, size ?? new Vector2(420, 80));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = Kit.ButtonHover,
                selectedSprite = Kit.ButtonHover,
                pressedSprite = Kit.ButtonPressed,
                disabledSprite = Kit.ButtonDisabled
            };
            Body(image.transform, "Caption", Vector2.zero, fontSize, Ink).text = caption.ToUpperInvariant();
            return button;
        }
    }
}
