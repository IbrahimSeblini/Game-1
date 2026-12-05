using System;
using UnityEngine;

namespace Game
{
    /// <summary>Self-repair upgrade: after a while without being hit, the ship gets 1 health back.</summary>
    public class HullRepair : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;

        float _unhurt;

        /// <summary>Seconds without a hit for each point of health; 0 = no repair.</summary>
        public float Interval { get; set; }

        public event Action Repaired;

        void OnEnable() => health.Damaged += Restart;

        void OnDisable() => health.Damaged -= Restart;

        void Restart() => _unhurt = 0f;

        void Update()
        {
            if (Interval <= 0f || health.IsDead || health.Current >= health.Max)
            {
                _unhurt = 0f;
                return;
            }
            _unhurt += Time.deltaTime;
            if (_unhurt < Interval) return;
            _unhurt = 0f;
            if (health.Heal(1)) Repaired?.Invoke();
        }
    }
}
