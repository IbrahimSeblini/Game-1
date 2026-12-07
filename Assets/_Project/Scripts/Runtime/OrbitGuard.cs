using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Orbiter: drones circle it and take the shots meant for it. Destroy them or shoot through a gap; once the
    /// saucer is gone the drones fly off downwards.
    /// </summary>
    public class OrbitGuard : MonoBehaviour, IEnemyPart
    {
        [SerializeField] OrbitConfig config;

        Enemy[] _drones;
        EnemySpawner _spawner;
        float _angle;

        public OrbitConfig Config => config;

        public int Guards
        {
            get
            {
                int count = 0;
                if (_drones != null)
                    foreach (Enemy drone in _drones)
                        if (drone != null) count++;
                return count;
            }
        }

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _angle = 0f;
            _drones ??= new Enemy[config.drones];
            for (int i = 0; i < _drones.Length; i++) _drones[i] = _spawner.Spawn(config.drone, Around(i));
            _spawner.Removed += OnRemoved;
        }

        Vector2 Around(int index)
        {
            float angle = (_angle + index * 360f / _drones.Length) * Mathf.Deg2Rad;
            return (Vector2)transform.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * config.radius;
        }

        void Update()
        {
            if (_drones == null) return;
            _angle += config.degreesPerSecond * Time.deltaTime;
            for (int i = 0; i < _drones.Length; i++)
                if (_drones[i] != null) _drones[i].transform.position = Around(i);
        }

        // Drones are pooled: one that leaves play is let go at once, so a reused one is never mistaken for a guard.
        void OnRemoved(Enemy enemy)
        {
            for (int i = 0; i < _drones.Length; i++)
                if (_drones[i] == enemy) _drones[i] = null;
        }

        void OnDisable()
        {
            if (_spawner == null) return;
            _spawner.Removed -= OnRemoved;
            _spawner = null;
            for (int i = 0; i < _drones.Length; i++)
            {
                if (_drones[i] == null) continue;
                Vector2 away = ((Vector2)(_drones[i].transform.position - transform.position)).normalized;
                var way = new Vector2(away.x, -Mathf.Abs(away.y) - config.scatterDrop);
                _drones[i].GetComponent<OrbitDrone>().Scatter(way.normalized * config.scatterSpeed);
                _drones[i] = null;
            }
        }
    }
}
