using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Lancelet's lance burns everything in its column, its own side too: any other enemy inside the beam while it
    /// fires is destroyed. Lure them under it.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class FriendlyFire : MonoBehaviour, IEnemyPart
    {
        [SerializeField] ColumnWarning column;
        [Tooltip("How far into the beam an enemy's middle must be, in units beyond the beam's edge (its body's size).")]
        [SerializeField, Min(0)] float reach = 0.4f;

        Enemy _self;
        EnemySpawner _spawner;
        readonly System.Collections.Generic.List<Enemy> _burnt = new();

        /// <summary>Enemies its lance has destroyed since it entered play.</summary>
        public int Burnt { get; private set; }

        void Awake() => _self = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            Burnt = 0;
        }

        void Update()
        {
            if (_spawner == null || !column.Firing) return;
            _burnt.Clear();
            foreach (Enemy enemy in _spawner.Alive)
                if (enemy != _self && enemy.gameObject.activeSelf && column.Contains(enemy.transform.position, reach))
                    _burnt.Add(enemy);
            foreach (Enemy enemy in _burnt)
            {
                enemy.TakeDamage(enemy.HitPoints + 1f, enemy.transform.position, pierce: true);
                Burnt++;
            }
        }
    }
}
