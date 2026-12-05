using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Sweep Config")]
    public class SweepConfig : ScriptableObject
    {
        [Tooltip("Flies across at a random height between these.")]
        public Vector2 height = new(4f, 9f);
        [Min(0)] public float speed = 3f;
        [Tooltip("Horizontal distance from the middle at which it enters (just off screen).")]
        [Min(0)] public float entryX = 8.6f;
        [Min(0)] public float bobAmplitude = 0.4f;
        [Min(0)] public float bobFrequency = 2f;
        [Tooltip("Sinks this fast while crossing.")]
        [Min(0)] public float sink = 0.25f;
    }
}
