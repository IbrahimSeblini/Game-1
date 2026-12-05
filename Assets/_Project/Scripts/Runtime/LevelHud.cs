using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>Progress bar and the level title shown at the start.</summary>
    public class LevelHud : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] RectTransform progressFill;
        [SerializeField] CanvasGroup titleGroup;
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text subtitle;
        [SerializeField] float titleTime = 3f;
        [SerializeField] float titleFade = 0.5f;

        float _shown = -1f;

        void Start()
        {
            title.text = director.Level.title;
            subtitle.text = director.Level.subtitle;
        }

        void Update()
        {
            titleGroup.alpha = Mathf.Clamp01((titleTime - director.Played) / titleFade);

            // Changing the rect rebuilds the canvas, so only do it for a visible difference.
            float progress = director.Progress;
            if (Mathf.Abs(progress - _shown) < 0.002f) return;
            _shown = progress;
            progressFill.anchorMax = new Vector2(progress, 1f);
        }
    }
}
