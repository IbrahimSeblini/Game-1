using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Flail Config")]
    public class FlailConfig : ScriptableObject
    {
        [Tooltip("Length of the chain.")]
        [Min(0)] public float radius = 2.4f;
        [Tooltip("Degrees per second.")]
        public float turnSpeed = 150f;
        [Tooltip("The chain pays out this fast when it enters play.")]
        [Min(0.1f)] public float extendSpeed = 3f;
    }
}
