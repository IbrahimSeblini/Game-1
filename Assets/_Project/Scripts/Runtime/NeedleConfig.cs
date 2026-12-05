using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Needle Config")]
    public class NeedleConfig : ScriptableObject
    {
        public Bullet needlePrefab;
        [Min(0)] public float firstDelay = 0.6f;
        [Tooltip("The warning line follows the ship this long...")]
        [Min(0)] public float trackTime = 1f;
        [Tooltip("...then stays still this long before the needle flies.")]
        [Min(0)] public float lockTime = 0.45f;
        [Min(0)] public float pause = 1.6f;
        [Tooltip("Degrees per second it turns while tracking.")]
        [Min(0)] public float turnSpeed = 140f;
        [Min(0)] public float needleSpeed = 17f;
        [Min(1)] public int needleDamage = 1;
    }
}
