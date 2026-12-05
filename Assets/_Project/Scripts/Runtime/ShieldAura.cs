using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Warden's shield: enemies near it take no damage from shots until it is destroyed (the Star Lance goes
    /// through). Never shields itself, another Warden or a boss.
    /// </summary>
    public class ShieldAura : MonoBehaviour, IEnemyPart
    {
        [SerializeField] ShieldConfig config;

        EnemySpawner _spawner;

        public ShieldConfig Config => config;

        public void Arm(in EnemyContext context) => _spawner = context.Spawner;

        void Update()
        {
            if (_spawner == null) return;
            Vector2 centre = transform.position;
            float reach = config.radius * config.radius;
            foreach (Enemy enemy in _spawner.Alive)
            {
                if (((Vector2)enemy.transform.position - centre).sqrMagnitude > reach) continue;
                if (enemy.TryGetComponent(out ShieldAura _) || enemy.TryGetComponent(out BossBrain _)) continue;
                enemy.Shield();
            }
        }
    }
}
