using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Bounce Config")]
    public class BounceConfig : ScriptableObject
    {
        [Tooltip("Distance from the middle at which a shot bounces back (just inside the screen's edge).")]
        [Min(1f)] public float halfWidth = 7.2f;
        [Tooltip("Bounces before it flies off the screen like any other shot.")]
        [Min(0)] public int maxBounces = 2;
    }
}
