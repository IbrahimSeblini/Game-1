using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Mortar Config")]
    public class MortarConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 0.8f;
        [Tooltip("From marking the spot to the bomb landing: the time to get out.")]
        [Min(0.1f)] public float flightTime = 1.4f;
        [Min(0)] public float pause = 1.8f;
        [Tooltip("Radius of the marked spot and of the blast.")]
        [Min(0.1f)] public float radius = 1.5f;
        [Min(0.01f)] public float blastTime = 0.18f;
        public Bullet shardPrefab;
        [Tooltip("Shards thrown out by the blast.")]
        [Min(0)] public int shards = 8;
        [Min(0)] public float shardSpeed = 3.8f;
        [Min(1)] public int shardDamage = 1;
    }
}
