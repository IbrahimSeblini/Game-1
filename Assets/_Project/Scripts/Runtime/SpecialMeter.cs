using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Star Lance charge, 0 to 1. Every kill counts the same; half the level's enemies charge it (at least 150), so a
    /// mid or late level gives 1 or 2 Lances (owner). Kills by the Star Lance itself add nothing.
    /// </summary>
    public class SpecialMeter : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;
        [SerializeField] SpecialConfig config;
        [SerializeField] LevelDirector director;

        // Below this much short of full, the meter counts as full (adding 1/N, N times, can fall short by rounding).
        const float Rounding = 0.0001f;

        public float Charge { get; private set; }
        /// <summary>Share of the kills no longer needed, 0 to 1 (Capacitor upgrade).</summary>
        public float KillCut { get; set; }
        /// <summary>Kills that charge the Lance from empty, upgrades included.</summary>
        public int KillsNeeded => Mathf.Max(1, Mathf.RoundToInt(BaseKills * (1f - Mathf.Clamp01(KillCut))));

        /// <summary>Kills that charge it with no upgrade, for the level being played.</summary>
        public int BaseKills => KillsFor(config, director.Level);

        public static int KillsFor(SpecialConfig config, LevelDefinition level) =>
            Mathf.Max(config.minimumKills, Mathf.CeilToInt(level.EnemyCount * config.levelShare));
        public bool IsFull => Charge >= 1f;
        /// <summary>Set while the Star Lance fires.</summary>
        public bool Locked { get; set; }

        public event Action<float> Changed;

        void OnEnable() => spawner.Killed += OnKilled;
        void OnDisable() => spawner.Killed -= OnKilled;

        void OnKilled(Vector3 position, Enemy enemy) => Add(1f / KillsNeeded);

        public void Add(float amount)
        {
            if (Locked || amount <= 0f || IsFull) return;
            Charge = Charge + amount >= 1f - Rounding ? 1f : Charge + amount;
            Changed?.Invoke(Charge);
        }

        public bool Spend()
        {
            if (!IsFull) return false;
            Charge = 0f;
            Changed?.Invoke(Charge);
            return true;
        }
    }
}
