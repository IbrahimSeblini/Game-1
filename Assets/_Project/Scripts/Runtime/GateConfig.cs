using UnityEngine;

namespace Game
{
    /// <summary>The two saucers of a laser gate.</summary>
    [CreateAssetMenu(menuName = "Game/Laser Gate")]
    public class GateConfig : ScriptableObject
    {
        public Enemy partner;
        [Min(1)] public float gap = 6f;
        [Tooltip("The fence only flickers, harmless, this long before it burns.")]
        [Min(0)] public float warmUp = 1.2f;
        [Min(0)] public float warnFlicker = 14f;
    }
}
