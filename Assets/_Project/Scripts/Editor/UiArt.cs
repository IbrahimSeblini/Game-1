using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The interface art: framed panels, plates, banners, buttons, gauges and pips drawn as pixel art in the active
    /// <see cref="UiTheme"/>, one pixel per interface unit, plus the imported emblem, icons and fonts.
    /// </summary>
    public static class UiArt
    {
        const string Folder = "Assets/_Project/Art/UI";
        const int PixelsPerUnit = 100; // the interface's own scale: one pixel is one unit of a 720 x 1280 screen

        // The coin is gold in every theme (it is the money).
        static readonly Color32 CoinEdge = Hex("05060F");
        static readonly Color32 GoldLight = Hex("FFE89A"), Gold = Hex("F0C030"), GoldDark = Hex("8A6212");
        static UiTheme _t;

        /// <summary>Everything the interface builders need.</summary>
        public sealed class Kit
        {
            public Sprite Panel, Plate, Card, HeadingPlate, Track, Fill;
            public Sprite Button, ButtonHover, ButtonPressed, ButtonDisabled, ButtonCurrent;
            public Sprite PipHealth, PipPower, LanceFrame, LanceCharge, LanceGlow, PauseIcon;
            public Sprite Emblem, IconHealth, IconPower, IconLance, IconBoss, IconHero, IconMedal, IconWing, IconGold,
                IconLaser;
            public TMP_FontAsset Heading, Body;
        }

        /// <summary>Draws the kit in the active theme (Data/UiSettings), which the screen builders then use too.</summary>
        public static Kit Build()
        {
            _t = UiThemes.Active();
            UiFontSet fonts = UiThemes.ActiveFonts();
            UiFactory.Theme = _t;
            UiFactory.Fonts = fonts;
            var kit = new Kit
            {
                Panel = Panel(),
                Plate = Plate("ui_plate", _t.plateBody),
                Card = Plate("ui_card", _t.cardBody),
                HeadingPlate = HeadingPlate(),
                Track = Track(),
                Fill = Fill(),
                Button = ButtonPlate("ui_button", _t.normal),
                ButtonHover = ButtonPlate("ui_button_hover", _t.hover),
                ButtonPressed = ButtonPlate("ui_button_pressed", _t.pressed),
                ButtonDisabled = ButtonPlate("ui_button_disabled", _t.disabled),
                ButtonCurrent = ButtonPlate("ui_button_current", _t.current),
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
                IconLaser = Imported("ui_icon_laser"),
                IconGold = Coin(),
                Heading = UiFonts.Load(fonts.heading),
                Body = UiFonts.Load(fonts.body)
            };
            return kit;
        }

        // ------------------------------------------------------------------------------------------ plates

        /// <summary>
        /// Menu frame: cut corners, an outline, a lit rim, a thin inner line round the body; rivets or bright corner
        /// marks when the theme has them.
        /// </summary>
        static Sprite Panel()
        {
            UiTheme.Frame f = _t.panelFrame;
            int rimFrom = f.outline, gapFrom = rimFrom + f.bevel, lineFrom = gapFrom + f.gap, bodyFrom = lineFrom + f.line;
            // Corners stay whole when the frame is stretched: marks and rivets must sit inside the border.
            int border = Mathf.Clamp(_t.panelCut + 10, 16, 30);
            int rivetAt = bodyFrom + 6;
            return Draw("ui_panel", 64, 64, border, (x, y, w, h) =>
            {
                int d = Depth(x, y, w, h, _t.panelCut, out bool lit);
                if (d < 0) return default;
                if (d < rimFrom) return _t.outline;
                int rx = Mathf.Min(x, w - 1 - x), ry = Mathf.Min(y, h - 1 - y);
                if (d < gapFrom)
                {
                    if (_t.cornerMarks && rx + ry < border - 1) return _t.cornerMark;
                    bool outer = d - rimFrom < Mathf.Max(1, f.bevel / 2);
                    return lit ? (outer ? _t.rimLight : _t.rim) : (outer ? _t.rim : _t.rimDark);
                }
                if (d < lineFrom) return _t.outline;
                if (d < bodyFrom) return lit ? _t.lineLit : _t.line;
                if (_t.rivets && Rivet(rx - rivetAt, ry - rivetAt, out Color32 rivet)) return rivet;
                return _t.body;
            });
        }

        /// <summary>
        /// Small dark plate: see-through behind the gauges of the HUD, solid behind the hangar's cards (no stars between
        /// the words).
        /// </summary>
        static Sprite Plate(string name, Color body)
        {
            int outline = Mathf.Max(1, _t.buttonFrame.outline - 1), edge = outline + 2;
            return Draw(name, 32, 32, 12, (x, y, w, h) =>
            {
                int d = Depth(x, y, w, h, _t.plateCut, out bool lit);
                if (d < 0) return default;
                if (d < outline) return _t.outline;
                if (d < edge) return lit ? _t.plateEdgeLit : _t.plateEdge;
                return body;
            });
        }

        /// <summary>The banner behind a screen's heading: a two-tone rim round a body lit at the top.</summary>
        static Sprite HeadingPlate()
        {
            UiTheme.Frame f = _t.panelFrame;
            int rimFrom = f.outline, gapFrom = rimFrom + Mathf.Max(1, f.bevel - 1), bodyFrom = gapFrom + f.gap;
            return Draw("ui_heading", 64, 64, 24, (x, y, w, h) =>
            {
                int d = Depth(x, y, w, h, _t.bannerCut, out bool lit);
                if (d < 0) return default;
                if (d < rimFrom) return _t.outline;
                if (d < gapFrom) return lit ? _t.rimLight : _t.rimDark;
                if (d < bodyFrom) return _t.outline;
                int fromTop = h - 1 - y;
                if (fromTop < 18) return _t.bannerTop;
                return y < 16 ? _t.bannerBottom : _t.banner;
            });
        }

        /// <summary>A raised button: outline, lit edge, lit top band, shaded bottom band; a stud at each end if the theme has them.</summary>
        static Sprite ButtonPlate(string name, UiTheme.ButtonLook look)
        {
            UiTheme.Frame f = _t.buttonFrame;
            int edgeFrom = f.outline, gapFrom = edgeFrom + f.bevel, bodyFrom = gapFrom + f.gap;
            return Draw(name, 64, 48, 18, (x, y, w, h) =>
            {
                int d = Depth(x, y, w, h, _t.buttonCut, out bool lit);
                if (d < 0) return default;
                if (d < edgeFrom) return _t.outline;
                if (d < gapFrom) return lit ? look.edgeLit : look.edge;
                if (d < bodyFrom) return _t.outline;
                bool inStud = _t.studs && (x >= 10 && x < 14 || x >= w - 14 && x < w - 10) && y >= 15 && y < h - 15;
                if (inStud) return look.stud;
                if (h - 1 - y < 14) return look.top;
                return y < 13 ? look.bottom : look.body;
            });
        }

        // ------------------------------------------------------------------------------------------ gauges

        /// <summary>Groove a bar fills.</summary>
        static Sprite Track() => Draw("ui_track", 16, 16, 6, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, 3, out bool lit);
            if (d < 0) return default;
            if (d < 2) return _t.outline;
            if (d < 4) return lit ? _t.trackEdgeLit : _t.trackEdge;
            return _t.trackBody;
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
            if (edge < 2f) return _t.outline;
            int fromTop = h - 1 - y;
            return fromTop < h / 3 + 1 ? Grey(255) : y < h / 3 ? Grey(150) : Grey(210);
        });

        // ------------------------------------------------------------------------------------------ Star Lance

        // The socket: outline, an 8 px rim, a dark gap, a coloured line, then the body the charge fills.
        const int LanceSize = 132, SocketRimFrom = 3, SocketGapFrom = 11, SocketLineFrom = 14, SocketBodyFrom = 17;

        static Sprite LanceFrame() => Draw("ui_lance_frame", LanceSize, LanceSize, 0, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, _t.socketCut, out bool lit);
            if (d < 0) return default;
            if (d < SocketRimFrom) return _t.outline;
            if (d < SocketGapFrom)
            {
                bool outer = d < SocketRimFrom + 3;
                return lit ? (outer ? _t.rimLight : _t.rim) : (outer ? _t.rim : _t.rimDark);
            }
            if (d < SocketLineFrom) return _t.outline;
            if (d < SocketBodyFrom) return _t.socketLine;
            return _t.socketBody;
        });

        static Sprite LanceCharge() => Draw("ui_lance_charge", LanceSize, LanceSize, 0,
            (x, y, w, h) => Depth(x, y, w, h, _t.socketCut, out _) >= SocketBodyFrom ? Grey(255) : default);

        static Sprite LanceGlow() => Draw("ui_lance_glow", 164, 164, 0, (x, y, w, h) =>
        {
            int d = Depth(x, y, w, h, _t.socketCut + 10, out _);
            if (d < 0) return default;
            return new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(d / 18f)));
        });

        static Sprite PauseIcon() => Draw("ui_icon_pause", 28, 28, 0, (x, y, w, h) =>
        {
            bool bar = x >= 3 && x < 12 || x >= 16 && x < 25;
            if (!bar) return default;
            int lx = x < 14 ? x - 3 : x - 16;
            if (lx == 0 || lx == 8 || y < 2 || y >= h - 2) return _t.outline;
            return lx < 4 ? _t.rimLight : _t.rim;
        });

        // ------------------------------------------------------------------------------------------ gold

        /// <summary>A gold coin with a raised star, lit from the top left like the other icons, with a dark outline.</summary>
        static Sprite Coin() => Draw("ui_icon_gold", 64, 64, 0, (x, y, w, h) =>
        {
            float cx = x - 31.5f, cy = y - 31.5f; // y points up
            float r = Mathf.Sqrt(cx * cx + cy * cy);
            if (r > 27.5f) return default;
            if (r > 25.2f) return CoinEdge;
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
            colour = r > 9 ? _t.outline : dx + dy < 0 && dx <= 0 ? _t.rivetDark : r <= 2 ? _t.rivetLight : _t.rivet;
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

        static Color32 Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }

        static Color32 Grey(byte v) => new(v, v, v, 255);

    }
}
