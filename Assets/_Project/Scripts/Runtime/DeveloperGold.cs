using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Developer button in the hangar (owner request): each press adds gold and saves, to try the upgrades.
    /// Remove before the gift.
    /// </summary>
    public class DeveloperGold : MonoBehaviour
    {
        [SerializeField] EconomyConfig economy;
        [SerializeField] Button button;

        void Awake() => button.onClick.AddListener(Give);

        public void Give()
        {
            Profile.AddGold(economy.developerGold);
            Profile.Save();
        }
    }
}
