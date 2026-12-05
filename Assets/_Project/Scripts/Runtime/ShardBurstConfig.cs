using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Shard Burst Config")]
    public class ShardBurstConfig : ScriptableObject
    {
        public Bullet bulletPrefab;
        [Tooltip("Shards in the ring when it is broken.")]
        [Min(1)] public int shards = 8;
        [Min(0)] public float shardSpeed = 4f;
        [Min(1)] public int shardDamage = 1;
    }
}
