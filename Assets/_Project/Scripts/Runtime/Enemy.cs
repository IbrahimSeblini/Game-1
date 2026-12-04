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
        Action<Vector3> _hit;
        int _hitPoints;

        public EnemyConfig Config => config;
        public float ExplosionScale => explosionScale;
        public int HitPoints => _hitPoints;
        public int MaxHitPoints { get; private set; }
        /// <summary>Health left, from 1 (untouched) to 0.</summary>
        public float Health01 => MaxHitPoints > 0 ? Mathf.Clamp01((float)_hitPoints / MaxHitPoints) : 0f;

        public event Action Damaged;

        /// <param name="healthScale">The level's difficulty: hit points are multiplied by it.</param>
        public void Spawn(Action<Enemy> despawned, Action<Enemy> killed, Action<Vector3> hit, float healthScale = 1f)
        {
            _despawned = despawned;
            _killed = killed;
            _hit = hit;
            MaxHitPoints = _hitPoints = Mathf.Max(1, Mathf.RoundToInt(config.hitPoints * healthScale));
        }

        public void Despawn() => _despawned?.Invoke(this);

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!gameObject.activeSelf) return;
            if (!other.TryGetComponent(out Bullet bullet) || bullet.Hostile || !bullet.gameObject.activeSelf) return;
            Vector3 at = bullet.transform.position;
            int damage = bullet.Damage;
            bullet.Despawn();
            TakeDamage(damage, at);
        }

        /// <summary>Hurts the enemy; at zero hit points it is destroyed. <paramref name="at"/> is where the hit lands.</summary>
        public void TakeDamage(int amount, Vector3 at)
        {
            if (!gameObject.activeSelf || _hitPoints <= 0) return;
            _hit?.Invoke(at);
            _hitPoints -= amount;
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
