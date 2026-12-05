using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Mine Layer Config")]
    public class MineLayerConfig : ScriptableObject
    {
        public Enemy mine;
        [Min(0.1f)] public float interval = 1.2f;
        [Min(0)] public float firstDelay = 0.8f;
        [Tooltip("Mines are only laid this far inside the screen sides.")]
        [Min(0)] public float maxX = 6.5f;
    }
}
