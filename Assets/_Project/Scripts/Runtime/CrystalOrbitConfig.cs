using UnityEngine;

namespace Game
{
    /// <summary>The Ruby Prism's crystals and its Burst special.</summary>
    [CreateAssetMenu(menuName = "Game/Plane Specials/Crystal Orbit")]
    public class CrystalOrbitConfig : ScriptableObject
    {
        [Header("Crystals")]
        [Tooltip("Crystals circling the ship without upgrades.")]
        [Min(1)] public int crystals = 3;
        [Tooltip("Just outside the energy shield, so they read clearly.")]
        [Min(0.3f)] public float orbitRadius = 1.95f;
        [Tooltip("Degrees a second round the ship.")]
        public float orbitSpeed = 150f;
        [Tooltip("Enemy shots this close to a crystal are caught.")]
        [Min(0.05f)] public float catchRadius = 0.4f;
        [Tooltip("The most shards stored; past it shots are still caught, just not kept.")]
        [Min(1)] public int maxStored = 60;
        [Tooltip("Degrees a second each crystal turns on itself.")]
        public float spin = 90f;

        [Header("Burst (special)")]
        public Bullet shardPrefab;
        [Min(0)] public int prewarm = 60;
        [Tooltip("Shards needed before it can burst.")]
        [Min(1)] public int burstMinimum = 8;
        [Min(0f)] public float shardDamage = 3f;
        [Min(0.5f)] public float shardSpeed = 13f;
        [Min(0f)] public float shardTurnRate = 360f;
        [Min(0f)] public float burstCooldown = 8f;
        [Tooltip("Half the width and height of the area its enemies are picked from (the screen).")]
        public Vector2 targetArea = new(7.5f, 13.3f);
    }
}
