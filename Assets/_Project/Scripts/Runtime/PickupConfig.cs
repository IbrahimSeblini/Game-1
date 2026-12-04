using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Pickup Config")]
    public class PickupConfig : ScriptableObject
    {
        [Tooltip("Units per second downwards.")]
        [Min(0)] public float fallSpeed = 2f;
        [Min(0)] public float swayAmplitude = 0.6f;
        [Min(0)] public float swayFrequency = 1.2f;
        [Tooltip("Removed once this far below the centre of the screen.")]
        public float despawnHeight = 14.5f;
        [Tooltip("Star Lance charge given instead when the item can't be used (already at top power or with wingmen).")]
        [Range(0, 1)] public float overflowCharge = 0.25f;
    }
}
