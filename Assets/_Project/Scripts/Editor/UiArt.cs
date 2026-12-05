using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The cockpit-style interface art: riveted metal plates, buttons, gauges and pips drawn as pixel art, one pixel per
    /// interface unit, plus the imported emblem, icons and fonts.
    /// </summary>
    public static class UiArt
    {
        const string Folder = "Assets/_Project/Art/UI";
        const string Fonts = "Assets/_Project/Art/Fonts";
        const int PixelsPerUnit = 100; // the interface's own scale: one pixel is one unit of a 720 x 1280 screen

        static readonly Color32 Black = Hex("05060F"), Navy = Hex("0E1433"), NavyLight = Hex("1B2658");
        static readonly Color32 SteelLight = Hex("A9B6E0"), Steel = Hex("5566A0"), SteelDark = Hex("2A3261");
        static readonly Color32 GoldLight = Hex("FFE89A"), Gold = Hex("F0C030"), GoldDark = Hex("8A6212");

        /// <summary>Everything the interface builders need.</summary>
        public sealed class Kit
        {
            public Sprite Panel, Plate, HeadingPlate, Track, Fill;
            public Sprite Button, ButtonHover, ButtonPressed, ButtonDisabled, ButtonCurrent;
            public Sprite PipHealth, PipPower, LanceFrame, LanceCharge, LanceGlow, PauseIcon;
            public Sprite Emblem, IconHealth, IconPower, IconLance, IconBoss, IconHero, IconMedal, IconWing, IconGold;
            public Font Heading, Body;
        }

        public static Kit Build()
        {
            var kit = new Kit
            {
                Panel = Panel(),
                Plate = Plate(),
                HeadingPlate = HeadingPlate(),
                Track = Track(),
                Fill = Fill(),
                Button = ButtonPlate("ui_button", Hex("2846B4"), Hex("4C6CE0"), Hex("1A2E78"), Gold),
                ButtonHover = ButtonPlate("ui_button_hover", Hex("C4262A"), Hex("F2544A"), Hex("7C1218"), GoldLight),
                ButtonPressed = ButtonPlate("ui_button_pressed", Hex("8C161C"), Hex("8C161C"), Hex("5A0C10"), GoldDark),
                ButtonDisabled = ButtonPlate("ui_button_disabled", Hex("2B2F45"), Hex("383D57"), Hex("1C1F30"), Steel),
                ButtonCurrent = ButtonPlate("ui_button_current", Hex("B8860E"), Hex("E8B428"), Hex("77530A"), GoldLight),
                PipHealth = Pip("ui_pip_health", 36, 24, 9),
                PipPower = Pip("ui_pip_power", 28, 14, 5),
                LanceFrame = LanceFrame(),
                LanceCharge = LanceCharge(),
                LanceGlow = LanceGlow(),
                PauseIcon = PauseIcon(),
                Emblem = Imported("ui_emblem"),
                IconHealth = Imported("ui_icon_health"),
                IconPower = Imported("ui_icon_power"),
                IconLance = Imported("ui_icon_lance"),
                IconBoss = Imported("ui_icon_boss"),
                IconHero = Imported("ui_icon_hero"),
                IconMedal = Imported("ui_icon_medal"),
                IconWing = Imported("ui_icon_wing"),
                IconGold = Coin(),
                Heading = LoadFont("Rajdhani-Bold"),
                Body = LoadFont("Rajdhani-SemiBold")
            };
            return kit;
        }

        // ------------------------------------------------------------------------------------------ plates

        /// <summary>Menu frame: cut corners, a gold bevel, a navy body and a rivet in each corner.</summary>
        static Sprite Panel() => Draw("ui_panel", 64, 64, 24, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, 14, out bool lit);
            if (d < 0) return default;
            if (d < 3) return Black;
            if (d < 8) return lit ? (d < 5 ? GoldLight : Gold) : (d < 5 ? Gold : GoldDark);
            if (d < 10) return Black;
            if (d < 12) return lit ? SteelDark : NavyLight;
            int rx = Mathf.Min(x, w - 1 - x), ry = Mathf.Min(y, h - 1 - y);
            return Rivet(rx - 18, ry - 18, out Color32 rivet) ? rivet : WithAlpha(Navy, 245);
        });

        /// <summary>Small dark backing plate for the gauges of the HUD.</summary>
        static Sprite Plate() => Draw("ui_plate", 32, 32, 12, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, 8, out bool lit);
            if (d < 0) return default;
            if (d < 2) return Black;
            if (d < 4) return lit ? Steel : SteelDark;
            return WithAlpha(Navy, 215);
        });

        /// <summary>Red banner with a gold edge, behind a screen's heading.</summary>
        static Sprite HeadingPlate() => Draw("ui_heading", 64, 64, 24, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, 18, out bool lit);
            if (d < 0) return default;
            if (d < 3) return Black;
            if (d < 7) return lit ? GoldLight : GoldDark;
            if (d < 9) return Black;
            int fromTop = h - 1 - y;
            if (fromTop < 18) return Hex("C4262A");
            return y < 16 ? Hex("6A0E14") : Hex("9C1A20");
        });

        /// <summary>Raised metal button: steel edge, lit top, shadowed bottom, a stud at each end.</summary>
        static Sprite ButtonPlate(string name, Color32 body, Color32 top, Color32 bottom, Color32 stud) =>
            Draw(name, 64, 48, 18, (x, y, w, h) =>
            {
                int d = Depth(x, y, w, h, 10, out bool lit);
                if (d < 0) return default;
                if (d < 3) return Black;
                if (d < 6) return lit ? SteelLight : SteelDark;
                if (d < 7) return Black;
                bool inStud = (x >= 10 && x < 14 || x >= w - 14 && x < w - 10) && y >= 15 && y < h - 15;
                if (inStud) return stud;
                if (h - 1 - y < 14) return top;
                return y < 13 ? bottom : body;
            });

        // ------------------------------------------------------------------------------------------ gauges

        /// <summary>Groove a bar fills.</summary>
        static Sprite Track() => Draw("ui_track", 16, 16, 6, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, 3, out bool lit);
            if (d < 0) return default;
            if (d < 2) return Black;
            if (d < 4) return lit ? SteelDark : Steel;
            return Hex("0A0C1C");
        });

        /// <summary>White bar with a bright top and shaded bottom, tinted by the image.</summary>
        static Sprite Fill() => Draw("ui_fill", 12, 12, 4, (x, y, w, h) =>
            h - 1 - y < 3 ? Grey(255) : y < 3 ? Grey(150) : Grey(215));

        /// <summary>A slanted armour segment in greys, tinted by the pip row.</summary>
        static Sprite Pip(string name, int width, int height, int slant) => Draw(name, width, height, 0, (x, y, w, h) =>
        {
            float lean = slant * (y / (float)(h - 1));
            float left = x - lean, right = lean + (w - slant) - 1 - x;
            float edge = Mathf.Min(Mathf.Min(left, right), Mathf.Min(y, h - 1 - y));
            if (edge < 0f) return default;
            if (edge < 2f) return Black;
            int fromTop = h - 1 - y;
            return fromTop < h / 3 + 1 ? Grey(255) : y < h / 3 ? Grey(150) : Grey(210);
        });

        // ------------------------------------------------------------------------------------------ Star Lance

        const int LanceSize = 132, LanceCut = 38;

        static Sprite LanceFrame() => Draw("ui_lance_frame", LanceSize, LanceSize, 0, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, LanceCut, out bool lit);
            if (d < 0) return default;
            if (d < 3) return Black;
            if (d < 11) return lit ? (d < 6 ? GoldLight : Gold) : (d < 6 ? Gold : GoldDark);
            if (d < 14) return Black;
            if (d < 17) return Hex("9C1A20");
            return Navy;
        });

        static Sprite LanceCharge() => Draw("ui_lance_charge", LanceSize, LanceSize, 0,
            (x, y, w, h) => Depth(x, y, w, h, LanceCut, out _) >= 17 ? Grey(255) : default);

        static Sprite LanceGlow() => Draw("ui_lance_glow", 164, 164, 0, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, 48, out _);
            if (d < 0) return default;
            return new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(d / 18f)));
        });

        static Sprite PauseIcon() => Draw("ui_icon_pause", 28, 28, 0, (x, y, w, h) =>
        {
            bool bar = x >= 3 && x < 12 || x >= 16 && x < 25;
            if (!bar) return default;
            int lx = x < 14 ? x - 3 : x - 16;
            if (lx == 0 || lx == 8 || y < 2 || y >= h - 2) return Black;
            return lx < 4 ? GoldLight : Gold;
        });

        // ------------------------------------------------------------------------------------------ gold

        /// <summary>A gold coin with a raised star, lit from the top left like the other icons, with a dark outline.</summary>
        static Sprite Coin() => Draw("ui_icon_gold", 64, 64, 0, (x, y, w, h) =>
        {
            float cx = x - 31.5f, cy = y - 31.5f; // y points up
            float r = Mathf.Sqrt(cx * cx + cy * cy);
            if (r > 27.5f) return default;
            if (r > 25.2f) return Black;
            float light = (cy - cx) / Mathf.Max(r, 0.001f) * 0.7071f; // +1 facing the top left
            if (r > 20.5f)
            {
                // The rim, with a glint at the top left.
                bool glint = r < 24f && light > 0.93f;
                if (glint) return Grey(255);
                return light > 0.35f ? GoldLight : light > -0.45f ? Gold : GoldDark;
            }
            if (r > 18.8f) return light > 0f ? GoldDark : GoldLight; // groove: the inner bevel faces the other way
            if (InStar(cx, cy))
            {
                if (!InStar(cx - 1.2f, cy + 1.2f)) return GoldLight;
                if (!InStar(cx + 1.2f, cy - 1.2f)) return GoldDark;
                return Hex("FFD54A");
            }
            return light < -0.4f && r > 11f ? Hex("D29A1E") : Gold;
        });

        /// <summary>Inside a five-pointed star pointing up, 14 px to its points and 6 px to its notches.</summary>
        static bool InStar(float x, float y)
        {
            const float outer = 14f, inner = 6f;
            bool inside = false;
            for (int i = 0, j = 9; i < 10; j = i++)
            {
                Vector2 a = StarCorner(i, outer, inner), b = StarCorner(j, outer, inner);
                if (a.y > y != b.y > y && x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x) inside = !inside;
            }
            return inside;
        }

        static Vector2 StarCorner(int i, float outer, float inner)
        {
            float angle = Mathf.PI / 2f + i * Mathf.PI / 5f;
            float radius = i % 2 == 0 ? outer : inner;
            return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius - 0.5f);
        }

        // ------------------------------------------------------------------------------------------ helpers

        /// <summary>
        /// Distance in pixels inside an octagon (a rectangle with cut corners), -1 outside. <paramref name="lit"/> is
        /// true when the nearest edge faces the light (top or left).
        /// </summary>
        static int Depth(int x, int y, int w, int h, int cut, out bool lit)
        {
            int left = x, right = w - 1 - x, bottom = y, top = h - 1 - y;
            // The corner edges are diagonal, so their distance is measured across the cut.
            int topLeft = Diagonal(left + top - cut), topRight = Diagonal(right + top - cut);
            int bottomLeft = Diagonal(left + bottom - cut), bottomRight = Diagonal(right + bottom - cut);
            int light = Mathf.Min(Mathf.Min(left, top), Mathf.Min(topLeft, topRight));
            int shade = Mathf.Min(Mathf.Min(right, bottom), Mathf.Min(bottomLeft, bottomRight));
            lit = light <= shade;
            return Mathf.Max(-1, Mathf.Min(light, shade));
        }

        static int Diagonal(int alongAxes) => alongAxes < 0 ? -1 : Mathf.FloorToInt(alongAxes * 0.7071f);

        static bool Rivet(int dx, int dy, out Color32 colour)
        {
            int r = dx * dx + dy * dy;
            colour = r > 9 ? Black : dx + dy < 0 && dx <= 0 ? SteelDark : r <= 2 ? SteelLight : Steel;
            return r <= 18;
        }

        static Sprite Draw(string name, int width, int height, int border, Func<int, int, int, int, Color32> paint)
        {
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = paint(x, y, width, height);

            Directory.CreateDirectory(Folder);
            string path = $"{Folder}/{name}.png";
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            return Import(path, border);
        }

        static Sprite Imported(string name) => Import($"{Folder}/{name}.png", 0);

        static Sprite Import(string path, int border)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new FileNotFoundException("Missing interface art: " + path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.spriteBorder = new Vector4(border, border, border, border);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Font LoadFont(string name)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>($"{Fonts}/{name}.ttf");
            if (font == null) throw new FileNotFoundException("Missing font: " + name);
            return font;
        }

        static Color32 Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }

        static Color32 Grey(byte v) => new(v, v, v, 255);

        static Color32 WithAlpha(Color32 c, byte a) => new(c.r, c.g, c.b, a);
    }
}
