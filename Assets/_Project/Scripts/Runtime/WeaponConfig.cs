using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Weapon Config")]
    public class WeaponConfig : ScriptableObject
    {
        [Min(0.01f)] public float shotsPerSecond;
        [Min(0)] public float bulletSpeed;
        [Min(1)] public int damage;
        public float muzzleOffset;
        public Bullet bulletPrefab;
        [Min(0)] public int prewarm;
    }
}
