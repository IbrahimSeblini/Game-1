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
        /// <summary>Multiplies the shards' damage (Sharp shards upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>Fewer shards needed to burst (Quick focus upgrade).</summary>
        public int MinimumCut { get; set; }
        /// <summary>Seconds off the cooldown (Quick burst upgrade).</summary>
        public float CooldownCut { get; set; }
        /// <summary>Shards needed before it can burst.</summary>
        public int Minimum => Mathf.Max(1, Config.burstMinimum - MinimumCut);
        protected override float Duration => 0f;
        protected override float CooldownTime => Mathf.Max(1f, Config.burstCooldown - CooldownCut);
        protected override bool CanStart => orbit.Stored >= Minimum;

        /// <summary>The cooldown first, then how far short of enough shards it is.</summary>
        public override float CooldownShare => CooldownLeft > 0f
            ? base.CooldownShare
            : 1f - Mathf.Clamp01((float)orbit.Stored / Minimum);

        void Start()
        {
            _pool = pools.For(Config.shardPrefab);
            _pool.Prewarm(Config.prewarm);
        }

        protected override void Begin()
        {
            int count = orbit.Take();
            var targets = EnemyPicks.OnScreen(spawner.Alive, transform.position, Config.targetArea);
            float damage = Config.shardDamage * weapon.DamageScale * DamageScale;
            Transform[] crystals = orbit.Crystals;
            int shown = orbit.Count;
            for (int i = 0; i < count; i++)
            {
                Vector3 from = shown > 0 ? crystals[i % shown].position : transform.position;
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
