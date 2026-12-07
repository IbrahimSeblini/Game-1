using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Enemy Config")]
    public class EnemyConfig : ScriptableObject
    {
        [Header("Body")]
        [Min(1)] public int hitPoints;
        [Min(0)] public float fallSpeed;
        [Min(0)] public float swayAmplitude;
        [Min(0)] public float swayFrequency;
        [Tooltip("Health the player loses on touching this enemy.")]
        [Min(0)] public int contactDamage = 2;
        [Tooltip("Share of the Star Lance meter (0-1) filled when the player destroys this enemy.")]
        [Range(0, 1)] public float specialCharge = 0.04f;
        [Tooltip("Gold paid when the player destroys it, before the level's gold scale.")]
        [Min(0)] public int gold;

        [Header("Shooting (leave the bullet empty for an enemy that never shoots)")]
        public Bullet bulletPrefab;
        [Min(0)] public float firstShotDelay;
        [Min(0.1f)] public float shotInterval = 1f;
        [Tooltip("Warning orb shown before each shot.")]
        [Min(0)] public float telegraphTime;
        [Min(0)] public float bulletSpeed;
        [Min(1)] public int bulletDamage = 1;
        [Min(1)] public int bulletCount = 1;
        [Tooltip("Angle between the outermost bullets, in degrees.")]
        [Range(0, 180)] public float spreadAngle;
        [Tooltip("Aimed: a fan towards the player. Ring: bullets all around the enemy.")]
        public ShotPattern pattern;
        [Tooltip("Volleys fired one after another each time it shoots; the aim is set at the first.")]
        [Min(1)] public int burstCount = 1;
        [Min(0)] public float burstGap = 0.12f;
        [Tooltip("A ring turns by this many degrees after each volley, so the gaps move.")]
        public float ringTwist;
        [Tooltip("Fires only while its movement holds still (the Lander, once it has landed).")]
        public bool onlyWhileHolding;
    }

    public enum ShotPattern { Aimed, Ring }
}
