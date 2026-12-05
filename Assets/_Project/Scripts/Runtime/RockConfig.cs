using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Rock Config")]
    public class RockConfig : ScriptableObject
    {
        [Tooltip("Random sideways speed towards the middle of the screen, between these.")]
        public Vector2 drift = new(0.2f, 1f);
        [Tooltip("Turns at a random speed up to this, in degrees per second.")]
        [Min(0)] public float spin = 40f;
    }
}
