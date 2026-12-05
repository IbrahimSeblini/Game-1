using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>
    /// Makes the pieces every screen is built from, in the cockpit style: the portrait play area, texts, pictures,
    /// plates and buttons. Layouts are in 720 x 1280 units.
    /// </summary>
    internal sealed class UiFactory
    {
        public static readonly Color Gold = new(0.98f, 0.79f, 0.22f);
        public static readonly Color Ink = new(0.95f, 0.95f, 0.94f);
        public static readonly Color Dim = new(0.62f, 0.68f, 0.86f);
        public static readonly Color Alarm = new(1f, 0.5f, 0.3f);
        static readonly Color Backdrop = new(0.02f, 0.025f, 0.06f);
        // The font is narrow and low: it is set this much larger than the sizes the layouts ask for.
        const float TypeScale = 1.25f;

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
            RectTransform sides = Box(canvas, "Sides", Vector2.zero, Vector2.zero, Vector2.zero, Backdrop);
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
        public Text Body(Transform parent, string name, Vector2 position, int size, Color color) =>
            Label(parent, name, position, size, color, Kit.Body);

        /// <summary>Bold text (headings and shouts).</summary>
        public Text Heading(Transform parent, string name, Vector2 position, int size, Color color) =>
            Label(parent, name, position, size, color, Kit.Heading);

        static Text Label(Transform parent, string name, Vector2 position, int size, Color color, Font font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(700, size * 1.6f);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = Mathf.RoundToInt(size * TypeScale);
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = color;
            text.raycastTarget = false;
            var outline = go.GetComponent<Outline>();
            // A thin dark edge: enough to read over the action without looking heavy.
            outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
            outline.effectDistance = size >= 40 ? new Vector2(2, -2) : new Vector2(1, -1);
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
