using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Beacon Config")]
    public class BeaconConfig : ScriptableObject
    {
        [Tooltip("Seconds after it stops before its first sweep.")]
        [Min(0)] public float firstDelay = 1.5f;
        [Tooltip("Seconds the circle it will sweep is marked, the beam faint, before it lights.")]
        [Min(0.1f)] public float warnTime = 1.1f;
        [Tooltip("Seconds the lit beam takes to turn one full circle.")]
        [Min(0.5f)] public float turnTime = 4.2f;
        [Tooltip("Seconds between sweeps (shortened as the level's fire rate rises).")]
        [Min(0)] public float pause = 3f;
        [Tooltip("How far the beam reaches from the Beacon: stay outside the circle, or slip round behind the beam.")]
        [Min(1f)] public float length = 6.5f;
        [Tooltip("Half the width of the beam that hurts.")]
        [Min(0.05f)] public float halfWidth = 0.28f;
    }
}
