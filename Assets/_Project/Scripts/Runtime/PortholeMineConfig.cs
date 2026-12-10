using UnityEngine;

namespace Game
{
    /// <summary>The Emperor's porthole mines: how they spread into a line, sink, and link up with lightning.</summary>
    [CreateAssetMenu(menuName = "Game/Porthole Mine Config")]
    public class PortholeMineConfig : ScriptableObject
    {
        [Header("Spreading out (MineDrift)")]
        [Tooltip("Places in a line, side by side across the field.")]
        [Min(2)] public int places = 7;
        [Tooltip("Half the width of the line (world units).")]
        [Min(0)] public float halfWidth = 6.3f;
        [Tooltip("How far below the porthole the line forms.")]
        [Min(0)] public float drop = 3f;
        [Tooltip("Seconds a mine takes to glide to its place.")]
        [Min(0.05f)] public float glideTime = 0.9f;
        [Tooltip("How fast the line sinks once formed, units a second.")]
        [Min(0)] public float sinkSpeed = 1.6f;
        [Tooltip("A mine dropped this long after the last one starts a new line.")]
        [Min(0)] public float newLineAfter = 1f;

        [Header("Lightning between them (MineLinks)")]
        [Tooltip("Seconds the links only flicker once both ends are in place; then they burn.")]
        [Min(0)] public float warnTime = 0.7f;
        [Tooltip("Half the thickness of a burning link (its hurting band).")]
        [Min(0)] public float linkHalfWidth = 0.2f;
    }
}
