using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Which level to play next, and how many levels the player has opened (saved between runs).
    /// Starting the game with "-level N" plays level N directly, "-level boss" the latest boss test and "-level bossN"
    /// the Nth (for testing).
    /// </summary>
    public static class LevelProgress
    {
        public const string UnlockedKey = "levels_unlocked";

        /// <summary>Index of the latest developer boss test: after every level (see <see cref="LevelCatalog.At"/>).</summary>
        public const int BossTest = int.MaxValue;

        /// <summary>The first developer boss test, at an index no level will reach; the Nth is N - 1 after it.</summary>
        public const int FirstBossTest = int.MaxValue / 2;

        static int _current = -1;

        /// <summary>Index of the level to play, from 0.</summary>
        public static int Current
        {
            get
            {
                if (_current < 0) _current = FromCommandLine();
                return _current;
            }
            set => _current = Mathf.Max(0, value);
        }

        /// <summary>How many levels may be played, at least one.</summary>
        public static int Unlocked => Mathf.Max(1, PlayerPrefs.GetInt(UnlockedKey, 1));

        public static bool IsUnlocked(int index) => index < Unlocked;

        /// <summary>The level "Play" carries on with: the latest one opened, from 0.</summary>
        public static int ContinueIndex(LevelCatalog catalog) => Mathf.Min(Unlocked, catalog.Count) - 1;

        /// <summary>Opens the first <paramref name="count"/> levels. Never closes any.</summary>
        public static void Unlock(int count)
        {
            if (count <= Unlocked) return;
            PlayerPrefs.SetInt(UnlockedKey, count);
            PlayerPrefs.Save();
        }

        static int FromCommandLine()
        {
            if (Application.isEditor) return 0;
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-level");
            if (i < 0 || i + 1 >= args.Length) return 0;
            if (args[i + 1] == "boss") return BossTest;
            if (args[i + 1].StartsWith("boss") && int.TryParse(args[i + 1].Substring(4), out int boss))
                return FirstBossTest + Mathf.Max(0, boss - 1);
            return int.TryParse(args[i + 1], out int level) ? Mathf.Max(0, level - 1) : 0;
        }
    }
}
