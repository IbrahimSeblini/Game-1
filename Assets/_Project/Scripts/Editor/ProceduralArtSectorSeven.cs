using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Sector 7's drawn effects: Admiral Minos's pink shot, whips, the searchlight, the torch, fields and roars.</summary>
    public static partial class ProceduralArt
    {
        /// <summary>
        /// Admiral Minos's shot: hot pink with a white core and a dark rim, the size of the saucer shot. Rosier than the
        /// first sectors' magenta shot, so the two never look alike.
        /// </summary>
        public static Sprite MinosBullet() => Paint("bullet_minos", 16, 16, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 7.6f) return Color.clear;
            if (r > 6.4f) return Hex("#2A0414");
            if (r > 4.4f) return Hex("#FF3F8E");
            return r > 2.8f ? Hex("#FFB3D2") : Color.white;
        });

        /// <summary>
        /// The Lasher's whip: a bone-white tendril, wavy and thinning to a point, <paramref name="length"/> units long
        /// along x. The pivot is at its root (left end).
        /// </summary>
        public static Sprite WhipTendril(string name, float length, float width)
        {
            int w = Mathf.RoundToInt(length * PixelsPerUnit), h = Mathf.Max(6, Mathf.RoundToInt(width * PixelsPerUnit));
            return Paint(name, w, h, (x, y) =>
            {
                float along = (x + w / 2f) / w;
                float wave = Mathf.Sin(along * 5f * Mathf.PI) * h * 0.18f * along;
                float half = h * 0.42f * (1f - along * 0.75f);
                float d = Mathf.Abs(y - wave);
                if (d > half) return Color.clear;
                if (d > half - 1.2f) return Hex("#3A2A2A");
                return d < half * 0.35f ? Hex("#FFF4E6") : Hex("#D8CBB8");
            }, pivot: new Vector2(0f, 0.5f));
        }

        /// <summary>
        /// The Watcher's searchlight: a white cone (tinted by the light's mood), pivot at the lamp, pointing down,
        /// brightest along the middle and fading towards its far end.
        /// </summary>
        public static Sprite LightCone(float halfAngle, float length)
        {
            float halfWidth = length * Mathf.Tan(halfAngle * Mathf.Deg2Rad);
            int w = Mathf.RoundToInt(halfWidth * 2f * PixelsPerUnit), h = Mathf.RoundToInt(length * PixelsPerUnit);
            return Paint("light_cone", w, h, (x, y) =>
            {
                float fromLamp = h / 2f - y, edge = fromLamp * (w / 2f) / h;
                if (Mathf.Abs(x) > edge) return Color.clear;
                float across = edge > 0.01f ? Mathf.Abs(x) / edge : 0f;
                float fade = 1f - fromLamp / h;
                var c = Color.white;
                c.a = Mathf.Clamp01((across > 0.9f ? 0.9f : 0.55f - across * 0.3f) * (0.35f + 0.65f * fade));
                return c;
            }, "VFX", pivot: new Vector2(0.5f, 1f));
        }

        /// <summary>
        /// The Welder's torch flame: white-blue at the nozzle, orange and ragged further out, pointing down from its pivot.
        /// </summary>
        public static Sprite FlameCone(float halfWidth, float length)
        {
            int w = Mathf.RoundToInt(halfWidth * 2f * PixelsPerUnit), h = Mathf.RoundToInt(length * PixelsPerUnit);
            return Paint("flame_cone", w, h, (x, y) =>
            {
                float fromNozzle = (h / 2f - y) / h;
                float ragged = Mathf.Sin(fromNozzle * 37f + x * 0.4f) * 0.08f;
                float edge = (w / 2f) * Mathf.Clamp01(0.15f + fromNozzle * 0.95f + ragged);
                float across = Mathf.Abs(x) / Mathf.Max(1f, edge);
                if (across > 1f) return Color.clear;
                Color c = fromNozzle < 0.18f
                    ? Color.Lerp(Color.white, Hex("#7FD8FF"), fromNozzle / 0.18f)
                    : across < 0.45f ? Hex("#FFE07A") : across < 0.8f ? Hex("#FF8A2A") : Hex("#C8361A");
                c.a = across > 0.8f ? 0.75f : 0.95f;
                return c;
            }, "VFX", pivot: new Vector2(0.5f, 1f));
        }

        /// <summary>The Lodestone's field: a faint disc in a rim of red and blue arcs, so its edge is easy to judge.</summary>
        public static Sprite MagnetCircle(float radius)
        {
            int size = Mathf.RoundToInt(radius * 2f * PixelsPerUnit);
            return Paint("magnet_circle", size, size, (x, y) =>
            {
                float r = Mathf.Sqrt(x * x + y * y), edge = size / 2f;
                if (r > edge) return Color.clear;
                float turn = Mathf.Repeat(Mathf.Atan2(y, x) * Mathf.Rad2Deg, 360f);
                Color c = Mathf.Repeat(turn, 60f) < 30f ? Hex("#FF4A4A") : Hex("#4A8CFF");
                if (r > edge - 4f) c.a = Mathf.Repeat(turn, 30f) < 22f ? 0.6f : 0.1f;
                else c.a = Mathf.Repeat(r, 30f) < 2.5f ? 0.14f : 0.05f;
                return c;
            }, "VFX");
        }

        /// <summary>The Bellower's roar: a thin pale ring, scaled up as it spreads.</summary>
        public static Sprite RoarRing() => Paint("roar_ring", 256, 256, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            if (r > 128f || r < 120f) return Color.clear;
            Color c = r > 125f ? Hex("#FFE9C8") : Hex("#FFB070");
            c.a = 0.8f;
            return c;
        }, "VFX");

        // Admiral Minos's tentacle colours, taken from his picture (concept R1).
        const string MinosLight = "#4CBB82", MinosMid = "#318F67", MinosDark = "#1C6851", MinosRim = "#243D3B";

        /// <summary>
        /// One length of Admiral Minos's lashing tentacle, along x, tiled as long as it reaches: his tentacles' greens in
        /// bands, light on top, a ring every length so it reads as moving. Drawn at his size (his pixels).
        /// </summary>
        public static Sprite MinosTentacleTile() => Paint("minos_tentacle_tile", 16, 14, (x, y) =>
        {
            if (Mathf.Abs(y) > 6.5f) return Hex(MinosRim);
            bool ring = x > 5.5f;
            if (y > 3.5f) return ring ? Hex(MinosMid) : Hex(MinosLight);
            if (y > 0f) return ring ? Hex(MinosDark) : Hex(MinosMid);
            // Pale suckers along its underside.
            if (y < -2f && y > -5f && Mathf.Abs(x + 2f) < 2f) return Hex("#9FE0B8");
            return y < -4f ? Hex(MinosDark) : Hex(MinosMid);
        }, fullRect: true);

        /// <summary>The end of his lashing tentacle: the tile's bands narrowing to a curled point, pivot at its root.</summary>
        public static Sprite MinosTentacleTip() => Paint("minos_tentacle_tip", 20, 14, (x, y) =>
        {
            float along = (x + 10f) / 20f;
            float bend = along * along * 3f;
            float half = 7f * (1f - along * along * 0.85f);
            float d = y - bend;
            if (Mathf.Abs(d) > half) return Color.clear;
            if (Mathf.Abs(d) > half - 1f) return Hex(MinosRim);
            return d > half * 0.35f ? Hex(MinosLight) : d > -half * 0.2f ? Hex(MinosMid) : Hex(MinosDark);
        }, pivot: new Vector2(0f, 0.5f));

        /// <summary>
        /// Lightning between his horns while his eye beam charges: pink-white bolts across <paramref name="width"/>
        /// pixels (his pixels), a few frames that loop.
        /// </summary>
        public static Sprite[] MinosLightning(int width, int height, int frameCount, int seed)
        {
            Color core = Color.white, inner = Hex("#FFC6E2"), outer = Hex("#FF3F8E"), halo = Hex("#8A1A5A");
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
                        if (x % 4 == 0) y += (float)(random.NextDouble() - 0.5) * 6f;
                        // Pinned to the horn tips at both ends.
                        float pin = Mathf.Min(x, width - 1 - x) / (width * 0.25f);
                        float row = Mathf.Lerp(height / 2f, Mathf.Clamp(y, 3f, height - 4f), Mathf.Clamp01(pin));
                        for (int dy = -3; dy <= 3; dy++)
                        {
                            int py = Mathf.RoundToInt(row) + dy;
                            if (py < 0 || py >= height) continue;
                            int ad = Mathf.Abs(dy);
                            int thick = b == 0 ? 1 : 0;
                            Color c = ad == 0 ? core :ad <= thick + 1 ? inner : ad <= thick + 2 ? outer : halo;
                            c.a = ad <= thick + 2 ? 1f : 0.5f;
                            Color32 old = pixels[py * width + x];
                            if (old.a > 0 && c.a < old.a / 255f) continue;
                            pixels[py * width + x] = c;
                        }
                    }
                }
                frames[f] = Save("VFX", $"minos_lightning_{f:00}", width, height, pixels);
            }
            return frames;
        }
    }
}
