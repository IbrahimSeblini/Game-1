using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>The ending film's code-drawn art: the shock ring, the warp streaks and the throne world's glowing cracks.</summary>
    public static partial class ProceduralArt
    {
        /// <summary>A thin ring of white-hot light with an orange edge and a soft glow inside: the world's shock wave.</summary>
        /// <remarks>Drawn smooth: it grows to three screens wide, where pixel steps showed as blocky rings.</remarks>
        public static Sprite ShockRing() => Smoothed(Paint("shock_ring", 256, 256, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 127f) return Color.clear;
            // A bright band with soft sides (no hard step to show when scaled up), over a glow rising towards it.
            float d = (r - 119f) / 4f;
            float band = Mathf.Exp(-d * d);
            float inner = Mathf.Clamp01((r - 70f) / 49f);
            float glow = inner * inner * 0.55f * (1f - Mathf.SmoothStep(0f, 1f, (r - 119f) / 8f));
            Color c = Color.Lerp(Hex("#FFB25A"), Color.Lerp(Color.white, Hex("#FF9A3A"), Mathf.Clamp01((r - 117f) / 10f)),
                band / Mathf.Max(band + glow, 1e-4f));
            c.a = Mathf.Max(band, glow);
            return c;
        }, "VFX"));

        /// <summary>
        /// A soft round glow, white at the heart going to <paramref name="edge"/>, fading smoothly to nothing, drawn
        /// smooth (not as pixels): fire behind breaking pieces and the light of Najmara's rebirth.
        /// </summary>
        public static Sprite SoftGlow(string name, Color edge)
        {
            const int size = 128;
            return Smoothed(Paint(name, size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y) / (size / 2f);
                if (r >= 1f) return Color.clear;
                Color c = Color.Lerp(Color.white, edge, Mathf.SmoothStep(0f, 1f, r / 0.45f));
                float fall = 1f - r;
                c.a = fall * fall * (3f - 2f * fall);
                return c;
            }, "VFX", true));
        }

        /// <summary>Re-imports a picture with smooth (bilinear) filtering, for light that is scaled up large.</summary>
        static Sprite Smoothed(Sprite sprite)
        {
            string path = AssetDatabase.GetAssetPath(sprite);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Light streaks for the warp: thin vertical lines, bright at the head and fading behind.</summary>
        public static Sprite WarpStreaks()
        {
            const int width = 240, height = 427;
            var pixels = new Color32[width * height];
            var random = new System.Random(40);
            Color[] tints = { Color.white, Hex("#BFF4FF"), Hex("#5FE6FF"), Hex("#FFE6B0") };
            for (int n = 0; n < 150; n++)
            {
                int x = random.Next(width), head = random.Next(height), length = 12 + random.Next(70);
                Color tint = tints[random.Next(tints.Length)];
                for (int i = 0; i < length; i++)
                {
                    // Wraps round, so the picture tiles top to bottom.
                    int y = (head + i) % height;
                    float a = 1f - i / (float)length;
                    Color c = tint;
                    c.a = a * a * 0.9f;
                    Color32 old = pixels[y * width + x];
                    if (old.a < c.a * 255f) pixels[y * width + x] = c;
                }
            }
            // 16 pixels a unit: the picture fills the 15 x 26.7 screen.
            return Save("VFX", "warp_streaks", width, height, pixels, true, null, 16f);
        }

        /// <summary>
        /// The glowing cracks of the breaking throne world (PixelLab art) on their own: only its white-hot, orange and
        /// gold pixels, drawn over it as added light so they shine and pulse.
        /// </summary>
        public static Sprite CracksGlow(string crackedPath)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(crackedPath));
            Color32[] from = source.GetPixels32();
            int width = source.width, height = source.height;
            UnityEngine.Object.DestroyImmediate(source);
            var pixels = new Color32[from.Length];
            for (int i = 0; i < from.Length; i++)
            {
                Color32 p = from[i];
                bool hot = p.a > 200 && p.r > 210 && p.g > 90 && p.b < 190 && p.r - p.b > 70;
                pixels[i] = hot ? p : new Color32(0, 0, 0, 0);
            }
            return Save("VFX", "throne_cracks_glow", width, height, pixels);
        }
    }
}
