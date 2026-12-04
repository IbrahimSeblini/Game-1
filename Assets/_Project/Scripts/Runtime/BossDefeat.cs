using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>When a boss falls, every enemy bullet vanishes and the enemies it brought are destroyed with it.</summary>
    public class BossDefeat : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;

        readonly List<Enemy> _others = new();

        void OnEnable() => spawner.Killed += OnKilled;
        void OnDisable() => spawner.Killed -= OnKilled;

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (!enemy.TryGetComponent(out BossBrain _)) return;

            // Once per boss, so a full search is fine, and unlike a physics query it also finds bullets fired this frame.
            foreach (Bullet bullet in FindObjectsByType<Bullet>())
                if (bullet.Hostile && bullet.gameObject.activeInHierarchy) bullet.Despawn();

            // A copy: destroying an enemy removes it from the spawner's list.
            _others.Clear();
            foreach (Enemy other in spawner.Alive)
                if (other != enemy) _others.Add(other);
            foreach (Enemy other in _others) other.TakeDamage(other.HitPoints, other.transform.position);
        }
    }
}
