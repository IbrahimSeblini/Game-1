using UnityEngine;

namespace Game
{
    /// <summary>
    /// Gives the player the weapon power and wingmen the level starts with (the developer boss test starts as a good
    /// run reaches the boss). Quietly: no item callouts.
    /// </summary>
    public class StartingLoadout : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] PowerLevel power;
        [SerializeField] Wingmen wingmen;

        void Start()
        {
            LevelDefinition level = director.Level;
            while (power.Current < level.startPower && power.Raise()) { }
            if (level.startWingmen) wingmen.Summon();
        }
    }
}
