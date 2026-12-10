using UnityEngine;

namespace Game
{
    /// <summary>How the hero's picture animates: its engine loop and when it shows its banked poses.</summary>
    [CreateAssetMenu(menuName = "Game/Hero Animation Config")]
    public class HeroAnimationConfig : ScriptableObject
    {
        [Tooltip("Frames per second of every loop (level, half bank, full bank). The loops share one clock, so a " +
                 "change of pose does not restart the engine flicker.")]
        [Min(1)] public float framesPerSecond = 12f;
        [Tooltip("Lean (0 level to 1 full, from ShipBank) from which the half-banked pose shows.")]
        [Range(0, 1)] public float halfBankAt = 0.25f;
        [Tooltip("Lean from which the fully banked pose shows.")]
        [Range(0, 1)] public float fullBankAt = 0.7f;
    }
}
