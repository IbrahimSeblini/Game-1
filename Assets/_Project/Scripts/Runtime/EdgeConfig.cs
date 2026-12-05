using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Edge Config")]
    public class EdgeConfig : ScriptableObject
    {
        [Tooltip("Takes its place at a random height between these.")]
        public Vector2 height = new(-4f, 5f);
        [Tooltip("Horizontal distance from the middle at which it enters (just off screen).")]
        [Min(0)] public float entryX = 8.8f;
        [Tooltip("Horizontal distance from the middle at which it holds, just inside the edge.")]
        [Min(0)] public float holdX = 6.6f;
        [Min(0.1f)] public float speed = 4f;
        [Tooltip("Seconds it holds before sliding back out.")]
        [Min(0)] public float stayTime = 6f;
    }
}
