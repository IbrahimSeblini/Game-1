using UnityEngine;

namespace Game
{
    /// <summary>The escort squad's craft: trails beside the ship and fires straight ahead. It can't be hit.</summary>
    public class Wingman : WingmanCraft
    {
        [SerializeField] WingmanConfig config;
        [SerializeField] Pools pools;

        PlayerWeapon _leaderGuns;
        Pool<Bullet> _pool;
        float _cooldown;

        float Interval => 1f / (config.shotsPerSecond * Mathf.Max(0.1f, Squad != null ? Squad.FireRateScale : 1f));

        protected override float FollowSharpness => config.followSharpness;

        public override void Join(Transform leader, Vector2 offset)
        {
            _leaderGuns = leader.GetComponent<PlayerWeapon>();
            _cooldown = Interval;
            base.Join(leader, offset);
        }

        void Update()
        {
            if (Time.deltaTime <= 0f || Leader == null) return;
            FollowLeader(Time.deltaTime);

            if (_leaderGuns != null && _leaderGuns.Jammed) return;
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + Interval);
            _pool ??= pools.For(config.bulletPrefab);
            Bullet bullet = _pool.Get(transform.position + Vector3.up * config.muzzleOffset);
            bullet.transform.rotation = Quaternion.identity;
            bullet.Launch(Vector2.up * config.bulletSpeed, config.damage * (Squad != null ? Squad.DamageScale : 1f), _pool.ReleaseAction);
        }
    }
}
