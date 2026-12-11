using System;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The interface looks (Data/UiThemes), font sets (Data/UiFontSets) and the pair in use (Data/UiSettings). Each
    /// asset's values are written once, when it is first made; after that the asset is the place to change them.
    /// </summary>
    internal static class UiThemes
    {
        const string ThemeFolder = LevelBuilder.Root + "/Data/UiThemes";
        const string FontFolder = LevelBuilder.Root + "/Data/UiFontSets";
        const string SettingsPath = LevelBuilder.Root + "/Data/UiSettings.asset";

        /// <summary>Every theme, in the order they are offered: the look until 2026-12-11 first.</summary>
        public static readonly (string name, Action<UiTheme> defaults)[] All =
        {
            ("Current", Current), ("NavyGold", NavyGold), ("CrimsonFalcon", CrimsonFalcon),
            ("StarlightGlass", StarlightGlass), ("ArcadePixel", ArcadePixel)
        };

        /// <summary>
        /// Every font set: the font until 2026-12-11 first. Scales were measured (2026-12-11) so each font's capitals
        /// stand as tall as Rajdhani's at 1.25, but a long label is at most 5% wider than in Rajdhani.
        /// </summary>
        public static readonly (string name, Action<UiFontSet> defaults)[] Fonts =
        {
            ("Rajdhani", f => Pair(f, "Rajdhani-Bold", "Rajdhani-SemiBold", 1.25f, 1.25f)),
            ("ChakraPetch", f => Pair(f, "ChakraPetch-Bold", "ChakraPetch-SemiBold", 1.12f, 1.14f)),
            ("TitilliumWeb", f => Pair(f, "TitilliumWeb-Bold", "TitilliumWeb-SemiBold", 1.17f, 1.17f)),
            ("Kanit", f => Pair(f, "Kanit-Bold", "Kanit-Medium", 1.17f, 1.2f)),
            ("BarlowSemiCondensed", f => Pair(f, "BarlowSemiCondensed-Bold", "BarlowSemiCondensed-SemiBold", 1.15f, 1.15f)),
            ("RussoOneTitillium", f => Pair(f, "RussoOne-Regular", "TitilliumWeb-SemiBold", 1.04f, 1.17f)),
            ("VT323", f => Pair(f, "VT323-Regular", "VT323-Regular", 1.41f, 1.41f))
        };

        public static UiTheme Active() => Settings().theme;

        public static UiFontSet ActiveFonts() => Settings().fonts;

        static UiSettings Settings()
        {
            foreach ((string name, Action<UiTheme> defaults) in All) Load(ThemeFolder, name, defaults);
            foreach ((string name, Action<UiFontSet> defaults) in Fonts) Load(FontFolder, name, defaults);
            var settings = AssetDatabase.LoadAssetAtPath<UiSettings>(SettingsPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<UiSettings>();
                AssetDatabase.CreateAsset(settings, SettingsPath);
            }
            // Unity's missing-reference objects are not null to ??: compare with == first.
            if (settings.theme == null) settings.theme = Load(ThemeFolder, All[0].name, All[0].defaults);
            if (settings.fonts == null) settings.fonts = Load(FontFolder, Fonts[0].name, Fonts[0].defaults);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            return settings;
        }

        static T Load<T>(string folder, string name, Action<T> defaults) where T : ScriptableObject
        {
            string path = $"{folder}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            System.IO.Directory.CreateDirectory(folder);
            asset = ScriptableObject.CreateInstance<T>();
            defaults(asset);
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            return asset;
        }

        static void Pair(UiFontSet f, string heading, string body, float headingScale, float bodyScale)
        {
            f.heading = heading; f.body = body; f.headingScale = headingScale; f.bodyScale = bodyScale;
        }

        // ------------------------------------------------------------------------------------------ the looks

        /// <summary>The look until 2026-12-11: navy and gold panels, red banners, blue steel buttons that turn red.</summary>
        static void Current(UiTheme t)
        {
            Text(t, "FAC938", "F2F2F0", "9EADDB", "FF804D");
            t.outline = H("05060F");
            t.panelFrame = Frame(3, 5, 2, 2);
            Rim(t, "FFE89A", "F0C030", "8A6212");
            t.lineLit = H("2A3261"); t.line = H("1B2658");
            t.body = H("0E1433", 245);
            t.rivets = true; t.rivetLight = H("A9B6E0"); t.rivet = H("5566A0"); t.rivetDark = H("2A3261");
            Plates(t, "5566A0", "2A3261", "0E1433");
            Banner(t, "C4262A", "9C1A20", "6A0E14");
            t.buttonFrame = Frame(3, 3, 1, 0);
            t.studs = true;
            const string steelLit = "A9B6E0", steel = "2A3261";
            t.normal = Look(steelLit, steel, "2846B4", "4C6CE0", "1A2E78", "F0C030");
            t.hover = Look(steelLit, steel, "C4262A", "F2544A", "7C1218", "FFE89A");
            t.pressed = Look(steelLit, steel, "8C161C", "8C161C", "5A0C10", "8A6212");
            t.disabled = Look(steelLit, steel, "2B2F45", "383D57", "1C1F30", "5566A0");
            t.current = Look(steelLit, steel, "B8860E", "E8B428", "77530A", "FFE89A");
            Gauges(t, "2A3261", "5566A0", "0A0C1C", "F0472F", "2B335C", "EB3D2E");
            Sockets(t, "9C1A20", "0E1433", "D1331F", "FFD959", "1A73BF", "66F2FF");
            Screens(t, "03040D", "05060F");
        }

        /// <summary>
        /// A. Navy and gold, one family: gold-rimmed navy panels and banners, blue buttons that light up when chosen,
        /// gold for the current one. Red only for danger.
        /// </summary>
        static void NavyGold(UiTheme t)
        {
            Text(t, "FFD45C", "F4F4F2", "A3B2DE", "FF7A52");
            t.outline = H("04050D");
            t.panelCut = 14; t.plateCut = 8; t.buttonCut = 10; t.bannerCut = 16;
            t.panelFrame = Frame(2, 4, 1, 2);
            Rim(t, "FFF0B8", "E9B937", "7E5710");
            t.lineLit = H("3A4C9A"); t.line = H("1C2759");
            t.body = H("0C1230", 242);
            t.rivets = true; t.rivetLight = H("FFF0B8"); t.rivet = H("C99A2A"); t.rivetDark = H("5E420C");
            Plates(t, "C99A2A", "5E420C", "0C1230");
            Banner(t, "2D4396", "1E2D6E", "121B47");
            t.buttonFrame = Frame(2, 3, 1, 0);
            t.studs = false;
            t.normal = Look("E9B937", "7E5710", "22398E", "3655BC", "142560", "E9B937");
            t.hover = Look("FFF6D0", "E9B937", "3A63D8", "6A90FA", "223F96", "FFF0B8");
            t.pressed = Look("E9B937", "7E5710", "142560", "142560", "0B1640", "7E5710");
            t.disabled = Look("5B6283", "2A2F48", "262B40", "323852", "191C2C", "5B6283");
            t.current = Look("FFF6D0", "7E5710", "C4901A", "F0C040", "7A5508", "FFF0B8");
            Gauges(t, "1C2759", "3A4C9A", "080B1C", "F2503A", "232B55", "EB3D2E");
            Sockets(t, "3A4C9A", "0C1230", "D1331F", "FFD959", "1A73BF", "66F2FF");
            Screens(t, "03040D", "04050D");
        }

        /// <summary>
        /// B. The hero's own colours: charcoal panels with an ivory rim and a crimson pinstripe, charcoal buttons that turn
        /// crimson when chosen, crimson banners, warm gold titles.
        /// </summary>
        static void CrimsonFalcon(UiTheme t)
        {
            Text(t, "F7C65A", "F6F2EC", "BDB3B8", "FF6A4D");
            t.outline = H("0A0507");
            t.panelCut = 12; t.plateCut = 7; t.buttonCut = 9; t.bannerCut = 14;
            t.panelFrame = Frame(2, 4, 1, 2);
            Rim(t, "FFFFFF", "DCE0E8", "8D95A8");
            t.lineLit = H("D02C33"); t.line = H("7C1218");
            t.body = H("16141B", 242);
            t.rivets = false;
            Plates(t, "C9CED8", "5D6476", "16141B");
            Banner(t, "E03A3F", "B5222B", "6E0F16");
            t.buttonFrame = Frame(2, 3, 1, 0);
            t.studs = false;
            t.normal = Look("C9CED8", "5D6476", "2C2832", "3E3946", "1C1920", "DCE0E8");
            t.hover = Look("FFFFFF", "C9CED8", "C42A33", "EE5058", "7C1218", "FFFFFF");
            t.pressed = Look("DCE0E8", "6B7285", "7C1218", "7C1218", "4E0B10", "8D95A8");
            t.disabled = Look("6B6670", "35313A", "2C2830", "39343E", "1E1B22", "6B6670");
            t.current = Look("FFF3CF", "7D5E17", "C99A2E", "EBC25A", "7D5E17", "FFF3CF");
            Gauges(t, "3A3540", "6B6670", "0D0A10", "F0373F", "3A2F36", "FF4A3A");
            Sockets(t, "C4262A", "16141B", "B5222B", "FFD27A", "1A73BF", "66F2FF");
            Screens(t, "0A0406", "070508");
        }

        /// <summary>
        /// C. Sleek and quiet: see-through deep-blue glass with a thin cyan edge and bright corner marks, dark glass buttons
        /// that light up cyan. No rivets, no studs.
        /// </summary>
        static void StarlightGlass(UiTheme t)
        {
            Text(t, "8EEBFF", "EEF8FF", "8FA8C6", "FF7A5C");
            t.outline = H("02040A");
            t.panelCut = 18; t.plateCut = 8; t.buttonCut = 10; t.bannerCut = 14;
            t.panelFrame = Frame(1, 2, 2, 1);
            Rim(t, "B4F6FF", "4FD2F0", "1F7FA8");
            t.lineLit = H("1A5577"); t.line = H("0F3550");
            t.body = H("061226", 215);
            t.rivets = false;
            t.cornerMarks = true; t.cornerMark = H("E8FDFF");
            Plates(t, "4FD2F0", "1F6F94", "061226", plateAlpha: 170, cardAlpha: 235);
            Banner(t, "123F63", "0B2B48", "071C31");
            t.buttonFrame = Frame(1, 2, 1, 0);
            t.studs = false;
            t.normal = Look("4FD2F0", "1F6F94", "0B2A47", "12406A", "071C31", "4FD2F0");
            t.hover = Look("E8FDFF", "4FD2F0", "15729C", "23A0CC", "0D4A6B", "E8FDFF");
            t.pressed = Look("4FD2F0", "1F6F94", "072033", "072033", "04131F", "1F6F94");
            t.disabled = Look("40546B", "222D3A", "18212C", "1F2A37", "11171F", "40546B");
            t.current = Look("E8FDFF", "1F7FA8", "1C93BE", "54D4F2", "125F80", "E8FDFF");
            Gauges(t, "0F3550", "1F6F94", "030814", "FF5A6A", "13263D", "FF4A5A");
            Sockets(t, "1F7FA8", "061226", "B83A2A", "FFD27A", "1A73BF", "66F2FF");
            Screens(t, "01030A", "02040A");
        }

        /// <summary>
        /// D. Bold arcade: thick black outlines, deep purple panels with an orange rim, violet buttons that turn orange,
        /// hot-pink banners. (A pixel font for headings was tried: too wide for the layouts and hard to read.)
        /// </summary>
        static void ArcadePixel(UiTheme t)
        {
            Text(t, "FFD34D", "FFFFFF", "C3B5F0", "FF4D6A");
            t.outline = H("000000");
            t.panelCut = 8; t.plateCut = 5; t.buttonCut = 6; t.bannerCut = 8; t.socketCut = 30;
            t.panelFrame = Frame(3, 5, 0, 2);
            Rim(t, "FFC36B", "F07F1E", "9A4410");
            t.lineLit = H("4A2C7A"); t.line = H("1C0D33");
            t.body = H("231140", 248);
            t.rivets = false;
            Plates(t, "F07F1E", "9A4410", "231140");
            Banner(t, "FF6A94", "E0306A", "8C1840");
            t.buttonFrame = Frame(3, 3, 0, 0);
            t.studs = false;
            t.normal = Look("9F8BFF", "3E2C9A", "5B3FD6", "7E64F2", "3A2694", "FFD34D");
            t.hover = Look("FFE88A", "C9741A", "F07F1E", "FFB347", "9A4410", "FFFFFF");
            t.pressed = Look("9F8BFF", "3E2C9A", "3A2694", "3A2694", "24165E", "9A4410");
            t.disabled = Look("6A6080", "34304A", "2E2940", "3A3450", "1D1A2A", "6A6080");
            t.current = Look("FFF4B8", "B8860E", "F2B92C", "FFE07A", "A8780C", "FFFFFF");
            Gauges(t, "1C0D33", "4A2C7A", "0A0414", "FF3D5A", "2E1A4D", "FF3D5A");
            Sockets(t, "E0306A", "231140", "E0306A", "FFD34D", "3B6FE0", "66F2FF");
            Screens(t, "0A0414", "0A0414");
        }

        // ------------------------------------------------------------------------------------------ helpers

        static void Text(UiTheme t, string accent, string ink, string dim, string alarm)
        {
            t.accent = H(accent); t.ink = H(ink); t.dim = H(dim); t.alarm = H(alarm);
        }

        static void Rim(UiTheme t, string light, string rim, string dark)
        {
            t.rimLight = H(light); t.rim = H(rim); t.rimDark = H(dark);
        }

        static void Plates(UiTheme t, string edgeLit, string edge, string body, byte plateAlpha = 215, byte cardAlpha = 255)
        {
            t.plateEdgeLit = H(edgeLit); t.plateEdge = H(edge);
            t.plateBody = H(body, plateAlpha); t.cardBody = H(body, cardAlpha);
        }

        static void Banner(UiTheme t, string top, string body, string bottom)
        {
            t.bannerTop = H(top); t.banner = H(body); t.bannerBottom = H(bottom);
        }

        static void Gauges(UiTheme t, string trackEdgeLit, string trackEdge, string trackBody, string health,
            string emptyPip, string bossFill)
        {
            t.trackEdgeLit = H(trackEdgeLit); t.trackEdge = H(trackEdge); t.trackBody = H(trackBody);
            t.health = H(health); t.emptyPip = H(emptyPip); t.bossFill = H(bossFill);
        }

        static void Sockets(UiTheme t, string line, string body, string lanceCharge, string lanceGlow,
            string laserCharge, string laserGlow)
        {
            t.socketLine = H(line); t.socketBody = H(body);
            t.lanceCharge = H(lanceCharge, 235); t.lanceGlow = H(lanceGlow, 0);
            t.laserCharge = H(laserCharge, 235); t.laserGlow = H(laserGlow, 0);
        }

        static void Screens(UiTheme t, string menuDim, string backdrop)
        {
            t.menuDim = H(menuDim, 184); t.backdrop = H(backdrop);
        }

        static UiTheme.Frame Frame(int outline, int bevel, int gap, int line) =>
            new() { outline = outline, bevel = bevel, gap = gap, line = line };

        static UiTheme.ButtonLook Look(string edgeLit, string edge, string body, string top, string bottom, string stud) =>
            new() { edgeLit = H(edgeLit), edge = H(edge), body = H(body), top = H(top), bottom = H(bottom), stud = H(stud) };

        static Color H(string hex, byte alpha = 255)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            c.a = alpha / 255f;
            return c;
        }
    }
}
