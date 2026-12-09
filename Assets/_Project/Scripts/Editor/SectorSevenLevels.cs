using System.Linq;
using UnityEditor;
using UnityEngine;
using static Game.EditorTools.SectorOne;
using Wave = Game.LevelDefinition.Wave;

namespace Game.EditorTools
{
    /// <summary>
    /// Levels 31 to 34: through Admiral Minos's docks towards the throne world; level 35 and the Admiral himself are in
    /// SectorSevenBoss. Each level brings in new machines alone first, then mixes them with the rest.
    /// </summary>
    public static partial class SectorSeven
    {
        /// <summary>Adds levels 31 to 35 after Sector 6's in the catalog, and Admiral Minos's boss test.</summary>
        public static void Build(DisplayConfig display, LevelCatalog catalog, Cast cast, SectorOne.Cast items)
        {
            Pickup power = items.Power, wingmen = items.Wingmen;
            Enemy minos = MinosPrefab(cast);
            var levels = new[]
            {
                Level("Level31", "LEVEL 31", "The outer rings", Hard(4.4f, 1.79f, 3.1f), 2f,
                    Level31Waves(cast, power, wingmen), Pay(4.7f, 11800), Built(5.25f, 2.6f)),
                Level("Level32", "LEVEL 32", "The shipyards", Hard(4.5f, 1.8f, 3.12f), 2f,
                    Level32Waves(cast, power, wingmen), Pay(4.8f, 12100), Built(5.4f, 2.65f)),
                Level("Level33", "LEVEL 33", "The cargo lanes", Hard(4.6f, 1.81f, 3.14f), 2f,
                    Level33Waves(cast, power, wingmen), Pay(4.9f, 12400), Built(5.55f, 2.7f)),
                Level("Level34", "LEVEL 34", "The labyrinth docks", Hard(4.7f, 1.82f, 3.16f), 2f,
                    Level34Waves(cast, power, wingmen), Pay(5f, 12700), Built(5.7f, 2.75f)),
                Level35(cast, minos, power, wingmen)
            };
            LevelDefinition bossTest = BossTest7(cast, minos, power, wingmen);
            var skies = new Skies(display);
            Level31Scenery(levels[0], skies);
            Level32Scenery(levels[1], skies);
            Level33Scenery(levels[2], skies);
            Level34Scenery(levels[3], skies);
            Level35Scenery(levels[4], skies);
            Level35Scenery(bossTest, skies);
            foreach (LevelDefinition level in levels) EditorUtility.SetDirty(level);
            EditorUtility.SetDirty(bossTest);
            catalog.levels = catalog.levels.Concat(levels).ToArray();
            catalog.bossTests = catalog.bossTests.Append(bossTest).ToArray();
            EditorUtility.SetDirty(catalog);
        }

        // ------------------------------------------------------------------------------------------ waves

        /// <summary>A column of Hornlets entering at the same spot, weaving down one after another.</summary>
        static void Column(Waves w, float time, Enemy hornlet, int count, float x, Pickup reward = null) =>
            w.Add(time, hornlet, count, 0.35f, x, 0f, reward);

        /// <summary>A pair of edge machines (Welders or Cranes): one from each side, left first.</summary>
        static void Pair(Waves w, float time, Enemy machine) => w.Add(time, machine, 2, 1.5f, -1f, 2f);

        /// <summary>Level 31: Hornlet columns, the Lasher's whips and the Watcher's searchlight.</summary>
        static Wave[] Level31Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Column(w, 3, c.Hornlet, 6, -0.5f, power);
            Column(w, 7, c.Hornlet, 6, 0.5f, power);
            Column(w, 12, c.Hornlet, 7, -0.2f, power);
            Column(w, 17, c.Hornlet, 7, 0.25f, power);
            // The Lasher, alone first: keep off its flanks.
            w.Add(24, c.Lasher, 1, 0f, 0f, 0f, power);
            Column(w, 31, c.Hornlet, 7, -0.6f, power);
            Column(w, 37, c.Hornlet, 8, 0.6f, wingmen);
            // The Watcher, alone first: shoot it, or stay out of the light.
            w.Add(43, c.Watcher, 1, 0f, 0.3f, 0f, power);
            Column(w, 50, c.Hornlet, 8, -0.4f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 56f + i * 18.5f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 11);
                Column(w, t, c.Hornlet, size, x, i % 2 == 0 ? power : null);
                w.Add(t + 2f, c.Lasher, i >= 5 ? 2 : 1, 1.5f, -x * 0.8f, x * 1.6f);
                Column(w, t + 5f, c.Hornlet, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null);
                // The light finds the ship more often with more machines above it to answer the alarm.
                if (i % 2 == 0) w.Add(t + 8f, c.Watcher, 1, 0f, x * 0.5f);
                else w.Add(t + 8f, c.Lasher, 1, 0f, x * 0.4f);
                Column(w, t + 11f, c.Hornlet, size - 2, -x * 0.4f, i % 3 == 1 ? power : null);
                if (i >= 6) w.Add(t + 14f, c.Watcher, 1, 0f, -x * 0.6f);
                if (i >= 3) Column(w, t + 16f, c.Hornlet, size - 3, x * 0.2f);
            }
            return w.ToArray();
        }

        /// <summary>Level 32: the Reaper's blades, the Welder's torch and the Crane's girder.</summary>
        static Wave[] Level32Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Column(w, 3, c.Hornlet, 7, -0.5f, power);
            Column(w, 7, c.Hornlet, 7, 0.5f, power);
            // The Reaper, alone first.
            w.Add(13, c.Reaper, 1, 0f, 0f, 0f, power);
            Column(w, 20, c.Hornlet, 7, -0.3f, power);
            // The Welder, alone first: it takes the ship's height.
            w.Add(26, c.Welder, 1, 0f, -1f, 0f, power);
            Column(w, 33, c.Hornlet, 8, 0.4f, wingmen);
            // The Crane, alone first: its girder stops shots, so aim at the cab.
            w.Add(39, c.Crane, 1, 0f, 1f, 0f, power);
            Column(w, 47, c.Hornlet, 8, -0.4f, power);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 54f + i * 18.5f, x = side[i % 2];
                int size = Mathf.Min(8 + i / 2, 11);
                Column(w, t, c.Hornlet, size, x, i % 2 == 0 ? power : null);
                if (i % 3 == 0) w.Add(t + 2f, c.Crane, 1, 0f, x < 0f ? 1f : -1f);
                else if (i % 3 == 1) Pair(w, t + 2f, c.Welder);
                else w.Add(t + 2f, c.Welder, 1, 0f, -x);
                w.Add(t + 4f, c.Reaper, i >= 6 ? 2 : 1, 1.5f, -x * 0.7f, x * 1.4f);
                Column(w, t + 6f, c.Hornlet, size, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null);
                w.Add(t + 9f, c.Lasher, 1, 0f, x * 0.5f);
                Column(w, t + 12f, c.Hornlet, size - 2, -x * 0.4f, i % 3 == 1 ? power : null);
                if (i >= 7) w.Add(t + 14f, i % 2 == 0 ? c.Reaper : c.Lasher, 1, 0f, x * 0.6f);
                if (i >= 3) Column(w, t + 16f, c.Hornlet, size - 3, x * 0.2f);
            }
            return w.ToArray();
        }

        /// <summary>Level 33: Tugs and their barges, crates and the Mimic among them, the Lodestone, the first walls.</summary>
        static Wave[] Level33Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Column(w, 3, c.Hornlet, 7, -0.5f, power);
            Column(w, 7, c.Hornlet, 7, 0.5f, power);
            // The Tug, alone first: its barge is cover from shots above.
            w.Add(13, c.Tug, 1, 0f, 0f, 0f, power);
            Column(w, 20, c.Hornlet, 7, 0.4f, power);
            // Real crates first, worth shooting; then one of them bites.
            w.Add(25, c.Crate, 3, 0.6f, -0.6f, 0.6f, power);
            w.Add(31, c.Crate, 2, 0.6f, 0.2f, 0.5f);
            w.Add(31.3f, c.Mimic, 1, 0f, 0.7f, 0f, power);
            // The Lodestone, alone first: shoot straight at its middle.
            w.Add(38, c.Lodestone, 1, 0f, 0f, 0f, wingmen);
            // The first dock walls: fly through the gaps.
            w.Add(46, c.Wall, 1, 0f, 0f);
            w.Add(52, c.Wall, 1, 0f, -0.45f);
            Column(w, 53, c.Hornlet, 6, -0.45f, power);
            w.Add(58, c.Wall, 1, 0f, 0.4f);
            float[] side = { -0.5f, 0.5f };
            for (int i = 0; i < 12; i++)
            {
                float t = 66f + i * 18f, x = side[i % 2];
                // Smaller columns than before: the machines above take more shooting.
                int size = Mathf.Min(7 + i / 2, 9);
                Column(w, t, c.Hornlet, size, x, i % 2 == 0 ? power : null);
                w.Add(t + 2f, c.Tug, 1, 0f, -x * 0.6f);
                w.Add(t + 4f, c.Crate, 3, 0.6f, x * 0.9f, -x * 0.5f);
                w.Add(t + 4.4f, c.Mimic, 1, 0f, -x * 0.2f);
                Column(w, t + 6f, c.Hornlet, size - 1, -x, i == 5 ? wingmen : i % 2 == 1 ? power : null);
                w.Add(t + 8f, i % 2 == 0 ? c.Lodestone : c.Reaper, 1, 0f, x * 0.5f);
                // A wall every other round, its gap away from the last.
                if (i % 2 == 1) w.Add(t + 10f, c.Wall, 1, 0f, x * 0.6f);
                Column(w, t + 12f, c.Hornlet, size - 2, -x * 0.4f, i % 3 == 1 ? power : null);
                w.Add(t + 13f, (i % 3) switch { 0 => c.Lasher, 1 => c.Watcher, _ => c.Welder }, 1, 0f,
                    i % 3 == 2 ? -1f : -x * 0.5f);
                if (i >= 6) w.Add(t + 15f, c.Crate, 2, 0.7f, -x * 0.6f, x * 0.4f);
                if (i >= 8) Column(w, t + 16f, c.Hornlet, size - 3, x * 0.2f);
            }
            return w.ToArray();
        }

        /// <summary>
        /// Level 34: the Bellower, and the labyrinth: walls one after another with the gap moving, and everything else
        /// between them.
        /// </summary>
        static Wave[] Level34Waves(Cast c, Pickup power, Pickup wingmen)
        {
            var w = new Waves();
            Column(w, 3, c.Hornlet, 7, -0.5f, power);
            Column(w, 7, c.Hornlet, 7, 0.5f, power);
            // The Bellower, alone first: its roar shoves the ship.
            w.Add(13, c.Bellower, 1, 0f, 0f, 0f, power);
            Column(w, 21, c.Hornlet, 8, -0.3f, power);
            // Into the labyrinth: a short corridor of walls, its gap moving across.
            float[] corridor = { 0f, -0.5f, 0.3f, 0.7f };
            for (int k = 0; k < corridor.Length; k++) w.Add(28f + k * 6.5f, c.Wall, 1, 0f, corridor[k]);
            Column(w, 30, c.Hornlet, 6, corridor[1], wingmen);
            w.Add(41, c.Bellower, 1, 0f, -0.4f, 0f, power);
            Column(w, 50, c.Hornlet, 8, 0.4f, power);
            float[] side = { -0.5f, 0.5f };
            float[][] gaps =
            {
                new[] { -0.6f, -0.1f, 0.4f }, new[] { 0.6f, 0.2f, -0.3f }, new[] { 0f, -0.5f, 0f },
                new[] { 0.5f, 0.6f, 0.1f }
            };
            for (int i = 0; i < 12; i++)
            {
                float t = 58f + i * 18f, x = side[i % 2];
                // Smaller columns than before: the machines above take more shooting.
                int size = Mathf.Min(7 + i / 2, 9);
                Column(w, t, c.Hornlet, size, x, i % 2 == 0 ? power : null);
                w.Add(t + 2f, i % 2 == 0 ? c.Bellower : c.Lodestone, 1, 0f, -x * 0.6f);
                // A wall a round, two every other round, the gap moving, with open sky between them to shoot in
                // (behind the steel the ship's shots stop).
                float[] g = gaps[i % gaps.Length];
                w.Add(t + 3f, c.Wall, 1, 0f, g[0]);
                if (i % 2 == 1) w.Add(t + 11f, c.Wall, 1, 0f, g[2]);
                // Hornlets follow the wall down through its gap, where the ship can shoot them.
                Column(w, t + 5f, c.Hornlet, size - 2, g[0], i == 5 ? wingmen : i % 2 == 1 ? power : null);
                w.Add(t + 7f, (i % 4) switch { 0 => c.Watcher, 1 => c.Reaper, 2 => c.Lasher, _ => c.Watcher }, 1, 0f,
                    x * 0.5f);
                if (i % 3 == 0) w.Add(t + 9f, c.Crane, 1, 0f, x < 0f ? 1f : -1f);
                else if (i % 3 == 1) w.Add(t + 9f, c.Tug, 1, 0f, -x * 0.3f);
                else
                {
                    w.Add(t + 9f, c.Crate, 2, 0.6f, x * 0.8f, -x * 0.6f);
                    w.Add(t + 9.3f, c.Mimic, 1, 0f, -x * 0.1f);
                }
                w.Add(t + 11f, c.Lasher, 1, 0f, -x * 0.6f);
                Column(w, t + 13f, c.Hornlet, size - 2, i % 2 == 1 ? g[2] : -x * 0.4f, i % 3 == 1 ? power : null);
                if (i >= 6) w.Add(t + 14f, i % 2 == 0 ? c.Welder : c.Reaper, 1, 0f, i % 2 == 0 ? -1f : x * 0.6f);
                // Cargo to break open (and cover for the machines behind it).
                if (i >= 6) w.Add(t + 15f, c.Crate, 2, 0.7f, -x * 0.6f, x * 0.4f);
                if (i >= 3) Column(w, t + 16f, c.Hornlet, size - 3, x * 0.2f);
            }
            return w.ToArray();
        }
    }
}
