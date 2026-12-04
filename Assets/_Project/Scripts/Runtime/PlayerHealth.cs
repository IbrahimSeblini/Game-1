using System;
using UnityEngine;

namespace Game
{
    /// <summary>One hit destroys the ship.</summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] PlayerConfig config;
        [SerializeField] CircleCollider2D hitbox;

        public event Action Died;
        public bool IsDead { get; private set; }

        /// <summary>Set after the level is won, and by the performance probe.</summary>
        public bool Invulnerable { get; set; }

        void Awake() => hitbox.radius = config.hitRadius;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Bullet bullet))
            {
                if (!bullet.Hostile) return;
                bullet.Despawn();
                Kill();
            }
            else if (other.TryGetComponent(out Enemy _)) Kill();
        }

        public void Kill()
        {
            if (IsDead || Invulnerable) return;
            IsDead = true;
            gameObject.SetActive(false);
            Died?.Invoke();
        }
    }
}
