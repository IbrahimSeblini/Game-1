using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Enemy Config")]
    public class EnemyConfig : ScriptableObject
    {
        [Min(1)] public int hitPoints;
        [Min(0)] public float fallSpeed;
        [Min(0)] public float swayAmplitude;
        [Min(0)] public float swayFrequency;
        [Min(0)] public float firstShotDelay;
        [Min(0.1f)] public float shotInterval;
        [Tooltip("Warning orb shown before each shot.")]
        [Min(0)] public float telegraphTime;
        [Min(0)] public float bulletSpeed;
        public Bullet bulletPrefab;
    }
}
