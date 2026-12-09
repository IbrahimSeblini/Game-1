using UnityEngine;

namespace Game
{
    /// <summary>Admiral Minos's thunder: lightning lanes struck round the ship.</summary>
    [CreateAssetMenu(menuName = "Game/Minos Thunder Config")]
    public class MinosThunderConfig : ScriptableObject
    {
        [Tooltip("Half the width of a lane that hurts (world units).")]
        [Min(0)] public float laneHalfWidth = 0.45f;
        [Tooltip("Distance between neighbouring lanes of a wave (world units); the middle one is on the ship.")]
        [Min(0)] public float laneSpacing = 2.8f;
        [Tooltip("Half the width of the play field (world units).")]
        [Min(0)] public float fieldHalfWidth = 7.5f;
        [Tooltip("Lanes stay this far inside the field's side edges (world units).")]
        [Min(0)] public float edgeMargin = 0.8f;
        [Tooltip("How long a strike lasts (seconds).")]
        [Min(0)] public float strikeTime = 0.35f;
        [Tooltip("Half the height a lane covers, from the middle of the screen (world units).")]
        [Min(0)] public float halfHeight = 14f;
    }
}
