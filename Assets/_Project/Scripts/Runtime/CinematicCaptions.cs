using System.Collections;
using TMPro;
using UnityEngine;

namespace Game
{
    /// <summary>Words over the ending film: a big gold heading or a plain line, each fading in and out.</summary>
    public class CinematicCaptions : MonoBehaviour
    {
        [SerializeField] TMP_Text heading;
        [SerializeField] CanvasGroup headingGroup;
        [SerializeField] TMP_Text line;
        [SerializeField] CanvasGroup lineGroup;
        [Min(0.01f)] [SerializeField] float fade = 0.7f;

        Coroutine _heading, _line;

        void Awake()
        {
            headingGroup.alpha = 0f;
            lineGroup.alpha = 0f;
        }

        /// <summary>
        /// Lays out every caption once, unseen, before the film: a letter's first use adds it to the font's atlas,
        /// which stalled the frame a caption came on.
        /// </summary>
        public void Prepare(System.Collections.Generic.IEnumerable<EndingConfig.Caption> captions)
        {
            foreach (EndingConfig.Caption caption in captions)
            {
                TMP_Text text = caption.heading ? heading : line;
                text.text = caption.text;
                text.ForceMeshUpdate();
            }
        }

        public void Show(string text, bool isHeading, float duration)
        {
            if (isHeading)
            {
                if (_heading != null) StopCoroutine(_heading);
                heading.text = text;
                _heading = StartCoroutine(Play(headingGroup, duration));
            }
            else
            {
                if (_line != null) StopCoroutine(_line);
                line.text = text;
                _line = StartCoroutine(Play(lineGroup, duration));
            }
        }

        public void HideAll()
        {
            StopAllCoroutines();
            headingGroup.alpha = 0f;
            lineGroup.alpha = 0f;
        }

        IEnumerator Play(CanvasGroup group, float duration)
        {
            float from = group.alpha;
            yield return Tween.Run(fade, k => group.alpha = Mathf.Lerp(from, 1f, k));
            yield return new WaitForSeconds(Mathf.Max(0f, duration - 2f * fade));
            yield return Tween.Run(fade, k => group.alpha = 1f - k);
        }
    }
}
