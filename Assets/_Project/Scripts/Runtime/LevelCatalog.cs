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

        [Tooltip("Developer level that starts at the boss fight: offered after the last level while every level is " +
                 "open, or started with \"-level boss\".")]
        public LevelDefinition bossTest;

        public int Count => levels.Length;

        /// <summary>The pause menu offers the boss test after the levels.</summary>
        public bool OffersBossTest => allLevelsOpen && bossTest != null;

        /// <summary>
        /// The level at <paramref name="index"/>, clamped to the catalog; any index after the last level is the boss
        /// test, when there is one.
        /// </summary>
        public LevelDefinition At(int index) => index >= levels.Length && bossTest != null
            ? bossTest
            : levels[Mathf.Clamp(index, 0, levels.Length - 1)];

        /// <summary>-1 for a level that is not in the catalog.</summary>
        public int IndexOf(LevelDefinition level) => Array.IndexOf(levels, level);
    }
}
