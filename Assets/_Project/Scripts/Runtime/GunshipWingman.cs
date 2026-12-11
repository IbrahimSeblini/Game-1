using UnityEngine;

namespace Game
{
    /// <summary>The gunship squad's craft: trails beside the ship and lobs a heavy shell now and then.</summary>
    public class GunshipWingman : WingmanCraft
    {
        [SerializeField] GunshipConfig config;
        [SerializeField] Pools pools;
        [SerializeField] AreaBlast blast;

        PlayerWeapon _leaderGuns;
        Pool<HeavyShell> _pool;
        float _cooldown;

        public GunshipConfig Config => config;

        float Interval => 1f / config.shellsPerSecond;
        /// <summary>Heavy shells upgrade: harder hits, to the enemy struck and the burst.</summary>
        public float DamageScale => 1f + Bonus(UpgradeStat.GunshipShells);
        /// <summary>Wide burst upgrade.</summary>
        public float BurstRadius => config.blastRadius * (1f + Bonus(UpgradeStat.GunshipBurst));

        protected override float FollowSharpness => config.followSharpness;

        void Start() => (_pool ??= pools.For(config.shellPrefab)).Prewarm(config.prewarm);

        public override void Join(Transform leader, Vector2 offset)
        {
            _leaderGuns = leader.GetComponent<PlayerWeapon>();
            base.Join(leader, offset);
            // The pair alternates: the right one waits a little longer.
            _cooldown = Interval * (Side > 0 ? 1f + config.stagger : 1f);
        }

        void Update()
        {
            if (Time.deltaTime <= 0f || Leader == null) return;
            FollowLeader(Time.deltaTime);
            if (_leaderGuns != null && _leaderGuns.Jammed) return;
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + Interval);
            _pool ??= pools.For(config.shellPrefab);
            HeavyShell shell = _pool.Get(transform.position + Vector3.up * config.muzzleOffset);
            shell.transform.rotation = Quaternion.identity;
            shell.Launch(Vector2.up * config.shellSpeed, config.damage * DamageScale, config.blastDamage * DamageScale,
                BurstRadius, config.effectScale * BurstRadius / config.blastRadius, blast, _pool.ReleaseAction);
        }
    }
}
