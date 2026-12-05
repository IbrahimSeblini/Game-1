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

        public LevelDefinition.Difficulty For(LevelDefinition level)
        {
            float offence = ShipStrength.Offence(upgrades, Profile.LevelOf, balance, weapon.criticalMultiplier);
            float defence = ShipStrength.Defence(upgrades, Profile.LevelOf, balance, player.maxHealth);
            return ShipStrength.Scale(level.difficulty, balance, offence, defence, level.expectedOffence,
                level.expectedDefence);
        }
    }
}
