using UnityEngine;

namespace Game
{
    /// <summary>The shield drone squad: no guns; each guards its side of the ship with an arc that catches shots.</summary>
    [CreateAssetMenu(menuName = "Game/Wingmen/Shield drone")]
    public class ShieldDroneConfig : ScriptableObject
    {
        [Tooltip("Close beside the ship, a little ahead, so the arcs cover its flanks.")]
        public Vector2[] offsets = { new(-1.35f, 0.2f), new(1.35f, 0.2f) };
        [Min(0.1f)] public float followSharpness = 14f;
        [Tooltip("Where the arc catches shots, from the drone (x away from the ship).")]
        public Vector2 catchOffset = new(0.35f, 0.25f);
        [Min(0.1f)] public float catchRadius = 0.95f;
        [Tooltip("Enemy shots an arc holds before it breaks (more with the Wingman guns upgrade).")]
        [Min(1)] public int hits = 6;
        [Tooltip("Seconds a broken arc takes to come back (less with the Rapid wingmen upgrade).")]
        [Min(0.1f)] public float rechargeTime = 8f;
        [Tooltip("Seconds the arc flashes white when it catches a shot.")]
        [Min(0f)] public float flashTime = 0.12f;
        [Tooltip("The arc's look while it holds; it fades as it weakens down to this share.")]
        [Range(0f, 1f)] public float weakestAlpha = 0.45f;
    }
}
