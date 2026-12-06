using UnityEngine;

namespace Game
{
    /// <summary>The Banshee's wail: rings of shots with a gap to slip through.</summary>
    [CreateAssetMenu(menuName = "Game/Wail Config")]
    public class WailConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1.6f;
        [Tooltip("Between wails, divided by the level's fire rate.")]
        [Min(0.1f)] public float interval = 3.4f;
        [Tooltip("The warning orb shows this long before each wail.")]
        [Min(0)] public float telegraphTime = 0.6f;
        public Bullet bulletPrefab;
        [Min(3)] public int bullets = 26;
        [Min(1)] public int rings = 2;
        [Tooltip("Seconds between the rings of one wail.")]
        [Min(0.05f)] public float ringGap = 0.4f;
        [Tooltip("Width of the gap, in degrees.")]
        [Min(5)] public float gapDegrees = 44f;
        [Tooltip("The first gap opens towards the ship, plus or minus this many degrees (so the ship has to move).")]
        [Min(0)] public float gapOffset = 32f;
        [Tooltip("Each following ring has its gap turned this many degrees (alternating sides).")]
        public float gapTwist = 20f;
        [Min(0.1f)] public float speed = 4.6f;
        [Min(1)] public int damage = 1;
    }
}
