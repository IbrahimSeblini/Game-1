using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    /// <summary>The game's scenes and how to move between them.</summary>
    public static class GameScenes
    {
        public const string Title = "Title";
        public const string Level = "Level";
        public const string Hangar = "Hangar";
        public const string Ending = "Ending";
        public const string Fleet = "Fleet";

        /// <summary>Starts level <paramref name="index"/> (from 0) of the catalog.</summary>
        public static void PlayLevel(int index)
        {
            LevelProgress.Current = index;
            Load(Level);
        }

        public static void OpenTitle() => Load(Title);

        public static void OpenHangar() => Load(Hangar);

        /// <summary>The Fleet: buy planes with gold and choose the one to fly.</summary>
        public static void OpenFleet() => Load(Fleet);

        /// <summary>The ending film, after the final boss.</summary>
        public static void OpenEnding() => Load(Ending);

        static void Load(string scene)
        {
            Time.timeScale = 1f; // may be leaving a paused game
            SceneManager.LoadScene(scene);
        }
    }
}
