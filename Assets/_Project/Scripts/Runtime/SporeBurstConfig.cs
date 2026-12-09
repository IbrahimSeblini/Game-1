using UnityEngine;

namespace Game
{
    /// <summary>Admiral Minos's spore pods: when they burst and what they fire.</summary>
    [CreateAssetMenu(menuName = "Game/Spore Burst Config")]
    public class SporeBurstConfig : ScriptableObject
    {
        [Tooltip("Seconds after launch before it bursts on its own.")]
        [Min(0)] public float fuse = 3.2f;
        [Tooltip("It bursts early when the ship comes this close (world units).")]
        [Min(0)] public float wakeRadius = 2.4f;
        [Tooltip("How long it swells (and glows) before it bursts: the warning.")]
        [Min(0)] public float swellTime = 0.5f;
        [Tooltip("How much bigger it gets while swelling (0.3: 30 %).")]
        [Min(0)] public float swell = 0.35f;
        [Min(1)] public int ringBullets = 8;
        [Min(0)] public float bulletSpeed = 4f;
        [Min(1)] public int bulletDamage = 1;
        public Bullet bullet;
    }
}
