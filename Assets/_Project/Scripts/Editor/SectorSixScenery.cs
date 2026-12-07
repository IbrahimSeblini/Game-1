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
    /// Sector 6's skies (owner: the throne world closer than in Sector 5 and bigger each level, more planets and
    /// clutter): the black Dark Moon underneath, gas giants and ice moons behind, Goda Goda's forts, rails, warships
    /// and radar passing by, and orbital clutter between them. Dimmed so the red shots stay the brightest things.
    /// </summary>
    public static partial class SectorSix
    {
        static readonly Color ThroneTint = new(0.86f, 0.84f, 0.94f);
        static readonly Color DarkMoonTint = new(0.9f, 0.92f, 1f);
        /// <summary>The big launch hatch on the Dark Moon's picture, from its centre, in units at scale 1.</summary>
        static readonly Vector2 LaunchHatch = new Vector2(-63f, 111f) / ProceduralArt.PixelsPerUnit;
        static readonly Color PlanetTint = new(0.62f, 0.64f, 0.78f);
        static readonly Color StructureTint = new(0.64f, 0.67f, 0.8f);
        static readonly Color WarshipTint = new(0.5f, 0.53f, 0.66f);
        static readonly Color ClutterTint = new(0.58f, 0.6f, 0.74f);
        static readonly Color BlueNebula = new(0.3f, 0.42f, 0.85f);
        static readonly Color RedNebula = new(0.6f, 0.2f, 0.25f);
        /// <summary>So slow that the throne world and the Dark Moon only creep a few units over a whole level.</summary>
        const float PlanetDrift = 0.008f;

        static Sprite Background(string name) => ProceduralArt.Load($"{Art}/Backgrounds/{name}.png");

        /// <summary>The pictures the Sector 6 skies are made of, loaded once per build.</summary>
        sealed class Skies
        {
            readonly DisplayConfig _display;
            readonly Stars _stars;
            public readonly Sprite Throne = Background("throne_world"), DarkMoon = Background("dark_moon"),
                FortA = Background("moon_fort_a"), FortB = Background("moon_fort_b"),
                RailA = Background("moon_rail_a"), RailB = Background("moon_rail_b"),
                GiantA = Background("dark_giant_a"), GiantB = Background("dark_giant_b"),
                Warship = Background("dark_warship"), Radar = Background("dark_radar");
            public readonly Sprite[] Ice = Enumerable.Range(0, 4).Select(i => Background($"dark_ice_{i}")).ToArray();
            readonly Sprite[] _clutter = Enumerable.Range(0, 6).Select(i => Background($"dark_prop_{i}")).ToArray();

            public Skies(DisplayConfig display)
            {
                _display = display;
                _stars = new Stars(display);
            }

            /// <summary>A gas giant or an ice moon a long way off: slow, behind the structures.</summary>
            public Layer Far(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale, PlanetTint, FarRockOrder);

            /// <summary>One of Goda Goda's structures passing underneath.</summary>
            public Layer Near(Sprite sprite, float x, float arrive, float speed, float scale) =>
                Landmark(sprite, _display, x, arrive, speed, scale, sprite == Warship ? WarshipTint : StructureTint,
                    LandmarkOrder);

            /// <summary>A planet hanging in place for the whole level.</summary>
            static Layer Hanging(Sprite sprite, Vector2 at, float scale, Color tint) => new()
            {
                sprite = sprite, start = at, speed = PlanetDrift, scale = scale, tint = tint, sortingOrder = PlanetOrder,
                visibleFrom = 0f, visibleUntil = Forever, fadeTime = 1f
            };

            /// <summary>Satellites, pods and rocks turning slowly.</summary>
            CloudLayer Clutter(int count) => new()
            {
                sprites = _clutter, count = count, speed = 0.85f, alpha = 1f, sortingOrder = FarRockOrder,
                scaleRange = new Vector2(0.6f, 0.95f), tint = ClutterTint, spin = 5f, visibleFrom = 0f,
                visibleUntil = Forever, fadeTime = 5f
            };

            /// <param name="throne">The throne world's place and size: bigger each level (owner).</param>
            /// <param name="moon">The Dark Moon's place and size: underneath, its top showing.</param>
            public void Apply(LevelDefinition level, Vector2 throne, float throneScale, Vector2 moon, float moonScale,
                int clutter, Gradient sky, IEnumerable<Layer> passing)
            {
                level.layers = new[]
                {
                    _stars.Far, _stars.Near, Hanging(Throne, throne, throneScale, ThroneTint),
                    Hanging(DarkMoon, moon, moonScale, DarkMoonTint)
                }.Concat(passing).ToArray();
                level.clouds = new[]
                {
                    Nebula(3, 0.18f, BlueNebula, 0f),
                    Nebula(2, 0.1f, RedNebula, 50f),
                    Rocks(Asteroids, false, 3, 0f, Forever, 5f),
                    Clutter(clutter)
                };
                level.sky = sky;
                level.moonSite = moon + LaunchHatch * moonScale;
                level.moonDrift = PlanetDrift;
            }
        }

        /// <summary>Arriving over the Dark Moon: its black rock below, the throne world closer than ever.</summary>
        static void Level26Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(3f, 6.6f), 0.98f, new Vector2(-2.6f, -10.5f), 1.2f, 12,
                Sky("#060A18", "#070B1A", "#04060F"), new[]
                {
                    s.Far(s.GiantA, -4.6f, -60f, 0.12f, 1.7f),
                    s.Far(s.Ice[0], 5f, 25f, 0.2f, 1.2f),
                    s.Far(s.Ice[2], -5.4f, 70f, 0.18f, 0.9f),
                    s.Far(s.GiantB, 4.6f, 120f, 0.12f, 1.5f),
                    s.Far(s.Ice[1], -5f, 190f, 0.2f, 1.1f),
                    s.Far(s.Ice[3], 5.2f, 240f, 0.18f, 0.8f),
                    s.Near(s.FortA, -4.4f, -10f, 0.9f, 1.7f),
                    s.Near(s.Radar, 4.6f, 8f, 0.85f, 1.3f),
                    s.Near(s.RailA, -3.8f, 26f, 0.8f, 1.6f),
                    s.Near(s.Warship, 3.2f, 44f, 0.6f, 1.9f),
                    s.Near(s.FortB, -4.6f, 64f, 0.9f, 1.6f),
                    s.Near(s.Radar, 5f, 82f, 0.85f, 1.1f),
                    s.Near(s.RailB, 3.8f, 98f, 0.8f, 1.7f),
                    s.Near(s.FortA, -4f, 118f, 0.9f, 1.5f),
                    s.Near(s.Warship, -3f, 136f, 0.6f, 1.7f),
                    s.Near(s.FortB, 4.4f, 158f, 0.9f, 1.8f),
                    s.Near(s.RailA, -4.2f, 176f, 0.8f, 1.5f),
                    s.Near(s.Radar, 4.8f, 194f, 0.85f, 1.2f),
                    s.Near(s.FortA, 4f, 214f, 0.9f, 1.6f),
                    s.Near(s.Warship, -3.2f, 232f, 0.6f, 2f),
                    s.Near(s.RailB, 4.2f, 254f, 0.8f, 1.5f),
                    s.Near(s.FortB, -4.4f, 272f, 0.9f, 1.7f)
                });

        /// <summary>Over the launch fields: more forts and rails, warships at anchor, the throne world larger.</summary>
        static void Level27Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(-2.8f, 6.8f), 1.08f, new Vector2(2.8f, -10.2f), 1.28f, 13,
                Sky("#070A1C", "#080A1C", "#050611"), new[]
                {
                    s.Far(s.GiantB, 4.8f, -60f, 0.12f, 1.8f),
                    s.Far(s.Ice[3], -5f, 20f, 0.2f, 1.2f),
                    s.Far(s.Ice[1], 5.2f, 80f, 0.18f, 0.85f),
                    s.Far(s.GiantA, -4.6f, 130f, 0.12f, 1.4f),
                    s.Far(s.Ice[0], 5f, 200f, 0.2f, 1f),
                    s.Far(s.Ice[2], -5.2f, 250f, 0.18f, 0.9f),
                    s.Near(s.RailA, 4.2f, -12f, 0.8f, 1.8f),
                    s.Near(s.FortB, -4.4f, 6f, 0.9f, 1.8f),
                    s.Near(s.Warship, 3f, 24f, 0.6f, 2.1f),
                    s.Near(s.Radar, -5f, 44f, 0.85f, 1.2f),
                    s.Near(s.RailB, -3.8f, 60f, 0.8f, 1.7f),
                    s.Near(s.FortA, 4.4f, 78f, 0.9f, 1.7f),
                    s.Near(s.Warship, -3f, 96f, 0.6f, 1.8f),
                    s.Near(s.RailA, 4f, 118f, 0.8f, 1.6f),
                    s.Near(s.Radar, 5f, 134f, 0.85f, 1.1f),
                    s.Near(s.FortB, -4.2f, 150f, 0.9f, 1.6f),
                    s.Near(s.Warship, 3.2f, 168f, 0.6f, 2.2f),
                    s.Near(s.RailB, -4f, 190f, 0.8f, 1.8f),
                    s.Near(s.FortA, 4.4f, 206f, 0.9f, 1.5f),
                    s.Near(s.Radar, -4.8f, 224f, 0.85f, 1.3f),
                    s.Near(s.Warship, -3f, 242f, 0.6f, 1.9f),
                    s.Near(s.RailA, 4.2f, 262f, 0.8f, 1.6f),
                    s.Near(s.FortB, -4.4f, 276f, 0.9f, 1.7f)
                });

        /// <summary>The repair docks: warships laid up beside the rails, the throne world larger still.</summary>
        static void Level28Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(3f, 6.8f), 1.18f, new Vector2(-2.4f, -10.1f), 1.34f, 14,
                Sky("#080A1E", "#090A1E", "#050612"), new[]
                {
                    s.Far(s.Ice[2], 5f, -60f, 0.18f, 1.1f),
                    s.Far(s.GiantA, -4.8f, 15f, 0.12f, 1.9f),
                    s.Far(s.Ice[0], 5.2f, 90f, 0.2f, 1f),
                    s.Far(s.GiantB, 4.6f, 140f, 0.12f, 1.6f),
                    s.Far(s.Ice[1], -5f, 195f, 0.2f, 1.2f),
                    s.Far(s.Ice[3], 5.1f, 255f, 0.18f, 0.9f),
                    s.Near(s.Warship, -3.2f, -10f, 0.6f, 2f),
                    s.Near(s.RailB, 4f, 8f, 0.8f, 1.8f),
                    s.Near(s.Warship, 3f, 30f, 0.6f, 1.7f),
                    s.Near(s.FortA, -4.4f, 48f, 0.9f, 1.8f),
                    s.Near(s.RailA, 4.2f, 66f, 0.8f, 1.7f),
                    s.Near(s.Radar, -5f, 84f, 0.85f, 1.3f),
                    s.Near(s.Warship, 3.2f, 104f, 0.6f, 2.2f),
                    s.Near(s.FortB, -4.2f, 122f, 0.9f, 1.8f),
                    s.Near(s.RailB, -4f, 144f, 0.8f, 1.6f),
                    s.Near(s.Warship, -3f, 164f, 0.6f, 1.9f),
                    s.Near(s.Radar, 4.8f, 184f, 0.85f, 1.2f),
                    s.Near(s.FortA, 4.4f, 202f, 0.9f, 1.7f),
                    s.Near(s.RailA, -4.2f, 222f, 0.8f, 1.8f),
                    s.Near(s.Warship, 3.1f, 240f, 0.6f, 2f),
                    s.Near(s.FortB, -4.4f, 260f, 0.9f, 1.6f),
                    s.Near(s.RailB, 4.2f, 278f, 0.8f, 1.7f)
                });

        /// <summary>The silent ring: radar dishes all round, the throne world filling the sky ahead.</summary>
        static void Level29Scenery(LevelDefinition level, Skies s) =>
            s.Apply(level, new Vector2(-2.6f, 6.9f), 1.28f, new Vector2(2.6f, -10f), 1.4f, 15,
                Sky("#09091F", "#0A0920", "#060512"), new[]
                {
                    s.Far(s.GiantA, 4.8f, -60f, 0.12f, 1.9f),
                    s.Far(s.Ice[1], -5.1f, 30f, 0.2f, 1.2f),
                    s.Far(s.Ice[2], 5.2f, 85f, 0.18f, 1f),
                    s.Far(s.GiantB, -4.7f, 135f, 0.12f, 1.7f),
                    s.Far(s.Ice[3], 5f, 200f, 0.2f, 1.1f),
                    s.Far(s.Ice[0], -5.2f, 255f, 0.18f, 0.9f),
                    s.Near(s.Radar, -4.8f, -12f, 0.85f, 1.5f),
                    s.Near(s.Radar, 4.8f, 6f, 0.85f, 1.3f),
                    s.Near(s.FortB, -4.4f, 26f, 0.9f, 1.8f),
                    s.Near(s.Warship, 3f, 44f, 0.6f, 2.2f),
                    s.Near(s.Radar, -5f, 66f, 0.85f, 1.4f),
                    s.Near(s.RailA, 4.2f, 84f, 0.8f, 1.8f),
                    s.Near(s.FortA, -4.2f, 104f, 0.9f, 1.8f),
                    s.Near(s.Radar, 5f, 122f, 0.85f, 1.5f),
                    s.Near(s.Warship, -3.1f, 142f, 0.6f, 2.1f),
                    s.Near(s.RailB, 4f, 164f, 0.8f, 1.7f),
                    s.Near(s.Radar, -4.8f, 182f, 0.85f, 1.2f),
                    s.Near(s.FortB, 4.4f, 202f, 0.9f, 1.9f),
                    s.Near(s.Warship, 3.2f, 224f, 0.6f, 1.9f),
                    s.Near(s.RailA, -4.2f, 244f, 0.8f, 1.7f),
                    s.Near(s.Radar, 4.9f, 262f, 0.85f, 1.4f),
                    s.Near(s.FortA, -4.4f, 278f, 0.9f, 1.7f)
                });
    }
}
