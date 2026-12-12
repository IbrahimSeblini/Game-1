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
        RecallBeacon,

        // Added with Sector 5, one per tab (appended, so saved profiles keep their meaning)
        PowerGuard,
        Shield,
        FieldRepairs,
        LanceWidth,
        WingmanFireRate,
        // Added with the Disc Laser's long cooldown (owner, 2026-12-11)
        LaserCooldown,

        // Each ship's own upgrades (owner, 2026-12-11: upgrades are bought per ship, some only for one ship)
        // larva2000
        LaserDuration,
        LaserPower,
        CrescentPower,
        MissileRate,
        // Red Comet
        DashCooldown,
        DashPower,
        DashReach,
        NeedlePierce,
        Slipstream,
        // Thunder Hog
        SlamRadius,
        SlamPower,
        SlamCooldown,
        PelletReach,
        SlamGuard,
        // Iron Anvil
        CannonCharge,
        SlugPower,
        OverchargeTime,
        OverchargeCooldown,
        TwinBarrel,
        // Hive
        DroneCount,
        DronePower,
        DroneSpeed,
        SwarmSize,
        SwarmCooldown,
        // Ruby Prism
        CrystalCount,
        CrystalReach,
        BurstPower,
        QuickFocus,
        BurstCooldown,

        // Each wingman squad's own upgrades (owner, 2026-12-11); the escort's are WingmanGuns and WingmanFireRate
        // Gunships
        GunshipShells,
        GunshipBurst,
        // Shield drones
        ShieldArcs,
        ShieldRecharge,
        // Bombers
        BomberWarheads,
        BomberTurnaround,
        // Bought before use (owner 2026-12-12): the Star Lance, and larva2000's Disc Laser
        LanceUnlock,
        DiscLaserUnlock
    }

    /// <summary>The hangar's tabs: five for every ship, then one per ship for its own upgrades.</summary>
    public enum UpgradeCategory
    {
        Weapon,
        Hull,
        Systems,
        StarLance,
        Wingmen,
        /// <summary>larva2000's own tab (the Disc Laser, crescents and missiles).</summary>
        DiscLaser,
        RedComet,
        ThunderHog,
        IronAnvil,
        Hive,
        RubyPrism
    }
}
