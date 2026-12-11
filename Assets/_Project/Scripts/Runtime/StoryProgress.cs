using UnityEngine;

namespace Game
{
    /// <summary>
    /// Which story films between sectors have been seen (saved between runs). Each plays once, the first time the
    /// player starts the next sector's first level, from any menu.
    /// </summary>
    public static class StoryProgress
    {
        public const string SeenKey = "story_seen";

        /// <summary>Levels in a sector (WORLD_BIBLE: 8 sectors of 5, a boss closing each).</summary>
        public const int LevelsPerSector = 5;

        /// <summary>The furthest level (from 0) whose film has been seen.</summary>
        public static int SeenUpTo => PlayerPrefs.GetInt(SeenKey, 0);

        /// <summary>Level <paramref name="index"/> opens a new sector and its film hasn't been seen yet.</summary>
        public static bool Pending(int index) =>
            index > 0 && index < LevelProgress.FirstBossTest && index % LevelsPerSector == 0 && index > SeenUpTo;

        public static void MarkSeen(int index)
        {
            if (index <= SeenUpTo) return;
            PlayerPrefs.SetInt(SeenKey, index);
            PlayerPrefs.Save();
        }
    }
}
