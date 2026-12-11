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

        protected override float Duration => 0f;
        protected override float CooldownTime => config.swarmCooldown;

        void Start()
        {
            _pool = pools.For(config.miniPrefab);
            _pool.Prewarm(config.prewarm);
        }

        protected override void Begin()
        {
            var targets = EnemyPicks.OnScreen(spawner.Alive, transform.position, config.targetArea);
            float damage = config.swarmDamage * weapon.DamageScale;
            for (int i = 0; i < config.swarmCount; i++)
            {
                Vector2 velocity = WeaponConfig.Direction(i * 360f / config.swarmCount) * config.swarmSpeed;
                Bullet mini = _pool.Get(transform.position);
                mini.Launch(velocity, damage, _pool.ReleaseAction);
                mini.Steer(velocity);
                if (mini.TryGetComponent(out SeekerMissile seeker))
                    seeker.Chase(EnemyPicks.Spread(targets, i), config.swarmTurnRate);
            }
        }
    }
}
