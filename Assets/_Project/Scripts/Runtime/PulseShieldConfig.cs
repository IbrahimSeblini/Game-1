using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Pulse Shield Config")]
    public class PulseShieldConfig : ScriptableObject
    {
        [Tooltip("Seconds after it arrives before its first shield.")]
        [Min(0)] public float firstDelay = 1.5f;
        [Tooltip("Seconds the shield is down between shields: the time to hit it.")]
        [Min(0.1f)] public float offTime = 4f;
        [Tooltip("Seconds the shield flickers before it closes.")]
        [Min(0.1f)] public float warnTime = 0.6f;
        [Tooltip("Seconds the shield is up: shots do no harm.")]
        [Min(0.1f)] public float onTime = 2f;
    }
}
