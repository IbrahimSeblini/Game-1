using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>A gold amount on screen: in a level, what it has earned; on the title and in the hangar, the purse.</summary>
    public class GoldLabel : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [Tooltip("In a level: shows its earnings. Leave empty to show the saved purse.")]
        [SerializeField] LevelGold level;

        void OnEnable()
        {
            if (level != null) level.Changed += Show;
            else Profile.Changed += ShowPurse;
            Show(level != null ? level.Total : Profile.Gold);
        }

        void OnDisable()
        {
            if (level != null) level.Changed -= Show;
            else Profile.Changed -= ShowPurse;
        }

        void ShowPurse() => Show(Profile.Gold);

        void Show(int gold) => label.text = Format(gold);

        /// <summary>Gold as the game writes it: 12,345.</summary>
        public static string Format(int gold) => gold.ToString("N0", CultureInfo.InvariantCulture);
    }
}
