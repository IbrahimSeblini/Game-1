using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Drops a wave's reward item where its last enemy falls, but only if the wave was destroyed (almost) completely:
    /// big waves may lose a few enemies off screen (<see cref="PickupConfig.waveEscapeShare"/>), small ones none.
    /// While the ship is weak, any wave it hit at least once pays (<see cref="PickupConfig.catchUpBelowPower"/>).
    /// </summary>
    public class WaveRewards : MonoBehaviour
    {
        struct Tally
        {
            public int Kills;
            public int Gone;
            public Vector3 LastKill;
        }

        [SerializeField] LevelDirector director;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] Pools pools;
        [SerializeField] PickupConfig config;
        [Tooltip("The ship's weapon power, for the catch-up rule. Optional.")]
        [SerializeField] PowerLevel power;
        [Tooltip("Rewards are dropped at least this far inside the screen edges.")]
        [SerializeField] Vector2 dropArea = new(6.4f, 12f);

        readonly Dictionary<Enemy, int> _waveOf = new();
        readonly Dictionary<int, Tally> _tallies = new();

        public event Action<Pickup> Dropped;

        void OnEnable()
        {
            director.Loaded += OnLoaded;
            director.Spawned += OnSpawned;
            spawner.Killed += OnKilled;
            spawner.Removed += OnRemoved;
        }

        void OnDisable()
        {
            director.Loaded -= OnLoaded;
            director.Spawned -= OnSpawned;
            spawner.Killed -= OnKilled;
            spawner.Removed -= OnRemoved;
        }

        void OnLoaded()
        {
            _waveOf.Clear();
            _tallies.Clear();
            foreach (LevelDefinition.Wave wave in director.Level.waves)
                if (wave.reward != null) pools.For(wave.reward).Prewarm(1);
        }

        void OnSpawned(Enemy enemy, int wave)
        {
            // Items that drop from a share of kills instead are skipped (ItemDrops, owner 2026-12-12: power, wingmen).
            Pickup reward = director.Level.waves[wave].reward;
            if (reward != null && config.DropChance(reward.Kind) <= 0f) _waveOf[enemy] = wave;
        }

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (!_waveOf.TryGetValue(enemy, out int wave)) return;
            Tally tally = _tallies.GetValueOrDefault(wave);
            tally.Kills++;
            tally.LastKill = position;
            _tallies[wave] = tally;
        }

        void OnRemoved(Enemy enemy)
        {
            if (!_waveOf.Remove(enemy, out int wave)) return;
            Tally tally = _tallies.GetValueOrDefault(wave);
            tally.Gone++;
            _tallies[wave] = tally;

            LevelDefinition.Wave definition = director.Level.waves[wave];
            if (tally.Gone < definition.count || tally.Kills == 0) return;
            bool catchingUp = power != null && power.Current < config.catchUpBelowPower;
            if (!catchingUp && tally.Kills < definition.count - config.EscapesAllowed(definition.count)) return;
            Drop(definition.reward, tally.LastKill);
        }

        void Drop(Pickup prefab, Vector3 position)
        {
            position.x = Mathf.Clamp(position.x, -dropArea.x, dropArea.x);
            position.y = Mathf.Min(position.y, dropArea.y);
            Pool<Pickup> pool = pools.For(prefab);
            Pickup pickup = pool.Get(position);
            pickup.Drop(pool.ReleaseAction);
            Dropped?.Invoke(pickup);
        }
    }
}
