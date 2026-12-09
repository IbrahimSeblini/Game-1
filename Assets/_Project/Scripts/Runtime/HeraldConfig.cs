using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Herald Config")]
    public class HeraldConfig : ScriptableObject
    {
        [Tooltip("Enemies within this many units of the Herald hear its horn.")]
        [Min(0.5f)] public float radius = 4.5f;
        [Tooltip("Enemies that hear the horn fire this many times as often.")]
        [Min(1f)] public float haste = 1.5f;
        [Tooltip("Seconds between the visible pulses of its horn.")]
        [Min(0.2f)] public float pulseInterval = 1.4f;
        [Tooltip("Seconds a pulse takes to spread out to the radius.")]
        [Min(0.1f)] public float pulseTime = 0.7f;
    }
}
