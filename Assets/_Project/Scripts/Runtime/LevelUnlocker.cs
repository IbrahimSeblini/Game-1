using UnityEngine;

namespace Game
{
    /// <summary>
    /// The level being played counts as opened (so "-level N" opens levels 1 to N), and winning a level opens the next.
    /// </summary>
    public class LevelUnlocker : MonoBehaviour
    {
        [SerializeField] LevelDirector director;

        void OnEnable() => director.Completed += OnCompleted;
        void OnDisable() => director.Completed -= OnCompleted;

        void Start() => LevelProgress.Unlock(director.Index + 1);

        void OnCompleted()
        {
            if (director.HasNextLevel) LevelProgress.Unlock(director.Index + 2);
        }
    }
}
