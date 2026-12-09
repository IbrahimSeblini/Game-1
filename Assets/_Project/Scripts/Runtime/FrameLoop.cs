using UnityEngine;

namespace Game
{
    /// <summary>Cycles sprite frames for as long as it is enabled.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FrameLoop : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [SerializeField] float framesPerSecond = 20f;
        [Tooltip("Starts at a random frame, so a squadron of the same ship does not flicker in step.")]
        [SerializeField] bool randomStart;

        SpriteRenderer _renderer;
        float _age;

        public Sprite[] Frames => frames;

        void Awake() => _renderer = GetComponent<SpriteRenderer>();

        void OnEnable() => _age = randomStart ? Random.value * frames.Length / Mathf.Max(0.01f, framesPerSecond) : 0f;

        void Update()
        {
            _age += Time.deltaTime;
            _renderer.sprite = frames[(int)(_age * framesPerSecond) % frames.Length];
        }
    }
}
