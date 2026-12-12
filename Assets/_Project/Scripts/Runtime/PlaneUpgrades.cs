using UnityEngine;

namespace Game
{
    /// <summary>
    /// Gives the flown ship its own upgrades as a level starts (each ship's tab in the hangar): the Disc Laser and
    /// discs, the dash, the slam, the cannon, the drones, the crystals. The shared upgrades are
    /// <see cref="ShipUpgrades"/>'s. Every part gets its value; only the flown ship's parts are switched on.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class PlaneUpgrades : MonoBehaviour
    {
        [SerializeField] UpgradeCatalog catalog;
        [SerializeField] PlayerWeapon weapon;
        [Header("larva2000")]
        [SerializeField] DiscLaser laser;
        [SerializeField] CrescentCutters cutters;
        [SerializeField] TailGuns tail;
        [Header("Red Comet")]
        [SerializeField] AfterburnerDash dash;
        [Header("Thunder Hog")]
        [SerializeField] ThunderSlam slam;
        [Header("Iron Anvil")]
        [SerializeField] ChargeCannon cannon;
        [Header("Hive")]
        [SerializeField] DroneBay bay;
        [SerializeField] DroneSwarm swarm;
        [Header("Ruby Prism")]
        [SerializeField] CrystalOrbit orbit;
        [SerializeField] PrismBurst burst;

        float Value(UpgradeStat stat) => catalog.Value(stat, Profile.LevelOf(stat), Profile.FlownShip);

        int Count(UpgradeStat stat) => Mathf.RoundToInt(Value(stat));

        void Awake()
        {
            laser.Owned = Count(UpgradeStat.DiscLaserUnlock) > 0;
            laser.CooldownCut = Value(UpgradeStat.LaserCooldown);
            laser.ExtraDuration = Value(UpgradeStat.LaserDuration);
            laser.DamageScale = 1f + Value(UpgradeStat.LaserPower);
            cutters.DamageScale = 1f + Value(UpgradeStat.CrescentPower);
            tail.RateScale = 1f + Value(UpgradeStat.MissileRate);

            dash.CooldownCut = Value(UpgradeStat.DashCooldown);
            dash.DamageScale = 1f + Value(UpgradeStat.DashPower);
            dash.ExtraDistance = Value(UpgradeStat.DashReach);
            dash.Slipstream = Value(UpgradeStat.Slipstream);

            slam.ExtraRadius = Value(UpgradeStat.SlamRadius);
            slam.DamageScale = 1f + Value(UpgradeStat.SlamPower);
            slam.CooldownCut = Value(UpgradeStat.SlamCooldown);
            slam.GuardTime = Value(UpgradeStat.SlamGuard);

            cannon.ChargeCut = Value(UpgradeStat.CannonCharge);
            cannon.DamageScale = 1f + Value(UpgradeStat.SlugPower);
            cannon.ExtraSurge = Value(UpgradeStat.OverchargeTime);
            cannon.SurgeCooldownCut = Value(UpgradeStat.OverchargeCooldown);
            cannon.Twin = Count(UpgradeStat.TwinBarrel) > 0;

            bay.ExtraDrones = Count(UpgradeStat.DroneCount);
            bay.DamageScale = 1f + Value(UpgradeStat.DronePower);
            bay.SpeedScale = 1f + Value(UpgradeStat.DroneSpeed);
            swarm.ExtraMinis = Count(UpgradeStat.SwarmSize);
            swarm.CooldownCut = Value(UpgradeStat.SwarmCooldown);

            orbit.ExtraCrystals = Count(UpgradeStat.CrystalCount);
            orbit.ReachScale = 1f + Value(UpgradeStat.CrystalReach);
            burst.DamageScale = 1f + Value(UpgradeStat.BurstPower);
            burst.MinimumCut = Count(UpgradeStat.QuickFocus);
            burst.CooldownCut = Value(UpgradeStat.BurstCooldown);

            // Shared by the ships whose guns pierce or fade.
            weapon.ExtraPierce = Count(UpgradeStat.NeedlePierce);
            weapon.ExtraRange = Value(UpgradeStat.PelletReach);
        }
    }
}
