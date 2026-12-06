using UnityEngine;

namespace Game
{
    /// <summary>A Derelict: a wreck that sleeps until the ship comes near, then fires rings of shots.</summary>
    [CreateAssetMenu(menuName = "Game/Wreck Config")]
    public class WreckConfig : ScriptableObject
    {
        [Tooltip("The ship this close wakes it.")]
        [Min(0.5f)] public float wakeRadius = 5.5f;
        [Tooltip("From waking to the first volley: the warning blinks.")]
        [Min(0.1f)] public float wakeTime = 0.7f;
        [Min(0.1f)] public float volleyGap = 1.2f;
        [Min(1)] public int volleys = 3;
        public Bullet bulletPrefab;
        [Min(3)] public int bullets = 12;
        [Tooltip("Each volley's ring is turned this many degrees from the one before.")]
        public float twist = 15f;
        [Min(0.1f)] public float speed = 4.2f;
        [Min(1)] public int damage = 1;
    }
}
