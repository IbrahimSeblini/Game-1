using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Geode Config")]
    public class GeodeConfig : ScriptableObject
    {
        [Tooltip("Grows one stage every this many seconds.")]
        [Min(0.1f)] public float growEvery = 4f;
        [Min(0)] public int maxStage = 3;
        [Tooltip("The shell gets this much bigger with each stage.")]
        [Min(0)] public float scalePerStage = 0.12f;
        public Bullet shardPrefab;
        [Tooltip("Shards in a ring when young, and how many more per stage.")]
        [Min(1)] public int shards = 5;
        [Min(0)] public int shardsPerStage = 3;
        [Min(0)] public float firstDelay = 1.8f;
        [Min(0.1f)] public float interval = 2.8f;
        [Min(0)] public float telegraphTime = 0.5f;
        [Min(0)] public float shardSpeed = 3.6f;
        [Min(1)] public int shardDamage = 1;
    }
}
