using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Min(0)] public float restartDelay;
        [Min(1)] public int targetFrameRate;
    }
}
