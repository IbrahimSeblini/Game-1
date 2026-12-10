using UnityEngine;

namespace Game
{
    /// <summary>How the Emperor's warship moves while it fires its lance and swings its pendulum bolt.</summary>
    [CreateAssetMenu(menuName = "Game/Emperor Motion Config")]
    public class EmperorMotionConfig : ScriptableObject
    {
        [Header("Electro lance")]
        [Tooltip("How fast the ship follows the player sideways while its lance fires (units a second): slow, so it can be outrun.")]
        [Min(0)] public float trackSpeed = 1.6f;
        [Tooltip("How fast it crosses the screen when the lance sweeps (enraged), units a second.")]
        [Min(0)] public float sweepSpeed = 4f;
        [Tooltip("It keeps its middle this far from the screen's centre at most.")]
        [Min(0)] public float maxX = 5f;

        [Header("Coming back")]
        [Tooltip("How fast it glides back to where it hangs after a move, units a second.")]
        [Min(0)] public float returnSpeed = 5f;
        [Tooltip("How fast it turns back upright after a pendulum swing, degrees a second.")]
        [Min(0)] public float uprightSpeed = 40f;
    }
}
