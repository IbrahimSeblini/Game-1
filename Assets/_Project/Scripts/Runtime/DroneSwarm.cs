using UnityEngine;

namespace Game
{
    /// <summary>The Hive's special: a ring of mini-drones bursts out, each chasing a different enemy.</summary>
    public class DroneSwarm : PlaneSpecial
    {
        [SerializeField] DroneBayConfig config;
        [SerializeField] Pools pools;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] EnemySpawner spawner;

        Pool<Bullet> _pool;

        /// <summary>Mini-drones added to each swarm (Bigger swarm upgrade).</summary>
        public int ExtraMinis { get; set; }
        /// <summary>Seconds off the cooldown (Quick swarm upgrade).</summary>
        public float CooldownCut { get; set; }
        public int SwarmCount => config.swarmCount + ExtraMinis;

        protected override float Duration => 0f;
        protected override float CooldownTime => Mathf.Max(1f, config.swarmCooldown - CooldownCut);

        void Start()
        {
            _pool = pools.For(config.miniPrefab);
            _pool.Prewarm(config.prewarm);
        }

        protected override void Begin()
        {
            var targets = EnemyPicks.OnScreen(spawner.Alive, transform.position, config.targetArea);
            float damage = config.swarmDamage * weapon.DamageScale;
            int count = SwarmCount;
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = WeaponConfig.Direction(i * 360f / count) * config.swarmSpeed;
                Bullet mini = _pool.Get(transform.position);
                mini.Launch(velocity, damage, _pool.ReleaseAction);
                mini.Steer(velocity);
                if (mini.TryGetComponent(out SeekerMissile seeker))
                    seeker.Chase(EnemyPicks.Spread(targets, i), config.swarmTurnRate);
            }
        }
    }
}
