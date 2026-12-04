using UnityEngine;

namespace Game
{
    /// <summary>Winning a level opens the next one.</summary>
    public class LevelUnlocker : MonoBehaviour
    {
        [SerializeField] LevelDirector director;

        void OnEnable() => director.Completed += OnCompleted;
        void OnDisable() => director.Completed -= OnCompleted;

        void OnCompleted()
        {
            if (director.HasNextLevel) LevelProgress.Unlock(director.Index + 2);
        }
    }
}
