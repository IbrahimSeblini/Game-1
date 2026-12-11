using UnityEngine;

namespace Game
{
    /// <summary>The gunship squad: few, slow, heavy shells that burst on impact.</summary>
    [CreateAssetMenu(menuName = "Game/Wingmen/Gunship")]
    public class GunshipConfig : ScriptableObject
    {
        public Vector2[] offsets = { new(-1.8f, -0.8f), new(1.8f, -0.8f) };
        [Min(0.1f)] public float followSharpness = 7f;
        [Tooltip("Shells a second from each gunship. The escort pair deals about 10 a second; this pair about 12 to one enemy, more in a crowd.")]
        [Min(0.01f)] public float shellsPerSecond = 0.6f;
        [Min(0.1f)] public float shellSpeed = 13f;
        [Tooltip("To the enemy struck.")]
        [Min(0f)] public float damage = 6f;
        [Tooltip("To every enemy in the burst, the one struck included.")]
        [Min(0f)] public float blastDamage = 4f;
        [Min(0.1f)] public float blastRadius = 1.5f;
        [Tooltip("Size of the explosion picture.")]
        [Min(0.1f)] public float effectScale = 0.9f;
        public float muzzleOffset = 0.7f;
        [Tooltip("The second gunship fires this share of an interval after the first, so they alternate.")]
        [Range(0f, 1f)] public float stagger = 0.5f;
        [Min(0)] public int prewarm = 6;
        public HeavyShell shellPrefab;
    }
}
