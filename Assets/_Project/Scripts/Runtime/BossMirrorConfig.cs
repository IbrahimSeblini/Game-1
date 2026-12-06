using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Boss Mirror Config")]
    public class BossMirrorConfig : ScriptableObject
    {
        [Tooltip("Closed: the core cannot be hit and shots that strike the mirror come back as shards.")]
        [Min(0.1f)] public float closedTime = 2.4f;
        [Tooltip("Open: the core can be hit.")]
        [Min(0.1f)] public float openTime = 2f;
        [Header("Shots sent back")]
        public Bullet shardPrefab;
        [Min(0)] public float shardSpeed = 6f;
        [Min(1)] public int shardDamage = 1;
        [Tooltip("At most one shot is sent back per this many seconds; the others are only blocked.")]
        [Min(0.05f)] public float reflectCooldown = 0.3f;
    }
}
