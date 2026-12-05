using UnityEngine;

namespace Game
{
    /// <summary>The Sower: leaves a mine behind every so often while it is on screen.</summary>
    public class MineLayer : MonoBehaviour, IEnemyPart
    {
        [SerializeField] MineLayerConfig config;

        EnemySpawner _spawner;
        float _timer;

        public MineLayerConfig Config => config;

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _timer = config.firstDelay;
        }

        void Update()
        {
            if (_spawner == null) return;
            _timer -= Time.deltaTime;
            if (_timer > 0f || Mathf.Abs(transform.position.x) > config.maxX) return;
            _timer = config.interval;
            _spawner.Spawn(config.mine, transform.position);
        }
    }
}
