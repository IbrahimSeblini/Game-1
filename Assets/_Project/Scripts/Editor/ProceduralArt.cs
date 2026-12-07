using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// Builds the code-made art: the ground assembled from PixelLab tiles, stars, bullets, sparks, glows
    /// and explosions. Also sets sprite import settings.
    /// </summary>
    public static class ProceduralArt
    {
        public const int PixelsPerUnit = 48;
        const string Folder = "Assets/_Project/Art";

        /// <param name="pivot">Its pivot (0 to 1 across the picture); none: the centre.</param>
        public static Sprite Load(string path, bool fullRect = false, Vector2? pivot = null)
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
            importer.maxTextureSize = 8192;
            importer.isReadable = false;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = fullRect ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            if (pivot.HasValue)
            {
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot.Value;
            }
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Sprite Save(string subFolder, string name, int width, int height, Color32[] pixels, bool fullRect = false,
            Vector2? pivot = null)
        {
            Directory.CreateDirectory($"{Folder}/{subFolder}");
            string path = $"{Folder}/{subFolder}/{name}.png";
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            return Load(path, fullRect, pivot);
        }

        static Sprite Paint(string name, int width, int height, Func<float, float, Color> paint, string folder = "Sprites",
            bool fullRect = false, Vector2? pivot = null)
        {
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = paint(x + 0.5f - width / 2f, y + 0.5f - height / 2f);
            return Save(folder, name, width, height, pixels, fullRect, pivot);
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        // ---------------------------------------------------------------- bullets and small effects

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

        /// <summary>
        /// A critical shot: the same twin bolts, longer, wider and white-hot, so it stands out from the normal shots and
        /// is never taken for an enemy's (magenta or orange) bullet.
        /// </summary>
        public static Sprite PlayerBulletCritical() => Paint("bullet_player_crit", 24, 36, (x, y) =>
        {
            float dx = Mathf.Abs(Mathf.Abs(x) - 7f);
            float tip = 1f - Mathf.Clamp01((y - 8f) / 10f);
            float tail = Mathf.Clamp01((y + 18f) / 16f);
            if (dx > 4f * tip + 0.5f) return Color.clear;
            if (dx < 2f && y > -10f) return Color.white;
            Color glow = dx < 3f ? Hex("#E6FDFF") : Hex("#5FE6FF");
            glow.a = tail;
            return glow;
        });

        /// <summary>Magenta orb with a white core, so it reads against any background.</summary>
        public static Sprite EnemyBullet() => Paint("bullet_enemy", 20, 20, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 9.5f) return Color.clear;
            if (r > 8f) return Hex("#2A0522");
            if (r > 5.5f) return Hex("#FF3CC8");
            return r > 3.5f ? Hex("#FF9AE4") : Color.white;
        });

        /// <summary>Bigger orange fireball with a white core, for bosses: never confused with the player's cyan shots.</summary>
        /// <summary>Sector 5's shot: orange, since magenta would be lost against the pink saucers.</summary>
        public static Sprite SaucerBullet() => Paint("bullet_saucer", 16, 16, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 7.6f) return Color.clear;
            if (r > 6.4f) return Hex("#2A0A04");
            if (r > 4.4f) return Hex("#FF7A1E");
            return r > 2.8f ? Hex("#FFC86A") : Color.white;
        });

        /// <summary>Sector 6's shot (owner: red with a light core), the same size as the saucer shot.</summary>
        public static Sprite GodaBullet() => Paint("bullet_goda", 16, 16, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 7.6f) return Color.clear;
            if (r > 6.4f) return Hex("#2A0306");
            if (r > 4.4f) return Hex("#FF2A2A");
            return r > 2.8f ? Hex("#FF9C8A") : Color.white;
        });

        /// <summary>The Grabber's cable: a steel chain, one unit long, stretched to the claw.</summary>
        public static Sprite GrabCable() => Paint("grab_cable", 8, PixelsPerUnit, (x, y) =>
        {
            float ax = Mathf.Abs(x);
            if (ax > 3.6f) return Color.clear;
            // Links every 8 pixels: a ring with a dark hole, joined by a thin bar.
            float along = Mathf.Repeat(y, 8f) - 4f;
            float ring = Mathf.Sqrt(ax * ax + along * along * 0.6f);
            if (ring <= 3.6f && ring > 1.6f) return ring > 2.9f ? Hex("#1B2230") : Hex("#8FA3BF");
            if (ax <= 0.9f) return Hex("#5C6B82");
            return Color.clear;
        });

        /// <summary>
        /// One armoured segment of Goda Goda's arm (placeholder until his final art), repeated along the arm: a steel-blue
        /// plate lit from the left with a bright lip, a panel line and two rivets, on a narrow dark joint. The pivot is
        /// at its bottom, where the arm meets the hand, so segments stay on the hand and slide out of his shoulder.
        /// </summary>
        public static Sprite GodaArmSegment() => Paint("goda_arm_segment", 16, 16, (x, y) =>
        {
            float ax = Mathf.Abs(x);
            Color outline = Hex("#141A2C");
            if (y < -5f)
            {
                // The joint between two plates: narrower and dark.
                if (ax > 5f) return Color.clear;
                if (ax > 4f) return outline;
                return x < -1f ? Hex("#3A4A6E") : Hex("#26324E");
            }
            if (ax > 7f) return Color.clear;
            if (ax > 6f || y > 7f) return outline;
            Color steel = x < -3f ? Hex("#8FB0DE") : x < 1f ? Hex("#6A8CC4") : x < 4f ? Hex("#4E6CA0") : Hex("#34497A");
            if (y > 5f) steel = Color.Lerp(steel, Color.white, 0.3f);
            if (y < -4f) steel = Color.Lerp(steel, outline, 0.45f);
            if (Mathf.Abs(y + 0.5f) < 0.6f && ax < 5f) steel = Color.Lerp(steel, outline, 0.55f);
            if (Mathf.Abs(ax - 4.5f) < 0.6f && Mathf.Abs(y - 2.5f) < 0.6f)
                steel = x < 0f ? Hex("#E4EEFA") : Hex("#9FB4D4");
            return steel;
        }, fullRect: true, pivot: new Vector2(0.5f, 0f));

        /// <summary>Goda Goda's shoulder (placeholder): a steel ball joint with a red light, where an arm leaves him.</summary>
        public static Sprite GodaShoulder() => Paint("goda_shoulder", 20, 20, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 9.5f) return Color.clear;
            if (r > 8.5f) return Hex("#141A2C");
            if (r < 2.2f) return r < 1.2f ? Hex("#FFD0C8") : Hex("#FF3B3B");
            if (r < 3.2f) return Hex("#141A2C");
            // Lit from the top left.
            float light = (-x + y) / 12f;
            return light > 0.45f ? Hex("#A8C4EA") : light > 0f ? Hex("#6A8CC4") : light > -0.45f ? Hex("#4E6CA0") : Hex("#34497A");
        });

        /// <summary>Goda Goda's wrist (placeholder): a wide steel cuff with a red band, where the arm meets the hand.</summary>
        public static Sprite GodaCuff() => Paint("goda_cuff", 20, 8, (x, y) =>
        {
            float ax = Mathf.Abs(x);
            if (ax > 9f) return Color.clear;
            if (ax > 8f || Mathf.Abs(y) > 3f) return Hex("#141A2C");
            if (Mathf.Abs(y) < 1f) return x < -2f ? Hex("#FF7A6A") : Hex("#D02A2A");
            return x < -4f ? Hex("#A8C4EA") : x < 2f ? Hex("#6A8CC4") : Hex("#3E5788");
        });

        /// <summary>
        /// Goda Goda's drill (placeholder until his final art), pointing down: a silver cone with spiral grooves under a
        /// blue collar. Four frames, the grooves moving, so it turns.
        /// </summary>
        public static Sprite[] GodaDrill()
        {
            const int width = 18, height = 36, frames = 4, collar = 6;
            var sprites = new Sprite[frames];
            for (int f = 0; f < frames; f++)
            {
                int frame = f;
                sprites[f] = Paint($"goda_drill_{f}", width, height, (x, y) =>
                {
                    // y from -18 (the tip) to 18 (the collar).
                    float fromTip = y + height / 2f, cone = height - collar;
                    if (fromTip > cone)
                    {
                        if (Mathf.Abs(x) > 8.5f) return Color.clear;
                        if (Mathf.Abs(x) > 7.5f || fromTip > height - 1f) return Hex("#141A2C");
                        return x < -2f ? Hex("#6FD0FF") : x < 3f ? Hex("#3AA8E8") : Hex("#2276B8");
                    }
                    float half = 8f * fromTip / cone;
                    if (Mathf.Abs(x) > half + 0.5f) return Color.clear;
                    if (Mathf.Abs(x) > half - 0.6f) return Hex("#1E2430");
                    bool groove = Mathf.Repeat(fromTip * 0.9f + x * 0.7f + frame * 1.5f, 6f) < 1.6f;
                    float side = half > 0.5f ? x / half : 0f;
                    Color steel = side < -0.4f ? Hex("#F2F6FA") : side < 0.2f ? Hex("#C4CCD8") : Hex("#8C96A6");
                    return groove ? Color.Lerp(steel, Hex("#4A5262"), 0.7f) : steel;
                });
            }
            return sprites;
        }

        /// <summary>The Mender's repair beam: soft green light with a bright thread, one unit long.</summary>
        public static Sprite RepairBeam() => Paint("repair_beam", 12, PixelsPerUnit, (x, y) =>
        {
            float ax = Mathf.Abs(x);
            if (ax > 5.6f) return Color.clear;
            // Brighter beads every 12 pixels read as something flowing along it.
            bool bead = Mathf.Repeat(y, 12f) < 4f;
            Color c = ax < 1.2f ? Hex("#E8FFE8") : Hex("#4CFF8A");
            c.a = ax < 1.2f ? 0.95f : bead && ax < 3.5f ? 0.7f : ax < 3.5f ? 0.4f : 0.18f;
            return c;
        }, "VFX");

        /// <summary>The Jammer's field: a faint violet disc inside a broken rim, so its edge is easy to judge.</summary>
        public static Sprite JamCircle(float radius)
        {
            int size = Mathf.RoundToInt(radius * 2f * PixelsPerUnit);
            return Paint("jam_circle", size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), edge = size / 2f;
                if (r > edge) return Color.clear;
                Color c = Hex("#B46BFF");
                float turn = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
                if (r > edge - 4f) c.a = Mathf.Repeat(turn, 15f) < 10f ? 0.65f : 0.15f;
                else c.a = Mathf.Repeat(r, 36f) < 3f ? 0.16f : 0.07f;
                return c;
            }, "VFX");
        }

        /// <summary>
        /// The tractor beam: a see-through purple cone, half as wide at the saucer as at its far end, with rings that
        /// read as pulling upwards.
        /// </summary>
        public static Sprite TractorCone(string name, float halfWidth, float length)
        {
            int w = Mathf.RoundToInt(halfWidth * 2f * PixelsPerUnit), h = Mathf.RoundToInt(length * PixelsPerUnit);
            return Paint(name, w, h, (x, y) =>
            {
                // y runs from -h/2 (far end) to h/2 (at the saucer).
                float below = (h / 2f - y) / h;
                float side = w / 2f * (0.5f + 0.5f * below) - Mathf.Abs(x);
                if (side < 0f) return Color.clear;
                Color c = Hex("#B46BFF");
                bool ring = Mathf.Repeat(y + Mathf.Abs(x) * 0.5f, 40f) < 6f;
                c.a = (side < 3f ? 0.7f : ring ? 0.4f : 0.14f) * (1f - 0.6f * below);
                return c;
            }, "VFX");
        }

        public static Sprite BossBullet() => Paint("bullet_boss", 28, 28, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 13.5f) return Color.clear;
            if (r > 11.5f) return Hex("#2A0A04");
            if (r > 8f) return Hex("#FF7A1E");
            return r > 5f ? Hex("#FFC86A") : Color.white;
        });

        /// <summary>A crystal shard (Sector 3): a magenta diamond with a white core, the enemy colour in a new shape.</summary>
        public static Sprite ShardBullet() => Paint("bullet_shard", 20, 20, (x, y) =>
        {
            float d = Mathf.Abs(x) + Mathf.Abs(y) * 0.8f;
            if (d > 9.5f) return Color.clear;
            if (d > 7.8f) return Hex("#2A0522");
            if (d > 5f) return Hex("#FF3CC8");
            return d > 2.8f ? Hex("#FFA8E8") : Color.white;
        });

        /// <summary>The Needler's needle: long and thin, pointing down its flight (turned when fired).</summary>
        public static Sprite NeedleBullet() => Paint("bullet_needle", 8, 32, (x, y) =>
        {
            // Widest near the back (top), narrowing to a point at the front (bottom).
            float half = Mathf.Lerp(0.6f, 4f, Mathf.InverseLerp(-16f, 10f, y));
            if (y > 14f) half *= Mathf.InverseLerp(16f, 14f, y);
            float a = Mathf.Abs(x);
            if (a > half) return Color.clear;
            if (a > half - 1.2f) return Hex("#3A0630");
            return a < half * 0.4f ? Color.white : Hex("#FF5AD2");
        });

        /// <summary>A pink shine laid over a closed mirror: when it is showing, the mirror sends shots back.</summary>
        public static Sprite MirrorGleam() => Paint("glow_mirror", 72, 24, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x / (36f * 36f) + y * y / (12f * 12f));
            if (r > 1f) return Color.clear;
            Color c = Color.Lerp(Color.white, Hex("#FF7AD8"), r);
            c.a = Mathf.Lerp(0.75f, 0f, r);
            return c;
        });

        /// <summary>The mirror wall between two pylons: a thin pane of pale crystal glass.</summary>
        public static Sprite MirrorWall(float width) => Paint("wall_mirror", Mathf.RoundToInt(width * PixelsPerUnit), 20,
            (x, y) =>
            {
                float a = Mathf.Abs(y);
                if (a > 9f) return Color.clear;
                // Bright facets slanting across the pane.
                bool facet = Mathf.Repeat(x + y * 1.5f, 34f) < 4f;
                // Pale glass, not the magenta of things that hurt: it only blocks.
                Color c = a > 7f ? Hex("#E8D8FF") : facet ? Color.white : Hex("#B9A6E8");
                c.a = a > 7f ? 0.7f : facet ? 0.55f : 0.18f;
                return c;
            });

        /// <summary>
        /// One world unit of ghost web strand, drawn tiled along its length: a pale thread in a faint green glow, with a
        /// bead of dew every unit. Full-rect, so a sprite renderer can tile it.
        /// </summary>
        public static Sprite WebStrand()
        {
            const int w = PixelsPerUnit, h = 16;
            Color thread = Hex("#E6FFF0"), glow = Hex("#7CFFB0");
            var pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    // A slight sag between beads, so the line reads as silk rather than a laser.
                    float centre = h / 2f - 0.5f + Mathf.Sin(x / (float)w * Mathf.PI) * 1.2f;
                    float d = Mathf.Abs(y - centre), bead = Mathf.Abs(x - w / 2f);
                    Color c = Color.clear;
                    if (bead < 2.5f && d < 2.5f) c = thread;
                    else if (d < 0.75f) { c = thread; c.a = 0.9f; }
                    else if (d < 3.5f) { c = glow; c.a = 0.28f * (1f - d / 3.5f) + 0.06f; }
                    pixels[y * w + x] = c;
                }
            return Save("VFX", "web_strand", w, h, pixels, true);
        }

        /// <summary>Ghost web clinging to the caught ship: spokes and rings, see-through.</summary>
        public static Sprite WebNet() => Paint("web_net", 80, 80, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 38f) return Color.clear;
            float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            bool spoke = Mathf.Abs(Mathf.DeltaAngle(angle, Mathf.Round(angle / 45f) * 45f)) * Mathf.Deg2Rad * r < 0.8f;
            // Rings that sag between the spokes, as a real web does.
            float sag = Mathf.Abs(Mathf.Sin(angle * Mathf.Deg2Rad * 4f)) * 2f;
            bool ring = r > 8f && Mathf.Repeat(r + sag, 9f) < 1.1f;
            if (!spoke && !ring) return Color.clear;
            Color c = Hex("#DFFFEA");
            c.a = Mathf.Lerp(0.85f, 0.35f, r / 38f);
            return c;
        });

        /// <summary>
        /// A ghost copy of a machine picture (a revenant): its shading recoloured in ghost greens, the brightest parts
        /// left nearly white.
        /// </summary>
        public static Sprite Ghost(string sourcePath, string name)
        {
            var source = new Texture2D(2, 2);
            source.LoadImage(File.ReadAllBytes(sourcePath));
            int w = source.width, h = source.height;
            Color32[] pixels = source.GetPixels32();
            UnityEngine.Object.DestroyImmediate(source);
            Color dark = Hex("#0B2A1C"), mid = Hex("#3FCB86"), light = Hex("#E4FFF0");
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a == 0) continue;
                Color c = pixels[i];
                float v = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
                Color g = v < 0.5f ? Color.Lerp(dark, mid, v * 2f) : Color.Lerp(mid, light, v * 2f - 1f);
                g.a = c.a;
                pixels[i] = g;
            }
            return Save("Sprites", name, w, h, pixels);
        }

        /// <summary>The rim of a marked spot, one world unit across.</summary>
        public static Sprite MarkRing() => Paint("mark_ring", PixelsPerUnit, PixelsPerUnit, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y), outer = PixelsPerUnit / 2f;
            if (r > outer || r < outer - 2.5f) return Color.clear;
            return Hex("#FF4A6A");
        }, "VFX");

        /// <summary>The disc that fills a marked spot as the moment comes, one world unit across.</summary>
        public static Sprite MarkFill() => Paint("mark_fill", PixelsPerUnit, PixelsPerUnit, (x, y) =>
        {
            if (Mathf.Sqrt(x * x + y * y) > PixelsPerUnit / 2f) return Color.clear;
            Color c = Hex("#FF2A5A");
            c.a = 0.28f;
            return c;
        }, "VFX");

        public static Sprite HitboxMarker() => Paint("hitbox_marker", 12, 12, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 6f) return Color.clear;
            if (r > 4.5f) return Hex("#101020");
            return r > 2.5f ? Hex("#5FE6FF") : Color.white;
        });

        /// <summary>Soft round glow in stepped rings (pixel-art style), white in the middle.</summary>
        public static Sprite Glow(string name, int size, Color edge) => Paint(name, size, size, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y) / (size / 2f);
            if (r > 1f) return Color.clear;
            Color c = r < 0.3f ? Color.white : Color.Lerp(Color.white, edge, Mathf.InverseLerp(0.3f, 0.6f, r));
            c.a = r < 0.6f ? 1f : r < 0.8f ? 0.6f : 0.3f;
            return c;
        }, "VFX");

        /// <summary>Four-pointed flash for the guns.</summary>
        public static Sprite MuzzleFlash() => Paint("muzzle_flash", 24, 24, (x, y) =>
        {
            float ax = Mathf.Abs(x), ay = Mathf.Abs(y);
            float star = Mathf.Min(ax, ay) * 2.2f + Mathf.Max(ax, ay) * 0.45f;
            if (star > 6f) return Color.clear;
            return star < 2.5f ? Color.white : star < 4.5f ? Hex("#AFF4FF") : Hex("#5FE6FF");
        }, "VFX");

        public static Sprite[] HitSpark()
        {
            const int size = 32, count = 5;
            var frames = new Sprite[count];
            for (int f = 0; f < count; f++)
            {
                float t = (f + 1f) / count;
                frames[f] = Paint($"spark_{f:00}", size, size, (x, y) =>
                {
                    float r = Mathf.Sqrt(x * x + y * y);
                    float angle = Mathf.Atan2(y, x);
                    float rays = Mathf.Pow(Mathf.Abs(Mathf.Cos(angle * 3f)), 6f);
                    float reach = (4f + 11f * t) * (0.45f + 0.55f * rays);
                    if (r > reach || r < 10f * t * t) return Color.clear;
                    float heat = 1f - r / reach - t * 0.5f;
                    return heat > 0.35f ? Color.white : heat > 0.1f ? Hex("#FFE27A") : Hex("#FF9A2E");
                }, "VFX");
            }
            return frames;
        }

        /// <summary>
        /// The Star Lance: a tall column of forked lightning over a soft gold glow, several frames that flicker
        /// when looped. Drawn bottom to top; the bolts start together at the bottom (the horns).
        /// </summary>
        public static Sprite[] Lightning(int width, int height, int frameCount, int seed)
        {
            Color core = Color.white, inner = Hex("#C8F6FF"), outer = Hex("#5FE6FF"), halo = Hex("#2A5BD8");
            Color gold = Hex("#FFE08A");
            var random = new System.Random(seed);
            var frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                var pixels = new Color32[width * height];
                float centre = width / 2f;

                // Soft column of light in stepped bands, brightest in the middle, fading towards the top.
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        float d = Mathf.Abs(x + 0.5f - centre) / centre;
                        float fade = 1f - 0.5f * y / height;
                        float a = d < 0.25f ? 0.5f : d < 0.5f ? 0.3f : d < 0.8f ? 0.14f : 0f;
                        if (a <= 0f) continue;
                        Color c = Color.Lerp(gold, outer, d);
                        c.a = a * fade;
                        pixels[y * width + x] = c;
                    }

                // Bolts: random walks upwards, each with a white core and coloured edges.
                int bolts = 3 + random.Next(2);
                for (int b = 0; b < bolts; b++)
                {
                    float x = centre + (float)(random.NextDouble() - 0.5) * 6f;
                    int thickness = b == 0 ? 2 : 1;
                    for (int y = 0; y < height; y++)
                    {
                        if (y % 6 == 0) x += (float)(random.NextDouble() - 0.5) * 9f;
                        x = Mathf.Clamp(x, centre - width * 0.38f, centre + width * 0.38f);
                        for (int dx = -thickness - 3; dx <= thickness + 3; dx++)
                        {
                            int px = Mathf.RoundToInt(x) + dx;
                            if (px < 0 || px >= width) continue;
                            int ad = Mathf.Abs(dx);
                            Color c = ad < thickness ? core : ad < thickness + 1 ? inner : ad < thickness + 2 ? outer : halo;
                            c.a = ad < thickness + 2 ? 1f : 0.55f;
                            Color32 old = pixels[y * width + px];
                            // Never draw a dimmer band over a brighter one.
                            if (old.a > 0 && c.a < old.a / 255f && ad >= thickness + 2) continue;
                            pixels[y * width + px] = c;
                        }
                    }
                }
                frames[f] = Save("VFX", $"lightning_{f:00}", width, height, pixels, true);
            }
            return frames;
        }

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

        // ---------------------------------------------------------------- Sector 2 warnings and effects

        /// <summary>The Warden's shield: a thin rim and a barely tinted dome, the size of the area it protects.</summary>
        public static Sprite ShieldBubble(float radius)
        {
            int size = Mathf.CeilToInt(radius * PixelsPerUnit) * 2;
            Color rim = Hex("#9CFF6A");
            return Paint("shield_bubble", size, size, (x, y) =>
            {
                float edge = size / 2f - Mathf.Sqrt(x * x + y * y);
                if (edge < 0f) return Color.clear;
                Color c = rim;
                // A dashed second ring inside the rim, so it reads as a force field.
                bool dash = Mathf.Repeat(Mathf.Atan2(y, x) * 24f / Mathf.PI, 2f) < 1f;
                c.a = edge < 3f ? 0.5f : edge < 8f ? 0.12f : edge < 11f && dash ? 0.3f : edge < 36f ? 0.045f : 0.02f;
                return c;
            }, "VFX");
        }

        /// <summary>
        /// Saqrion's Energy shield: a honeycomb dome in cyan, clear in the middle so the ship reads through it,
        /// brightening towards a white-gold rim, with a highlight on the upper left. <paramref name="radius"/> in
        /// world units.
        /// </summary>
        public static Sprite PlayerShield(float radius)
        {
            int size = Mathf.CeilToInt(radius * PixelsPerUnit) * 2;
            float half = size / 2f;
            const float cell = 9f;
            Color cyan = Hex("#5FE6FF"), deep = Hex("#2A8CFF"), rim = Hex("#FFF4C8");
            return Paint("player_shield", size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y) / half;
                if (r > 1f) return Color.clear;
                float edge = (1f - r) * half;
                // Rim: two pixels of white-gold, then a cyan band.
                if (edge < 2f) return new Color(rim.r, rim.g, rim.b, 0.95f);
                if (edge < 4f) return new Color(cyan.r, cyan.g, cyan.b, 0.8f);

                // Honeycomb, pressed flatter towards the rim like a dome seen from above.
                float bend = 1f + 0.6f * r * r;
                float hx = x * bend, hy = y * bend;
                float q = (0.57735f * hx - hy / 3f) / cell, s = 2f / 3f * hy / cell;
                float cq = Mathf.Round(q), cs = Mathf.Round(s), cr = Mathf.Round(-q - s);
                float dq = Mathf.Abs(cq - q), ds = Mathf.Abs(cs - s), dr = Mathf.Abs(cr + q + s);
                if (dq > ds && dq > dr) cq = -cs - cr;
                else if (ds > dr) cs = -cq - cr;
                float ox = hx - cell * 1.73205f * (cq + cs / 2f), oy = hy - cell * 1.5f * cs;
                float inner = Mathf.Max(Mathf.Abs(ox), Mathf.Abs(ox) * 0.5f + Mathf.Abs(oy) * 0.866f);
                bool line = cell * 0.866f - inner < 1.1f;

                // Fresnel: almost clear at the centre, denser towards the edge.
                float fresnel = Mathf.Pow(r, 3f);
                Color c = Color.Lerp(deep, cyan, r);
                c.a = 0.04f + 0.3f * fresnel + (line ? 0.12f + 0.45f * fresnel : 0f);
                // Highlight arc on the upper left.
                float light = Mathf.Clamp01((-x + y) / (half * 1.414f));
                if (r > 0.72f && r < 0.86f && light > 0.55f)
                {
                    c = Color.Lerp(c, Color.white, 0.7f);
                    c.a = Mathf.Max(c.a, 0.55f * light);
                }
                return c;
            }, "VFX");
        }

        /// <summary>A marked path: dashed orange edges and downward chevrons, hanging from its top.</summary>
        public static Sprite WarningColumn(string name, float width, float length, float taper = 0f)
        {
            int w = Mathf.RoundToInt(width * PixelsPerUnit), h = Mathf.RoundToInt(length * PixelsPerUnit);
            float taperPixels = taper * PixelsPerUnit;
            Color edge = Hex("#FF7A1E");
            return Paint(name, w, h, (x, y) =>
            {
                // Paint's y runs from -h/2 (bottom) to h/2 (top, where the enemy is).
                float side = w / 2f * TaperShare(h / 2f - y, taperPixels) - Mathf.Abs(x);
                if (side < 0f) return Color.clear;
                Color c = edge;
                if (side < 3f) c.a = Mathf.Repeat(y, 24f) < 15f ? 0.85f : 0.2f;
                else c.a = Mathf.Repeat(y - Mathf.Abs(x) * 0.8f, 48f) < 7f ? 0.45f : 0.1f;
                return c;
            }, "VFX");
        }

        /// <summary>
        /// Width share of a beam or its warning line at <paramref name="fromStart"/> pixels from where it leaves the
        /// emitter: a point that flares open (a "&lt;" shape) over the first <paramref name="taperPixels"/>.
        /// </summary>
        static float TaperShare(float fromStart, float taperPixels)
        {
            if (taperPixels <= 0f || fromStart >= taperPixels) return 1f;
            float t = Mathf.Clamp01(fromStart / taperPixels);
            return 0.08f + 0.92f * Mathf.Pow(t, 0.7f);
        }

        /// <summary>
        /// A beam: a white-hot core in wavering toxic green, several frames that loop. The top end (at the emitter)
        /// flares open from a point over <paramref name="taper"/> units; a beam that ends on screen fades out over its
        /// last <paramref name="fadeEnd"/> units.
        /// </summary>
        public static Sprite[] Beam(string name, float width, float length, int frameCount, float taper = 0f,
            float fadeEnd = 0f, string[] colours = null)
        {
            int w = Mathf.RoundToInt(width * PixelsPerUnit), h = Mathf.RoundToInt(length * PixelsPerUnit);
            float taperPixels = taper * PixelsPerUnit, fadePixels = fadeEnd * PixelsPerUnit;
            // Inner, glow and halo; green unless a sector gives its own.
            colours ??= new[] { "#E6FFD2", "#7CFF3C", "#1F8A2E" };
            Color inner = Hex(colours[0]), glow = Hex(colours[1]), halo = Hex(colours[2]);
            var frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                float phase = f * Mathf.PI * 2f / frameCount;
                var pixels = new Color32[w * h];
                for (int y = 0; y < h; y++)
                {
                    float wave = Mathf.Sin(y * 0.11f + phase) * 0.07f + Mathf.Sin(y * 0.31f - phase * 2f) * 0.05f;
                    // Rows are stored bottom first: the top row is at the emitter.
                    float share = TaperShare(h - 1 - y, taperPixels);
                    float fade = fadePixels > 0f ? Mathf.Clamp01(y / fadePixels) : 1f;
                    share *= Mathf.Lerp(0.6f, 1f, fade);
                    for (int x = 0; x < w; x++)
                    {
                        float d = Mathf.Abs(x + 0.5f - w / 2f) / (w / 2f * share) + wave * share;
                        if (d > 1f) continue;
                        Color c = d < 0.22f ? Color.white : d < 0.42f ? inner : d < 0.7f ? glow : halo;
                        c.a = (d < 0.7f ? 1f : d < 0.88f ? 0.7f : 0.35f) * fade;
                        pixels[y * w + x] = c;
                    }
                }
                frames[f] = Save("VFX", $"{name}_{f:00}", w, h, pixels, true);
            }
            return frames;
        }

        /// <summary>Where a boss's head was: a ragged black scorch with glowing embers, for a fire glow to sit on.</summary>
        public static Sprite Scorch(string name, int size, int seed)
        {
            Color soot = Hex("#14100E"), char_ = Hex("#2A1C16"), ember = Hex("#FF7A1E"), hot = Hex("#FFD84A");
            return Paint(name, size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y) / (size / 2f);
                float lumps = Fractal(x * 0.12f + seed, y * 0.12f - seed, 3);
                float edge = 0.55f + 0.45f * lumps;
                if (r > edge) return Color.clear;
                // Glowing cracks through black soot: burnt out, not a light to shoot at.
                float crack = Mathf.Abs(Fractal(x * 0.18f - seed, y * 0.18f + seed, 2) - 0.5f);
                if (crack < 0.025f && r < edge * 0.85f) return r < edge * 0.4f ? hot : ember;
                Color c = r < edge * 0.7f ? soot : char_;
                c.a = r < edge * 0.85f ? 1f : 0.7f;
                return c;
            }, "VFX");
        }

        // ---------------------------------------------------------------- space

        /// <summary>Repeating star field on a transparent layer, so the sky colour shows through.</summary>
        /// <summary>A star field that repeats vertically. Far layers are dense and dim, near ones sparse and bright.</summary>
        public static Sprite Stars(string name, int width, int height, int areaPerStar, float brightness, bool haze,
            int seed)
        {
            var pixels = new Color32[width * height];
            var random = new System.Random(seed);
            Color[] tints = { Color.white, Hex("#CFE3FF"), Hex("#FFF1C9"), Hex("#FFD2E8"), Hex("#AFC6FF") };

            // Faint violet nebula haze, in three stepped strengths.
            for (int y = 0; y < height && haze; y++)
                for (int x = 0; x < width; x++)
                {
                    float n = Looping(x, y, height / 4, 5, 913, height);
                    if (n < 0.6f) continue;
                    Color c = Color.Lerp(Hex("#3A2470"), Hex("#6A3CA0"), Mathf.InverseLerp(0.6f, 0.75f, n));
                    c.a = n < 0.65f ? 0.12f : n < 0.7f ? 0.2f : 0.28f;
                    pixels[y * width + x] = c;
                }

            for (int i = 0; i < width * height / areaPerStar; i++)
            {
                int x = random.Next(width), y = random.Next(height);
                Color c = tints[random.Next(tints.Length)];
                double roll = random.NextDouble();
                c.a = (roll < 0.6 ? 0.45f : 1f) * brightness;
                pixels[y * width + x] = c;
                if (roll > 0.97)
                {
                    // A bright star with a small cross.
                    c.a = 0.6f * brightness;
                    for (int d = 1; d <= 2; d++)
                    {
                        if (x + d < width) pixels[y * width + x + d] = c;
                        if (x - d >= 0) pixels[y * width + x - d] = c;
                        pixels[((y + d) % height) * width + x] = c;
                        pixels[((y - d + height) % height) * width + x] = c;
                    }
                }
            }
            return Save("Backgrounds", name, width, height, pixels, true);
        }

        /// <summary>
        /// A white two-pixel edge around a sprite's shape (solid inner ring, faint outer ring), on a canvas two pixels
        /// larger on every side so the centre stays put. Tinted by the renderer.
        /// </summary>
        public static Sprite Outline(Sprite source)
        {
            const int pad = 2;
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(source)));
            int sw = texture.width, sh = texture.height, w = sw + pad * 2, h = sh + pad * 2;
            Color32[] src = texture.GetPixels32();
            UnityEngine.Object.DestroyImmediate(texture);

            bool Solid(int x, int y)
            {
                x -= pad; y -= pad;
                return x >= 0 && y >= 0 && x < sw && y < sh && src[y * sw + x].a > 127;
            }

            var pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (Solid(x, y)) continue;
                    int nearest = 99;
                    for (int oy = -pad; oy <= pad; oy++)
                        for (int ox = -pad; ox <= pad; ox++)
                            if (Solid(x + ox, y + oy)) nearest = Mathf.Min(nearest, Mathf.Max(Mathf.Abs(ox), Mathf.Abs(oy)));
                    if (nearest == 1) pixels[y * w + x] = new Color32(255, 255, 255, 255);
                    else if (nearest == 2) pixels[y * w + x] = new Color32(255, 255, 255, 90);
                }
            return Save("Sprites", source.name + "_outline", w, h, pixels);
        }

        /// <summary>
        /// Copies a rectangular picture with its top and bottom edges dissolving into space over <paramref name="fade"/>
        /// pixels, dithered so that every pixel stays either solid or clear (pixel-art style).
        /// </summary>
        public static Sprite FadeEdges(string sourcePath, string name, int fade)
        {
            var source = new Texture2D(2, 2);
            source.LoadImage(File.ReadAllBytes(sourcePath));
            int w = source.width, h = source.height;
            Color32[] pixels = source.GetPixels32();
            UnityEngine.Object.DestroyImmediate(source);

            int[] bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
            for (int y = 0; y < h; y++)
            {
                float edge = Mathf.Min(y, h - 1 - y) / (float)fade;
                if (edge >= 1f) continue;
                for (int x = 0; x < w; x++)
                    if (edge < (bayer[y % 4 * 4 + x % 4] + 0.5f) / 16f) pixels[y * w + x].a = 0;
            }
            return Save("Backgrounds", name, w, h, pixels);
        }

        /// <summary>
        /// Copies a picture drawn on a dark sky with the sky made transparent: the dark pixels reachable from the
        /// top edge are cleared, then any small leftover islands (the picture's own stars) are removed.
        /// </summary>
        public static Sprite CutOutSky(string sourcePath, string name, float darkness = 0.22f, int smallestIsland = 60)
        {
            var source = new Texture2D(2, 2);
            source.LoadImage(File.ReadAllBytes(sourcePath));
            int w = source.width, h = source.height;
            Color32[] pixels = source.GetPixels32();
            UnityEngine.Object.DestroyImmediate(source);

            var clear = new bool[w * h];
            var stack = new Stack<int>();
            for (int x = 0; x < w; x++) stack.Push((h - 1) * w + x); // texture rows start at the bottom
            while (stack.Count > 0)
            {
                int i = stack.Pop();
                if (clear[i]) continue;
                Color c = pixels[i];
                if (c.a > 0.1f && c.maxColorComponent > darkness) continue;
                clear[i] = true;
                int x = i % w, y = i / w;
                if (x > 0) stack.Push(i - 1);
                if (x < w - 1) stack.Push(i + 1);
                if (y > 0) stack.Push(i - w);
                if (y < h - 1) stack.Push(i + w);
            }

            // Remove opaque islands that are too small to be part of the picture.
            var seen = new bool[w * h];
            var island = new List<int>();
            for (int start = 0; start < w * h; start++)
            {
                if (clear[start] || seen[start]) continue;
                island.Clear();
                stack.Push(start);
                seen[start] = true;
                while (stack.Count > 0)
                {
                    int i = stack.Pop();
                    island.Add(i);
                    int x = i % w, y = i / w;
                    for (int oy = -1; oy <= 1; oy++)
                        for (int ox = -1; ox <= 1; ox++)
                        {
                            int nx = x + ox, ny = y + oy, n = ny * w + nx;
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h || clear[n] || seen[n]) continue;
                            seen[n] = true;
                            stack.Push(n);
                        }
                }
                if (island.Count < smallestIsland) foreach (int i in island) clear[i] = true;
            }

            for (int i = 0; i < pixels.Length; i++) if (clear[i]) pixels[i] = new Color32(0, 0, 0, 0);
            return Save("Backgrounds", name, w, h, pixels);
        }

        // ---------------------------------------------------------------- ground from PixelLab tiles

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / (float)0xFFFFFF;
            }
        }

        /// <summary>Value noise that repeats every <paramref name="period"/> pixels vertically.</summary>
        static float Looping(float x, float y, int cell, int octaves, int seed, int period)
        {
            float sum = 0f, amplitude = 0.5f, total = 0f;
            // A whole number of cells per period at every octave, or the loop would not close.
            int cells = Mathf.Max(1, period / cell);
            for (int i = 0; i < octaves; i++, cells *= 2)
            {
                float size = (float)period / cells;
                float gx = x / size, gy = y / size;
                int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
                float tx = Mathf.SmoothStep(0f, 1f, gx - x0), ty = Mathf.SmoothStep(0f, 1f, gy - y0);
                int ya = ((y0 % cells) + cells) % cells, yb = (ya + 1) % cells;
                float bottom = Mathf.Lerp(Hash(x0, ya, seed + i), Hash(x0 + 1, ya, seed + i), tx);
                float top = Mathf.Lerp(Hash(x0, yb, seed + i), Hash(x0 + 1, yb, seed + i), tx);
                sum += Mathf.Lerp(bottom, top, ty) * amplitude;
                total += amplitude;
                amplitude *= 0.52f;
            }
            return sum / total;
        }
    }
}
