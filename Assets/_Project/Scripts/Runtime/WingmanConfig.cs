using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Wingman Config")]
    public class WingmanConfig : ScriptableObject
    {
        [Tooltip("Place beside the ship for each wingman.")]
        public Vector2[] offsets = { new(-1.7f, -0.7f), new(1.7f, -0.7f) };
        [Tooltip("How quickly they catch up with the ship; lower trails further behind.")]
        [Min(0.1f)] public float followSharpness = 9f;
        [Min(0.01f)] public float shotsPerSecond = 5f;
        [Min(0)] public float bulletSpeed = 22f;
        [Min(1)] public int damage = 1;
        public float muzzleOffset = 0.6f;
        public Bullet bulletPrefab;
    }
}
