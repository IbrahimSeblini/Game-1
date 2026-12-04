using UnityEngine;

namespace Game
{
    public class FrameRateCap : MonoBehaviour
    {
        [SerializeField] LevelConfig config;

        void Awake()
        {
            // vSync would override the cap and follow the monitor's refresh rate instead.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = config.targetFrameRate;
        }
    }
}
