using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Pounder: while it holds still it swells, slams down and sends a ring of shots outwards, with one way through
    /// near the ship's direction.
    /// </summary>
    public class ShockwaveSlam : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] ShockwaveConfig config;
        [SerializeField] Transform body;
        [SerializeField] GameObject warning;

        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        float _fireRate = 1f, _speedScale = 1f, _timer;
        Vector3 _size;

        public ShockwaveConfig Config => config;
        public Bullet BulletPrefab => config.bulletPrefab;
        public bool WindingUp => warning.activeSelf;
        /// <summary>The middle of the way through the last ring, in degrees (0 is to the right).</summary>
        public float GapAngle { get; private set; }

        public event Action Slammed;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _size = body.localScale;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _bullets = context.Pools.For(config.bulletPrefab);
            _fired = context.ShotFired;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            _speedScale = context.Difficulty.bulletSpeed;
            _timer = config.firstDelay + config.windUp;
            Rest();
        }

        void Update()
        {
            if (!_hold.IsHolding || _target == null || !_target.gameObject.activeSelf)
            {
                Rest();
                _timer = Mathf.Max(_timer, config.windUp);
                return;
            }
            _timer -= Time.deltaTime;
            bool winding = _timer <= config.windUp;
            warning.SetActive(winding && _timer > 0f);
            body.localScale = winding ? _size * (1f + config.swell * (1f - Mathf.Clamp01(_timer / config.windUp))) : _size;
            if (_timer > 0f) return;
            Slam();
            _timer = config.pause / _fireRate + config.windUp;
        }

        void Rest()
        {
            warning.SetActive(false);
            body.localScale = _size;
        }

        void Slam()
        {
            Rest();
            Vector2 to = _target.position - transform.position;
            GapAngle = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg + UnityEngine.Random.Range(-config.gapOffset, config.gapOffset);
            float speed = config.bulletSpeed * _speedScale;
            for (int i = 0; i < config.bullets; i++)
            {
                float angle = i * 360f / config.bullets;
                if (Mathf.Abs(Mathf.DeltaAngle(angle, GapAngle)) < config.gap * 0.5f) continue;
                float a = angle * Mathf.Deg2Rad;
                var direction = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                _bullets.Get(transform.position).Launch(direction * speed, config.bulletDamage, _bullets.ReleaseAction);
            }
            _fired?.Invoke();
            Slammed?.Invoke();
        }
    }
}
