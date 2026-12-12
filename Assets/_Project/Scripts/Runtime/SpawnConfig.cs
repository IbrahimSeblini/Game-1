using UnityEngine;

namespace Game
{
    /// <summary>The play area as enemies see it.</summary>
    [CreateAssetMenu(menuName = "Game/Spawn Config")]
    public class SpawnConfig : ScriptableObject
    {
        public float spawnHeight;
        [Tooltip("Wave positions of -1..1 are scaled by this.")]
        [Min(0)] public float spawnHalfWidth;
        [Min(0)] public float despawnHeight;
        [Min(0)] public float despawnHalfWidth = 11.5f;
        [Min(0)] public int bulletPrewarm;

        [Header("Pace (owner 2026-12-12: more enemies, no downtime)")]
        [Tooltip("Extra enemies in every wave but a boss's, as a share of its count (0.5: a wave of 4 brings 6). " +
                 "They follow on at the wave's spacing, mirrored across the screen.")]
        [Min(0)] public float extraEnemies = 0.5f;
        [Tooltip("Easy difficulty (owner 2026-12-12): this share of every wave's enemies, bosses excepted (0.6 = 40% fewer).")]
        [Range(0.1f, 1)] public float easyEnemies = 0.6f;
        [Tooltip("Seconds the screen may stay empty before the next wave is brought forward.")]
        [Min(0.1f)] public float maxQuiet = 2f;
    }
}
