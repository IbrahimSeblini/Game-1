using UnityEngine;

namespace Game
{
    /// <summary>Descends, warns, then charges at where the player was.</summary>
    [RequireComponent(typeof(Enemy))]
    public class DiverMovement : MonoBehaviour
    {
        enum Phase { Approach, Warn, Dive }

        [SerializeField] DiverConfig config;
        [SerializeField] GameObject warning;

        Enemy _enemy;
        Transform _target;
        Phase _phase;
        Vector2 _direction;
        float _timer;

        /// <summary>Charging at where the player was (after its warning).</summary>
        public bool Diving => _phase == Phase.Dive;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(Transform target)
        {
            _target = target;
            _phase = Phase.Approach;
            _direction = Vector2.down;
            transform.rotation = Quaternion.identity;
            warning.SetActive(false);
        }

        void Update()
        {
            switch (_phase)
            {
                case Phase.Approach:
                    Move(Vector2.down, _enemy.Config.fallSpeed);
                    if (transform.position.y <= config.aimHeight) StartWarning();
                    break;
                case Phase.Warn:
                    _timer -= Time.deltaTime;
                    if (_timer > 0f) return;
                    warning.SetActive(false);
                    _phase = Phase.Dive;
                    break;
                default:
                    Move(_direction, config.diveSpeed);
                    break;
            }
        }

        void StartWarning()
        {
            _phase = Phase.Warn;
            _timer = config.warnTime;
            Vector2 toTarget = _target != null && _target.gameObject.activeSelf
                ? (Vector2)(_target.position - transform.position) : Vector2.zero;
            // A revenant can rise right on the ship: with nowhere to aim it goes straight down.
            if (toTarget.sqrMagnitude > 0.0001f) _direction = toTarget.normalized;
            // Sprites are drawn nose-down.
            transform.rotation = Quaternion.FromToRotation(Vector3.down, _direction);
            warning.SetActive(true);
        }

        void Move(Vector2 direction, float speed) =>
            transform.position += (Vector3)(direction * (speed * Time.deltaTime));
    }
}
