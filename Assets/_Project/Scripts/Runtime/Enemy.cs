using System;
using UnityEngine;

namespace Game
{
    /// <summary>Health and collisions. Player bullets damage it.</summary>
    public class Enemy : MonoBehaviour
    {
        [SerializeField] EnemyConfig config;
        [SerializeField] float explosionScale = 1f;

        Action<Enemy> _despawned;
        Action<Enemy> _killed;
        int _hitPoints;

        public EnemyConfig Config => config;
        public float ExplosionScale => explosionScale;

        public event Action Damaged;

        public void Spawn(Action<Enemy> despawned, Action<Enemy> killed)
        {
            _despawned = despawned;
            _killed = killed;
            _hitPoints = config.hitPoints;
        }

        public void Despawn() => _despawned?.Invoke(this);

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!gameObject.activeSelf) return;
            if (!other.TryGetComponent(out Bullet bullet) || bullet.Hostile || !bullet.gameObject.activeSelf) return;
            bullet.Despawn();
            _hitPoints -= bullet.Damage;
            if (_hitPoints > 0)
            {
                Damaged?.Invoke();
                return;
            }
            _killed?.Invoke(this);
            Despawn();
        }
    }
}
