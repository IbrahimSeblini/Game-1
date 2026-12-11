using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using Layer = Game.LevelDefinition.Layer;

namespace Game.EditorTools
{
    /// <summary>
    /// Painted skies for Sectors 1-3 (owner, 2026-12-11: polish the first sectors' backgrounds). One painting per
    /// sector, made into a strip whose ends join, scrolls slowly behind everything in place of the far stars and the
    /// old nebula clouds; the sector's planets, wrecks and rocks still pass in front of it.
    /// </summary>
    internal static class PaintedSkies
    {
        internal const string Sector1 = "sky_sector1", Sector2 = "sky_sector2", Sector3 = "sky_sector3";

        /// <summary>Behind the far stars.</summary>
        internal const int SkyOrder = FarStarsOrder - 5;
        /// <summary>Picture rows the strip's ends are blended over so they join without a seam.</summary>
        const int BlendRows = 128;
        /// <summary>World units a second: far slower than the stars, so the painting reads as far away.</summary>
        const float Speed = 0.08f;

        // Dimmed so the shots stay the brightest things on screen.
        static readonly Dictionary<string, Color> Tints = new()
        {
            { Sector1, new Color(0.62f, 0.64f, 0.74f) },
            { Sector2, new Color(0.5f, 0.48f, 0.47f) },
            { Sector3, new Color(0.52f, 0.46f, 0.5f) }
        };

        /// <summary>
        /// Puts the sector's painted sky behind <paramref name="level"/>: it replaces the far stars and the nebula
        /// clouds. <paramref name="dropPlanets"/> also removes the planet pictures (when the painting has its own).
        /// </summary>
        internal static void Use(LevelDefinition level, DisplayConfig display, string sky, bool dropPlanets = false)
        {
            var layer = new Layer
            {
                sprite = Strip(sky, display), repeat = true, start = Vector2.zero, speed = Speed, scale = 1f,
                tint = Tints[sky], sortingOrder = SkyOrder, visibleFrom = 0f, visibleUntil = SectorOne.Forever,
                fadeTime = 1f
            };
            level.layers = new[] { layer }
                .Concat(level.layers.Where(l => l.sortingOrder != FarStarsOrder &&
                                                !(dropPlanets && l.sortingOrder == PlanetOrder)))
                .ToArray();
            level.clouds = level.clouds.Where(c => c.sortingOrder != NebulaOrder).ToArray();
        }

        /// <summary>
        /// The painting <paramref name="name"/> as a strip that loops: its last <see cref="BlendRows"/> rows fade into
        /// its first, so the bottom meets the top. Imported so it is exactly the screen's width.
        /// </summary>
        static Sprite Strip(string name, DisplayConfig display)
        {
            string folder = $"{Root}/Art/Backgrounds";
            var source = new Texture2D(2, 2);
            source.LoadImage(File.ReadAllBytes($"{folder}/{name}.png"));
            int w = source.width, h = source.height - BlendRows;
            Color32[] from = source.GetPixels32();
            var strip = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color32 own = from[y * w + x];
                    // The first rows take over from the rows past the end, which continue the last row of the strip.
                    strip[y * w + x] = y < BlendRows
                        ? Color32.Lerp(from[(h + y) * w + x], own, (float)y / BlendRows)
                        : own;
                }
            Object.DestroyImmediate(source);
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.SetPixels32(strip);
            string path = $"{folder}/{name}_loop.png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            return ProceduralArt.Load(path, true, null, w / display.WorldWidth);
        }
    }
}
