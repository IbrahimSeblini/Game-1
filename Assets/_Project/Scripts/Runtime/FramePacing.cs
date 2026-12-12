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

        static int _levelCap;

        void Awake()
        {
            _levelCap = config.maxFrameRate;
            ApplyCap();
        }

        /// <summary>The level's cap and the player's (Settings: frame rate), whichever is lower.</summary>
        public static void ApplyCap()
        {
            int player = GameSettings.FrameCap;
            Apply(_levelCap > 0 && player > 0 ? Mathf.Min(_levelCap, player) : Mathf.Max(_levelCap, player));
        }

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
