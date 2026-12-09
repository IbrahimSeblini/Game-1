using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Magnet Config")]
    public class MagnetConfig : ScriptableObject
    {
        [Tooltip("The ship's shots inside this circle are pushed away from the middle, in units.")]
        [Min(0.5f)] public float radius = 3.2f;
        [Tooltip("How hard shots are pushed, in units a second per second (their speed stays the same).")]
        [Min(0)] public float push = 90f;
    }
}
