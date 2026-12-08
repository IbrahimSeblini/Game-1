using UnityEngine;

namespace Game
{
    /// <summary>How a boss's wings beat (Goda Goda's, 10e).</summary>
    [CreateAssetMenu(menuName = "Game/Wing Flap Config")]
    public class WingFlapConfig : ScriptableObject
    {
        [Tooltip("How far each wing swings either way about its root, in degrees.")]
        [Min(0)] public float angle = 7f;
        [Tooltip("Wing beats a second.")]
        [Min(0)] public float beatsPerSecond = 1.6f;
        [Tooltip("At the top of a beat a wing is this much shorter, as if seen tilting towards the camera.")]
        [Range(0f, 0.5f)] public float squash = 0.08f;
    }
}
