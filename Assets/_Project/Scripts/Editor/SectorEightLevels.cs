using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Levels 36 to 40: into Emperor Zharuun's skies. Each level brings in five new Guard ships alone first, then mixes
    /// them with the rest and with the fleets back from Sectors 5 and 6.
    /// </summary>
    public static partial class SectorEight
    {
        /// <summary>Adds Sector 8's levels after Sector 7's in the catalog.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            var levels = new[]
            {
                Level("Level36", "LEVEL 36", "The storm gate", Hard(4.9f, 1.85f, 3.2f), 2f,
                    Level36Waves(cast, power, wingmen), Pay(5.1f, 13000), Built(6f, 2.85f)),
                Level("Level37", "LEVEL 37", "The palace skies", Hard(5f, 1.86f, 3.22f), 2f,
                    Level37Waves(cast, power, wingmen), Pay(5.2f, 13300), Built(6.15f, 2.9f))
            };
            // Owner: half of Sector 8's own ships come up from the planet, out of its golden circles.
            FromThePlanet(levels[0], cast.Glaive, cast.Stasis, cast.Herald);
            FromThePlanet(levels[1], cast.Aegis, cast.Comet);
            var skies = new Skies(display);
            Level36Scenery(levels[0], skies);
            Level37Scenery(levels[1], skies);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            catalog.levels = catalog.levels.Concat(levels).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>
        /// Every wave of <paramref name="risers"/> rises from a port on the planet (Wave.fromMoon, ports from the
        /// level's scenery). Set on every build, so it also reaches level assets that already exist.
        /// </summary>
        static void FromThePlanet(LevelDefinition level, params Enemy[] risers)
        {
            for (int i = 0; i < level.waves.Length; i++)
                level.waves[i].fromMoon = System.Array.IndexOf(risers, level.waves[i].enemy) >= 0;
        }

        /// <summary>A zigzag chain of Sparks entering at the same spot, one after another.</summary>
        static void Chain(Waves w, float time, Enemy spark, int count, float x, Pickup reward = null) =>
            w.Add(time, spark, count, 0.3f, x, 0f, reward);

        /// <summary>A Bolt spiral (Sector 6): a line of Bolts following each other round the corkscrew.</summary>
        static void Spiral(Waves w, float time, Enemy bolt, int count, float x, Pickup reward = null) =>
            w.Add(time, bolt, count, 0.32f, x, 0f, reward);

        /// <summary>An edge machine on the side <paramref name="x"/> points at.</summary>
        static float Side(float x) => x < 0f ? -1f : 1f;

        /// <summary>
        /// Level 36: Spark chains; the Glaive's blade, the Gale's gust, the Stasis's frozen volleys and the Herald's
        /// horn, each alone first; Disklets, Raptors, Bolts and Rocketeers back from the earlier fleets.
        /// </summary>
        static Wave[] Level36Waves(Cast c, Pickup power, Pickup wingmen)
        {
            SectorFive.Cast five = c.Five;
            SectorSix.Cast six = c.Six;
            var w = new Waves();
            Chain(w, 3, c.Spark, 6, -0.5f, power);
            Chain(w, 7, c.Spark, 6, 0.5f, power);
            // The Glaive, alone first: its blade loops out and back.
            w.Add(12, c.Glaive, 1, 0f, 0f, 0f, power);
            Chain(w, 19, c.Spark, 7, -0.3f, power);
            // The Gale, alone first: leave the marked lane.
            w.Add(24, c.Gale, 1, 0f, -1f, 0f, power);
            Chain(w, 31, c.Spark, 7, 0.4f, wingmen);
            // The Stasis, alone first: keep moving while its shots hang.
            w.Add(36, c.Stasis, 1, 0f, 0.2f, 0f, power);
            w.Add(44, five.Disklet, 8, 0.4f, -0.5f, 0f, power);
            // The Herald, with a chain under it: see how much faster they fire, and shoot it first.
            w.Add(50, c.Herald, 1, 0f, 0f, 0f, power);
            Chain(w, 53, c.Spark, 7, -0.2f);
            Chain(w, 58, c.Spark, 7, 0.3f, power);
            Spiral(w, 64, six.Bolt, 7, 0.5f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 72f + i * 18f, x = side[i % 2];
                int size = Mathf.Min(7 + i / 2, 10);
                Chain(w, t, c.Spark, size, x, i % 2 == 0 ? power : null);
                switch (i % 4)
                {
                    case 0: w.Add(t + 2f, c.Glaive, 1, 0f, -x * 0.6f); break;
                    case 1: w.Add(t + 2f, c.Stasis, 1, 0f, -x * 0.5f); break;
                    case 2: w.Add(t + 2f, c.Gale, 1, 0f, Side(-x)); break;
                    default:
                        w.Add(t + 2f, c.Glaive, 1, 0f, x * 0.6f);
                        w.Add(t + 3f, c.Stasis, 1, 0f, -x * 0.5f);
                        break;
                }
                if (i % 3 == 0) w.Add(t + 4f, c.Herald, 1, 0f, x * 0.3f);
                Chain(w, t + 6f, c.Spark, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null);
                switch (i % 4)
                {
                    case 0: w.Add(t + 8f, five.RaptorStrafe, 3, 0.45f, x, 0f); break;
                    case 1: w.Add(t + 8f, five.Disklet, size, 0.34f, -x, 0f); break;
                    case 2: w.Add(t + 8f, six.Rocketeer, 1, 0f, x * 0.5f); break;
                    default: w.Add(t + 8f, five.RaptorDive, 3, 0.45f, -x, 0f); break;
                }
                Chain(w, t + 11f, c.Spark, size - 2, -x * 0.4f, i % 3 == 1 ? power : null);
                if (i >= 5) w.Add(t + 13f, i % 2 == 0 ? c.Gale : c.Stasis, 1, 0f, i % 2 == 0 ? Side(x) : x * 0.6f);
                if (i >= 3) Spiral(w, t + 15f, six.Bolt, size - 3, x * 0.2f);
            }
            return w.ToArray();
        }

        /// <summary>
        /// Level 37: the Aegis's shield, the Relay's links, Comet dives, Ricochet shots and the Beacon's sweep, each
        /// alone first (the Relay with ships to link); Beamers, Blinkers, Grabbers and Sawblades back.
        /// </summary>
        static Wave[] Level37Waves(Cast c, Pickup power, Pickup wingmen)
        {
            SectorFive.Cast five = c.Five;
            SectorSix.Cast six = c.Six;
            var w = new Waves();
            Chain(w, 3, c.Spark, 7, -0.5f, power);
            Chain(w, 7, c.Spark, 7, 0.5f, power);
            // The Aegis, alone first: hit it while the bubble is open.
            w.Add(12, c.Aegis, 1, 0f, 0f, 0f, power);
            Chain(w, 20, c.Spark, 7, -0.3f, power);
            // Comets, a few at a time: do not cross their burning trails.
            w.Add(25, c.Comet, 3, 0.8f, -0.6f, 0.6f, power);
            Chain(w, 31, c.Spark, 7, 0.4f, wingmen);
            // The Ricochet, alone first: its diamonds come back off the sides.
            w.Add(36, c.Ricochet, 1, 0f, 0f, 0f, power);
            // The Relay, with two Aegis to link: break the links by shooting it.
            w.Add(45, c.Aegis, 2, 1f, -0.5f, 1f);
            w.Add(47, c.Relay, 1, 0f, 0f, 0f, power);
            Chain(w, 55, c.Spark, 7, -0.4f, power);
            // The Beacon, alone first: stay outside its circle, or slip round behind the beam.
            w.Add(61, c.Beacon, 1, 0f, 0.2f, 0f, power);
            w.Add(69, five.Beamer, 1, 0f, -0.4f, 0f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 76f + i * 18f, x = side[i % 2];
                int size = Mathf.Min(7 + i / 2, 10);
                Chain(w, t, c.Spark, size, x, i % 2 == 0 ? power : null);
                switch (i % 4)
                {
                    case 0:
                        w.Add(t + 2f, c.Aegis, 1, 0f, -x * 0.6f);
                        w.Add(t + 3f, c.Relay, 1, 0f, -x * 0.2f);
                        break;
                    case 1: w.Add(t + 2f, c.Beacon, 1, 0f, -x * 0.4f); break;
                    case 2: w.Add(t + 2f, c.Ricochet, 1, 0f, -x * 0.5f); break;
                    default:
                        w.Add(t + 2f, c.Relay, 1, 0f, x * 0.3f);
                        w.Add(t + 2.5f, c.Ricochet, 1, 0f, -x * 0.6f);
                        break;
                }
                w.Add(t + 5f, c.Comet, i >= 6 ? 4 : 3, 0.7f, x * 0.9f, -x * 0.6f);
                Chain(w, t + 7f, c.Spark, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null);
                switch (i % 4)
                {
                    case 0: w.Add(t + 9f, five.Blinker, 1, 0f, x); break;
                    case 1: w.Add(t + 9f, six.Sawblade, 2, 0.9f, x, -x * 0.5f); break;
                    case 2: w.Add(t + 9f, six.Grabber, 1, 0f, x * 0.6f); break;
                    default: w.Add(t + 9f, five.Beamer, 1, 0f, -x * 0.4f); break;
                }
                Chain(w, t + 12f, c.Spark, size - 2, -x * 0.4f, i % 3 == 1 ? power : null);
                if (i >= 5) w.Add(t + 14f, i % 2 == 0 ? c.Aegis : c.Beacon, 1, 0f, x * 0.6f);
                if (i >= 3) w.Add(t + 16f, c.Comet, 2, 0.6f, -x * 0.7f, x * 1.4f);
            }
            return w.ToArray();
        }
    }
}
