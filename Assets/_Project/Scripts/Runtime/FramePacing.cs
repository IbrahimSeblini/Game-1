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

        const int MobileMinimum = 120;

        static int HighestRefresh()
        {
            float best = (float)Screen.currentResolution.refreshRateRatio.value;
            foreach (Resolution r in Screen.resolutions) best = Mathf.Max(best, (float)r.refreshRateRatio.value);
            return Mathf.RoundToInt(best);
        }

        public static void Apply(int maxFrameRate)
        {
            if (Application.isMobilePlatform)
            {
                QualitySettings.vSyncCount = 0;
                // Owner 2026-12-16: a 120 Hz phone ran at 60. Phones often report their current (power-saving) rate,
                // so ask for the fastest the screen lists, at least 120; a 60 Hz screen simply shows every other frame.
                int refresh = Mathf.Max(MobileMinimum, HighestRefresh());
                Application.targetFrameRate = maxFrameRate > 0 ? Mathf.Min(refresh, maxFrameRate) : refresh;
                return;
            }
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = maxFrameRate > 0 ? maxFrameRate : -1;
        }
    }
}
