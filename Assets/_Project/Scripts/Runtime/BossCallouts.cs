using UnityEngine;

namespace Game
{
    /// <summary>Shouts the boss's arrival, each new phase and its defeat.</summary>
    public class BossCallouts : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] Callouts callouts;
        [SerializeField] Color warningColor = new(1f, 0.3f, 0.25f);
        [SerializeField] Color victoryColor = new(1f, 0.82f, 0.25f);

        BossBrain _boss;

        void OnEnable()
        {
            director.Spawned += OnSpawned;
            spawner.Killed += OnKilled;
        }

        void OnDisable()
        {
            director.Spawned -= OnSpawned;
            spawner.Killed -= OnKilled;
            Follow(null);
        }

        void OnSpawned(Enemy enemy, int wave)
        {
            if (!enemy.TryGetComponent(out BossBrain boss)) return;
            Follow(boss);
            callouts.Show($"WARNING!\n{boss.Config.pilotName}", warningColor);
        }

        void OnPhase(int phase)
        {
            string shout = _boss.Config.phases[phase].shout;
            string name = string.IsNullOrEmpty(_boss.Config.machineName) ? _boss.Config.pilotName : _boss.Config.machineName;
            callouts.Show(string.IsNullOrEmpty(shout) ? $"{name}\nENRAGED!" : shout, warningColor);
        }

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (_boss == null || enemy.gameObject != _boss.gameObject) return;
            callouts.Show($"{_boss.Config.pilotName}\nDEFEATED!", victoryColor);
            Follow(null);
        }

        void Follow(BossBrain boss)
        {
            if (_boss != null) _boss.PhaseChanged -= OnPhase;
            _boss = boss;
            if (_boss != null) _boss.PhaseChanged += OnPhase;
        }
    }
}
