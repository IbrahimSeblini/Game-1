using UnityEngine;

namespace Game
{
    /// <summary>A homing rocket that stops near the ship, marks a ring and blows up in it.</summary>
    [CreateAssetMenu(menuName = "Game/Rocket Config")]
    public class RocketConfig : ScriptableObject
    {
        [Tooltip("It stops and arms once this close to the ship.")]
        [Min(0)] public float triggerDistance = 1.7f;
        [Tooltip("It arms after this long in flight even if it never got close.")]
        [Min(0.1f)] public float fuseTime = 4.5f;
        [Tooltip("From marking the ring to the blast: the time to get out (or shoot it).")]
        [Min(0.1f)] public float armTime = 0.75f;
        [Tooltip("Radius of the marked ring and of the blast.")]
        [Min(0.1f)] public float radius = 2f;
        [Min(0.01f)] public float blastTime = 0.2f;
    }
}
