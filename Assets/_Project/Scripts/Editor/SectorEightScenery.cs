using System.Linq;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using CloudLayer = Game.LevelDefinition.CloudLayer;
using Layer = Game.LevelDefinition.Layer;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 8's skies: inside the throne world's atmosphere (owner's pick, sky_b2: violet storm clouds over the gold
    /// circuits of the palace city). The picture fills the screen and creeps down; violet storm clouds drift past at
    /// two depths and the Emperor's warships cross far below, all dimmed so the lime shots stay the brightest things.
    /// </summary>
    public static partial class SectorEight
    {
        /// <summary>The sky is a whole picture behind everything: darker, so the battle reads over its gold.</summary>
        static readonly Color SkyTint = new(0.56f, 0.54f, 0.66f);
        static readonly Color FarCloudTint = new(0.55f, 0.52f, 0.68f);
        static readonly Color NearCloudTint = new(0.7f, 0.68f, 0.84f);
        /// <summary>Hazy with distance (see-through), so they never read as enemies.</summary>
        static readonly Color FleetTint = new(0.5f, 0.48f, 0.68f, 0.55f);
        /// <summary>Under the ships' shadows, so the shadows fall on the near clouds.</summary>
        const int NearCloudOrder = ShadowOrder - 2;

        static Sprite Background(string name) => ProceduralArt.Load($"{Art}/Backgrounds/{name}.png");

        /// <summary>The pictures the Sector 8 skies are made of, loaded once per build.</summary>
        sealed class Skies
        {
            readonly DisplayConfig _display;
            /// <summary>The throne world's surface, painted as one long strip whose ends join.</summary>
            readonly Sprite _surface = Background("throne_surface");
            readonly Sprite[] _clouds = Enumerable.Range(0, 4).Select(i => Background($"throne_cloud_{i}")).ToArray();
            public readonly Sprite Warship = Background("dark_warship"), Carrier = Background("frontier_carrier");
            readonly SurfacePortsConfig _ports;

            public Skies(DisplayConfig display)
            {
                _display = display;
                _ports = Ports(_surface);
            }

            /// <summary>One of the Emperor's warships crossing far below, under the far clouds.</summary>
            public Layer Fleet(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale, FleetTint, FarRockOrder - 1);

            CloudLayer Clouds(int count, float speed, float alpha, int order, Vector2 scale, Color tint) => new()
            {
                sprites = _clouds, count = count, speed = speed, alpha = alpha, sortingOrder = order,
                scaleRange = scale, tint = tint, spin = 0f, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 4f
            };

            /// <summary>
            /// The surface filling the screen and scrolling past underneath (owner: we fly in the atmosphere, so the
            /// ground must be seen moving): one long strip that loops without a seam. <paramref name="x"/> moves it
            /// sideways to show another part of the city.
            /// </summary>
            public void Apply(LevelDefinition level, float x, float scale, float speed, int farClouds, int nearClouds,
                Layer[] fleet)
            {
                var surface = new Layer
                {
                    sprite = _surface, repeat = true, start = new Vector2(x, 0f), speed = speed, scale = scale,
                    tint = SkyTint, sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
                };
                level.layers = new[] { surface }.Concat(fleet).ToArray();
                level.ports = _ports;
                // Further up, nearer the ship, so faster than the ground.
                level.clouds = new[]
                {
                    Clouds(farClouds, speed * 1.6f, 0.8f, FarRockOrder, new Vector2(0.9f, 1.4f), FarCloudTint),
                    Clouds(nearClouds, speed * 3.4f, 0.5f, NearCloudOrder, new Vector2(1.3f, 1.7f), NearCloudTint)
                };
                level.sky = Sky("#0E0820", "#0E0820", "#0E0820");
            }
        }

        /// <summary>
        /// The golden circles on the throne world's surface that the Guard rises from (owner: half the Sector 8 ships
        /// come from the planet): x, y in pixels from the strip's top left, radius in pixels, measured on
        /// throne_surface.png. Spaced closer than a screen, so one is always in sight.
        /// </summary>
        static readonly Vector3[] ThronePorts =
        {
            new(289, 310, 10), new(104, 470, 20), new(276, 465, 20),       // citadel landing pads
            new(291, 727, 38), new(99, 755, 38),                            // reactor rings
            new(186, 1222, 30),                                             // the launch well in the terraces
            new(192, 1545, 40), new(79, 1545, 16), new(304, 1545, 16),      // sun emblem and its orbs
            new(192, 1655, 22),
            new(299, 1950, 20), new(99, 1960, 20), new(112, 2072, 15),      // gold discs in the circuit city
            new(74, 2320, 18), new(192, 2365, 36),                          // the great disc
            new(159, 2720, 18), new(99, 2955, 14), new(219, 3055, 18),      // web district orbs
            new(92, 3125, 18)
        };

        static SurfacePortsConfig Ports(Sprite surface)
        {
            var config = Data<SurfacePortsConfig>("ThronePorts", c =>
            {
                c.maxX = 6.3f; c.edgeMargin = 1.5f; c.preferAbove = -3f; c.preferBelow = 7f; c.bandWeight = 3f;
                c.frameTime = 0.07f; c.openingScale = 2.4f; c.sharedWithin = 0.6f; c.prewarm = 8;
            });
            // Tied to the picture, not balance: rewritten on every build.
            config.surface = surface;
            config.ports = ThronePorts;
            config.sortingOrder = PlanetOrder + 1;
            config.opening = ProceduralArt.PortOpening(96, 12, 1f / config.openingScale);
            UnityEditor.EditorUtility.SetDirty(config);
            return config;
        }

        /// <summary>The storm gate: the palace city far below, storm clouds rolling past, the fleet on patrol.</summary>
        static void Level36Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, 0f, 2.1f, 1.3f, 4, 2, new[]
            {
                s.Fleet(s.Warship, 3.4f, 20f, 1.65f, 1.6f),
                s.Fleet(s.Carrier, -3f, 80f, 1.6f, 1.7f),
                s.Fleet(s.Warship, -3.6f, 150f, 1.65f, 1.5f),
                s.Fleet(s.Carrier, 3.2f, 215f, 1.6f, 1.6f),
                s.Fleet(s.Warship, 3f, 270f, 1.65f, 1.7f)
            });

        /// <summary>The palace skies: lower over the city (faster ground), the other side of it, more of the fleet.</summary>
        static void Level37Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, -0.8f, 2.2f, 1.5f, 4, 3, new[]
            {
                s.Fleet(s.Carrier, -3.2f, 10f, 1.85f, 1.7f),
                s.Fleet(s.Warship, 3.4f, 60f, 1.9f, 1.6f),
                s.Fleet(s.Warship, -3.4f, 120f, 1.9f, 1.5f),
                s.Fleet(s.Carrier, 3f, 175f, 1.85f, 1.7f),
                s.Fleet(s.Warship, -3f, 230f, 1.9f, 1.6f),
                s.Fleet(s.Carrier, 3.2f, 280f, 1.85f, 1.6f)
            });

        /// <summary>The golden avenues: lower still, the ground rushing by, the fleet in close formation.</summary>
        static void Level38Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, 0.7f, 2.3f, 1.7f, 5, 3, new[]
            {
                s.Fleet(s.Warship, -3.4f, 15f, 2.1f, 1.6f),
                s.Fleet(s.Warship, 3.2f, 50f, 2.1f, 1.5f),
                s.Fleet(s.Carrier, -3f, 105f, 2.05f, 1.7f),
                s.Fleet(s.Warship, 3.4f, 160f, 2.1f, 1.6f),
                s.Fleet(s.Carrier, 3f, 215f, 2.05f, 1.6f),
                s.Fleet(s.Warship, -3.2f, 265f, 2.1f, 1.7f)
            });

        /// <summary>The throne approach: skimming the city, the whole home fleet gathered under the storm.</summary>
        static void Level39Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, -0.4f, 2.4f, 1.9f, 5, 4, new[]
            {
                s.Fleet(s.Carrier, 3.2f, 10f, 2.3f, 1.7f),
                s.Fleet(s.Warship, -3.4f, 45f, 2.35f, 1.6f),
                s.Fleet(s.Warship, 3.4f, 90f, 2.35f, 1.5f),
                s.Fleet(s.Carrier, -3f, 140f, 2.3f, 1.7f),
                s.Fleet(s.Warship, 3f, 185f, 2.35f, 1.6f),
                s.Fleet(s.Carrier, -3.2f, 235f, 2.3f, 1.6f),
                s.Fleet(s.Warship, 3.4f, 280f, 2.35f, 1.7f)
            });

        /// <summary>
        /// The throne: over the palace itself, the home fleet streaming past until the Emperor comes; then only the
        /// storm and the city below.
        /// </summary>
        static void Level40Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, -0.4f, 2.4f, 2f, 5, 4, new[]
            {
                s.Fleet(s.Warship, -3.2f, 8f, 2.45f, 1.6f),
                s.Fleet(s.Carrier, 3.2f, 40f, 2.4f, 1.7f),
                s.Fleet(s.Warship, -3.4f, 80f, 2.45f, 1.5f),
                s.Fleet(s.Carrier, 3f, 115f, 2.4f, 1.6f)
            });
    }
}
