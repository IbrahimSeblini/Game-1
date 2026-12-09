using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Roar Config")]
    public class RoarConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1.2f;
        [Tooltip("Seconds it swells (mouth glowing) before it roars.")]
        [Min(0.1f)] public float windUp = 0.9f;
        [Tooltip("Seconds between roars (divided by the level's fire rate).")]
        [Min(0)] public float pause = 4.5f;
        [Tooltip("How much bigger it swells, as a share of its size.")]
        [Min(0)] public float swell = 0.2f;
        [Tooltip("How fast the roar's ring spreads, in units a second.")]
        [Min(0.5f)] public float ringSpeed = 9f;
        [Tooltip("The ring fades out at this radius, in units.")]
        [Min(0.5f)] public float maxRadius = 14f;
        [Tooltip("How far the ring shoves the ship away when it passes over it, in units.")]
        [Min(0)] public float pushDistance = 2.4f;
        [Tooltip("Seconds the shove takes.")]
        [Min(0.05f)] public float pushTime = 0.3f;
    }
}
