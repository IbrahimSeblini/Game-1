using UnityEngine;

namespace Game
{
    /// <summary>
    /// Gives the ship the upgrades bought in the hangar when a level starts: the only script that turns upgrade levels
    /// into the values the ship's parts use. Early, so every part has its values before any Start.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class ShipUpgrades : MonoBehaviour
    {
        [SerializeField] UpgradeCatalog catalog;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] PowerLevel power;
        [SerializeField] PlayerHealth health;
        [SerializeField] HullRepair repair;
        [SerializeField] PlayerMovement movement;
        [SerializeField] ItemMagnet magnet;
        [SerializeField] LevelGold gold;
        [SerializeField] SpecialMeter meter;
        [SerializeField] StarLance lance;
        [SerializeField] Wingmen wingmen;
        [SerializeField] WingmanRecall recall;
        [SerializeField] PickupCollector collector;
        [Tooltip("The plane flown: its speed multiplies the Thrusters upgrade.")]
        [SerializeField] PlaneLoadout loadout;

        public UpgradeCatalog Catalog => catalog;

        float Value(UpgradeStat stat) => catalog.Value(stat, Profile.LevelOf(stat), Profile.FlownShip);

        int Count(UpgradeStat stat) => Mathf.RoundToInt(Value(stat));

        void Awake()
        {
            weapon.DamageScale = 1f + Value(UpgradeStat.BeamDamage);
            weapon.FireRateScale = 1f + Value(UpgradeStat.FireRate);
            weapon.CriticalChance = Value(UpgradeStat.CriticalShots);
            power.ExtraLevels = Count(UpgradeStat.Overdrive);
            power.Guards = Count(UpgradeStat.PowerGuard);

            health.SetArmour(Count(UpgradeStat.Armour));
            health.ExtraRecovery = Value(UpgradeStat.ShockAbsorbers);
            repair.Interval = Value(UpgradeStat.SelfRepair);
            health.LastStands = Count(UpgradeStat.LastStand);
            health.Shields = Count(UpgradeStat.Shield);

            float planeSpeed = loadout != null ? loadout.Plane.speedScale : 1f;
            movement.SpeedScale = (1f + Value(UpgradeStat.Thrusters)) * planeSpeed;
            magnet.Radius = Value(UpgradeStat.ItemMagnet);
            gold.Multiplier = 1f + Value(UpgradeStat.Salvage);
            collector.Repairs = Count(UpgradeStat.FieldRepairs);

            lance.Owned = Count(UpgradeStat.LanceUnlock) > 0;
            // Not bought: the meter stays empty, so nothing suggests it can be used.
            meter.Locked = !lance.Owned;
            meter.KillCut = Value(UpgradeStat.LanceCharge);
            lance.ExtraDuration = Value(UpgradeStat.LanceDuration);
            lance.DamageScale = 1f + Value(UpgradeStat.LanceVoltage);
            lance.WidthScale = 1f + Value(UpgradeStat.LanceWidth);

            wingmen.DamageScale = 1f + Value(UpgradeStat.WingmanGuns);
            wingmen.Armour = Count(UpgradeStat.WingmanArmour);
            wingmen.FireRateScale = 1f + Value(UpgradeStat.WingmanFireRate);
            foreach (UpgradeStat stat in Wingmen.SquadStats) wingmen.SetBonus(stat, Value(stat));
            recall.Delay = Value(UpgradeStat.RecallBeacon);
        }

        // What the ship starts the level with (after every Awake, so the parts are ready).
        void Start()
        {
            int startPower = Count(UpgradeStat.HotStart);
            while (power.Current < startPower && power.Raise()) { }
            meter.Add(Value(UpgradeStat.PreCharge));
            if (Count(UpgradeStat.Escort) > 0) wingmen.Summon();
        }
    }
}
