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
            [Tooltip("The wingman squad id it improves (Wingmen tab); empty = every squad.")]
            public string squad = "";
            public string title;
            [Tooltip("One short line: what it does.")]
            public string description;
            [Tooltip("How the value of a level reads, e.g. \"+{0:0%}\" (0.15 reads +15%).")]
            public string effect;
            [Tooltip("The effect at each level, level 1 first.")]
            public float[] values = Array.Empty<float>();
            [Tooltip("Gold for each level, level 1 first.")]
            public int[] costs = Array.Empty<int>();
            [Tooltip("A shared upgrade tuned to a ship's design (owner, 2026-12-11: the Comet gets little armour but more " +
                     "speed and damage...): that ship's own values and prices. Ships without one use the ones above.")]
            public Variant[] variants = Array.Empty<Variant>();

            public int MaxLevel => Mathf.Min(values.Length, costs.Length);

            Variant VariantFor(string shipId)
            {
                if (variants == null || string.IsNullOrEmpty(shipId)) return null;
                foreach (Variant v in variants)
                    if (v.ship == shipId) return v;
                return null;
            }

            /// <summary>The values ship <paramref name="shipId"/> gets from this upgrade, level 1 first.</summary>
            public float[] ValuesFor(string shipId) => VariantFor(shipId)?.values ?? values;

            /// <summary>The prices ship <paramref name="shipId"/> pays, level 1 first.</summary>
            public int[] CostsFor(string shipId) => VariantFor(shipId)?.costs ?? costs;

            public int MaxLevelFor(string shipId) => Mathf.Min(ValuesFor(shipId).Length, CostsFor(shipId).Length);

            /// <summary>The effect at <paramref name="level"/> for ship <paramref name="shipId"/>; 0 when nothing is bought.</summary>
            public float ValueAt(string shipId, int level)
            {
                int max = MaxLevelFor(shipId);
                return level <= 0 || max == 0 ? 0f : ValuesFor(shipId)[Mathf.Min(level, max) - 1];
            }

            /// <summary>Gold ship <paramref name="shipId"/> pays for the level after <paramref name="level"/>; 0 when there is none.</summary>
            public int CostAfter(string shipId, int level) =>
                level >= 0 && level < MaxLevelFor(shipId) ? CostsFor(shipId)[level] : 0;

            public string Describe(string shipId, int level) =>
                string.Format(CultureInfo.InvariantCulture, effect, ValueAt(shipId, level));

            public bool IsFor(string shipId) => string.IsNullOrEmpty(ship) || ship == shipId;

            public bool IsForSquad(string squadId) => string.IsNullOrEmpty(squad) || squad == squadId;

            /// <summary>The effect at <paramref name="level"/>; 0 when nothing is bought.</summary>
            public float ValueAt(int level) => level <= 0 || MaxLevel == 0 ? 0f : values[Mathf.Min(level, MaxLevel) - 1];

            /// <summary>Gold for the level after <paramref name="level"/>; 0 when there is none.</summary>
            public int CostAfter(int level) => level >= 0 && level < MaxLevel ? costs[level] : 0;

            /// <summary>The effect of <paramref name="level"/> as the hangar shows it.</summary>
            public string Describe(int level) => string.Format(CultureInfo.InvariantCulture, effect, ValueAt(level));
        }

        /// <summary>One ship's own values and prices for a shared upgrade.</summary>
        [Serializable]
        public class Variant
        {
            public string ship;
            public float[] values = Array.Empty<float>();
            public int[] costs = Array.Empty<int>();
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

        /// <summary>The effect of <paramref name="stat"/> at <paramref name="level"/> for ship <paramref name="shipId"/>.</summary>
        public float Value(UpgradeStat stat, int level, string shipId) => Find(stat)?.ValueAt(shipId, level) ?? 0f;
    }
}
