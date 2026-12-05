using UnityEngine;

namespace Game
{
    /// <summary>A mine: shoot it, or after its fuse it bursts into a ring of bullets.</summary>
    [RequireComponent(typeof(Enemy))]
    public class MineFuse : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] MineConfig config;
        [SerializeField] GameObject warning;

        Enemy _enemy;
        Pool<Bullet> _bullets;
        EnemyContext _context;
        float _remaining;

        public MineConfig Config => config;
        public Bullet BulletPrefab => config.bulletPrefab;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            _context = context;
            _bullets = context.Pools.For(config.bulletPrefab);
            _remaining = config.fuse;
            warning.SetActive(false);
        }

        void Update()
        {
            if (_bullets == null) return;
            _remaining -= Time.deltaTime;
            warning.SetActive(_remaining < config.warnTime &&
                              Mathf.Repeat(_remaining * config.blinksPerSecond, 1f) > 0.5f);
            if (_remaining > 0f) return;
            Burst();
        }

        void Burst()
        {
            float speed = config.bulletSpeed * _context.Difficulty.bulletSpeed;
            for (int i = 0; i < config.bullets; i++)
                _bullets.Get(transform.position).Launch(BulletPatterns.Ring(i, config.bullets, 0f) * speed,
                    config.bulletDamage, _bullets.ReleaseAction);
            _context.ShotFired?.Invoke();
            _enemy.Despawn();
        }
    }
}
