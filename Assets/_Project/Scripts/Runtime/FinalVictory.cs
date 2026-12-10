using UnityEngine;

namespace Game
{
    /// <summary>Winning the last level (King Vega's) plays the ending film instead of the level-complete screen.</summary>
    public class FinalVictory : MonoBehaviour
    {
        [SerializeField] LevelDirector director;

        void OnEnable() => director.Completed += OnCompleted;
        void OnDisable() => director.Completed -= OnCompleted;

        void OnCompleted()
        {
            if (director.IsFinale) GameScenes.OpenEnding();
        }
    }
}
