using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Crescent Cutters: a half-moon blade from each side disc, all the time. The main gun's damage and fire-rate
    /// upgrades apply, and a Jammer's field stops them too.
    /// </summary>
    public class CrescentCutters : MonoBehaviour
    {
        [SerializeField] CrescentConfig config;
        [SerializeField] Pools pools;
        [SerializeField] PlayerWeapon weapon;

        Pool<Bullet> _pool;
        float _cooldown;

        public CrescentConfig Config => config;
        /// <summary>Multiplies the blades' damage (Sharp crescents upgrade).</summary>
        public float DamageScale { get; set; } = 1f;

        /// <summary>A pair has just left the discs.</summary>
        public event Action Fired;

        void Start()
        {
            _pool = pools.For(config.bulletPrefab);
            _pool.Prewarm(config.prewarm);
            _cooldown = config.interval;
        }

        void Update()
        {
            // The main gun is the switch: off or jammed, so are these.
            if (Time.deltaTime <= 0f || !weapon.isActiveAndEnabled || weapon.Jammed) return;
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + config.interval / Mathf.Max(0.1f, weapon.FireRateScale));
            Fire(1f);
            Fire(-1f);
            Fired?.Invoke();
        }

        void Fire(float side)
        {
            Vector3 from = transform.position + new Vector3(config.discOffset.x * side, config.discOffset.y, 0f);
            float angle = config.outwardAngle * side;
            Bullet blade = _pool.Get(from);
            blade.transform.rotation = Quaternion.Euler(0f, 0f, -angle);
            blade.Launch(WeaponConfig.Direction(angle) * config.speed, config.damage * weapon.DamageScale * DamageScale,
                _pool.ReleaseAction);
        }
    }
}
