using UnityEngine;

namespace Game
{
    /// <summary>
    /// A melee machine: when it rams the ship it hurts it (its contact damage) and breaks apart, so a swarm is spent by
    /// hitting, not left sitting on the ship. While the ship blinks after a hit, a ram does it no harm but still breaks
    /// the machine.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class RamBurst : MonoBehaviour
    {
        Enemy _enemy;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!gameObject.activeSelf || !other.TryGetComponent(out PlayerHealth ship) || ship.IsDead) return;
            ship.TakeDamage(_enemy.Config.contactDamage);
            _enemy.TakeDamage(_enemy.HitPoints + 1f, transform.position, pierce: true);
        }
    }
}
