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
        public const string Interlude = "Interlude";

        /// <summary>
        /// Starts level <paramref name="index"/> (from 0) of the catalog; the first time a new sector starts, its story
        /// film plays first (<see cref="StoryProgress"/>).
        /// </summary>
        public static void PlayLevel(int index)
        {
            LevelProgress.Current = index;
            Load(StoryProgress.Pending(index) ? Interlude : Level);
        }

        /// <summary>Starts level <paramref name="index"/> straight away, with no film: the way out of a film.</summary>
        public static void EnterLevel(int index)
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
