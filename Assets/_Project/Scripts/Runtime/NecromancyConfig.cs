using UnityEngine;

namespace Game
{
    /// <summary>A Gravecaller: enemies destroyed close to it rise once as ghosts, while it lives.</summary>
    [CreateAssetMenu(menuName = "Game/Necromancy Config")]
    public class NecromancyConfig : ScriptableObject
    {
        public Enemy ghost;
        [Min(0.5f)] public float radius = 4.5f;
        [Tooltip("At most this many of its ghosts at a time.")]
        [Min(1)] public int maxGhosts = 4;
    }
}
