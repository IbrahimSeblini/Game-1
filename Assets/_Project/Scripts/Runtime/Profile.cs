using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The player's saved gold, upgrades and first wins. Changes stay in memory until <see cref="Save"/>; a level saves
    /// when it ends (won, lost or left), the hangar after each purchase.
    /// </summary>
    public static class Profile
    {
        static IProfileStore _store;
        static ProfileData _data;

        /// <summary>Where the profile is kept. Setting it (tests do) forgets what was loaded.</summary>
        public static IProfileStore Store
        {
            get => _store ??= new FileProfileStore();
            set
            {
                _store = value;
                _data = null;
            }
        }

        static ProfileData Data => _data ??= Store.Load() ?? new ProfileData();

        public static int Gold => Data.gold;

        /// <summary>Gold or an upgrade changed.</summary>
        public static event Action Changed;

        public static void AddGold(int amount)
        {
            if (amount <= 0) return;
            Data.gold += amount;
            Changed?.Invoke();
        }

        /// <summary>Returns false, spending nothing, when there is not enough gold.</summary>
        public static bool Spend(int amount)
        {
            if (amount < 0 || amount > Data.gold) return false;
            Data.gold -= amount;
            Changed?.Invoke();
            return true;
        }

        public static int LevelOf(UpgradeStat stat)
        {
            string name = stat.ToString();
            foreach (UpgradeLevel bought in Data.upgrades)
                if (bought.stat == name) return bought.level;
            return 0;
        }

        public static void SetLevel(UpgradeStat stat, int level)
        {
            string name = stat.ToString();
            var entry = new UpgradeLevel { stat = name, level = Mathf.Max(0, level) };
            int i = Data.upgrades.FindIndex(bought => bought.stat == name);
            if (i >= 0) Data.upgrades[i] = entry;
            else Data.upgrades.Add(entry);
            Changed?.Invoke();
        }

        public static bool HasWon(int levelIndex) => Data.levelsWon.Contains(levelIndex);

        public static void MarkWon(int levelIndex)
        {
            if (!HasWon(levelIndex)) Data.levelsWon.Add(levelIndex);
        }

        /// <summary>Writes the profile. A failure is logged, never thrown: the game goes on.</summary>
        public static void Save()
        {
            try
            {
                Store.Save(Data);
            }
            catch (Exception e)
            {
                Debug.LogError("The profile could not be saved: " + e.Message);
            }
        }

        /// <summary>Starts over with no gold and no upgrades (not saved until <see cref="Save"/>).</summary>
        public static void Clear()
        {
            _data = new ProfileData();
            Changed?.Invoke();
        }
    }
}
