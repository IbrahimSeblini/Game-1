using UnityEngine;

namespace Game
{
    /// <summary>The Star Lance: a column of lightning from the horns, charged by kills.</summary>
    [CreateAssetMenu(menuName = "Game/Special Config")]
    public class SpecialConfig : ScriptableObject
    {
        [Min(0.1f)] public float duration = 1.6f;
        [Tooltip("Width of the lightning column, in world units.")]
        [Min(0.1f)] public float width = 2.6f;
        [Min(0.02f)] public float tickInterval = 0.1f;
        [Min(1)] public int damagePerTick = 3;
        [Tooltip("Where the column starts, above the ship's centre.")]
        public float noseOffset = 1.1f;
        [Min(0)] public float shake = 0.3f;
        [Tooltip("Share of the level's wave enemies that charges the Lance from empty: 0.5 = twice at most (owner: " +
                 "1 to 2 Lances in mid and late levels). The Capacitor upgrade takes a share off.")]
        [Range(0.05f, 1f)] public float levelShare = 0.5f;
        [Tooltip("Fewest kills that charge it, for levels with few enemies (boss fights add their own).")]
        [Min(1)] public int minimumKills = 150;
    }
}
