using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The player's settings, kept between sessions (owner 2026-12-12: everything a phone needs): music and sound
    /// volume, vibration, screen shake and a frame rate cap that saves battery. Difficulty is in GameDifficulty.
    /// </summary>
    public static class GameSettings
    {
        const string MusicKey = "settings_music", SoundKey = "settings_sounds", VibrationKey = "settings_vibration",
            ShakeKey = "settings_shake", FrameKey = "settings_frame_cap";

        /// <summary>The volume steps a press cycles through, loudest first.</summary>
        public static readonly float[] VolumeSteps = { 1f, 0.75f, 0.5f, 0.25f, 0f };
        /// <summary>Frame rate caps a press cycles through (0: the screen's own rate).</summary>
        public static readonly int[] FrameCaps = { 0, 60, 30 };

        public static event Action Changed;

        public static float Music { get => PlayerPrefs.GetFloat(MusicKey, 1f); set => Set(MusicKey, value); }
        public static float Sounds { get => PlayerPrefs.GetFloat(SoundKey, 1f); set => Set(SoundKey, value); }
        public static bool Vibration { get => PlayerPrefs.GetInt(VibrationKey, 1) == 1; set => Set(VibrationKey, value); }
        public static bool ScreenShake { get => PlayerPrefs.GetInt(ShakeKey, 1) == 1; set => Set(ShakeKey, value); }
        public static int FrameCap { get => PlayerPrefs.GetInt(FrameKey, 0); set => Set(FrameKey, value); }

        static void Set(string key, float value) { PlayerPrefs.SetFloat(key, value); Saved(); }
        static void Set(string key, bool value) { PlayerPrefs.SetInt(key, value ? 1 : 0); Saved(); }
        static void Set(string key, int value) { PlayerPrefs.SetInt(key, value); Saved(); }

        static void Saved()
        {
            PlayerPrefs.Save();
            Apply();
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Apply()
        {
            CameraShake.Enabled = ScreenShake;
            FramePacing.ApplyCap();
        }

        /// <summary>A short buzz on phones, when vibration is on.</summary>
        public static void Buzz()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (Vibration) Handheld.Vibrate();
#endif
        }
    }
}
