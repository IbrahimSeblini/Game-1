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
        /// <summary>Ids of the Fleet planes bought (the free one is always owned).</summary>
        public List<string> planes = new();
        /// <summary>Id of the plane flown; empty = the hero's.</summary>
        public string plane = "";
        /// <summary>Ids of the wingman squads bought (the escort is always owned).</summary>
        public List<string> squads = new();
        /// <summary>Id of the squad the Wingmen item calls in; empty = the escort.</summary>
        public string squad = "";
    }

    [Serializable]
    public struct UpgradeLevel
    {
        /// <summary>The <see cref="UpgradeStat"/> name.</summary>
        public string stat;
        public int level;
        /// <summary>The ship it was bought for (a plane id). Empty in profiles from before the Fleet: larva2000.</summary>
        public string ship;
    }
}
