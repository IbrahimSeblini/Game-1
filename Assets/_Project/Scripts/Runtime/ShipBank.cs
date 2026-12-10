using UnityEngine;

namespace Game
{
    /// <summary>Leans the ship's picture into turns and lets it hover slightly, so it reads as flying, not sliding.</summary>
    public class ShipBank : MonoBehaviour
    {
        [SerializeField] Transform visual;
        [Tooltip("Sideways speed (units/s) that gives the full lean.")]
        [SerializeField] float fullLeanSpeed = 8f;
        [Tooltip("How much narrower the ship looks at full lean (a turn seen from above).")]
        [Range(0, 0.5f)] [SerializeField] float squash = 0.16f;
        [SerializeField] float tiltDegrees = 5f;
        [SerializeField] float response = 9f;
        [SerializeField] float hoverHeight = 0.05f;
        [SerializeField] float hoverSpeed = 2.2f;

        Vector3 _last;
        float _lean;
        float _phase;

        /// <summary>How far the ship leans into its turn: -1 full left, 0 level, 1 full right.</summary>
        public float Lean => _lean;

        void OnEnable()
        {
            _last = transform.position;
            _phase = Random.value * 10f;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            float speed = (transform.position.x - _last.x) / dt;
            _last = transform.position;
            _lean = Mathf.Lerp(_lean, Mathf.Clamp(speed / fullLeanSpeed, -1f, 1f), 1f - Mathf.Exp(-response * dt));

            visual.localScale = new Vector3(1f - Mathf.Abs(_lean) * squash, 1f, 1f);
            visual.localRotation = Quaternion.Euler(0f, 0f, -_lean * tiltDegrees);
            _phase += dt * hoverSpeed;
            visual.localPosition = new Vector3(0f, Mathf.Sin(_phase) * hoverHeight, 0f);
        }
    }
}
