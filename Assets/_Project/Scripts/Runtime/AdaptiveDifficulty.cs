using UnityEngine;

namespace Game
{
    /// <summary>The difficulty a level is played at: its own, raised for a ship stronger than it was built for.</summary>
    public class AdaptiveDifficulty : MonoBehaviour
    {
        [SerializeField] BalanceConfig balance;
        [SerializeField] UpgradeCatalog upgrades;
        [SerializeField] PlayerConfig player;
        [SerializeField] WeaponConfig weapon;
        [Tooltip("The Fleet: a plane's own health counts in its strength, and its own upgrade values.")]
        [SerializeField] PlaneCatalog planes;

        public LevelDefinition.Difficulty For(LevelDefinition level)
        {
            string ship = Profile.FlownShip;
            PlaneDefinition plane = planes != null ? planes.Find(Profile.SelectedPlane) : null;
            int health = player.maxHealth + (plane != null ? plane.health : 0);
            float offence = ShipStrength.Offence(upgrades, Profile.LevelOf, balance, weapon.criticalMultiplier, ship);
            float defence = ShipStrength.Defence(upgrades, Profile.LevelOf, balance, health, ship);
            return ShipStrength.Scale(level.difficulty, balance, offence, defence, level.expectedOffence,
                level.expectedDefence);
        }
    }
}
