using UnityEngine;

namespace Game
{
    /// <summary>
    /// Which story films between sectors have been seen (saved between runs, one mark per film). Each plays once, the
    /// first time the player starts the next sector's first level, from any menu.
    /// </summary>
    public static class StoryProgress
    {
        // One bit per sector whose film has been seen. (The first version kept "seen up to level N" under
        // "story_seen": a boss test from level select counted as a sector start and hid every film; that key is ignored.)
        public const string SeenKey = "story_films_seen";

        /// <summary>Levels in a sector (WORLD_BIBLE: 8 sectors of 5, a boss closing each).</summary>
        public const int LevelsPerSector = 5;
        public const int Sectors = 8;

        static int SeenMask => PlayerPrefs.GetInt(SeenKey, 0);

        static int Bit(int index) => 1 << (index / LevelsPerSector);

        /// <summary>Level <paramref name="index"/> (from 0) is the first of Sectors 2 to 8. Boss tests, numbered after
        /// the last level, are not.</summary>
        public static bool OpensSector(int index) =>
            index > 0 && index < Sectors * LevelsPerSector && index % LevelsPerSector == 0;

        public static bool Seen(int index) => OpensSector(index) && (SeenMask & Bit(index)) != 0;

        /// <summary>Level <paramref name="index"/> opens a new sector and its film hasn't been seen yet.</summary>
        public static bool Pending(int index) => OpensSector(index) && !Seen(index);

        public static void MarkSeen(int index)
        {
            if (!OpensSector(index) || Seen(index)) return;
            PlayerPrefs.SetInt(SeenKey, SeenMask | Bit(index));
            PlayerPrefs.Save();
        }
    }
}
