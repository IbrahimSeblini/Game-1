using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The Fleet's pictures (owner's picks, 2026-12-11): each plane's engine loop and half / full left banks (the right
    /// banks are those mirrored here), their outlines, the drones, crystals and special icons, and the code-drawn
    /// shots of the five new guns.
    /// </summary>
    internal static class FleetArt
    {
        internal const string Folder = "Assets/_Project/Art/Sprites/Planes";
        static readonly Vector2 Pivot = new(0.5f, 0.5f);

        internal sealed class Frames
        {
            public Sprite[] level, halfLeft, fullLeft, halfRight, fullRight, outlines;
            public Sprite[] All => level.Concat(halfLeft).Concat(fullLeft).Concat(halfRight).Concat(fullRight).ToArray();
        }

        /// <summary>Plane <paramref name="id"/>'s loops (folder Planes/id, files id_level_00.png...), with outlines.</summary>
        internal static Frames Load(string id)
        {
            var frames = new Frames
            {
                level = Loop(id, "level"),
                halfLeft = Loop(id, "half_left"),
                fullLeft = Loop(id, "full_left"),
                halfRight = Mirrored(id, "half_left", "half_right"),
                fullRight = Mirrored(id, "full_left", "full_right"),
            };
            frames.outlines = frames.All.Select(s => ProceduralArt.Outline(s, folder: "Sprites/Planes/" + id)).ToArray();
            return frames;
        }

        /// <summary>A picture from Planes/parts (drones, crystals, special icons), centred.</summary>
        internal static Sprite Part(string name) => ProceduralArt.Load($"{Folder}/parts/{name}.png");

        static Sprite[] Loop(string id, string pose)
        {
            string[] paths = Directory.GetFiles($"{Folder}/{id}", $"{id}_{pose}_??.png").Select(p => p.Replace('\\', '/'))
                .OrderBy(p => p).ToArray();
            if (paths.Length == 0) throw new FileNotFoundException($"Missing plane frames: {id}_{pose}");
            return paths.Select(p => ProceduralArt.Load(p, pivot: Pivot)).ToArray();
        }

        static Sprite[] Mirrored(string id, string from, string to)
        {
            Sprite[] source = Loop(id, from);
            var result = new Sprite[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                var texture = new Texture2D(2, 2);
                texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(source[i])));
                int w = texture.width, h = texture.height;
                Color32[] pixels = texture.GetPixels32(), flipped = new Color32[pixels.Length];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        flipped[y * w + (w - 1 - x)] = pixels[y * w + x];
                texture.Reinitialize(w, h, TextureFormat.RGBA32, false);
                texture.SetPixels32(flipped);
                string path = $"{Folder}/{id}/{id}_{to}_{i:00}.png";
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                result[i] = ProceduralArt.Load(path, pivot: Pivot);
            }
            return result;
        }

        static Color Hex(string hex) => LevelBuilder.Hex(hex);

        // ---------------------------------------------------------------- shots (pointing up, as they fly)

        /// <summary>Red Comet: a thin red-hot needle with a white core and a fading orange tail.</summary>
        internal static Sprite Needle() => ProceduralArt.Paint("shot_comet_needle", 6, 30, (x, y) =>
        {
            // Sharp at the top, widest a third of the way down, a tail below.
            float t = Mathf.InverseLerp(15f, -15f, y);
            float half = t < 0.3f ? Mathf.Lerp(0.4f, 3f, t / 0.3f) : Mathf.Lerp(3f, 0.6f, (t - 0.3f) / 0.7f);
            float a = Mathf.Abs(x);
            if (a > half) return Color.clear;
            Color c = a > half - 1f ? Hex("#7A0A10") : a < half * 0.45f ? Color.white : Hex("#FF5A2A");
            if (t > 0.65f) c = Color.Lerp(c, Hex("#FFB040"), 0.5f);
            c.a = t > 0.75f ? Mathf.Lerp(1f, 0.35f, (t - 0.75f) / 0.25f) : 1f;
            return c;
        });

        /// <summary>Thunder Hog: a round gold pellet, dark rim, white glint at the top left.</summary>
        internal static Sprite Pellet() => ProceduralArt.Paint("shot_hog_pellet", 14, 14, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 6.5f) return Color.clear;
            if (r > 5.2f) return Hex("#5A2A00");
            if ((x + 2f) * (x + 2f) + (y - 2f) * (y - 2f) < 3f) return Color.white;
            return r > 3.2f ? Hex("#FFB21E") : Hex("#FFE98A");
        });

        /// <summary>Iron Anvil: a heavy cyan-white slug with a dark casing and a glowing trail.</summary>
        internal static Sprite Slug() => ProceduralArt.Paint("shot_anvil_slug", 22, 44, (x, y) =>
        {
            float a = Mathf.Abs(x);
            // Rounded nose at the top, straight body, a glow trail fading out below.
            float body = y > 10f ? Mathf.Sqrt(Mathf.Max(0f, 121f - (y - 10f) * (y - 10f) * 1.1f)) : 9f;
            if (y < -8f)
            {
                float fade = Mathf.InverseLerp(-22f, -8f, y);
                float half = 7f * fade;
                if (a > half) return Color.clear;
                Color trail = a < half * 0.4f ? Color.white : Hex("#5FE6FF");
                trail.a = 0.25f + 0.65f * fade;
                return trail;
            }
            if (a > body || y > 21f) return Color.clear;
            if (a > body - 1.5f || y > 19.5f) return Hex("#0C2A4A");
            if (a < 2.5f) return Color.white;
            return a < 5.5f ? Hex("#BFF6FF") : Hex("#38B6E8");
        });

        /// <summary>Hive: a short orange-white bolt.</summary>
        internal static Sprite Bolt() => ProceduralArt.Paint("shot_hive_bolt", 8, 18, (x, y) =>
        {
            float half = Mathf.Lerp(3.5f, 1f, Mathf.InverseLerp(4f, -9f, y));
            if (y > 6f) half *= Mathf.InverseLerp(9f, 6f, y);
            float a = Mathf.Abs(x);
            if (a > half) return Color.clear;
            if (a > half - 1f) return Hex("#7A2E00");
            return a < half * 0.5f ? Hex("#FFF4DA") : Hex("#FF8A1E");
        });

        /// <summary>Ruby Prism: a pink crystal shard, a white facet on its left side.</summary>
        internal static Sprite Shard() => ProceduralArt.Paint("shot_prism_shard", 12, 22, (x, y) =>
        {
            float d = Mathf.Abs(x) / 5.5f + Mathf.Abs(y) / 10.5f;
            if (d > 1f) return Color.clear;
            if (d > 0.82f) return Hex("#4A0626");
            if (x < 0f && x > -3f && y > -4f) return Color.white;
            return x < 0f ? Hex("#FF7AC8") : Hex("#D41E6E");
        });

        /// <summary>Thunder Hog's slam: a gold-white shock ring <paramref name="radius"/> world units across its middle.</summary>
        internal static Sprite SlamRing(float radius)
        {
            int size = Mathf.CeilToInt(radius * ProceduralArt.PixelsPerUnit) * 2;
            float outer = size / 2f;
            return ProceduralArt.Paint("vfx_hog_slam", size, size, (x, y) =>
            {
                float edge = outer - Mathf.Sqrt(x * x + y * y);
                if (edge < 0f) return Color.clear;
                if (edge < 3f) return Color.white;
                if (edge < 8f) return Hex("#FFE066");
                if (edge < 16f) return new Color(1f, 0.6f, 0.15f, 0.55f);
                if (edge < 30f) return new Color(1f, 0.5f, 0.1f, 0.18f);
                return Color.clear;
            }, "VFX");
        }
    }
}
