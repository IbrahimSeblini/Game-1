using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A burning patch a Comet leaves behind: hurts the ship while it burns, then fades out and goes back to its pool.
    /// Harmless once it has faded to <see cref="harmlessBelow"/>.
    /// </summary>
    public class Ember : MonoBehaviour
    {
        [SerializeField] SpriteRenderer picture;
        [SerializeField] Collider2D body;
        [Tooltip("Share of its life spent fading out at the end.")]
        [SerializeField, Range(0.05f, 1f)] float fadeShare = 0.4f;
        [Tooltip("Stops hurting once it has faded below this much.")]
        [SerializeField, Range(0f, 1f)] float harmlessBelow = 0.35f;

        Action<Ember> _release;
        Color _color;
        float _life, _age;

        /// <summary>Still hurts the ship.</summary>
        public bool Burning => body.enabled;

        void Awake() => _color = picture.color;

        public void Light(float lifetime, Action<Ember> release)
        {
            _life = Mathf.Max(0.05f, lifetime);
            _age = 0f;
            _release = release;
            picture.color = _color;
            body.enabled = true;
            transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
        }

        void Update()
        {
            _age += Time.deltaTime;
            float left = 1f - _age / _life;
            if (left <= 0f)
            {
                _release?.Invoke(this);
                return;
            }
            float strength = Mathf.Clamp01(left / fadeShare);
            Color c = _color;
            c.a *= strength;
            picture.color = c;
            body.enabled = strength >= harmlessBelow;
        }
    }
}
