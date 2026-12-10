using UnityEngine;

namespace Game
{
    /// <summary>A shatter crystal: when the player breaks it, it bursts into a ring of shards (turned at random).</summary>
    [RequireComponent(typeof(Enemy))]
    public class ShardBurst : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] ShardBurstConfig config;

        Pool<Bullet> _shards;
        EnemyContext _context;

        public ShardBurstConfig Config => config;
        public Bullet BulletPrefab => config.bulletPrefab;

        void Awake() => GetComponent<Enemy>().Destroyed += Burst;

        public void Arm(in EnemyContext context)
        {
            _context = context;
            _shards = context.Pools.For(config.bulletPrefab);
        }

        void Burst()
        {
            if (_shards == null) return;
            if (config.onlyWithin > 0f && (_context.Target == null || !_context.Target.gameObject.activeSelf ||
                Vector2.Distance(_context.Target.position, transform.position) > config.onlyWithin)) return;
            float speed = config.shardSpeed * _context.Difficulty.bulletSpeed, turn = Random.Range(0f, 360f);
            for (int i = 0; i < config.shards; i++)
                _shards.Get(transform.position).Launch(BulletPatterns.Ring(i, config.shards, turn) * speed,
                    config.shardDamage, _shards.ReleaseAction);
            _context.ShotFired?.Invoke();
        }
    }
}
