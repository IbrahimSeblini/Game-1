using UnityEngine;

namespace Game
{
    /// <summary>Destroyed, it breaks into smaller pieces (the Tumbler's drones, a rock's halves).</summary>
    [RequireComponent(typeof(Enemy))]
    public class SplitOnDeath : MonoBehaviour, IEnemyPart
    {
        [SerializeField] SplitConfig config;

        EnemySpawner _spawner;

        public SplitConfig Config => config;

        void Awake() => GetComponent<Enemy>().Destroyed += Split;

        public void Arm(in EnemyContext context) => _spawner = context.Spawner;

        void Split()
        {
            if (_spawner == null) return;
            Vector2 at = transform.position;
            for (int i = 0; i < config.count; i++)
            {
                float side = config.count == 1 ? 0f : Mathf.Lerp(-1f, 1f, i / (config.count - 1f));
                Enemy piece = _spawner.Spawn(config.piece, at + new Vector2(side * config.spread, 0f));
                if (piece.TryGetComponent(out RockDrift drift)) drift.Push(side * config.pushSpeed);
            }
        }
    }
}
