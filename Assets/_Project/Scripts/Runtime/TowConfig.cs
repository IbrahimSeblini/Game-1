using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Tow Config")]
    public class TowConfig : ScriptableObject
    {
        [Tooltip("Distance from the tug up to the middle of the barge it tows, in units.")]
        [Min(0)] public float distance = 3.1f;
        [Tooltip("The barge's half size: half its length (along the tow) and half its width, in units.")]
        public Vector2 halfSize = new(1.45f, 0.8f);
    }
}
