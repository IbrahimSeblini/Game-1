using UnityEngine;

namespace Game
{
    /// <summary>Comes in from one side of the screen low down and crosses to the other (the Weaver).</summary>
    [RequireComponent(typeof(Enemy))]
    public class CrossMovement : MonoBehaviour
    {
        [SerializeField] CrossConfig config;

        Vector2 _velocity;
        float _baseY, _age;

        public CrossConfig Config => config;
        /// <summary>The side it came in from: -1 left, 1 right.</summary>
        public float FromSide { get; private set; }

        // The pool sets the spawn position before enabling it: its x says which side to come in from.
        void OnEnable()
        {
            FromSide = transform.position.x < 0f ? -1f : 1f;
            _baseY = Random.Range(config.height.x, config.height.y);
            transform.position = new Vector3(FromSide * config.entryX, _baseY, 0f);
            _velocity = new Vector2(-FromSide * Random.Range(config.speed.x, config.speed.y),
                Random.Range(config.climb.x, config.climb.y));
            _age = 0f;
        }

        void Update()
        {
            _age += Time.deltaTime;
            _baseY += _velocity.y * Time.deltaTime;
            Vector3 p = transform.position;
            p.x += _velocity.x * Time.deltaTime;
            p.y = _baseY + Mathf.Sin(_age * config.waveFrequency * 2f * Mathf.PI) * config.waveAmplitude;
            transform.position = p;
        }
    }
}
