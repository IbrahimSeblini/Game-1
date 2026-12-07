using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Shockwave Config")]
    public class ShockwaveConfig : ScriptableObject
    {
        public Bullet bulletPrefab;
        [Min(0)] public float firstDelay = 0.8f;
        [Tooltip("Rest between slams (shorter at higher fire rates).")]
        [Min(0.1f)] public float pause = 3f;
        [Tooltip("It swells and glows this long before each slam.")]
        [Min(0)] public float windUp = 0.9f;
        [Min(1)] public int bullets = 44;
        [Tooltip("The way through the ring, in degrees.")]
        [Range(0, 180)] public float gap = 55f;
        [Tooltip("The way through opens at most this far from the ship's direction, in degrees.")]
        [Range(0, 180)] public float gapOffset = 35f;
        [Min(0)] public float bulletSpeed = 4.5f;
        [Min(1)] public int bulletDamage = 1;
        [Tooltip("How much bigger it gets while winding up.")]
        [Min(0)] public float swell = 0.25f;
    }
}
