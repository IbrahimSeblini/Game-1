using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Applies the items the player flies over. Items that can't be used mend the hull while Field repairs last, and
    /// otherwise charge the Star Lance.
    /// </summary>
    public class PickupCollector : MonoBehaviour
    {
        [SerializeField] PickupConfig config;
        [SerializeField] PlayerHealth health;
        [SerializeField] PowerLevel power;
        [SerializeField] Wingmen wingmen;
        [SerializeField] SpecialMeter meter;

        /// <summary>The item, and whether it had its own effect (false = turned into Star Lance charge).</summary>
        public event Action<PickupKind, bool> Collected;
        /// <summary>A spare item gave 1 health back (raised after Collected).</summary>
        public event Action Mended;

        /// <summary>Spare items left this level that give 1 health back (Field repairs upgrade).</summary>
        public int Repairs { get; set; }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (health.IsDead || !other.TryGetComponent(out Pickup pickup) || !pickup.gameObject.activeSelf) return;
            pickup.Despawn();
            Collect(pickup.Kind);
        }

        bool FillLance()
        {
            if (meter.Locked || meter.IsFull) return false;
            meter.Add(1f);
            return true;
        }

        public void Collect(PickupKind kind)
        {
            bool used = kind switch
            {
                PickupKind.Power => power.Raise(),
                PickupKind.Wingmen => wingmen.Summon(),
                PickupKind.LanceCharge => FillLance(),
                _ => false
            };
            bool mended = !used && Repairs > 0 && health.Heal(1);
            if (mended) Repairs--;
            else if (!used) meter.Add(config.overflowCharge);
            Collected?.Invoke(kind, used || mended);
            if (mended) Mended?.Invoke();
        }
    }
}
