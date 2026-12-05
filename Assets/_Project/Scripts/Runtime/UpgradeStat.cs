namespace Game
{
    /// <summary>
    /// What an upgrade improves; one upgrade per value. The names are written into the saved profile: never rename
    /// one, only add new ones.
    /// </summary>
    public enum UpgradeStat
    {
        // Weapon: the Falcon Beam
        BeamDamage,
        FireRate,
        CriticalShots,
        Overdrive,

        // Hull
        Armour,
        ShockAbsorbers,
        SelfRepair,
        LastStand,

        // Systems
        Thrusters,
        ItemMagnet,
        HotStart,
        Salvage,

        // Star Lance
        LanceCharge,
        LanceDuration,
        LanceVoltage,
        PreCharge,

        // Wingmen
        WingmanGuns,
        WingmanArmour,
        Escort,
        RecallBeacon
    }

    /// <summary>The hangar's tabs.</summary>
    public enum UpgradeCategory
    {
        Weapon,
        Hull,
        Systems,
        StarLance,
        Wingmen
    }
}
