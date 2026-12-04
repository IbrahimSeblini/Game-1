using System;
using UnityEngine;

namespace Game
{
    /// <summary>Health bar rules: bullets and collisions cost health, then a short recovery during which nothing hurts.</summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] PlayerConfig config;
        [SerializeField] CircleCollider2D hitbox;

        float _recovery;

        public int Current { get; private set; }
        public int Max => config.maxHealth;
        public bool IsDead { get; private set; }
        public bool IsRecovering => _recovery > 0f;
        public float RecoveryTime => config.recoveryTime;

        /// <summary>Set after the level is won, and by tests and the performance probe.</summary>
        public bool Invulnerable { get; set; }

        /// <summary>Set while the Star Lance fires.</summary>
        public bool Shielded { get; set; }

        public event Action<int> HealthChanged;
        public event Action Damaged;
        public event Action Died;

        void Awake()
        {
            hitbox.radius = config.hitRadius;
            Current = config.maxHealth;
        }

        void Update()
        {
            if (_recovery > 0f) _recovery -= Time.deltaTime;
        }

        void OnTriggerEnter2D(Collider2D other) => Touch(other);

        // Staying inside an enemy keeps hurting once the recovery is over.
        void OnTriggerStay2D(Collider2D other) => Touch(other);

        void Touch(Collider2D other)
        {
            if (other.TryGetComponent(out Bullet bullet))
            {
                // While blinking, bullets pass through, which is easier to read than vanishing.
                if (!bullet.Hostile || !bullet.gameObject.activeSelf || !CanBeHurt) return;
                bullet.Despawn();
                TakeDamage(bullet.Damage);
            }
            else if (other.TryGetComponent(out Enemy enemy)) TakeDamage(enemy.Config.contactDamage);
        }

        bool CanBeHurt => !IsDead && !Invulnerable && !Shielded && !IsRecovering;

        public void TakeDamage(int amount)
        {
            if (!CanBeHurt || amount <= 0) return;
            Current = Mathf.Max(0, Current - amount);
            HealthChanged?.Invoke(Current);
            if (Current == 0)
            {
                Die();
                return;
            }
            _recovery = config.recoveryTime;
            Damaged?.Invoke();
        }

        public void Kill()
        {
            if (IsDead || Invulnerable) return;
            Current = 0;
            HealthChanged?.Invoke(Current);
            Die();
        }

        void Die()
        {
            IsDead = true;
            gameObject.SetActive(false);
            Died?.Invoke();
        }
    }
}
