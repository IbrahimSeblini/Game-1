using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Ruby Prism's special: every shard its crystals caught flies back out, each one chasing an enemy.
    /// It needs a few shards first: the button fills as the crystals catch shots.
    /// </summary>
    public class PrismBurst : PlaneSpecial
    {
        [SerializeField] CrystalOrbit orbit;
        [SerializeField] Pools pools;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] EnemySpawner spawner;

        Pool<Bullet> _pool;

        CrystalOrbitConfig Config => orbit.Config;
        protected override float Duration => 0f;
        protected override float CooldownTime => Config.burstCooldown;
        protected override bool CanStart => orbit.Stored >= Config.burstMinimum;

        /// <summary>The cooldown first, then how far short of enough shards it is.</summary>
        public override float CooldownShare => CooldownLeft > 0f
            ? base.CooldownShare
            : 1f - Mathf.Clamp01((float)orbit.Stored / Config.burstMinimum);

        void Start()
        {
            _pool = pools.For(Config.shardPrefab);
            _pool.Prewarm(Config.prewarm);
        }

        protected override void Begin()
        {
            int count = orbit.Take();
            var targets = EnemyPicks.OnScreen(spawner.Alive, transform.position, Config.targetArea);
            float damage = Config.shardDamage * weapon.DamageScale;
            Transform[] crystals = orbit.Crystals;
            for (int i = 0; i < count; i++)
            {
                Vector3 from = crystals.Length > 0 ? crystals[i % crystals.Length].position : transform.position;
                Vector2 velocity = WeaponConfig.Direction(i * 360f / count) * Config.shardSpeed;
                Bullet shard = _pool.Get(from);
                shard.Launch(velocity, damage, _pool.ReleaseAction);
                shard.Steer(velocity);
                if (shard.TryGetComponent(out SeekerMissile seeker))
                    seeker.Chase(EnemyPicks.Spread(targets, i), Config.shardTurnRate);
            }
        }
    }
}
