using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Gold earned in a level. Every kill pays at once and is kept even when the ship is lost; winning pays the
    /// level's bonus, in full only the first time. The profile is saved when the level is won and when it ends.
    /// </summary>
    public class LevelGold : MonoBehaviour
    {
        [SerializeField] EconomyConfig config;
        [SerializeField] LevelDirector director;
        [SerializeField] EnemySpawner spawner;

        float _carry;

        /// <summary>Multiplies all gold earned (Salvage upgrade).</summary>
        public float Multiplier { get; set; } = 1f;
        public int FromKills { get; private set; }
        public int WinBonus { get; private set; }
        /// <summary>The level was won for the first time.</summary>
        public bool FirstWin { get; private set; }
        public int Total => FromKills + WinBonus;

        /// <summary>The level's gold so far.</summary>
        public event Action<int> Changed;
        /// <summary>The level was won and its bonus paid.</summary>
        public event Action Settled;

        void OnEnable()
        {
            spawner.Killed += OnKilled;
            director.Completed += OnCompleted;
        }

        void OnDisable()
        {
            spawner.Killed -= OnKilled;
            director.Completed -= OnCompleted;
            // Leaving the level (lost, restarted, menu, quit): what was earned is kept.
            Profile.Save();
        }

        void OnKilled(Vector3 position, Enemy enemy)
        {
            // Kills pay little each now: the fractions are carried, so small kills still add up.
            _carry += enemy.Config.gold * director.Level.goldScale * config.killGoldShare * Multiplier +
                      config.killGoldBonus;
            int gold = Mathf.FloorToInt(_carry);
            _carry -= gold;
            if (gold <= 0) return;
            FromKills += gold;
            Profile.AddGold(gold);
            Changed?.Invoke(Total);
        }

        void OnCompleted()
        {
            // Levels outside the catalog (the developer boss test) pay no bonus.
            int index = director.Index;
            if (index >= 0)
            {
                FirstWin = !Profile.HasWon(index);
                float share = FirstWin ? 1f : config.replayWinShare;
                WinBonus = Mathf.RoundToInt(director.Level.winGold * config.winGoldShare * share * Multiplier);
                Profile.MarkWon(index);
                Profile.AddGold(WinBonus);
                Changed?.Invoke(Total);
            }
            Profile.Save();
            Settled?.Invoke();
        }
    }
}
