using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Dash Config")]
    public class DashConfig : ScriptableObject
    {
        [Tooltip("Horizontal distance from the middle at which it enters and leaves (off screen).")]
        [Min(0)] public float entryX = 9.2f;
        [Tooltip("Horizontal distance from the middle at which it stops between dashes.")]
        [Min(0)] public float holdX = 6.5f;
        [Min(0.1f)] public float enterSpeed = 6f;
        [Tooltip("The lane is marked this long before each dash.")]
        [Min(0)] public float warnTime = 0.75f;
        [Min(0.1f)] public float dashSpeed = 16f;
        [Min(1)] public int dashes = 2;
        [Tooltip("Dashes at the ship's height, kept between these.")]
        public Vector2 height = new(-7f, 6f);
        [Header("Shards left behind to fall")]
        public Bullet shardPrefab;
        [Min(0.1f)] public float shardEvery = 2.6f;
        [Min(0)] public float shardSpeed = 3.4f;
        [Min(1)] public int shardDamage = 1;
    }
}
