using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Min(0)] public float restartDelay;
        [Tooltip("0 = follow the screen's refresh rate (60, 144 Hz...). Otherwise an upper limit.")]
        [Min(0)] public int maxFrameRate;
    }
}
