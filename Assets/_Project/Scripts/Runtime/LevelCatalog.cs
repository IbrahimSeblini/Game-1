using System;
using UnityEngine;

namespace Game
{
    /// <summary>Every level in playing order.</summary>
    [CreateAssetMenu(menuName = "Game/Level Catalog")]
    public class LevelCatalog : ScriptableObject
    {
        public LevelDefinition[] levels = Array.Empty<LevelDefinition>();

        [Tooltip("Every level can be picked from the pause menu, opened or not (owner playtesting).")]
        public bool allLevelsOpen;

        [Tooltip("Developer levels that start at a boss fight, one per boss: offered after the last level while every " +
                 "level is open, or started with \"-level boss\" (the latest) or \"-level bossN\".")]
        public LevelDefinition[] bossTests = Array.Empty<LevelDefinition>();

        public int Count => levels.Length;

        /// <summary>How many boss tests the pause menu offers after the levels.</summary>
        public int BossTestsOffered => allLevelsOpen ? bossTests.Length : 0;

        /// <summary>
        /// The level at <paramref name="index"/>, clamped to the catalog; indexes after the last level are the boss
        /// tests, in order (any later index is the last one).
        /// </summary>
        public LevelDefinition At(int index)
        {
            if (index < levels.Length || bossTests.Length == 0) return levels[Mathf.Clamp(index, 0, levels.Length - 1)];
            // From the command line the boss tests have indexes of their own (LevelProgress.FirstBossTest).
            int test = index >= LevelProgress.FirstBossTest ? index - LevelProgress.FirstBossTest : index - levels.Length;
            return bossTests[Mathf.Min(test, bossTests.Length - 1)];
        }

        /// <summary>True for a developer boss test.</summary>
        public bool IsBossTest(LevelDefinition level) => Array.IndexOf(bossTests, level) >= 0;

        /// <summary>-1 for a level that is not in the catalog.</summary>
        public int IndexOf(LevelDefinition level) => Array.IndexOf(levels, level);
    }
}
