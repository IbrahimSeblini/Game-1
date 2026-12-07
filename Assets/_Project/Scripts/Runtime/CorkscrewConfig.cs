using UnityEngine;

namespace Game
{
    /// <summary>The Bolt: falls while circling, so a swarm of them reads as a spiral.</summary>
    [CreateAssetMenu(menuName = "Game/Corkscrew Config")]
    public class CorkscrewConfig : ScriptableObject
    {
        [Tooltip("Radius of the circle it turns round as it falls.")]
        [Min(0)] public float radius = 1.6f;
        [Tooltip("Turns a second.")]
        [Min(0)] public float turns = 0.55f;
        [Tooltip("The circle is squashed to this height (1: round), so it reads as a corkscrew seen from above.")]
        [Range(0f, 1f)] public float squash = 0.45f;
    }
}
