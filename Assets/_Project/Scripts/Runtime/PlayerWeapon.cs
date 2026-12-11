using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Fires upwards all the time, with the bullet pattern of the current power level. Upgrades scale its damage and
    /// rate, and make some shots critical.
    /// </summary>
    public class PlayerWeapon : MonoBehaviour
    {
        [SerializeField] WeaponConfig config;
        [SerializeField] Pools pools;
        [SerializeField] PowerLevel power;

        Pool<Bullet> _pool;
        float _cooldown;
        // Long before frame 0: not jammed.
        int _jamFrame = -1000;

        public WeaponConfig Config => config;

        /// <summary>Another plane's gun (PlaneLoadout, before Start makes the bullet pool).</summary>
        public void Use(WeaponConfig gun) => config = gun;
        public float DamageScale { get; set; } = 1f;
        public float FireRateScale { get; set; } = 1f;
        /// <summary>Enemies each bullet goes through beyond its gun's own (the Red Comet's Needle pierce).</summary>
        public int ExtraPierce { get; set; }
        /// <summary>Distance added to a gun whose shots fade (the Thunder Hog's Long barrels).</summary>
        public float ExtraRange { get; set; }
        /// <summary>How far its shots fly before fading; 0 = to the edge of the screen.</summary>
        public float Range => config.range > 0f ? config.range + ExtraRange : 0f;

        float _boost = 1f, _boostLeft;

        /// <summary>Fires <paramref name="scale"/> times as fast for <paramref name="seconds"/> (the Comet's Slipstream).</summary>
        public void Boost(float scale, float seconds)
        {
            _boost = Mathf.Max(1f, scale);
            _boostLeft = seconds;
        }
        /// <summary>Chance (0 to 1) that a bullet is critical: stronger, and drawn brighter.</summary>
        public float CriticalChance { get; set; }

        /// <summary>A Jammer's field is on the ship: the guns do not fire.</summary>
        public bool Jammed => Time.frameCount - _jamFrame <= 1;

        public event Action Fired;
        /// <summary>The guns have just been jammed.</summary>
        public event Action JamStarted;

        /// <summary>Jams the guns for this frame; a field keeps calling.</summary>
        public void Jam()
        {
            bool already = Jammed;
            _jamFrame = Time.frameCount;
            if (!already) JamStarted?.Invoke();
        }

        void Start()
        {
            _pool = pools.For(config.bulletPrefab);
            _pool.Prewarm(config.prewarm);
        }

        void Update()
        {
            if (Time.deltaTime <= 0f || Jammed) return;
            if (_boostLeft > 0f) _boostLeft -= Time.deltaTime;
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            float boost = _boostLeft > 0f ? _boost : 1f;
            _cooldown = Mathf.Max(0f, _cooldown + 1f / (config.shotsPerSecond * FireRateScale * boost));
            float damage = config.damage * DamageScale;

            Vector3 muzzle = transform.position + Vector3.up * config.muzzleOffset;
            WeaponConfig.Barrel[] barrels = config.stages[power.Current - 1].barrels;
            foreach (WeaponConfig.Barrel barrel in barrels)
            {
                Bullet bullet = _pool.Get(muzzle + (Vector3)barrel.offset);
                bullet.transform.rotation = Quaternion.Euler(0f, 0f, -barrel.angle);
                bool critical = CriticalChance > 0f && UnityEngine.Random.value < CriticalChance;
                bullet.Launch(WeaponConfig.Direction(barrel.angle) * config.bulletSpeed,
                    critical ? damage * config.criticalMultiplier : damage, _pool.ReleaseAction, critical);
                bullet.Reach(config.pierce + ExtraPierce, Range);
            }
            Fired?.Invoke();
        }
    }
}
