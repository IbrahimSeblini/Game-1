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
    /// Sector 7's skies (owner: the golden and purple throne world as big as possible as we approach, because the
    /// Sector 8 fight is in its atmosphere). Levels 31 and 32 show the whole world, bigger each time; from level 33 the
    /// close view (owner's pick, S3) fills the screen, its cities and gold veins right below. Docks, shipyards and
    /// warships pass underneath, steel-blue and dimmed so the pink shots stay the brightest things.
    /// </summary>
    public static partial class SectorSeven
    {
        static readonly Color ThroneTint = new(0.84f, 0.82f, 0.94f);
        /// <summary>The close view is a whole picture behind everything: darker, so the battle reads over it.</summary>
        static readonly Color CloseTint = new(0.62f, 0.6f, 0.72f);
        static readonly Color PlanetTint = new(0.58f, 0.62f, 0.78f);
        static readonly Color StructureTint = new(0.6f, 0.66f, 0.82f);
        static readonly Color WarshipTint = new(0.48f, 0.53f, 0.68f);
        static readonly Color ClutterTint = new(0.56f, 0.6f, 0.76f);
        static readonly Color SteelNebula = new(0.3f, 0.45f, 0.8f);
        static readonly Color GoldNebula = new(0.62f, 0.46f, 0.2f);
        /// <summary>So slow that the throne world only creeps a few units over a whole level.</summary>
        const float PlanetDrift = 0.008f;
        /// <summary>A level's length, near enough: the close view starts this much above the top so it never shows its edge.</summary>
        const float LevelSeconds = 300f;

        static Sprite Background(string name) => ProceduralArt.Load($"{Art}/Backgrounds/{name}.png");

        /// <summary>The pictures the Sector 7 skies are made of, loaded once per build.</summary>
        sealed class Skies
        {
            readonly DisplayConfig _display;
            readonly Stars _stars;
            public readonly Sprite Throne = Background("throne_world"), Close = Background("throne_close"),
                Ringed = Background("planet_ringed"), Dock = Background("frontier_dock"),
                Shipyard = Background("frontier_shipyard"), Carrier = Background("frontier_carrier"),
                Gate = Background("frontier_gate"), Beacon = Background("frontier_beacon"),
                Warship = Background("dark_warship"), RailA = Background("moon_rail_a"), RailB = Background("moon_rail_b"),
                GiantA = Background("dark_giant_a"), GiantB = Background("dark_giant_b");
            public readonly Sprite[] Moons = Enumerable.Range(0, 4).Select(i => Background($"frontier_moon_{i}")).ToArray();
            readonly Sprite[] _clutter = Enumerable.Range(0, 8).Select(i => Background($"frontier_prop_{i}")).ToArray();

            public Skies(DisplayConfig display)
            {
                _display = display;
                _stars = new Stars(display);
            }

            /// <summary>A planet or moon a long way off: slow, behind the structures.</summary>
            public Layer Far(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale, PlanetTint, FarRockOrder);

            /// <summary>One of the Admiral's docks, yards or ships passing underneath.</summary>
            public Layer Near(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale,
                    sprite == Warship || sprite == Carrier ? WarshipTint : StructureTint, LandmarkOrder);

            /// <summary>Satellites, tanks and cargo pods turning slowly.</summary>
            CloudLayer Clutter(int count) => new()
            {
                sprites = _clutter, count = count, speed = 0.85f, alpha = 1f, sortingOrder = FarRockOrder,
                scaleRange = new Vector2(0.6f, 0.95f), tint = ClutterTint, spin = 5f, visibleFrom = 0f,
                visibleUntil = Forever, fadeTime = 5f
            };

            /// <summary>The whole throne world hanging ahead, at <paramref name="at"/>: levels 31 and 32.</summary>
            public void Apply(LevelDefinition level, Vector2 at, float scale, int clutter, Gradient sky,
                IEnumerable<Layer> passing)
            {
                var throne = new Layer
                {
                    sprite = Throne, start = at, speed = PlanetDrift, scale = scale, tint = ThroneTint,
                    sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
                };
                level.layers = new[] { _stars.Far, _stars.Near, throne }.Concat(passing).ToArray();
                level.clouds = new[]
                {
                    Nebula(3, 0.18f, SteelNebula, 0f),
                    Nebula(2, 0.12f, GoldNebula, 40f),
                    Rocks(Asteroids, false, 3, 0f, Forever, 5f),
                    Clutter(clutter)
                };
                level.sky = sky;
            }

            /// <summary>
            /// The close view filling the screen (levels 33 to 35): its top edge starts high enough above the screen
            /// that it never comes into sight as the picture creeps down; <paramref name="x"/> moves it sideways to
            /// show more of the world.
            /// </summary>
            public void ApplyClose(LevelDefinition level, float x, float scale, int clutter, Gradient sky,
                IEnumerable<Layer> passing)
            {
                float halfHeight = Close.bounds.extents.y * scale;
                float top = _display.WorldHeight / 2f + PlanetDrift * LevelSeconds;
                var close = new Layer
                {
                    sprite = Close, start = new Vector2(x, top - halfHeight), speed = PlanetDrift, scale = scale,
                    tint = CloseTint, sortingOrder = PlanetOrder, visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
                };
                // The picture has its own stars and covers the sky, so no star layers or nebulae behind it.
                level.layers = new[] { close }.Concat(passing).ToArray();
                level.clouds = new[] { Rocks(Asteroids, false, 3, 0f, Forever, 5f), Clutter(clutter) };
                level.sky = sky;
            }
        }

        /// <summary>The outer rings: the throne world ahead, larger than ever, a ringed giant and moons behind.</summary>
        static void Level31Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(2.2f, 7f), 1.6f, 12, Sky("#0A0820", "#0B0A22", "#060512"), new[]
            {
                s.Far(s.Ringed, -4.6f, -60f, 0.12f, 1.9f),
                s.Far(s.Moons[0], 5f, 25f, 0.2f, 1.1f),
                s.Far(s.GiantA, -4.8f, 80f, 0.12f, 1.6f),
                s.Far(s.Moons[2], 5.2f, 150f, 0.18f, 0.9f),
                s.Far(s.Ringed, -5f, 210f, 0.12f, 1.5f),
                s.Near(s.Beacon, -5.6f, -10f, 0.9f, 1.1f),
                s.Near(s.Dock, 4.4f, 6f, 0.9f, 1.6f),
                s.Near(s.RailA, -3.8f, 24f, 0.8f, 1.7f),
                s.Near(s.Warship, 3f, 42f, 0.6f, 2f),
                s.Near(s.Gate, -3.6f, 62f, 0.75f, 2f),
                s.Near(s.Beacon, 5.4f, 80f, 0.9f, 1f),
                s.Near(s.Shipyard, -4.2f, 96f, 0.85f, 1.7f),
                s.Near(s.Dock, 4.2f, 116f, 0.9f, 1.5f),
                s.Near(s.Carrier, -2.6f, 134f, 0.6f, 1.9f),
                s.Near(s.RailB, 4f, 160f, 0.8f, 1.6f),
                s.Near(s.Beacon, -5.4f, 178f, 0.9f, 1f),
                s.Near(s.Warship, 3.2f, 194f, 0.6f, 2.1f),
                s.Near(s.Dock, -4.4f, 214f, 0.9f, 1.6f),
                s.Near(s.Gate, 3.6f, 232f, 0.75f, 1.9f),
                s.Near(s.Shipyard, -4f, 252f, 0.85f, 1.6f),
                s.Near(s.RailA, 4.2f, 272f, 0.8f, 1.7f)
            });

        /// <summary>The shipyards: the throne world bigger still, yards and carriers at anchor below.</summary>
        static void Level32Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(-1.6f, 7.6f), 2f, 13, Sky("#0B0822", "#0C0A24", "#070513"), new[]
            {
                s.Far(s.GiantB, 4.8f, -60f, 0.12f, 1.8f),
                s.Far(s.Moons[1], -5f, 30f, 0.2f, 1.1f),
                s.Far(s.Ringed, 4.8f, 100f, 0.12f, 1.6f),
                s.Far(s.Moons[3], -5.2f, 180f, 0.18f, 0.9f),
                s.Near(s.Shipyard, 4.2f, -12f, 0.85f, 1.9f),
                s.Near(s.Carrier, -2.8f, 6f, 0.6f, 2.1f),
                s.Near(s.Dock, 4.4f, 26f, 0.9f, 1.7f),
                s.Near(s.Shipyard, -4.2f, 44f, 0.85f, 1.8f),
                s.Near(s.Warship, 3f, 62f, 0.6f, 2.1f),
                s.Near(s.RailA, -4f, 82f, 0.8f, 1.8f),
                s.Near(s.Shipyard, 4.4f, 100f, 0.85f, 1.7f),
                s.Near(s.Carrier, -3f, 118f, 0.6f, 2.2f),
                s.Near(s.Dock, 4.2f, 144f, 0.9f, 1.6f),
                s.Near(s.Beacon, -5.4f, 162f, 0.9f, 1.1f),
                s.Near(s.Shipyard, -4f, 178f, 0.85f, 1.9f),
                s.Near(s.Warship, 3.2f, 196f, 0.6f, 2f),
                s.Near(s.RailB, -4.2f, 216f, 0.8f, 1.7f),
                s.Near(s.Carrier, 3f, 234f, 0.6f, 2f),
                s.Near(s.Shipyard, -4.4f, 258f, 0.85f, 1.8f),
                s.Near(s.Dock, 4.2f, 276f, 0.9f, 1.6f)
            });

        /// <summary>The cargo lanes: the throne world now fills the screen below the lanes.</summary>
        static void Level33Scenery(LevelDefinition level, Skies s) =>
            s.ApplyClose(level, -0.6f, 2.06f, 12, Sky("#070512", "#070512", "#070512"), new[]
            {
                s.Near(s.Dock, -4.4f, -10f, 0.9f, 1.7f),
                s.Near(s.RailA, 4.2f, 10f, 0.8f, 1.8f),
                s.Near(s.Beacon, -5.4f, 30f, 0.9f, 1.1f),
                s.Near(s.Dock, 4.4f, 46f, 0.9f, 1.6f),
                s.Near(s.Warship, -3f, 64f, 0.6f, 2f),
                s.Near(s.RailB, 4f, 86f, 0.8f, 1.7f),
                s.Near(s.Gate, -3.6f, 104f, 0.75f, 2f),
                s.Near(s.Dock, 4.2f, 124f, 0.9f, 1.7f),
                s.Near(s.Beacon, -5.4f, 142f, 0.9f, 1f),
                s.Near(s.RailA, -4f, 158f, 0.8f, 1.8f),
                s.Near(s.Carrier, 3f, 176f, 0.6f, 2f),
                s.Near(s.Dock, -4.4f, 202f, 0.9f, 1.6f),
                s.Near(s.RailB, 4.2f, 220f, 0.8f, 1.7f),
                s.Near(s.Gate, -3.6f, 238f, 0.75f, 1.9f),
                s.Near(s.Dock, 4.4f, 258f, 0.9f, 1.7f),
                s.Near(s.Beacon, -5.4f, 276f, 0.9f, 1.1f)
            });

        /// <summary>The labyrinth docks: closer still, docks and rails crowding the lanes.</summary>
        static void Level34Scenery(LevelDefinition level, Skies s) =>
            s.ApplyClose(level, -1.6f, 2.35f, 14, Sky("#070512", "#070512", "#070512"), new[]
            {
                s.Near(s.RailA, -4.2f, -10f, 0.8f, 1.9f),
                s.Near(s.Dock, 4.4f, 6f, 0.9f, 1.8f),
                s.Near(s.Shipyard, -4.2f, 22f, 0.85f, 1.8f),
                s.Near(s.RailB, 4.2f, 40f, 0.8f, 1.8f),
                s.Near(s.Dock, -4.4f, 56f, 0.9f, 1.7f),
                s.Near(s.Warship, 3f, 74f, 0.6f, 2.1f),
                s.Near(s.RailA, -4f, 94f, 0.8f, 1.9f),
                s.Near(s.Dock, 4.4f, 110f, 0.9f, 1.8f),
                s.Near(s.Shipyard, -4.2f, 128f, 0.85f, 1.7f),
                s.Near(s.Gate, 3.6f, 146f, 0.75f, 2f),
                s.Near(s.RailB, -4.2f, 164f, 0.8f, 1.8f),
                s.Near(s.Dock, 4.4f, 180f, 0.9f, 1.7f),
                s.Near(s.Carrier, -3f, 198f, 0.6f, 2.1f),
                s.Near(s.RailA, 4.2f, 222f, 0.8f, 1.8f),
                s.Near(s.Dock, -4.4f, 238f, 0.9f, 1.8f),
                s.Near(s.Shipyard, 4.2f, 256f, 0.85f, 1.7f),
                s.Near(s.RailB, -4.2f, 274f, 0.8f, 1.8f)
            });

        /// <summary>Admiral Minos's own sky: his throne world closest of all, filling the screen behind him.</summary>
        static void Level35Scenery(LevelDefinition level, Skies s) =>
            s.ApplyClose(level, -0.4f, 2.65f, 10, Sky("#070512", "#070512", "#070512"), new[]
            {
                s.Near(s.Dock, -4.4f, -10f, 0.9f, 1.8f),
                s.Near(s.RailA, 4.2f, 8f, 0.8f, 1.9f),
                s.Near(s.Shipyard, -4.2f, 26f, 0.85f, 1.8f),
                s.Near(s.Warship, 3f, 44f, 0.6f, 2.1f),
                s.Near(s.Gate, -3.6f, 62f, 0.75f, 2f),
                s.Near(s.Dock, 4.4f, 80f, 0.9f, 1.8f),
                s.Near(s.Carrier, -3f, 98f, 0.6f, 2.1f),
                s.Near(s.RailB, 4.2f, 118f, 0.8f, 1.8f),
                s.Near(s.Beacon, -5.4f, 136f, 0.9f, 1.1f)
            });
    }
}
