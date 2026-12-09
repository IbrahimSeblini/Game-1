using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Spark Config")]
    public class SparkConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 0.8f;
        [Tooltip("The torch sputters this long before the flame comes out.")]
        [Min(0)] public float warnTime = 0.9f;
        [Tooltip("Seconds the flame burns.")]
        [Min(0)] public float burnTime = 1.4f;
        [Tooltip("Seconds between flames (divided by the level's fire rate).")]
        [Min(0)] public float pause = 2f;
        [Tooltip("How far the flame reaches from the torch, in units.")]
        [Min(0.5f)] public float length = 6.5f;
        [Tooltip("Half the flame's width at its far end, in units.")]
        [Min(0.1f)] public float halfWidth = 1.1f;
    }
}
