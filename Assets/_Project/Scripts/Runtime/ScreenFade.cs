using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>A colour laid over the whole picture: fades to and from black, or a white flash.</summary>
    [RequireComponent(typeof(Image))]
    public class ScreenFade : MonoBehaviour
    {
        Image _image;

        void Awake() => _image = GetComponent<Image>();

        public void Set(Color color, float alpha)
        {
            _image ??= GetComponent<Image>();
            color.a = alpha;
            _image.color = color;
        }

        /// <summary>From the current cover to <paramref name="alpha"/> of <paramref name="color"/>.</summary>
        public IEnumerator To(Color color, float alpha, float duration)
        {
            _image ??= GetComponent<Image>();
            float from = _image.color.a;
            return Tween.Run(duration, k => Set(color, Mathf.Lerp(from, alpha, k)), false);
        }
    }
}
