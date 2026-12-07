using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Ricochet Config")]
    public class RicochetConfig : ScriptableObject
    {
        [Min(0)] public float speed = 8f;
        [Tooltip("Course in degrees away from straight down.")]
        [Range(0, 85)] public float angle = 55f;
        [Tooltip("The side walls it bounces between.")]
        [Min(0)] public float halfWidth = 6f;
        [Tooltip("After this many bounces it flies on out of the screen.")]
        [Min(0)] public int bounces = 4;
    }
}
