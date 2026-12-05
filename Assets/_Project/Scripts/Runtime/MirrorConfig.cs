using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Mirror Config")]
    public class MirrorConfig : ScriptableObject
    {
        [Tooltip("The shard a blocked shot comes back as.")]
        public Bullet shardPrefab;
        [Min(0)] public float shardSpeed = 6f;
        [Min(1)] public int shardDamage = 1;
        [Tooltip("At most one shot is sent back per this many seconds; the others are only blocked.")]
        [Min(0.05f)] public float reflectCooldown = 0.25f;
        [Tooltip("The mirror swings open this long before each volley...")]
        [Min(0)] public float openBefore = 0.6f;
        [Tooltip("...and closes this long after it.")]
        [Min(0)] public float openAfter = 0.9f;
    }
}
