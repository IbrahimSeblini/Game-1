using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Goda Heads Config")]
    public class GodaHeadsConfig : ScriptableObject
    {
        [Tooltip("The rocket a head becomes.")]
        public Enemy rocket;
        [Tooltip("The heads shake this much while their rockets light.")]
        [Min(0)] public float shake = 0.05f;
        [Tooltip("Seconds between the two heads leaving.")]
        [Min(0)] public float launchGap = 0.35f;
        [Tooltip("After both have gone, two new heads start to grow this much later (owner).")]
        [Min(0)] public float regrowDelay = 5f;
        [Min(0.05f)] public float regrowTime = 1.2f;
    }
}
