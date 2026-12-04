using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] SpawnConfig config;
        [SerializeField] Transform target;

        readonly List<Enemy> _alive = new();
        Pool<Enemy> _enemies;
        Pool<Bullet> _bullets;
        float _timer;

        public IReadOnlyList<Enemy> Alive => _alive;

        void Start()
        {
            _enemies = new Pool<Enemy>(config.enemyPrefab, transform, config.prewarm);
            _bullets = new Pool<Bullet>(config.enemyPrefab.Config.bulletPrefab, null, config.bulletPrewarm);
            _timer = config.startDelay;
        }

        void Update()
        {
            for (int i = _alive.Count - 1; i >= 0; i--)
                if (_alive[i].transform.position.y < -config.despawnHeight) _alive[i].Despawn();

            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _timer = config.interval;
            Spawn(new Vector2(Random.Range(-config.spawnHalfWidth, config.spawnHalfWidth), config.spawnHeight));
        }

        public Enemy Spawn(Vector2 position)
        {
            Enemy enemy = _enemies.Get(position);
            enemy.Spawn(Release);
            if (enemy.TryGetComponent(out EnemyShooter shooter)) shooter.Arm(target, _bullets);
            _alive.Add(enemy);
            return enemy;
        }

        void Release(Enemy enemy)
        {
            _alive.Remove(enemy);
            _enemies.Release(enemy);
        }
    }
}
