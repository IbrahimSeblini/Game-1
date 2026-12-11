using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The tail wing: a seeker missile from each wing tip, aimed at the nearest enemy on screen. The main
    /// gun's damage and fire-rate upgrades apply, and a Jammer's field stops them too.
    /// </summary>
    public class TailGuns : MonoBehaviour
    {
        [SerializeField] TailGunConfig config;
        [SerializeField] Pools pools;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] EnemySpawner spawner;

        Pool<Bullet> _pool;
        float _cooldown;

        public TailGunConfig Config => config;
        /// <summary>Multiplies how often they fire (Missile rack upgrade).</summary>
        public float RateScale { get; set; } = 1f;

        public event Action Fired;

        void Start()
        {
            _pool = pools.For(config.missilePrefab);
            _pool.Prewarm(config.prewarm);
            _cooldown = config.interval;
        }

        void Update()
        {
            // The main gun is the switch: off or jammed, so are these.
            if (Time.deltaTime <= 0f || !weapon.isActiveAndEnabled || weapon.Jammed) return;
            _cooldown -= Time.deltaTime;
            if (_cooldown > 0f) return;
            _cooldown = Mathf.Max(0f, _cooldown + config.interval / Mathf.Max(0.1f, weapon.FireRateScale * RateScale));
            Fire(1f);
            Fire(-1f);
            Fired?.Invoke();
        }

        void Fire(float side)
        {
            Vector3 from = transform.position + new Vector3(config.tipOffset.x * side, config.tipOffset.y, 0f);
            Vector2 velocity = WeaponConfig.Direction(config.launchAngle * side) * config.speed;
            Bullet missile = _pool.Get(from);
            missile.Launch(velocity, config.damage * weapon.DamageScale, _pool.ReleaseAction);
            missile.Steer(velocity);
            if (missile.TryGetComponent(out SeekerMissile seeker)) seeker.Chase(Nearest(from), config.turnRate);
        }

        /// <summary>The nearest enemy on screen and not too far behind, or null.</summary>
        Enemy Nearest(Vector3 from)
        {
            Enemy best = null;
            float bestDistance = float.MaxValue;
            foreach (Enemy enemy in spawner.Alive)
            {
                if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;
                Vector3 p = enemy.transform.position;
                if (Mathf.Abs(p.x) > config.chaseArea.x || Mathf.Abs(p.y) > config.chaseArea.y) continue;
                if (p.y < from.y + config.minAhead) continue;
                float d = (p - from).sqrMagnitude;
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = enemy;
                }
            }
            return best;
        }
    }
}
