using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>One row of the Settings window: each press moves the setting to its next choice.</summary>
    public class SettingButton : MonoBehaviour
    {
        public enum Kind { Music, Sounds, Vibration, ScreenShake, FrameRate, Difficulty }

        [SerializeField] Kind kind;
        [SerializeField] Button button;
        [SerializeField] TMP_Text label;

        void Awake() => button.onClick.AddListener(Next);

        void OnEnable()
        {
            GameSettings.Changed += Show;
            GameDifficulty.Changed += Show;
            Show();
        }

        void OnDisable()
        {
            GameSettings.Changed -= Show;
            GameDifficulty.Changed -= Show;
        }

        void Next()
        {
            switch (kind)
            {
                case Kind.Music: GameSettings.Music = NextOf(GameSettings.VolumeSteps, GameSettings.Music); break;
                case Kind.Sounds: GameSettings.Sounds = NextOf(GameSettings.VolumeSteps, GameSettings.Sounds); break;
                case Kind.Vibration: GameSettings.Vibration = !GameSettings.Vibration; break;
                case Kind.ScreenShake: GameSettings.ScreenShake = !GameSettings.ScreenShake; break;
                case Kind.FrameRate: GameSettings.FrameCap = NextOf(GameSettings.FrameCaps, GameSettings.FrameCap); break;
                case Kind.Difficulty: GameDifficulty.IsEasy = !GameDifficulty.IsEasy; break;
            }
        }

        static T NextOf<T>(T[] steps, T current)
        {
            int i = System.Array.IndexOf(steps, current);
            return steps[(i + 1) % steps.Length]; // an unknown value (-1) starts over at the first step
        }

        static string Volume(float v) => v <= 0f ? "Off" : $"{Mathf.RoundToInt(v * 100f)}%";
        static string OnOff(bool on) => on ? "On" : "Off";

        void Show() => label.text = kind switch
        {
            Kind.Music => $"Music: {Volume(GameSettings.Music)}",
            Kind.Sounds => $"Sounds: {Volume(GameSettings.Sounds)}",
            Kind.Vibration => $"Vibration: {OnOff(GameSettings.Vibration)}",
            Kind.ScreenShake => $"Screen shake: {OnOff(GameSettings.ScreenShake)}",
            Kind.FrameRate => GameSettings.FrameCap > 0 ? $"Frame rate: {GameSettings.FrameCap} (saves battery)"
                : "Frame rate: Max",
            _ => GameDifficulty.IsEasy ? "Difficulty: Easy" : "Difficulty: Normal"
        };
    }
}
