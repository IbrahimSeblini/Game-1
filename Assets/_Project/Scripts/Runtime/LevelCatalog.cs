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

        public int Count => levels.Length;

        /// <summary>The level at <paramref name="index"/>, clamped to the catalog.</summary>
        public LevelDefinition At(int index) => levels[Mathf.Clamp(index, 0, levels.Length - 1)];

        /// <summary>-1 for a level that is not in the catalog.</summary>
        public int IndexOf(LevelDefinition level) => Array.IndexOf(levels, level);
    }
}
