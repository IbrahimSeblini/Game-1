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

        /// <summary>
        /// Every theme. The owner picked "Current" (2026-12-11); the four other looks shown then were removed.
        /// </summary>
        public static readonly (string name, Action<UiTheme> defaults)[] All = { ("Current", Current) };

        /// <summary>
        /// Every font set. The owner picked VT323 (2026-12-11); its scale makes its capitals as tall as the earlier
        /// font's (Rajdhani at 1.25). The six other fonts shown then were removed.
        /// </summary>
        public static readonly (string name, Action<UiFontSet> defaults)[] Fonts =
        {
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
