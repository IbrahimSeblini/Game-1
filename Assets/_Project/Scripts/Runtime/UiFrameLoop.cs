using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>Cycles a UI picture's frames (the hero's engine loop on the menus), on unscaled time.</summary>
    [RequireComponent(typeof(Image))]
    public class UiFrameLoop : MonoBehaviour
    {
        [SerializeField] HeroAnimationConfig config;
        [SerializeField] Sprite[] frames;

        Image _image;
        float _age;

        void Awake() => _image = GetComponent<Image>();

        /// <summary>Plays other frames from now on (the Fleet's preview, the flown plane on the menus).</summary>
        public void Play(Sprite[] newFrames)
        {
            frames = newFrames;
            _age = 0f;
            if (_image == null) _image = GetComponent<Image>();
            if (frames != null && frames.Length > 0) _image.sprite = frames[0];
        }

        void Update()
        {
            if (frames == null || frames.Length == 0) return;
            _age += Time.unscaledDeltaTime;
            _image.sprite = frames[(int)(_age * config.framesPerSecond) % frames.Length];
        }
    }
}
