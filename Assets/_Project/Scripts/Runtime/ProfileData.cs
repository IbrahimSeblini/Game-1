using System;
using System.Collections.Generic;

namespace Game
{
    /// <summary>What the saved profile holds: gold, bought upgrades and the levels won at least once.</summary>
    [Serializable]
    public class ProfileData
    {
        /// <summary>Raise when the layout changes, and convert older profiles when loading them.</summary>
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public int gold;
        public List<UpgradeLevel> upgrades = new();
        /// <summary>Catalog indexes of the levels won at least once (their first-win bonus is paid).</summary>
        public List<int> levelsWon = new();
    }

    [Serializable]
    public struct UpgradeLevel
    {
        /// <summary>The <see cref="UpgradeStat"/> name.</summary>
        public string stat;
        public int level;
    }
}
