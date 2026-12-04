using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Draws the code-made art (bullets, explosions, backdrops) and sets sprite import settings.</summary>
    public static class ProceduralArt
    {
        public const int PixelsPerUnit = 48;
        const string Folder = "Assets/_Project/Art";
        const int BackdropWidth = 960, BackdropHeight = 1080;

        public static Sprite Load(string path, bool fullRect = false)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new FileNotFoundException("Missing art: " + path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = fullRect ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Sprite Save(string subFolder, string name, int width, int height, Color32[] pixels, bool fullRect = false)
        {
            Directory.CreateDirectory($"{Folder}/{subFolder}");
            string path = $"{Folder}/{subFolder}/{name}.png";
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            return Load(path, fullRect);
        }

        static Sprite Paint(string name, int width, int height, Func<float, float, Color> paint)
        {
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = paint(x + 0.5f - width / 2f, y + 0.5f - height / 2f);
            return Save("Sprites", name, width, height, pixels);
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        /// <summary>Two parallel cyan bolts, one per front gun.</summary>
        public static Sprite PlayerBullet() => Paint("bullet_player", 20, 28, (x, y) =>
        {
            float dx = Mathf.Abs(Mathf.Abs(x) - 6f);
            float tip = 1f - Mathf.Clamp01((y - 6f) / 8f);
            float tail = Mathf.Clamp01((y + 14f) / 14f);
            if (dx > 3.2f * tip + 0.4f) return Color.clear;
            if (dx < 1.2f && y > -6f) return Color.white;
            Color glow = dx < 2.2f ? Hex("#5FE6FF") : Hex("#1E7FD0");
            glow.a = tail;
            return glow;
        });

        /// <summary>Magenta orb with a white core, so it reads against any backdrop.</summary>
        public static Sprite EnemyBullet() => Paint("bullet_enemy", 20, 20, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 9.5f) return Color.clear;
            if (r > 8f) return Hex("#2A0522");
            if (r > 5.5f) return Hex("#FF3CC8");
            return r > 3.5f ? Hex("#FF9AE4") : Color.white;
        });

        public static Sprite HitboxMarker() => Paint("hitbox_marker", 12, 12, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 6f) return Color.clear;
            if (r > 4.5f) return Hex("#101020");
            return r > 2.5f ? Hex("#5FE6FF") : Color.white;
        });

        public static Sprite[] Explosion(string name, int size, int frameCount, int seed)
        {
            var frames = new Sprite[frameCount];
            var random = new System.Random(seed);
            var sparks = new Vector3[22];
            for (int i = 0; i < sparks.Length; i++)
                sparks[i] = new Vector3((float)(random.NextDouble() * Math.PI * 2), 0.55f + (float)random.NextDouble() * 0.45f,
                    (float)random.NextDouble());

            Color white = Hex("#FFFBE8"), yellow = Hex("#FFD84A"), orange = Hex("#FF8A1E"), red = Hex("#C4301E"),
                smoke = Hex("#453540"), dark = Hex("#221C28");

            for (int f = 0; f < frameCount; f++)
            {
                float t = (f + 1f) / frameCount;
                float grow = 1f - (1f - t) * (1f - t);
                var pixels = new Color32[size * size];
                float half = size / 2f;
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x + 0.5f - half) / half, dy = (y + 0.5f - half) / half;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        float lumps = Fractal(dx * 3.5f + seed, dy * 3.5f - t * 1.5f, 3);
                        float radius = (0.25f + 0.6f * grow) * (0.65f + 0.7f * lumps);
                        if (r > radius) continue;
                        // Holes open up from the centre as the fire burns out.
                        float burn = Fractal(dx * 6f - seed, dy * 6f + t * 2f, 3);
                        if (burn < (t - 0.5f) * 1.7f) continue;
                        float heat = 1.25f - r / radius * 0.75f - t * 1.05f + (burn - 0.5f) * 0.8f;
                        Color c = heat > 0.85f ? white : heat > 0.62f ? yellow : heat > 0.4f ? orange
                            : heat > 0.2f ? red : heat > 0.02f ? smoke : dark;
                        c.a = heat > 0.2f ? 1f : Mathf.Clamp01(1.4f - t);
                        pixels[y * size + x] = c;
                    }

                foreach (Vector3 spark in sparks)
                {
                    if (t > 0.55f + spark.z * 0.45f) continue;
                    float distance = spark.y * grow * (half - 3f);
                    for (int step = 0; step < 5; step++)
                    {
                        float d = distance - step * 1.6f;
                        int px = (int)(half + Mathf.Cos(spark.x) * d), py = (int)(half + Mathf.Sin(spark.x) * d);
                        if (d < 0 || px < 0 || py < 0 || px >= size - 1 || py >= size - 1) continue;
                        Color32 c = step == 0 ? white : step < 3 ? yellow : orange;
                        pixels[py * size + px] = c;
                        if (step < 2) pixels[py * size + px + 1] = pixels[(py + 1) * size + px] = c;
                    }
                }
                frames[f] = Save("VFX", $"{name}_{f:00}", size, size, pixels);
            }
            return frames;
        }

        static float Fractal(float x, float y, int octaves)
        {
            float sum = 0f, amplitude = 0.5f, total = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += Mathf.PerlinNoise(x + 31.7f * i + 100f, y + 17.3f * i + 100f) * amplitude;
                total += amplitude;
                amplitude *= 0.5f;
                x *= 2f;
                y *= 2f;
            }
            return Mathf.Clamp01(sum / total);
        }

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
            }
        }

        /// <summary>Value noise that repeats every BackdropHeight pixels vertically, so scrolling has no seam.</summary>
        static float Looping(float x, float y, int cell, int octaves, int seed)
        {
            float sum = 0f, amplitude = 0.5f, total = 0f;
            // A whole number of cells per image height at every octave, or the loop would not close.
            int period = BackdropHeight / cell;
            for (int i = 0; i < octaves; i++, period *= 2)
            {
                float size = (float)BackdropHeight / period;
                float gx = x / size, gy = y / size;
                int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
                float tx = Mathf.SmoothStep(0f, 1f, gx - x0), ty = Mathf.SmoothStep(0f, 1f, gy - y0);
                int ya = ((y0 % period) + period) % period, yb = (ya + 1) % period;
                float bottom = Mathf.Lerp(Hash(x0, ya, seed + i), Hash(x0 + 1, ya, seed + i), tx);
                float top = Mathf.Lerp(Hash(x0, yb, seed + i), Hash(x0 + 1, yb, seed + i), tx);
                sum += Mathf.Lerp(bottom, top, ty) * amplitude;
                total += amplitude;
                amplitude *= 0.52f;
            }
            return sum / total;
        }

        /// <summary>Earth from high above: sea, coast, forests, mountains and the research base.</summary>
        public static Sprite EarthGround()
        {
            const int w = BackdropWidth, h = BackdropHeight;
            // Cell sizes must divide the height for the noise to loop: 270 = 1080 / 4.
            var height = new float[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    height[y * w + x] = Looping(x, y, 270, 7, 11);

            Color deep = Hex("#12285A"), shallow = Hex("#1F4C82"), sand = Hex("#8C7B55"), grass = Hex("#3D6B3A"),
                meadow = Hex("#55783C"), forest = Hex("#23482F"), rock = Hex("#6E5240"), peak = Hex("#9C7E6A");
            var pixels = new Color32[w * h];

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float e = height[y * w + x];
                    float grain = Hash(x, y, 5);
                    float woods = Looping(x, y, 90, 4, 77);
                    Color c;
                    if (e < 0.43f)
                    {
                        c = Color.Lerp(deep, shallow, Mathf.InverseLerp(0.30f, 0.43f, e));
                        // Wave glints.
                        if (grain > 0.985f && Looping(x, y * 3, 30, 2, 9) > 0.55f) c += new Color(0.08f, 0.1f, 0.12f);
                    }
                    else
                    {
                        if (e < 0.445f) c = sand;
                        else if (e < 0.60f) c = Color.Lerp(grass, meadow, Looping(x, y, 45, 3, 21));
                        else if (e < 0.68f) c = Color.Lerp(meadow, rock, Mathf.InverseLerp(0.60f, 0.68f, e));
                        else c = Color.Lerp(rock, peak, Mathf.InverseLerp(0.68f, 0.76f, e));

                        // Individual tree crowns, each lit from the top left.
                        if (e > 0.455f && e < 0.62f && woods > 0.54f)
                        {
                            int cx = x / 6, cy = y / 6;
                            float ox = x % 6 - 2.5f, oy = y % 6 - 2.5f;
                            if (Hash(cx, cy, 3) > 0.25f && ox * ox + oy * oy < 8f)
                                c = forest * (1f + (oy - ox) * 0.11f);
                            else c = Color.Lerp(c, forest, 0.5f);
                        }

                        // Hill shading from the height difference towards the light.
                        float lit = height[((y + 3) % h) * w + Mathf.Max(0, x - 3)];
                        c *= 1f + Mathf.Clamp((e - lit) * 11f, -0.45f, 0.4f);
                    }
                    c *= 0.94f + grain * 0.12f;
                    c.a = 1f;
                    pixels[y * w + x] = c;
                }

            DrawBase(pixels, w);

            // Keep the ground darker and bluer than anything that moves on it.
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.Lerp(pixels[i], Hex("#14204A"), 0.32f);
            return Save("Backgrounds", "earth_ground", w, h, pixels, true);
        }

        static void Rect(Color32[] p, int w, int x0, int y0, int width, int height, Color c)
        {
            for (int y = y0; y < y0 + height; y++)
                for (int x = x0; x < x0 + width; x++)
                    p[y * w + x] = c;
        }

        static void Dome(Color32[] p, int w, int cx, int cy, int radius, Color c)
        {
            // Shadow first, then the dome with a highlight towards the top left.
            for (int pass = 0; pass < 2; pass++)
                for (int y = -radius; y <= radius; y++)
                    for (int x = -radius; x <= radius; x++)
                    {
                        if (x * x + y * y > radius * radius) continue;
                        if (pass == 0)
                        {
                            p[(cy + y - radius / 2) * w + cx + x + radius / 2] = new Color32(14, 18, 26, 255);
                            continue;
                        }
                        float light = Mathf.Clamp((y - x) / (float)radius, -1f, 1f);
                        bool seam = x % 7 == 0 || (x * x + y * y > (radius - 2) * (radius - 2));
                        Color shade = c * (0.85f + 0.3f * light - (seam ? 0.18f : 0f));
                        shade.a = 1f;
                        p[(cy + y) * w + cx + x] = shade;
                    }
        }

        static void DrawBase(Color32[] p, int w)
        {
            Color apron = Hex("#5A5F68"), road = Hex("#3E424C"), paint = Hex("#D9D5B8"), wall = Hex("#C9CDD6"),
                roof = Hex("#9E3A34");
            const int x = 130, y = 330;

            Rect(p, w, x, y, 230, 190, apron);
            Rect(p, w, x + 258, y - 80, 46, 360, road);
            for (int i = 0; i < 11; i++) Rect(p, w, x + 279, y - 66 + i * 32, 4, 18, paint);
            for (int i = 0; i < 5; i++) Rect(p, w, x + 263 + i * 8, y - 76, 4, 14, paint);
            Rect(p, w, x + 230, y + 80, 28, 14, road);
            Rect(p, w, x - 130, y + 40, 130, 8, road);

            Dome(p, w, x + 70, y + 120, 44, wall);
            Dome(p, w, x + 160, y + 150, 24, wall);
            Dome(p, w, x + 185, y + 55, 30, Hex("#7FA8C8"));
            for (int i = 0; i < 3; i++)
            {
                Rect(p, w, x + 30 + i * 40, y + 14, 30, 44, new Color32(20, 24, 32, 255));
                Rect(p, w, x + 26 + i * 40, y + 20, 30, 44, roof);
                Rect(p, w, x + 40 + i * 40, y + 20, 2, 44, paint);
            }
            for (int i = 0; i < 12; i++) Rect(p, w, x + 8 + i * 18, y + 178, 6, 6, paint);
        }

        /// <summary>Scattered clouds on a transparent layer.</summary>
        public static Sprite Clouds()
        {
            const int w = BackdropWidth, h = BackdropHeight;
            var pixels = new Color32[w * h];
            Color bright = Hex("#F4E9E4"), shade = Hex("#8E9CC4");
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float density = Looping(x, y, 270, 7, 203);
                    if (density < 0.60f) continue;
                    float towardsLight = Looping(x - 10, y + 10, 270, 7, 203);
                    Color c = Color.Lerp(shade, bright, Mathf.Clamp01(0.5f + (density - towardsLight) * 9f));
                    // Stepped opacity keeps a pixel-art edge.
                    c.a = density < 0.63f ? 0.18f : density < 0.67f ? 0.32f : 0.46f;
                    pixels[y * w + x] = c;
                }
            return Save("Backgrounds", "clouds", w, h, pixels, true);
        }
    }
}
