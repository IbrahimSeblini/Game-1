using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Spawn Config")]
    public class SpawnConfig : ScriptableObject
    {
        public Enemy enemyPrefab;
        [Min(0)] public float startDelay;
        [Min(0.1f)] public float interval;
        public float spawnHeight;
        [Min(0)] public float spawnHalfWidth;
        [Min(0)] public float despawnHeight;
        [Min(0)] public int prewarm;
        [Min(0)] public int bulletPrewarm;
    }
}
