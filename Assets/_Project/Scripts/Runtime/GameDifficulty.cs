using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Normal (the game as designed) or Easy (fewer enemies in every wave, SpawnConfig.easyEnemies). Chosen on the
    /// title screen and kept between sessions (owner 2026-12-12).
    /// </summary>
    public static class GameDifficulty
    {
        public const string Key = "difficulty_easy";

        public static bool IsEasy
        {
            get => PlayerPrefs.GetInt(Key, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(Key, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static event Action Changed;
    }
}
