using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Cross Config")]
    public class CrossConfig : ScriptableObject
    {
        [Tooltip("Where it enters, just off the side of the screen (the side its spawn x points to).")]
        public float entryX = 9.2f;
        [Tooltip("Height it crosses at, picked at random between x and y.")]
        public Vector2 height = new(-6f, 4f);
        [Tooltip("Sideways speed, picked at random between x and y.")]
        public Vector2 speed = new(2.2f, 3f);
        [Tooltip("Upward (+) or downward (-) drift while crossing, picked at random between x and y.")]
        public Vector2 climb = new(-0.6f, 0.6f);
        [Tooltip("Gentle up-and-down wave on top of the drift.")]
        [Min(0)] public float waveAmplitude = 0.4f;
        [Min(0)] public float waveFrequency = 1.2f;
    }
}
