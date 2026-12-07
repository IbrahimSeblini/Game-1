using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Game.EditorTools.LevelBuilder;
using static Game.EditorTools.SectorOne;
using CloudLayer = Game.LevelDefinition.CloudLayer;
using Layer = Game.LevelDefinition.Layer;

namespace Game.EditorTools
{
    /// <summary>
    /// Sector 5's skies (owner: lots to see): the throne world far away, moons and floating cities behind, the fleet's
    /// structures passing by (about one every 15 seconds) and small orbital clutter drifting between them.
    /// Everything is dimmed: the orange shots and the pink saucers must stay the brightest things.
    /// </summary>
    public static partial class SectorFive
    {
        static readonly Color ThroneTint = new(0.86f, 0.84f, 0.94f);
        static readonly Color MoonTint = new(0.66f, 0.63f, 0.78f);
        static readonly Color CityTint = new(0.72f, 0.68f, 0.8f);
        static readonly Color StructureTint = new(0.68f, 0.64f, 0.8f);
        static readonly Color CarrierTint = new(0.54f, 0.5f, 0.66f);
        static readonly Color ClutterTint = new(0.62f, 0.6f, 0.76f);
        static readonly Color VioletNebula = new(0.5f, 0.35f, 0.85f);
        static readonly Color GoldNebula = new(0.65f, 0.48f, 0.22f);
        /// <summary>So slow that the throne world only creeps down a few units over a whole level.</summary>
        const float ThroneDrift = 0.008f;

        static Sprite Background(string name) => ProceduralArt.Load($"{Art}/Backgrounds/{name}.png");

        /// <summary>The pictures the Sector 5 skies are made of, loaded once per build.</summary>
        sealed class Skies
        {
            readonly DisplayConfig _display;
            readonly Stars _stars;
            public readonly Sprite Throne = Background("throne_world"), Dock = Background("frontier_dock"),
                Beacon = Background("frontier_beacon"), Carrier = Background("frontier_carrier"),
                Shipyard = Background("frontier_shipyard"), Gate = Background("frontier_gate"),
                CityA = Background("frontier_city_a"), CityB = Background("frontier_city_b"),
                Monument = Background("frontier_monument"), Wreck = Background("frontier_wreck");
            public readonly Sprite[] Moons = Enumerable.Range(0, 4).Select(i => Background($"frontier_moon_{i}")).ToArray();
            readonly Sprite[] _clutter = Enumerable.Range(0, 8).Select(i => Background($"frontier_prop_{i}")).ToArray();

            public Skies(DisplayConfig display)
            {
                _display = display;
                _stars = new Stars(display);
            }

            /// <summary>A moon or a city a long way off: slow, behind the structures.</summary>
            public Layer Far(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale,
                    sprite == CityA || sprite == CityB ? CityTint : MoonTint, FarRockOrder);

            /// <summary>One of the fleet's structures passing underneath.</summary>
            public Layer Near(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale, sprite == Carrier ? CarrierTint : StructureTint,
                    LandmarkOrder);

            /// <summary>The goal of the war, hanging far away: bigger each level (owner).</summary>
            Layer ThroneWorld(Vector2 at, float scale) => new()
            {
                sprite = Throne, start = at, speed = ThroneDrift, scale = scale, tint = ThroneTint,
                sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
            };

            /// <summary>Satellites, tanks and cargo pods turning slowly, and a few far rocks.</summary>
            CloudLayer Clutter(int count) => new()
            {
                sprites = _clutter, count = count, speed = 0.85f, alpha = 1f, sortingOrder = FarRockOrder,
                scaleRange = new Vector2(0.6f, 0.9f), tint = ClutterTint, spin = 5f, visibleFrom = 0f,
                visibleUntil = Forever, fadeTime = 5f
            };

            public void Apply(LevelDefinition level, Vector2 throne, float throneScale, int clutter, Gradient sky,
                IEnumerable<Layer> passing)
            {
                level.layers = new[] { _stars.Far, _stars.Near, ThroneWorld(throne, throneScale) }.Concat(passing)
                    .ToArray();
                level.clouds = new[]
                {
                    Nebula(3, 0.2f, VioletNebula, 0f),
                    Nebula(2, 0.12f, GoldNebula, 40f),
                    Rocks(Asteroids, false, 3, 0f, Forever, 5f),
                    Clutter(clutter)
                };
                level.sky = sky;
            }
        }

        static void Level21Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(3f, 6.2f), 0.58f, 7, Sky("#0B0716", "#0D0718", "#080510"), new[]
            {
                s.Far(s.Moons[0], -4.8f, -75f, 0.12f, 1.15f),
                s.Far(s.CityA, 4.4f, 20f, 0.32f, 1.45f),
                s.Far(s.Moons[2], -5.4f, 85f, 0.2f, 0.6f),
                s.Far(s.CityB, -4.2f, 150f, 0.32f, 1.45f),
                s.Far(s.Moons[1], 4.8f, 215f, 0.16f, 0.9f),
                s.Near(s.Beacon, -5.6f, -10f, 0.9f, 1f),
                s.Near(s.Shipyard, 3.8f, 4f, 0.85f, 1.7f),
                s.Near(s.Wreck, -4f, 22f, 0.8f, 1.4f),
                s.Near(s.Beacon, 5.4f, 38f, 0.9f, 1f),
                s.Near(s.Gate, -3.4f, 50f, 0.75f, 2f),
                s.Near(s.Dock, 4.6f, 68f, 0.9f, 1.4f),
                s.Near(s.Monument, -3.8f, 86f, 0.7f, 2.1f),
                s.Near(s.Carrier, 2.6f, 105f, 0.6f, 2f),
                s.Near(s.Shipyard, -4.2f, 134f, 0.85f, 1.5f),
                s.Near(s.Beacon, 5f, 148f, 0.9f, 1f),
                s.Near(s.Wreck, 3.8f, 160f, 0.8f, 1.6f),
                s.Near(s.Dock, -4.4f, 178f, 0.9f, 1.2f),
                s.Near(s.Gate, 3.6f, 195f, 0.75f, 1.8f),
                s.Near(s.Monument, 4f, 214f, 0.7f, 1.7f),
                s.Near(s.Beacon, -5.2f, 228f, 0.9f, 1f),
                s.Near(s.Carrier, -2.8f, 240f, 0.6f, 1.7f),
                s.Near(s.Shipyard, 4.2f, 266f, 0.85f, 1.4f)
            });

        /// <summary>Closer in: the throne world larger, and the saucer fleet's docks and yards all round.</summary>
        static void Level22Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(-2.8f, 6.2f), 0.66f, 9, Sky("#100820", "#0E0719", "#090510"), new[]
            {
                s.Far(s.Moons[1], 5f, -70f, 0.13f, 1f),
                s.Far(s.CityB, 4f, 30f, 0.32f, 1.45f),
                s.Far(s.Moons[0], -5.2f, 95f, 0.18f, 0.75f),
                s.Far(s.CityA, -4.4f, 165f, 0.32f, 1.45f),
                s.Far(s.Moons[2], 4.6f, 220f, 0.17f, 0.85f),
                s.Near(s.Dock, 4.4f, -12f, 0.9f, 1.8f),
                s.Near(s.Shipyard, -4f, 6f, 0.85f, 1.8f),
                s.Near(s.Beacon, 5.4f, 22f, 0.9f, 1.1f),
                s.Near(s.Carrier, -2.6f, 38f, 0.6f, 2.2f),
                s.Near(s.Dock, 4.8f, 66f, 0.9f, 1.3f),
                s.Near(s.Shipyard, 3.6f, 84f, 0.85f, 2f),
                s.Near(s.Dock, -4.6f, 100f, 0.9f, 1.5f),
                s.Near(s.Wreck, 4.2f, 118f, 0.8f, 1.3f),
                s.Near(s.Gate, -3.2f, 134f, 0.75f, 2.1f),
                s.Near(s.Beacon, -5.6f, 152f, 0.9f, 1.1f),
                s.Near(s.Shipyard, -3.8f, 166f, 0.85f, 1.6f),
                s.Near(s.Monument, 3.8f, 184f, 0.7f, 1.9f),
                s.Near(s.Dock, -4.2f, 202f, 0.9f, 1.8f),
                s.Near(s.Carrier, 2.8f, 216f, 0.6f, 1.9f),
                s.Near(s.Beacon, 5.2f, 244f, 0.9f, 1f),
                s.Near(s.Shipyard, -4.4f, 256f, 0.85f, 1.5f),
                s.Near(s.Dock, 4f, 272f, 0.9f, 1.4f)
            });

        /// <summary>Where an older fleet died: broken saucers everywhere, a dead gate, moons crowding in.</summary>
        static void Level23Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(2.6f, 6.2f), 0.74f, 11, Sky("#12081C", "#150818", "#0C050E"), new[]
            {
                s.Far(s.Moons[3], -5f, -70f, 0.13f, 1.05f),
                s.Far(s.CityA, 4.6f, 40f, 0.32f, 1.35f),
                s.Far(s.Moons[1], -4.6f, 80f, 0.2f, 0.7f),
                s.Far(s.Moons[0], 5f, 150f, 0.16f, 0.9f),
                s.Far(s.CityB, -4.4f, 195f, 0.32f, 1.35f),
                s.Near(s.Wreck, -4.2f, -14f, 0.85f, 1.7f),
                s.Near(s.Wreck, 3.8f, 6f, 0.8f, 1.2f),
                s.Near(s.Beacon, -5.4f, 20f, 0.9f, 1f),
                s.Near(s.Monument, 4f, 34f, 0.7f, 2f),
                s.Near(s.Wreck, -3.2f, 52f, 0.7f, 2.4f),
                s.Near(s.Gate, 3.6f, 74f, 0.75f, 1.6f),
                s.Near(s.Shipyard, -4.2f, 92f, 0.85f, 1.6f),
                s.Near(s.Wreck, 4.4f, 108f, 0.85f, 1.5f),
                s.Near(s.Carrier, -2.6f, 122f, 0.6f, 2f),
                s.Near(s.Beacon, 5.4f, 150f, 0.9f, 1f),
                s.Near(s.Wreck, 3.4f, 162f, 0.75f, 2f),
                s.Near(s.Monument, -3.8f, 180f, 0.7f, 1.8f),
                s.Near(s.Dock, 4.4f, 196f, 0.9f, 1.4f),
                s.Near(s.Wreck, -4.4f, 212f, 0.85f, 1.3f),
                s.Near(s.Gate, -3.2f, 232f, 0.75f, 2f),
                s.Near(s.Wreck, 3.6f, 250f, 0.8f, 1.8f),
                s.Near(s.Beacon, -5.2f, 268f, 0.9f, 1f)
            });

        /// <summary>The admiral's home port: carriers at anchor, yards, cities, the throne world looming.</summary>
        static void Level24Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(-2.4f, 6.4f), 0.82f, 12, Sky("#170A24", "#150920", "#0D0614"), new[]
            {
                s.Far(s.Moons[2], 5.2f, -75f, 0.13f, 1.1f),
                s.Far(s.CityB, -4.4f, -20f, 0.32f, 1.5f),
                s.Far(s.CityA, 4.4f, 70f, 0.32f, 1.5f),
                s.Far(s.Moons[3], -5.2f, 120f, 0.18f, 0.7f),
                s.Far(s.CityB, 4.2f, 180f, 0.32f, 1.4f),
                s.Near(s.Carrier, 2.8f, -20f, 0.6f, 2.1f),
                s.Near(s.Dock, -4.4f, 8f, 0.9f, 1.6f),
                s.Near(s.Beacon, 5.4f, 22f, 0.9f, 1.1f),
                s.Near(s.Shipyard, -3.8f, 36f, 0.85f, 1.9f),
                s.Near(s.Carrier, -2.8f, 56f, 0.6f, 1.6f),
                s.Near(s.Dock, 4.6f, 80f, 0.9f, 1.5f),
                s.Near(s.Monument, -3.8f, 96f, 0.7f, 2.2f),
                s.Near(s.Shipyard, 4f, 112f, 0.85f, 1.7f),
                s.Near(s.Gate, -3.4f, 130f, 0.75f, 1.9f),
                s.Near(s.Carrier, 2.4f, 146f, 0.55f, 2.4f),
                s.Near(s.Beacon, -5.6f, 176f, 0.9f, 1.1f),
                s.Near(s.Dock, -4.2f, 188f, 0.9f, 1.7f),
                s.Near(s.Monument, 3.8f, 204f, 0.7f, 2.3f),
                s.Near(s.Shipyard, -4f, 220f, 0.85f, 1.6f),
                s.Near(s.Carrier, -2.4f, 236f, 0.6f, 1.9f),
                s.Near(s.Gate, 3.6f, 258f, 0.75f, 2.1f),
                s.Near(s.Dock, 4.2f, 274f, 0.9f, 1.4f)
            });
    }
}
