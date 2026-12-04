using System;
using UnityEngine;

namespace Game
{
    /// <summary>Plays sprite frames once and returns to its pool.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnimation : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [SerializeField] float framesPerSecond = 20f;

        SpriteRenderer _renderer;
        Action<SpriteAnimation> _finished;
        float _age;

        void Awake() => _renderer = GetComponent<SpriteRenderer>();

        public void Play(Action<SpriteAnimation> finished)
        {
            _finished = finished;
            _age = 0f;
            _renderer.sprite = frames[0];
        }

        void Update()
        {
            _age += Time.deltaTime;
            int frame = (int)(_age * framesPerSecond);
            if (frame < frames.Length) _renderer.sprite = frames[frame];
            else _finished?.Invoke(this);
        }
    }
}
