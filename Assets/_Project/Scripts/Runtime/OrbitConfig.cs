using UnityEngine;

namespace Game
{
    /// <summary>The drones that circle an Orbiter.</summary>
    [CreateAssetMenu(menuName = "Game/Orbit Guard")]
    public class OrbitConfig : ScriptableObject
    {
        public Enemy drone;
        [Min(1)] public int drones = 4;
        [Min(0.1f)] public float radius = 1.7f;
        public float degreesPerSecond = 120f;
        [Tooltip("How fast the drones fly off once their saucer is gone.")]
        [Min(0.1f)] public float scatterSpeed = 6f;
        [Tooltip("Added downwards to the way they fly off, so every drone leaves the screen.")]
        [Min(0.1f)] public float scatterDrop = 0.5f;
    }
}
