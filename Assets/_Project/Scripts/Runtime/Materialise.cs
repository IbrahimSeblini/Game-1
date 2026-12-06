using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A revenant rising: fades in where it appears, and only collides (can be hit, can hurt) once it is fully there.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class Materialise : MonoBehaviour, IEnemyPart
    {
        [SerializeField] RevenantConfig config;
        [Tooltip("The pictures that fade: body, outline, shadow.")]
        [SerializeField] SpriteRenderer[] pictures = Array.Empty<SpriteRenderer>();

        Collider2D _body;
        float[] _alphas;
        float _timer;

        public RevenantConfig Config => config;
        /// <summary>Fully there: shots reach it.</summary>
        public bool IsSolid => _body.enabled;

        void Awake()
        {
            _body = GetComponent<Collider2D>();
            _alphas = new float[pictures.Length];
            for (int i = 0; i < pictures.Length; i++) _alphas[i] = pictures[i].color.a;
        }

        public void Arm(in EnemyContext context)
        {
            _timer = config.fadeTime;
            _body.enabled = false;
            Tint(0f);
        }

        void Update()
        {
            if (_timer <= 0f) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f) _body.enabled = true;
        }

        // In LateUpdate, after HitFlash has set the body's colour.
        void LateUpdate() => Tint(1f - Mathf.Clamp01(_timer / config.fadeTime));

        void Tint(float shown)
        {
            for (int i = 0; i < pictures.Length; i++)
            {
                Color colour = pictures[i].color;
                colour.a = _alphas[i] * config.ghostAlpha * shown;
                pictures[i].color = colour;
            }
        }
    }
}
