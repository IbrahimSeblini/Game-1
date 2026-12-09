using UnityEngine;

namespace Game
{
    /// <summary>Where a level's ground ports are on screen at a level time, and which one a launch rises from.</summary>
    public static class SurfacePorts
    {
        public struct Port
        {
            /// <summary>World position of the port's centre.</summary>
            public Vector2 Position;
            /// <summary>How the port moves with the ground, units per second.</summary>
            public Vector2 Drift;
            /// <summary>Port radius in world units.</summary>
            public float Radius;
        }

        /// <summary>
        /// The port a launch arriving at <paramref name="x"/> should rise from at level <paramref name="time"/>: the
        /// closest across, among those on screen, preferring ports in the middle of the screen. False if the level has
        /// no ground ports or none is on screen.
        /// </summary>
        public static bool TryFind(LevelDefinition level, float worldHeight, float time, float x, out Port port)
        {
            port = default;
            SurfacePortsConfig config = level.ports;
            if (config == null || config.surface == null) return false;
            int index = System.Array.FindIndex(level.layers, l => l.sprite == config.surface && l.repeat);
            if (index < 0) return false;

            LevelDefinition.Layer layer = level.layers[index];
            Sprite sprite = config.surface;
            float unit = layer.scale / sprite.pixelsPerUnit;
            float height = sprite.bounds.size.y * layer.scale;
            float firstCopy = ScrollingBackdrop.RepeatY(layer.speed * time, height, worldHeight);
            float top = worldHeight / 2f - config.edgeMargin, bottom = -top;
            float rows = sprite.rect.height;
            Vector2 pivot = sprite.pivot; // pixels from the bottom left

            float best = float.MaxValue;
            foreach (Vector3 p in config.ports)
            {
                float px = layer.start.x + (p.x - pivot.x) * unit;
                if (Mathf.Abs(px) > config.maxX) continue;
                float local = (rows - p.y - pivot.y) * unit;
                // The screen is shorter than the picture, so a port is on screen in at most one of the two copies.
                for (int copy = 0; copy < 2; copy++)
                {
                    float py = firstCopy + local + copy * height;
                    if (py > top || py < bottom) continue;
                    float outside = Mathf.Max(0f, config.preferAbove - py) + Mathf.Max(0f, py - config.preferBelow);
                    float score = Mathf.Abs(px - x) + outside * config.bandWeight;
                    if (score >= best) continue;
                    best = score;
                    port = new Port
                    {
                        Position = new Vector2(px, py), Drift = Vector2.down * layer.speed, Radius = p.z * unit
                    };
                }
            }
            return best < float.MaxValue;
        }
    }
}
