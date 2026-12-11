using System;
using System.Collections.Generic;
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
        /// <summary>Gold was spent (the amount): the purchase chime.</summary>
        public static event Action<int> Spent;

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
            Spent?.Invoke(amount);
            return true;
        }

        /// <summary>larva2000's plane id: upgrades bought before the Fleet belong to it.</summary>
        public const string HeroShip = "larva2000";

        /// <summary>The plane id of the ship flown (larva2000 until another is chosen).</summary>
        public static string FlownShip => string.IsNullOrEmpty(Data.plane) ? HeroShip : Data.plane;

        static string ShipOf(UpgradeLevel bought) => string.IsNullOrEmpty(bought.ship) ? HeroShip : bought.ship;

        /// <summary>The level of <paramref name="stat"/> bought for the ship flown.</summary>
        public static int LevelOf(UpgradeStat stat) => LevelOf(FlownShip, stat);

        /// <summary>Every ship buys its own upgrade levels (owner, 2026-12-11).</summary>
        public static int LevelOf(string ship, UpgradeStat stat)
        {
            string name = stat.ToString();
            foreach (UpgradeLevel bought in Data.upgrades)
                if (bought.stat == name && ShipOf(bought) == ship) return bought.level;
            return 0;
        }

        /// <summary>Sets the level for the ship flown.</summary>
        public static void SetLevel(UpgradeStat stat, int level) => SetLevel(FlownShip, stat, level);

        public static void SetLevel(string ship, UpgradeStat stat, int level)
        {
            string name = stat.ToString();
            var entry = new UpgradeLevel { stat = name, level = Mathf.Max(0, level), ship = ship };
            int i = Data.upgrades.FindIndex(bought => bought.stat == name && ShipOf(bought) == ship);
            if (i >= 0) Data.upgrades[i] = entry;
            else Data.upgrades.Add(entry);
            Changed?.Invoke();
        }

        /// <summary>Id of the plane chosen; empty for the hero's (see <see cref="FlownShip"/>).</summary>
        public static string SelectedPlane => Data.plane ?? "";

        public static bool OwnsPlane(PlaneDefinition plane) => plane.IsFree || Data.planes.Contains(plane.id);

        /// <summary>Pays for a Fleet plane. False when it is owned already or the gold is short.</summary>
        public static bool BuyPlane(PlaneDefinition plane)
        {
            if (OwnsPlane(plane) || !Spend(plane.price)) return false;
            Data.planes.Add(plane.id);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Flies this plane from now on. False when it is not owned.</summary>
        public static bool SelectPlane(PlaneDefinition plane)
        {
            if (!OwnsPlane(plane)) return false;
            Data.plane = plane.id;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Id of the wingman squad chosen; empty for the escort.</summary>
        public static string SelectedSquad => Data.squad ?? "";

        public static bool OwnsSquad(SquadDefinition squad) =>
            squad.IsFree || (Data.squads ??= new List<string>()).Contains(squad.id);

        /// <summary>Pays for a wingman squad. False when it is owned already or the gold is short.</summary>
        public static bool BuySquad(SquadDefinition squad)
        {
            if (OwnsSquad(squad) || !Spend(squad.price)) return false;
            Data.squads.Add(squad.id);
            Changed?.Invoke();
            return true;
        }

        /// <summary>The Wingmen item calls in this squad from now on. False when it is not owned.</summary>
        public static bool SelectSquad(SquadDefinition squad)
        {
            if (!OwnsSquad(squad)) return false;
            Data.squad = squad.id;
            Changed?.Invoke();
            return true;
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
