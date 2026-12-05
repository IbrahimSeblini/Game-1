using System;
using UnityEngine;

namespace Game
{
    /// <summary>Star Lance charge, 0 to 1. Each kill adds its enemy's share; kills by the Star Lance itself add nothing.</summary>
    public class SpecialMeter : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;

        public float Charge { get; private set; }
        /// <summary>Multiplies the charge each kill gives (Lance capacitor upgrade).</summary>
        public float ChargeScale { get; set; } = 1f;
        public bool IsFull => Charge >= 1f;

        /// <summary>Set while the Star Lance fires.</summary>
        public bool Locked { get; set; }

        public event Action<float> Changed;

        void OnEnable() => spawner.Killed += OnKilled;

        void OnDisable() => spawner.Killed -= OnKilled;

        void OnKilled(Vector3 position, Enemy enemy) => Add(enemy.Config.specialCharge * ChargeScale);

        public void Add(float amount)
        {
            if (Locked || amount <= 0f || IsFull) return;
            Charge = Mathf.Min(1f, Charge + amount);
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
