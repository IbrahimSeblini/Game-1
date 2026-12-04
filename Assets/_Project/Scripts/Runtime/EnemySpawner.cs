using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Creates enemies from pools and tracks the living ones.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] SpawnConfig config;
        [SerializeField] Transform target;
        [SerializeField] Pools pools;

        readonly List<Enemy> _alive = new();
        readonly Dictionary<Enemy, Pool<Enemy>> _owners = new();
        Action<Enemy> _release;
        Action<Enemy> _kill;
        Action _shotFired;
        Action<Vector3> _hit;

        public IReadOnlyList<Enemy> Alive => _alive;
        public SpawnConfig Config => config;

        public event Action<Vector3, Enemy> Killed;
        public event Action ShotFired;
        public event Action<Vector3> Hit;
        /// <summary>An enemy left play, destroyed or not (Killed comes first when it was destroyed).</summary>
        public event Action<Enemy> Removed;

        void Awake()
        {
            _release = Release;
            _kill = enemy => Killed?.Invoke(enemy.transform.position, enemy);
            _shotFired = () => ShotFired?.Invoke();
            _hit = position => Hit?.Invoke(position);
        }

        /// <summary>Creates instances up front so that none are created mid-fight.</summary>
        public void Prewarm(Enemy prefab, int count)
        {
            pools.For(prefab).Prewarm(count);
            if (prefab.Config.bulletPrefab != null)
                pools.For(prefab.Config.bulletPrefab).Prewarm(config.bulletPrewarm);
        }

        public Enemy Spawn(Enemy prefab, Vector2 position)
        {
            Pool<Enemy> pool = pools.For(prefab);
            Enemy enemy = pool.Get(position);
            _owners[enemy] = pool;
            enemy.transform.rotation = Quaternion.identity;
            enemy.Spawn(_release, _kill, _hit);
            if (prefab.Config.bulletPrefab != null && enemy.TryGetComponent(out EnemyShooter shooter))
                shooter.Arm(target, pools.For(prefab.Config.bulletPrefab), _shotFired);
            if (enemy.TryGetComponent(out DiverMovement diver)) diver.Arm(target);
            _alive.Add(enemy);
            return enemy;
        }

        void Update()
        {
            for (int i = _alive.Count - 1; i >= 0; i--)
            {
                Vector3 p = _alive[i].transform.position;
                if (p.y < -config.despawnHeight || Mathf.Abs(p.x) > config.despawnHalfWidth) _alive[i].Despawn();
            }
        }

        void Release(Enemy enemy)
        {
            if (!_alive.Remove(enemy)) return;
            _owners[enemy].Release(enemy);
            Removed?.Invoke(enemy);
        }
    }
}
