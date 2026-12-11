using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Star Lance charge, 0 to 1. Every kill counts the same (owner: 200 kills charge it); kills by the Star Lance itself
    /// add nothing.
    /// </summary>
    public class SpecialMeter : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;
        [SerializeField] SpecialConfig config;

        // Below this much short of full, the meter counts as full (adding 1/N, N times, can fall short by rounding).
        const float Rounding = 0.0001f;

        public float Charge { get; private set; }
        /// <summary>Share of the kills no longer needed, 0 to 1 (Capacitor upgrade).</summary>
        public float KillCut { get; set; }
        /// <summary>Kills that charge the Lance from empty, upgrades included.</summary>
        public int KillsNeeded => Mathf.Max(1, Mathf.RoundToInt(config.killsToCharge * (1f - Mathf.Clamp01(KillCut))));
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
