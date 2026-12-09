using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Dock Wall Config")]
    public class DockWallConfig : ScriptableObject
    {
        [Tooltip("Half the width of the gap between the two walls, in units.")]
        [Min(0.5f)] public float gapHalfWidth = 1.8f;
        [Tooltip("Half the walls' thickness, in units.")]
        [Min(0.1f)] public float halfThickness = 0.45f;
        [Tooltip("How far each wall runs out from the gap, in units (well past the screen's edge).")]
        [Min(1)] public float wallLength = 16f;
        [Tooltip("Damage a wall does to the ship that touches it.")]
        [Min(1)] public int damage = 1;
    }
}
