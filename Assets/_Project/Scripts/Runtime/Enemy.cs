using System;
using UnityEngine;

namespace Game
{
    /// <summary>Health and collisions. Player bullets damage it.</summary>
    public class Enemy : MonoBehaviour
    {
        [SerializeField] EnemyConfig config;

        Action<Enemy> _release;
        int _hitPoints;

        public EnemyConfig Config => config;

        public void Spawn(Action<Enemy> release)
        {
            _release = release;
            _hitPoints = config.hitPoints;
        }

        public void Despawn() => _release?.Invoke(this);

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!gameObject.activeSelf) return;
            if (!other.TryGetComponent(out Bullet bullet) || bullet.Hostile || !bullet.gameObject.activeSelf) return;
            bullet.Despawn();
            _hitPoints -= bullet.Damage;
            if (_hitPoints <= 0) Despawn();
        }
    }
}
