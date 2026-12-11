using UnityEngine;

namespace Game
{
    /// <summary>
    /// Gold rules. Kills pay their enemy's gold (EnemyConfig) times the level's gold scale (LevelDefinition), kept even
    /// when the ship is lost; winning pays the level's win bonus, in full only the first time.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Economy Config")]
    public class EconomyConfig : ScriptableObject
    {
        [Tooltip("Share of a level's win bonus paid when it is won again.")]
        [Range(0, 1)] public float replayWinShare = 0.25f;

        [Tooltip("Share of an upgrade level's price paid back when it is refunded (owner 2026-12-12: half, so changing " +
                 "your mind costs something).")]
        [Range(0, 1)] public float refundShare = 0.5f;

        [Tooltip("Seconds the refund button waits for the second press that confirms it.")]
        [Min(0.1f)] public float refundConfirmTime = 3f;

        [Tooltip("Developer button in the hangar (owner request, for testing upgrades): gold added per press.")]
        [Min(0)] public int developerGold = 1000;
    }
}
