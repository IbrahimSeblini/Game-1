using System;
using UnityEngine;

namespace Game
{
    /// <summary>Applies the items the player flies over. Items that can't be used charge the Star Lance instead.</summary>
    public class PickupCollector : MonoBehaviour
    {
        [SerializeField] PickupConfig config;
        [SerializeField] PlayerHealth health;
        [SerializeField] PowerLevel power;
        [SerializeField] Wingmen wingmen;
        [SerializeField] SpecialMeter meter;

        /// <summary>The item, and whether it had its own effect (false = turned into Star Lance charge).</summary>
        public event Action<PickupKind, bool> Collected;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (health.IsDead || !other.TryGetComponent(out Pickup pickup) || !pickup.gameObject.activeSelf) return;
            pickup.Despawn();
            Collect(pickup.Kind);
        }

        public void Collect(PickupKind kind)
        {
            bool used = kind switch
            {
                PickupKind.Power => power.Raise(),
                PickupKind.Wingmen => wingmen.Summon(),
                _ => false
            };
            if (!used) meter.Add(config.overflowCharge);
            Collected?.Invoke(kind, used);
        }
    }
}
