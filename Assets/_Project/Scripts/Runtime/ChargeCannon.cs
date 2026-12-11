using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Iron Anvil's main weapon: a heavy slug that goes through every enemy in its path. It charges by itself
    /// (twice as fast while the ship holds still), glowing on the nose, then fires. Power levels make the slug
    /// stronger; the gun's fire-rate upgrade charges it faster; a Jammer's field stops it.
    /// </summary>
    public class ChargeCannon : MonoBehaviour
    {
        [SerializeField] ChargeCannonConfig config;
        [SerializeField] Pools pools;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] PowerLevel power;
        [SerializeField] ShipVelocity motion;
        [SerializeField] SpriteRenderer glow;

        Pool<Bullet> _pool;

        public ChargeCannonConfig Config => config;
        /// <summary>0 to 1: how far the next slug has charged.</summary>
        public float Charge { get; private set; }
        /// <summary>Firing slugs one after another (the Surge special).</summary>
        public bool Surging { get; set; }
        /// <summary>Damage of the next slug.</summary>
        public float SlugDamage =>
            config.damage * (1f + config.damagePerPower * (power.Current - 1)) * weapon.DamageScale;

        public event Action Fired;

        void Start()
        {
            _pool = pools.For(config.slugPrefab);
            _pool.Prewarm(config.prewarm);
        }

        void OnDisable()
        {
            Charge = 0f;
            Surging = false;
            if (glow != null) glow.enabled = false;
        }

        void Update()
        {
            bool on = Time.deltaTime > 0f && weapon.isActiveAndEnabled && !weapon.Jammed;
            glow.enabled = on;
            if (!on) return;
            float time = Surging ? config.surgeInterval : config.chargeTime;
            bool still = motion.Velocity.sqrMagnitude < config.stillSpeed * config.stillSpeed;
            float scale = (still && !Surging ? config.stillChargeScale : 1f) * Mathf.Max(0.1f, weapon.FireRateScale);
            Charge += Time.deltaTime * scale / time;
            if (Charge >= 1f)
            {
                Charge = Mathf.Min(Charge - 1f, 0.5f);
                Fire();
            }
            glow.transform.localScale = Vector3.one * (config.glowScale * Mathf.Lerp(0.3f, 1f, Charge));
            Color c = glow.color;
            c.a = Mathf.Lerp(0.15f, 1f, Charge);
            glow.color = c;
        }

        void Fire()
        {
            Bullet slug = _pool.Get(transform.position + Vector3.up * config.muzzleOffset);
            slug.Launch(Vector2.up * config.speed, SlugDamage, _pool.ReleaseAction);
            slug.Reach(config.pierce, 0f);
            Fired?.Invoke();
        }
    }
}
