using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Mine Config")]
    public class MineConfig : ScriptableObject
    {
        [Tooltip("Seconds until it bursts.")]
        [Min(0.1f)] public float fuse = 2.6f;
        [Tooltip("Blinks this long before bursting.")]
        [Min(0)] public float warnTime = 0.9f;
        [Min(1)] public float blinksPerSecond = 9f;
        public Bullet bulletPrefab;
        [Min(1)] public int bullets = 8;
        [Min(0)] public float bulletSpeed = 4f;
        [Min(1)] public int bulletDamage = 1;
    }
}
