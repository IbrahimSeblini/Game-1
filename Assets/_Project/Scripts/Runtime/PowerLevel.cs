using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Weapon power, 1 to the weapon's top level. Power items raise it; every hit lowers it by one, except the hits
    /// the Power guard upgrade covers.
    /// </summary>
    public class PowerLevel : MonoBehaviour
    {
        [SerializeField] WeaponConfig weapon;
        [SerializeField] PlayerHealth health;

        public int Current { get; private set; } = 1;
        /// <summary>Power levels past the standard ones (Overdrive upgrade).</summary>
        public int ExtraLevels { get; set; }
        /// <summary>Hits left this level that don't lower the power (Power guard upgrade).</summary>
        public int Guards { get; set; }
        public int Max => Mathf.Clamp(weapon.standardLevels + ExtraLevels, 1, weapon.MaxLevel);
        public bool IsMax => Current >= Max;

        public event Action<int> Changed;

        /// <summary>Another plane's gun and its power stages (PlaneLoadout).</summary>
        public void Use(WeaponConfig gun) => weapon = gun;
        /// <summary>A hit that would have lowered the power was covered by the Power guard.</summary>
        public event Action Guarded;

        void OnEnable() => health.Damaged += OnHit;

        void OnDisable() => health.Damaged -= OnHit;

        void OnHit()
        {
            if (Guards > 0 && Current > 1)
            {
                Guards--;
                Guarded?.Invoke();
                return;
            }
            Lower();
        }

        /// <summary>Returns false when already at the top level.</summary>
        public bool Raise()
        {
            if (IsMax) return false;
            Current++;
            Changed?.Invoke(Current);
            return true;
        }

        public void Lower()
        {
            if (Current <= 1) return;
            Current--;
            Changed?.Invoke(Current);
        }
    }
}
