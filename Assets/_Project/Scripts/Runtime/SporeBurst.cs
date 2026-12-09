using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// One of Admiral Minos's spore pods: it drifts down from his shell, then swells and glows and bursts into a ring
    /// of shots, after its fuse or as soon as the ship comes close. Shot down first, it is gone for good.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class SporeBurst : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] SporeBurstConfig config;
        [Tooltip("Its picture, which swells before it bursts.")]
        [SerializeField] Transform body;
        [Tooltip("The glow shown while it swells.")]
        [SerializeField] GameObject glow;

        Enemy _enemy;
        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        Vector3 _size;
        float _timer, _swelling, _speedScale = 1f, _twist;
        bool _swell;

        public SporeBurstConfig Config => config;
        public Bullet BulletPrefab => config.bullet;
        /// <summary>It is swelling: about to burst.</summary>
        public bool Swelling => _swell;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _size = body.localScale;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _bullets = context.Pools.For(config.bullet);
            _fired = context.ShotFired;
            _speedScale = context.Difficulty.bulletSpeed;
            // The fuse is not shortened by the level's fire rate: it is how long the player has to shoot it.
            _timer = config.fuse;
            _twist = UnityEngine.Random.Range(0f, 360f);
            _swell = false;
            _swelling = 0f;
            body.localScale = _size;
            glow.SetActive(false);
        }

        void Update()
        {
            if (!_swell)
            {
                _timer -= Time.deltaTime;
                bool near = _target != null && _target.gameObject.activeSelf &&
                            Vector2.Distance(_target.position, transform.position) < config.wakeRadius;
                if (_timer > 0f && !near) return;
                _swell = true;
                glow.SetActive(true);
            }
            _swelling += Time.deltaTime;
            float share = config.swellTime > 0f ? Mathf.Clamp01(_swelling / config.swellTime) : 1f;
            body.localScale = _size * (1f + config.swell * share);
            if (share < 1f) return;
            Burst();
            _enemy.Despawn();
        }

        void Burst()
        {
            float speed = config.bulletSpeed * _speedScale;
            for (int i = 0; i < config.ringBullets; i++)
            {
                float a = (_twist + i * 360f / config.ringBullets) * Mathf.Deg2Rad;
                _bullets.Get(transform.position)
                    .Launch(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed, config.bulletDamage, _bullets.ReleaseAction);
            }
            _fired?.Invoke();
        }
    }
}
