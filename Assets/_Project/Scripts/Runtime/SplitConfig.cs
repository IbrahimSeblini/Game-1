using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Split Config")]
    public class SplitConfig : ScriptableObject
    {
        public Enemy piece;
        [Min(1)] public int count = 2;
        [Tooltip("Pieces appear this far to each side of where it broke.")]
        [Min(0)] public float spread = 0.7f;
        [Tooltip("Sideways speed given to drifting pieces.")]
        [Min(0)] public float pushSpeed = 1.6f;
    }
}
