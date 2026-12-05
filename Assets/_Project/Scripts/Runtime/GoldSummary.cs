using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>The gold lines of the level-complete screen: the level's total, and where it came from.</summary>
    public class GoldSummary : MonoBehaviour
    {
        [SerializeField] LevelGold gold;
        [SerializeField] Text total;
        [SerializeField] Text detail;

        void OnEnable() => gold.Settled += Show;

        void OnDisable() => gold.Settled -= Show;

        void Show()
        {
            total.text = $"+{GoldLabel.Format(gold.Total)} GOLD";
            string bonus = gold.FirstWin ? "First win" : "Replay bonus";
            detail.text = $"Enemies {GoldLabel.Format(gold.FromKills)}     {bonus} {GoldLabel.Format(gold.WinBonus)}";
        }
    }
}
