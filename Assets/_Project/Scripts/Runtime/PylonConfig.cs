using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Pylon Config")]
    public class PylonConfig : ScriptableObject
    {
        [Tooltip("The other pylon, which enters beside this one.")]
        public Enemy partner;
        [Tooltip("Distance between the two pylons.")]
        [Min(1)] public float gap = 6f;
    }
}
