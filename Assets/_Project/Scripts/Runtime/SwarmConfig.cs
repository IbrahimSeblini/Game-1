using UnityEngine;

namespace Game
{
    /// <summary>A swarm drone: it dives at the ship, turning only so fast, and flies on past once it is committed.</summary>
    [CreateAssetMenu(menuName = "Game/Swarm Config")]
    public class SwarmConfig : ScriptableObject
    {
        [Min(0)] public float speed = 4.5f;
        [Tooltip("Each drone's speed varies by up to this share either way, so a swarm spreads out.")]
        [Range(0, 0.5f)] public float speedSpread = 0.15f;
        [Tooltip("Degrees a second it can turn towards the ship.")]
        [Min(0)] public float turnRate = 70f;
        [Tooltip("Once it is less than this far above the ship it stops turning and flies straight on (out the bottom).")]
        public float commitHeight = 2.2f;
        [Tooltip("Instances made up front for a level that sends them (a swarm keeps dozens alive).")]
        [Min(0)] public int prewarm = 40;
    }
}
