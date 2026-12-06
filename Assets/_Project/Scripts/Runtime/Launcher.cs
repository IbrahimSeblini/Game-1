using UnityEngine;

namespace Game
{
    /// <summary>Launches small enemies from its bay every so often while it holds still.</summary>
    public class Launcher : MonoBehaviour, IEnemyPart
    {
        [SerializeField] LauncherConfig config;
        [SerializeField] GameObject warning;

        IHoldsStill _hold;
        EnemySpawner _spawner;
        LevelDefinition.Difficulty _difficulty;
        string _name;
        float _timer;

        public LauncherConfig Config => config;

        /// <summary>A launch happened.</summary>
        public event System.Action Launched;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _difficulty = context.Difficulty;
            _name = config.launched.name + "(";
            _timer = config.firstDelay;
            warning.SetActive(false);
        }

        void Update()
        {
            if (_spawner == null) return;
            if (_hold != null && !_hold.IsHolding)
            {
                warning.SetActive(false);
                _timer = Mathf.Max(_timer, config.telegraphTime);
                return;
            }
            _timer -= Time.deltaTime;
            warning.SetActive(_timer > 0f && _timer <= config.telegraphTime);
            if (_timer > 0f) return;
            _timer = config.interval / Mathf.Max(0.1f, _difficulty.fireRate);
            warning.SetActive(false);
            int alive = 0;
            foreach (Enemy enemy in _spawner.Alive)
                if (enemy.name.StartsWith(_name)) alive++;
            if (alive + config.perLaunch > config.maxAlive) return;
            for (int i = 0; i < config.perLaunch; i++)
            {
                float side = config.perLaunch == 1 ? 0f : (i - (config.perLaunch - 1) * 0.5f) * config.spacing;
                _spawner.Spawn(config.launched, (Vector2)transform.position + config.bay + new Vector2(side, 0f));
            }
            Launched?.Invoke();
        }
    }
}
