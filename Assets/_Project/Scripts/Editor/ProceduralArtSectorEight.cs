using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Sector 8's drawn effects: the Emperor's lime shot, the Gale's wind lane, the Herald's rings, shields.</summary>
    public static partial class ProceduralArt
    {
        /// <summary>
        /// Emperor Zharuun's shot: electric lime with a white core and a dark rim, the size of the saucer shot. Lime, so
        /// it never looks like the ship's own cyan shots or the gold of his sky.
        /// </summary>
        public static Sprite ThroneBullet() => Paint("bullet_throne", 16, 16, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 7.6f) return Color.clear;
            if (r > 6.4f) return Hex("#102600");
            if (r > 4.4f) return Hex("#B6FF3A");
            return r > 2.8f ? Hex("#E8FFB8") : Color.white;
        });

        /// <summary>
        /// The Gale's wind lane, <paramref name="length"/> by <paramref name="height"/> units, blowing to +x: a faint
        /// lilac band with brighter edges, pale streaks and chevrons. Each frame moves the streaks a quarter of their
        /// spacing on, so the frames loop.
        /// </summary>
        public static Sprite[] GustBand(float length, float height, int frameCount)
        {
            int w = Mathf.RoundToInt(length * PixelsPerUnit), h = Mathf.RoundToInt(height * PixelsPerUnit);
            Color fill = Hex("#B9A8FF"), edge = Hex("#E6DEFF"), streak = Color.white;
            const int period = 96;
            var random = new System.Random(8);
            // Streaks: a row, where along the period it starts, and its length.
            var rows = new (int y, int start, int length)[14];
            for (int i = 0; i < rows.Length; i++)
                rows[i] = (4 + random.Next(h - 8), random.Next(period), 24 + random.Next(44));
            var frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                int shift = f * period / frameCount;
                var pixels = new Color32[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float fromEdge = Mathf.Min(y, h - 1 - y);
                        Color c = fill;
                        c.a = fromEdge < 2f ? 0.6f : fromEdge < 4f ? 0.3f : 0.1f;
                        if (fromEdge < 2f) c = new Color(edge.r, edge.g, edge.b, c.a);
                        // Chevrons pointing along the wind, every two periods.
                        int along = Mathf.FloorToInt(Mathf.Repeat(x - shift, period * 2));
                        float mid = h / 2f, dy = Mathf.Abs(y - mid);
                        if (dy < h * 0.32f && Mathf.Abs(along - (40f - dy * 0.9f)) < 3f) c = new Color(edge.r, edge.g, edge.b, 0.45f);
                        pixels[y * w + x] = c;
                    }
                foreach ((int y, int start, int len) in rows)
                    for (int x = 0; x < w; x++)
                    {
                        int at = Mathf.FloorToInt(Mathf.Repeat(x - shift - start, period));
                        if (at >= len) continue;
                        // Bright at the head (the +x end), fading towards the tail.
                        float head = at / (float)len;
                        Color c = streak;
                        c.a = 0.15f + 0.6f * head;
                        pixels[y * w + x] = c;
                    }
                frames[f] = Save("VFX", $"gust_band_{f:00}", w, h, pixels, true);
            }
            return frames;
        }

        /// <summary>
        /// The Ricochet's shot: a lime diamond with a white core (not round like the other shots), so it is clear which
        /// shots will come back off the sides.
        /// </summary>
        public static Sprite RicochetBullet() => Paint("bullet_ricochet", 18, 18, (x, y) =>
        {
            float d = Mathf.Abs(x) + Mathf.Abs(y);
            if (d > 8.6f) return Color.clear;
            if (d > 7.2f) return Hex("#102600");
            if (d > 4.6f) return Hex("#B6FF3A");
            return d > 2.6f ? Hex("#E8FFB8") : Color.white;
        });

        /// <summary>
        /// Lime lightning along x, <paramref name="width"/> by <paramref name="height"/> pixels, pinned to the middle
        /// at both ends (a Relay's link), jagged differently in each looping frame.
        /// </summary>
        public static Sprite[] ThroneArc(string name, int width, int height, int frameCount, int seed)
        {
            Color inner = Hex("#E8FFB8"), outer = Hex("#B6FF3A"), halo = Hex("#3A7A10");
            var random = new System.Random(seed);
            var frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                var pixels = new Color32[width * height];
                for (int b = 0; b < 2; b++)
                {
                    float y = height / 2f;
                    for (int x = 0; x < width; x++)
                    {
                        if (x % 4 == 0) y += (float)(random.NextDouble() - 0.5) * (b == 0 ? 5f : 7f);
                        float pin = Mathf.Min(x, width - 1 - x) / (width * 0.2f);
                        float row = Mathf.Lerp(height / 2f, Mathf.Clamp(y, 3f, height - 4f), Mathf.Clamp01(pin));
                        for (int dy = -3; dy <= 3; dy++)
                        {
                            int py = Mathf.RoundToInt(row) + dy;
                            if (py < 0 || py >= height) continue;
                            int ad = Mathf.Abs(dy), thick = b == 0 ? 1 : 0;
                            if (ad > thick + 2) continue;
                            Color c = ad == 0 && b == 0 ? Color.white : ad <= thick ? inner : ad <= thick + 1 ? outer : halo;
                            c.a = b == 1 ? 0.7f : ad <= thick + 1 ? 1f : 0.55f;
                            Color32 old = pixels[py * width + x];
                            if (old.a > 0 && c.a < old.a / 255f) continue;
                            pixels[py * width + x] = c;
                        }
                    }
                }
                frames[f] = Save("VFX", $"{name}_{f:00}", width, height, pixels, true);
            }
            return frames;
        }

        /// <summary>
        /// The Beacon's beam: a lime ray along x from its pivot (the lamp, at the left end), white in the middle,
        /// widening a little and fading towards its far end; the frames shimmer.
        /// </summary>
        public static Sprite[] BeaconRay(float length, float halfWidth, int frameCount, string name = "beacon_ray")
        {
            int w = Mathf.RoundToInt(length * PixelsPerUnit), h = Mathf.Max(8, Mathf.RoundToInt(halfWidth * 2.6f * PixelsPerUnit));
            var frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                var pixels = new Color32[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float along = x / (float)w, half = h / 2f * (0.55f + 0.45f * along);
                        float d = Mathf.Abs(y + 0.5f - h / 2f) / half;
                        if (d > 1f) continue;
                        float shimmer = 0.85f + 0.15f * Mathf.Sin(x * 0.35f - f * 1.6f);
                        Color c = d < 0.3f ? Color.white : d < 0.65f ? Hex("#E8FFB8") : Hex("#B6FF3A");
                        c.a = (d < 0.65f ? 1f : 0.6f) * shimmer * Mathf.Lerp(1f, 0.55f, along);
                        pixels[y * w + x] = c;
                    }
                frames[f] = Save("VFX", $"{name}_{f:00}", w, h, pixels, true, new Vector2(0f, 0.5f));
            }
            return frames;
        }

        /// <summary>The circle a Beacon's beam will sweep: a dashed orange rim like every other warning, a faint fill.</summary>
        public static Sprite BeaconReach(float radius, string name = "warning_beacon_reach")
        {
            int size = Mathf.RoundToInt(radius * 2f * PixelsPerUnit);
            Color edge = Hex("#FF7A1E");
            return Paint(name, size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), outer = size / 2f;
                if (r > outer) return Color.clear;
                Color c = edge;
                float turn = Mathf.Repeat(Mathf.Atan2(y, x) * Mathf.Rad2Deg, 360f);
                if (r > outer - 4f) c.a = Mathf.Repeat(turn, 6f) < 3.5f ? 0.85f : 0.2f;
                else c.a = 0.05f;
                return c;
            }, "VFX");
        }

        /// <summary>A Comet's burning patch: a ragged lime-white electric flame, different in each looping frame.</summary>
        public static Sprite[] EmberFlame(int size, int frameCount)
        {
            var frames = new Sprite[frameCount];
            var random = new System.Random(36);
            for (int f = 0; f < frameCount; f++)
            {
                float[] lobes = new float[7];
                for (int i = 0; i < lobes.Length; i++) lobes[i] = 0.7f + (float)random.NextDouble() * 0.3f;
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float dx = x + 0.5f - size / 2f, dy = y + 0.5f - size / 2f;
                        float turn = Mathf.Repeat(Mathf.Atan2(dy, dx) / (2f * Mathf.PI), 1f) * lobes.Length;
                        int a = (int)turn % lobes.Length, b = (a + 1) % lobes.Length;
                        float edge = Mathf.Lerp(lobes[a], lobes[b], turn - (int)turn) * size / 2f;
                        float r = Mathf.Sqrt(dx * dx + dy * dy) / edge;
                        if (r > 1f) continue;
                        Color c = r < 0.3f ? Color.white : r < 0.6f ? Hex("#E8FFB8") : r < 0.85f ? Hex("#B6FF3A") : Hex("#4F9A18");
                        c.a = r < 0.85f ? 0.95f : 0.6f;
                        pixels[y * size + x] = c;
                    }
                frames[f] = Save("VFX", $"ember_{f:00}", size, size, pixels);
            }
            return frames;
        }

        /// <summary>
        /// A golden port on the planet opening for a launch, <paramref name="frameCount"/> frames of
        /// <paramref name="size"/> px: the rim lights and the core charges, a white flare with turning spokes and a
        /// gold-and-lime ring of light spreading out, then it fades. The port's own rim sits at
        /// <paramref name="rim"/> of the half-size, so the ring spreads past it.
        /// </summary>
        public static Sprite[] PortOpening(int size, int frameCount, float rim)
        {
            Color white = Color.white, pale = Hex("#FFF1B8"), gold = Hex("#FFC23A"), deep = Hex("#FF9A1A"),
                lime = Hex("#B6FF3A");
            // Pixel-art alpha: a few hard steps, no smooth gradients.
            static float Step(float a) => a >= 0.85f ? 1f : a >= 0.55f ? 0.75f : a >= 0.3f ? 0.5f : a >= 0.1f ? 0.25f : 0f;

            var frames = new Sprite[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                float t = (f + 0.5f) / frameCount;
                float charge = Mathf.Clamp01(t / 0.3f);                    // 0..1 over the first 30 %
                float flare = Mathf.Clamp01((t - 0.25f) / 0.3f);            // the flare builds and holds
                float fade = Mathf.Clamp01((t - 0.55f) / 0.45f);            // then everything fades
                float coreR = Mathf.Lerp(0.08f, rim * 0.9f, charge) * (1f - 0.6f * fade);
                float wave = Mathf.Lerp(rim, 1f, Mathf.Clamp01((t - 0.3f) / 0.6f));
                float spin = t * 1.6f;

                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float dx = (x + 0.5f - size / 2f) / (size / 2f), dy = (y + 0.5f - size / 2f) / (size / 2f);
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        if (r > 1f) continue;
                        Color c = Color.clear;

                        // The rim lighting up around the port.
                        float rimLight = Mathf.Abs(r - rim) < 0.05f ? Mathf.Lerp(0.3f, 1f, charge) * (1f - fade) : 0f;
                        if (rimLight > 0f) c = Over(c, gold, rimLight);

                        // Spokes of light turning out from the core while it flares.
                        if (flare > 0f && r > coreR && r < rim + 0.38f)
                        {
                            float turn = Mathf.Repeat(Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + spin, 1f) * 8f;
                            float across = Mathf.Abs(turn - Mathf.Round(turn));
                            float reach = 1f - (r - coreR) / (rim + 0.38f - coreR);
                            if (across < 0.07f + 0.05f * reach) c = Over(c, pale, flare * (1f - fade) * reach);
                        }

                        // The ring of light spreading out: lime at its leading edge, gold behind.
                        float ring = Mathf.Abs(r - wave);
                        if (t > 0.3f && ring < 0.06f)
                            c = Over(c, ring < 0.025f && r >= wave - 0.01f ? lime : gold, (1f - fade) * (ring < 0.03f ? 1f : 0.55f));

                        // The core: white middle, pale and gold rims, deep orange haze around it.
                        if (r < coreR) c = Over(c, r < coreR * 0.55f ? white : r < coreR * 0.8f ? pale : gold,
                            Mathf.Lerp(0.6f, 1f, charge) * (1f - fade * 0.8f));
                        else if (r < coreR + 0.12f) c = Over(c, deep, 0.45f * charge * (1f - fade));

                        c.a = Step(c.a);
                        pixels[y * size + x] = c;
                    }
                frames[f] = Save("VFX", $"port_opening_{f:00}", size, size, pixels);
            }
            return frames;
        }

        /// <summary><paramref name="top"/> over <paramref name="under"/> at <paramref name="alpha"/>.</summary>
        static Color Over(Color under, Color top, float alpha)
        {
            alpha = Mathf.Clamp01(alpha);
            float a = alpha + under.a * (1f - alpha);
            if (a <= 0f) return Color.clear;
            Color mixed = (top * alpha + under * under.a * (1f - alpha)) / a;
            mixed.a = a;
            return mixed;
        }

        /// <summary>The Herald's horn call: a thin gold ring, scaled up as it spreads.</summary>
        public static Sprite HornRing() => Paint("horn_ring", 256, 256, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 128f || r < 118f) return Color.clear;
            Color c = r > 124f ? Hex("#FFF1B8") : Hex("#FFC23A");
            c.a = 0.85f;
            return c;
        }, "VFX");

        /// <summary>
        /// The Herald's reach: a faint gold disc with a dashed rim, so it is clear which enemies it hastens. Drawn
        /// 4 units across; the horn scales it to its radius.
        /// </summary>
        public static Sprite HornReach() => Paint("horn_reach", 192, 192, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 96f) return Color.clear;
            Color c = Hex("#FFC23A");
            float turn = Mathf.Repeat(Mathf.Atan2(y, x) * Mathf.Rad2Deg, 360f);
            // A bright dashed rim with a white line inside it, so it stands out from the gold city below.
            if (r > 92f) c.a = Mathf.Repeat(turn, 10f) < 6f ? 0.9f : 0.2f;
            else if (r > 90f) return new Color(1f, 0.97f, 0.85f, 0.55f);
            else c.a = Mathf.Repeat(r, 24f) < 1.5f ? 0.1f : 0.07f;
            return c;
        }, "VFX");

        /// <summary>
        /// The Aegis's shield: a bubble of pale gold hexagons, brightest at its rim. Drawn
        /// <paramref name="radius"/> units around its middle. The Emperor's own is saved under its own name.
        /// </summary>
        public static Sprite AegisBubble(float radius, string name = "aegis_bubble")
        {
            int size = Mathf.RoundToInt(radius * 2f * PixelsPerUnit);
            const float cell = 7f;
            return Paint(name, size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), edge = size / 2f;
                if (r > edge) return Color.clear;
                // Hexagon grid: distance to the nearest cell centre on two offset rows.
                float rowH = cell * 1.732f;
                float best = float.MaxValue;
                for (int k = 0; k < 2; k++)
                {
                    float ox = k * cell, oy = k * rowH / 2f;
                    float cx = Mathf.Round((x - ox) / (cell * 2f)) * cell * 2f + ox;
                    float cy = Mathf.Round((y - oy) / rowH) * rowH + oy;
                    best = Mathf.Min(best, Mathf.Max(Mathf.Abs(x - cx) * 0.866f + Mathf.Abs(y - cy) * 0.5f,
                        Mathf.Abs(y - cy)));
                }
                bool line = best > cell * 0.78f;
                float rim = Mathf.InverseLerp(edge * 0.55f, edge, r);
                Color c = r > edge - 2.5f ? Hex("#FFF6D0") : line ? Hex("#FFD86A") : Hex("#FFC23A");
                c.a = r > edge - 2.5f ? 0.9f : line ? 0.25f + 0.45f * rim : 0.05f + 0.15f * rim;
                return c;
            }, "VFX");
        }

        /// <summary>
        /// A Halo's orb: bigger than a shot, a white-hot core in a lime ball with a dark rim and a soft lime corona, so a
        /// hanging ring of them reads at a glance.
        /// </summary>
        public static Sprite HaloOrb() => Paint("bullet_halo_orb", 26, 26, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 12.6f) return Color.clear;
            if (r > 9.6f)
            {
                Color corona = Hex("#B6FF3A");
                corona.a = Mathf.Lerp(0.45f, 0.05f, (r - 9.6f) / 3f);
                return corona;
            }
            if (r > 8.4f) return Hex("#102600");
            if (r > 6f) return Hex("#B6FF3A");
            if (r > 3.6f) return Hex("#E8FFB8");
            return Color.white;
        });

        /// <summary>
        /// A Hurler's shell: a heavy bronze slug with a lime-hot nose and a dark outline, pointing down its flight
        /// (pictures point up: Bullet.Steer turns them).
        /// </summary>
        public static Sprite HurlerShell() => Paint("bullet_hurler_shell", 14, 24, (x, y) =>
        {
            // x, y from the middle; the nose is at +y.
            float nx = x / 6.4f, ny = (y + 2f) / 9.6f;
            float body = nx * nx + (ny > 0f ? ny * ny * ny * ny : ny * ny);
            if (y > 9f || body > 1f) return Color.clear;
            if (body > 0.7f) return Hex("#1A1206");
            if (y > 3f) return y > 6f ? Color.white : Hex("#D8FF6A");
            if (y < -9f) return Hex("#B6FF3A");
            bool band = y > -3.5f && y < -1.5f;
            return band ? Hex("#6A4A1E") : x < -1.5f ? Hex("#E8C77A") : Hex("#B8904A");
        });

        // ---------------------------------------------------------------- Emperor Zharuun

        /// <summary>
        /// The Emperor's needle: a long thin lime dart with a white core and a dark rim, sharp at the front (+y; it is
        /// turned to its flight), so a fan of them reads as different from his round shots.
        /// </summary>
        public static Sprite EmperorNeedle() => Paint("bullet_emperor_needle", 10, 36, (x, y) =>
        {
            // Widest a third of the way back from the tip; a sharp point in front, a thin tail behind.
            float t = (y + 18f) / 36f;
            float half = t > 0.66f ? Mathf.Lerp(3.6f, 0.2f, (t - 0.66f) / 0.34f) : Mathf.Lerp(1f, 3.6f, t / 0.66f);
            float ax = Mathf.Abs(x);
            if (ax > half) return Color.clear;
            if (ax > half - 1.1f) return Hex("#102600");
            if (ax > half - 2.2f) return Hex("#B6FF3A");
            return t > 0.35f ? Color.white : Hex("#E8FFB8");
        });

        /// <summary>
        /// The bolts of his band broadsides: short lime darts pointing along their flight (+y; turned as they bend
        /// down), with a pale tail.
        /// </summary>
        public static Sprite EmperorBolt() => Paint("bullet_emperor_bolt", 14, 22, (x, y) =>
        {
            float nx = x / 6f, ny = y / 10.5f;
            float d = nx * nx + (ny > 0f ? ny * ny * ny * ny : ny * ny);
            if (d > 1f) return Color.clear;
            if (d > 0.68f) return Hex("#102600");
            if (y > 2f) return d < 0.3f ? Color.white : Hex("#E8FFB8");
            Color c = Hex("#B6FF3A");
            c.a = Mathf.Lerp(0.55f, 1f, (y + 10.5f) / 12.5f);
            return c;
        });

        /// <summary>
        /// An ember from his exhaust: a falling lime-and-white flame, its hot head at the bottom (it falls straight
        /// down, unturned) and its flickering tail streaming up. The head is the picture's middle, where its hitbox is.
        /// </summary>
        public static Sprite EmperorEmber() => Paint("bullet_emperor_ember", 18, 40, (x, y) =>
        {
            // Head: a disc in the middle; tail: a cone narrowing upwards with a little waver.
            float head = Mathf.Sqrt(x * x + y * y);
            float tailHalf = Mathf.Lerp(6.5f, 0.5f, Mathf.InverseLerp(0f, 19f, y));
            float waver = Mathf.Sin(y * 0.9f) * 0.8f;
            bool inTail = y > 0f && y < 19f && Mathf.Abs(x - waver) < tailHalf;
            if (head > 7.2f && !inTail) return Color.clear;
            if (head <= 7.2f)
            {
                if (head > 6f) return Hex("#102600");
                if (head > 3.8f) return Hex("#B6FF3A");
                return head > 2f ? Hex("#E8FFB8") : Color.white;
            }
            Color c = Mathf.Abs(x - waver) < tailHalf * 0.45f ? Hex("#E8FFB8") : Hex("#B6FF3A");
            c.a = Mathf.Lerp(0.95f, 0.15f, Mathf.InverseLerp(0f, 19f, y));
            return c;
        });
    }
}
