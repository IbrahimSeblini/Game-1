using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Gravecaller's power: while it lives, an enemy destroyed within its reach rises once as a ghost where it fell.
    /// Ghosts, snake wagons and hounds (which rise on their own) do not rise.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class Necromancy : MonoBehaviour, IEnemyPart
    {
        [SerializeField] NecromancyConfig config;

        Enemy _self;
        EnemySpawner _spawner;
        string _ghostName;

        public NecromancyConfig Config => config;

        void Awake() => _self = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            if (_spawner != null) _spawner.Killed -= Fell;
            _spawner = context.Spawner;
            _ghostName = config.ghost.name + "(";
            _spawner.Killed += Fell;
        }

        void OnDisable()
        {
            if (_spawner == null) return;
            _spawner.Killed -= Fell;
            _spawner = null;
        }

        void Fell(Vector3 at, Enemy dead)
        {
            if (dead == _self || !gameObject.activeInHierarchy) return;
            if (Vector2.Distance(at, transform.position) > config.radius) return;
            if (dead.GetComponent<Materialise>() != null || dead.GetComponent<SnakeMovement>() != null ||
                dead.GetComponent<SplitOnDeath>() != null || dead.GetComponent<BossBrain>() != null) return;
            int ghosts = 0;
            foreach (Enemy alive in _spawner.Alive)
                if (alive.name.StartsWith(_ghostName)) ghosts++;
            if (ghosts >= config.maxGhosts) return;
            _spawner.Spawn(config.ghost, at);
        }
    }
}
