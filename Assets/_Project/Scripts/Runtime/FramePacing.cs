using UnityEngine;

namespace Game
{
    /// <summary>
    /// One new frame per screen refresh (60, 120, 144 Hz...), so motion is even. On desktop this is vSync;
    /// phones ignore vSync, so there the frame rate is set to the display's refresh rate.
    /// </summary>
    public class FramePacing : MonoBehaviour
    {
        [SerializeField] LevelConfig config;

        void Awake() => Apply(config.maxFrameRate);

        public static void Apply(int maxFrameRate)
        {
            if (Application.isMobilePlatform)
            {
                QualitySettings.vSyncCount = 0;
                int refresh = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
                Application.targetFrameRate = maxFrameRate > 0 ? Mathf.Min(refresh, maxFrameRate) : refresh;
                return;
            }
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = maxFrameRate > 0 ? maxFrameRate : -1;
        }
    }
}
