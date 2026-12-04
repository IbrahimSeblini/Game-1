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
    }
}
