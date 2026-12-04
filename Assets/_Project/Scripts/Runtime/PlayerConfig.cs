using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Keyboard and stick speed, world units per second.")]
        [Min(0)] public float moveSpeed;
        [Tooltip("1 = the ship follows the mouse or finger exactly.")]
        [Min(0)] public float dragSensitivity = 1f;
        [Tooltip("Half size of the area the ship may fly in, in world units.")]
        public Vector2 boundsHalfSize;

        [Header("Health")]
        [Min(1)] public int maxHealth = 5;
        [Tooltip("Seconds of blinking after a hit, during which nothing can hurt the ship.")]
        [Min(0)] public float recoveryTime = 1.2f;
        [Min(1)] public float blinksPerSecond = 12f;
        [Min(0)] public float hitRadius;
    }
}
