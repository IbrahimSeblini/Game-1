using System;
using System.Globalization;
using UnityEngine;

namespace Game
{
    /// <summary>Everything the hangar sells: what each level of an upgrade gives and what it costs.</summary>
    [CreateAssetMenu(menuName = "Game/Upgrade Catalog")]
    public class UpgradeCatalog : ScriptableObject
    {
        [Serializable]
        public class Upgrade
        {
            public UpgradeStat stat;
            public UpgradeCategory category;
            [Tooltip("The plane id it is sold for; empty = every ship (each ship still buys its own levels).")]
            public string ship = "";
            public string title;
            [Tooltip("One short line: what it does.")]
            public string description;
            [Tooltip("How the value of a level reads, e.g. \"+{0:0%}\" (0.15 reads +15%).")]
            public string effect;
            [Tooltip("The effect at each level, level 1 first.")]
            public float[] values = Array.Empty<float>();
            [Tooltip("Gold for each level, level 1 first.")]
            public int[] costs = Array.Empty<int>();

            public int MaxLevel => Mathf.Min(values.Length, costs.Length);

            public bool IsFor(string shipId) => string.IsNullOrEmpty(ship) || ship == shipId;

            /// <summary>The effect at <paramref name="level"/>; 0 when nothing is bought.</summary>
            public float ValueAt(int level) => level <= 0 || MaxLevel == 0 ? 0f : values[Mathf.Min(level, MaxLevel) - 1];

            /// <summary>Gold for the level after <paramref name="level"/>; 0 when there is none.</summary>
            public int CostAfter(int level) => level >= 0 && level < MaxLevel ? costs[level] : 0;

            /// <summary>The effect of <paramref name="level"/> as the hangar shows it.</summary>
            public string Describe(int level) => string.Format(CultureInfo.InvariantCulture, effect, ValueAt(level));
        }

        /// <summary>A tab of the hangar.</summary>
        [Serializable]
        public class Category
        {
            public UpgradeCategory category;
            [Tooltip("The plane id whose own tab this is; empty = a tab every ship has.")]
            public string ship = "";
            public string title;
            public string tagline;
            public Sprite icon;

            public bool IsFor(string shipId) => string.IsNullOrEmpty(ship) || ship == shipId;
        }

        public Category[] categories = Array.Empty<Category>();
        public Upgrade[] upgrades = Array.Empty<Upgrade>();

        /// <summary>The tabs the hangar shows for ship <paramref name="shipId"/>: the shared ones, then its own.</summary>
        public System.Collections.Generic.List<Category> TabsFor(string shipId)
        {
            var tabs = new System.Collections.Generic.List<Category>();
            foreach (Category c in categories)
                if (c.IsFor(shipId)) tabs.Add(c);
            return tabs;
        }

        public Upgrade Find(UpgradeStat stat)
        {
            foreach (Upgrade upgrade in upgrades)
                if (upgrade.stat == stat) return upgrade;
            return null;
        }

        /// <summary>The effect of <paramref name="stat"/> at <paramref name="level"/>; 0 when the catalog lacks it.</summary>
        public float Value(UpgradeStat stat, int level) => Find(stat)?.ValueAt(level) ?? 0f;
    }
}
