using UnityEngine;

namespace Game
{
    /// <summary>Cycles sprite frames for as long as it is enabled.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FrameLoop : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [SerializeField] float framesPerSecond = 20f;

        SpriteRenderer _renderer;
        float _age;

        void Awake() => _renderer = GetComponent<SpriteRenderer>();

        void OnEnable() => _age = 0f;

        void Update()
        {
            _age += Time.deltaTime;
            _renderer.sprite = frames[(int)(_age * framesPerSecond) % frames.Length];
        }
    }
}
