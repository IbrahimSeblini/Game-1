using UnityEngine;

namespace Game
{
    /// <summary>The Hive's drones and its Swarm special.</summary>
    [CreateAssetMenu(menuName = "Game/Plane Specials/Drone Bay")]
    public class DroneBayConfig : ScriptableObject
    {
        [Header("Drones")]
        [Min(1)] public int minDrones = 2;
        [Min(1)] public int maxDrones = 4;
        [Tooltip("Power levels for each drone past the first ones (2 = one more drone at power 3 and 5).")]
        [Min(1)] public int powerPerDrone = 2;
        [Tooltip("Just outside the energy shield, so they read clearly.")]
        [Min(0.3f)] public float orbitRadius = 1.95f;
        [Tooltip("Degrees a second round the ship.")]
        public float orbitSpeed = 120f;
        [Tooltip("A drone flies at enemies this close to the ship.")]
        [Min(0.5f)] public float attackRange = 7f;
        [Min(0.5f)] public float flySpeed = 16f;
        [Tooltip("Damage of one drone strike (the gun's damage upgrades apply).")]
        [Min(0f)] public float damage = 4f;
        [Tooltip("How close a drone gets to strike.")]
        [Min(0.05f)] public float strikeDistance = 0.4f;
        [Tooltip("Seconds a drone waits after a strike (shorter with the fire-rate upgrade).")]
        [Min(0f)] public float rest = 0.55f;
        [Tooltip("Degrees a second each drone turns on itself.")]
        public float spin = 180f;

        [Header("Swarm (special)")]
        public Bullet miniPrefab;
        [Min(0)] public int prewarm = 24;
        [Min(1)] public int swarmCount = 12;
        [Min(0f)] public float swarmDamage = 6f;
        [Min(0.5f)] public float swarmSpeed = 11f;
        [Tooltip("Degrees a second a mini-drone turns towards its enemy.")]
        [Min(0f)] public float swarmTurnRate = 420f;
        [Min(0f)] public float swarmCooldown = 18f;
        [Tooltip("Half the width and height of the area its enemies are picked from (the screen).")]
        public Vector2 targetArea = new(7.5f, 13.3f);
    }
}
