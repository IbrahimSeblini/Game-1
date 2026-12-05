using System;
using UnityEngine;

namespace Game
{
    /// <summary>Weapon power, 1 to the weapon's top level. Power items raise it; every hit lowers it by one.</summary>
    public class PowerLevel : MonoBehaviour
    {
        [SerializeField] WeaponConfig weapon;
        [SerializeField] PlayerHealth health;

        public int Current { get; private set; } = 1;
        /// <summary>Power levels past the standard ones (Overdrive upgrade).</summary>
        public int ExtraLevels { get; set; }
        public int Max => Mathf.Clamp(weapon.standardLevels + ExtraLevels, 1, weapon.MaxLevel);
        public bool IsMax => Current >= Max;

        public event Action<int> Changed;

        void OnEnable() => health.Damaged += Lower;

        void OnDisable() => health.Damaged -= Lower;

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
