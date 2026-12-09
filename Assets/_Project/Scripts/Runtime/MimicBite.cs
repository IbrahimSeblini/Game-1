using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Mimic: a cargo crate like the others drifting down the lanes, until the ship comes close or shoots it. Then
    /// its lid opens on teeth and eyes, and it fires ring after ring of shots. Real crates pay well; this one bites.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class MimicBite : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] MimicConfig config;
        [SerializeField] SpriteRenderer picture;
        [SerializeField] SpriteRenderer outline;
        [SerializeField] Sprite closed, closedOutline, open, openOutline;
        [Tooltip("Glows over its eyes, shown once it is awake.")]
        [SerializeField] GameObject eyes;

        Enemy _enemy;
        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        float _fireRate = 1f, _speedScale = 1f, _timer, _twist;
        bool _awake;

        public MimicConfig Config => config;
        public Bullet BulletPrefab => config.bullet;
        /// <summary>It has woken (shows its teeth).</summary>
        public bool IsAwake => _awake;

        public event Action Woke;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable() => _enemy.Damaged += Wake;

        void OnDisable() => _enemy.Damaged -= Wake;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _bullets = context.Pools.For(config.bullet);
            _fired = context.ShotFired;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            _speedScale = context.Difficulty.bulletSpeed;
            _twist = UnityEngine.Random.Range(0f, 360f);
            _awake = false;
            picture.sprite = closed;
            outline.sprite = closedOutline;
            eyes.SetActive(false);
        }

        void Update()
        {
            if (_target == null || !_target.gameObject.activeSelf) return;
            if (!_awake)
            {
                if (Vector2.Distance(_target.position, transform.position) < config.wakeRadius) Wake();
                return;
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            Ring();
            _timer = config.ringInterval / _fireRate;
        }

        void Wake()
        {
            if (_awake) return;
            _awake = true;
            picture.sprite = open;
            outline.sprite = openOutline;
            eyes.SetActive(true);
            _timer = config.firstRingDelay;
            Woke?.Invoke();
        }

        void Ring()
        {
            float speed = config.bulletSpeed * _speedScale;
            for (int i = 0; i < config.ringBullets; i++)
            {
                float a = (_twist + i * 360f / config.ringBullets) * Mathf.Deg2Rad;
                var direction = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                _bullets.Get(transform.position).Launch(direction * speed, config.bulletDamage, _bullets.ReleaseAction);
            }
            _twist += config.ringTwist;
            _fired?.Invoke();
        }
    }
}
