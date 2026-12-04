using System;
using UnityEngine;

namespace Game
{
    /// <summary>Fires upwards all the time.</summary>
    public class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] WeaponConfig config;
        [SerializeField] Pools pools;

        Pool<Bullet> _pool;
        float _cooldown;

        public event Action Fired;

        void Start()
        {
            _pool = pools.For(config.bulletPrefab);
            _pool.Prewarm(config.prewarm);
        }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + 1f / config.shotsPerSecond);
            Bullet bullet = _pool.Get(transform.position + Vector3.up * config.muzzleOffset);
            bullet.Launch(Vector2.up * config.bulletSpeed, config.damage, _pool.ReleaseAction);
            Fired?.Invoke();
        }
    }
}
