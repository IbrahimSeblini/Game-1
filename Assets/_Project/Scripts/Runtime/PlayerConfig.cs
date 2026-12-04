using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Min(0)] public float moveSpeed;
        [Min(0)] public float hitRadius;
        [Tooltip("Half size of the area the ship may fly in, in world units.")]
        public Vector2 boundsHalfSize;
    }
}
