using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// On desktop the game always starts fullscreen at the screen's own resolution. Unity remembers the last window
    /// mode and size between runs, which could otherwise leave the game in a small or upscaled, blurry window.
    /// Starting with "-screen-fullscreen" or "-screen-width" on the command line keeps what was asked for.
    /// </summary>
    public class NativeResolution : MonoBehaviour
    {
        void Awake()
        {
            if (Application.isMobilePlatform || Application.isEditor) return;
            string[] args = Environment.GetCommandLineArgs();
            if (Array.IndexOf(args, "-screen-fullscreen") >= 0 || Array.IndexOf(args, "-screen-width") >= 0) return;

            // In fullscreen, Screen.currentResolution reports the game's size; the display knows its own.
            int width = Display.main.systemWidth, height = Display.main.systemHeight;            if (Screen.fullScreenMode == FullScreenMode.FullScreenWindow && Screen.width == width && Screen.height == height)
                return;
            Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow, Screen.currentResolution.refreshRateRatio);
        }
    }
}
