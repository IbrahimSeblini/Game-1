using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The ending film's code-drawn art: the shock ring, the warp streaks, Planet Vega's air and spreading cracks, and
    /// the fleeing ships' engine trails.
    /// </summary>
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
        /// smooth (not as pixels): fire behind breaking pieces and the light of Planet Fleed's rebirth.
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

        /// <summary>Radius in pixels of the planet that <see cref="PlanetAtmosphere"/> is drawn round.</summary>
        public const float AtmosphereRadius = 100f;

        /// <summary>
        /// The glow of a planet's air, drawn as added light over it: a thin bright limb just inside its edge and a haze
        /// fading out beyond it, brighter on the sunlit upper left, pale blue going to violet.
        /// </summary>
        public static Sprite PlanetAtmosphere() => Smoothed(Paint("planet_atmosphere", 256, 256, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 127f) return Color.clear;
            float sun = r > 0.01f ? (-x + y) / (r * 1.41421f) : 0f;
            float lit = 0.35f + 0.65f * Mathf.Clamp01(sun * 0.5f + 0.5f);
            float a;
            if (r < AtmosphereRadius)
            {
                float d = (AtmosphereRadius - r) / 6f;
                a = Mathf.Exp(-d * d) * 0.8f;
            }
            else a = Mathf.Exp(-(r - AtmosphereRadius) / 8f) * 0.85f * (1f - Mathf.SmoothStep(0f, 1f, (r - 117f) / 10f));
            Color c = Color.Lerp(Hex("#CFE0FF"), Hex("#6B4CFF"), Mathf.Clamp01((r - AtmosphereRadius + 4f) / 22f));
            c.a = a * lit;
            return c;
        }, "VFX", true));

        /// <summary>
        /// Glowing cracks spreading across a planet, as <paramref name="frames"/> pictures the size of its own, each with
        /// more of them than the one before: branching cracks run out from a few places where the crust gives first,
        /// a white-hot line with an orange glow round it, the newest parts the brightest. Only on the planet itself.
        /// </summary>
        /// <param name="planetPath">The planet's picture: the cracks keep to it, and the sprites match it.</param>
        public static Sprite[] PlanetCracks(string planetPath, string name, int frames, float radius)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(planetPath));
            Color32[] planet = source.GetPixels32();
            int w = source.width, h = source.height;
            UnityEngine.Object.DestroyImmediate(source);

            // When each pixel cracks (0 to 1; above 1: never), for the white-hot line and its glow.
            var line = new float[w * h];
            var halo = new float[w * h];
            // How far each glowing pixel is from its line, in pixels: the glow fades out from the line.
            var haloAway = new float[w * h];
            for (int i = 0; i < line.Length; i++) line[i] = halo[i] = 2f;
            var random = new System.Random(77);
            float Next() => (float)random.NextDouble();
            var centre = new Vector2(w / 2f, h / 2f);

            void Stamp(Vector2 p, float t)
            {
                const int reach = 5;
                for (int dy = -reach; dy <= reach; dy++)
                    for (int dx = -reach; dx <= reach; dx++)
                    {
                        int x = Mathf.RoundToInt(p.x) + dx, y = Mathf.RoundToInt(p.y) + dy;
                        if (x < 0 || y < 0 || x >= w || y >= h) continue;
                        int i = y * w + x;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d <= 1.5f) line[i] = Mathf.Min(line[i], t);
                        if (d > reach || t >= halo[i]) continue;
                        halo[i] = t;
                        haloAway[i] = d / reach;
                    }
            }

            // A crack runs on in a wandering line, now and then splitting; it stops at the planet's edge.
            void Run(Vector2 at, float heading, float length, float t, int depth)
            {
                // Jagged: a new bend every few pixels, round a steady overall line.
                float line0 = heading;
                for (float along = 0f; along < length; along += 1.5f)
                {
                    if (Next() < 0.12f) heading = line0 + (Next() - 0.5f) * 1.4f;
                    at += new Vector2(Mathf.Cos(heading), Mathf.Sin(heading)) * 1.5f;
                    if (Vector2.Distance(at, centre) > radius - 3f) return;
                    float when = t + along / 340f;
                    Stamp(at, when);
                    if (depth < 2 && Next() < 0.007f)
                        Run(at, line0 + (Next() < 0.5f ? -1f : 1f) * (0.6f + Next() * 0.5f), (length - along) * 0.5f,
                            when, depth + 1);
                }
            }

            // The crust gives first in a few places, one after another, and the cracks race out from each.
            for (int s = 0; s < 5; s++)
            {
                float angle = Next() * Mathf.PI * 2f, away = Mathf.Sqrt(Next()) * radius * 0.65f;
                Vector2 origin = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * away;
                float start = s * 0.1f;
                const int arms = 3;
                for (int a = 0; a < arms; a++)
                    Run(origin, angle + a * Mathf.PI * 2f / arms + (Next() - 0.5f) * 0.8f, 90f + Next() * 110f, start, 0);
            }

            // Times scaled so that the last frame shows every crack.
            float last = 0.01f;
            for (int i = 0; i < line.Length; i++)
                if (line[i] < 2f) last = Mathf.Max(last, line[i]);
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] < 2f) line[i] /= last;
                if (halo[i] < 2f) halo[i] /= last;
            }

            Color hot = Hex("#FFF7DA"), warm = Hex("#FFC15A"), glow = Hex("#FF6A1A");
            var sprites = new Sprite[frames];
            var pixels = new Color32[w * h];
            for (int f = 0; f < frames; f++)
            {
                float now = (f + 1f) / frames;
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color c = Color.clear;
                    if (planet[i].a > 128)
                    {
                        if (line[i] <= now) c = Color.Lerp(hot, warm, Mathf.Clamp01((now - line[i]) / 0.7f));
                        else if (halo[i] <= now)
                        {
                            c = glow;
                            float fade = 1f - haloAway[i];
                            c.a = 0.9f * fade;
                        }
                    }
                    pixels[i] = c;
                }
                sprites[f] = Save("VFX", $"{name}_{f:D2}", w, h, pixels);
            }
            return sprites;
        }

        /// <summary>
        /// An engine trail: a soft streak of blue-white light, brightest where it leaves the engine (the bottom, its
        /// pivot) and fading out behind. Drawn smooth.
        /// </summary>
        public static Sprite EngineTrail()
        {
            const int width = 32, height = 128;
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f - width / 2f) / (width / 2f), v = (y + 0.5f) / height;
                    float along = Mathf.Pow(1f - v, 1.6f);
                    float across = Mathf.Exp(-u * u * 5f) * (1f - Mathf.SmoothStep(0.75f, 1f, Mathf.Abs(u)));
                    Color c = Color.Lerp(Color.white, Hex("#5FC8FF"), Mathf.Clamp01(v * 1.6f + Mathf.Abs(u) * 0.8f));
                    c.a = along * across;
                    pixels[y * width + x] = c;
                }
            return Smoothed(Save("VFX", "engine_trail", width, height, pixels, true, new Vector2(0.5f, 0f)));
        }
    }
}
