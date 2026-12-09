using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Mimic Config")]
    public class MimicConfig : ScriptableObject
    {
        [Tooltip("It wakes when the ship comes this close (or when it is shot).")]
        [Min(0)] public float wakeRadius = 4.5f;
        [Tooltip("Seconds from waking (jaws opening) to the first ring.")]
        [Min(0)] public float firstRingDelay = 0.45f;
        [Tooltip("Seconds between rings (divided by the level's fire rate).")]
        [Min(0.1f)] public float ringInterval = 1.6f;
        [Min(1)] public int ringBullets = 12;
        [Tooltip("Degrees each ring is turned from the one before, so the gaps move.")]
        public float ringTwist = 15f;
        public float bulletSpeed = 4.2f;
        [Min(1)] public int bulletDamage = 1;
        public Bullet bullet;
    }
}
