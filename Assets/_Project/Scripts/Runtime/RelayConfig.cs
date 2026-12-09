using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Relay Config")]
    public class RelayConfig : ScriptableObject
    {
        [Tooltip("Links reach enemies up to this far away.")]
        [Min(0.5f)] public float range = 4.8f;
        [Tooltip("At most this many links at once (one per enemy linked).")]
        [Min(1)] public int maxLinks = 3;
        [Tooltip("Seconds after it stops before its first links.")]
        [Min(0)] public float firstDelay = 1.2f;
        [Tooltip("Seconds the links flicker faintly (harmless) before they close.")]
        [Min(0.1f)] public float warnTime = 0.8f;
        [Tooltip("Seconds the links burn and hurt.")]
        [Min(0.1f)] public float onTime = 2.4f;
        [Tooltip("Seconds between link bursts (shortened as the level's fire rate rises).")]
        [Min(0)] public float pause = 2.6f;
        [Tooltip("Half the width of a link that hurts.")]
        [Min(0.05f)] public float halfWidth = 0.18f;
    }
}
