using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Aegis: every few seconds a bubble flickers round it and closes; while it is closed, shots do it no harm (the
    /// Star Lance still goes through). Hit it while the bubble is open. A small foretaste of the Emperor's own shield.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class PulseShield : MonoBehaviour, IEnemyPart
    {
        enum Phase { Open, Closing, Closed }

        [SerializeField] PulseShieldConfig config;
        [SerializeField] SpriteRenderer bubble;
        [Tooltip("The bubble's alpha while it is closed; it flickers fainter while closing.")]
        [SerializeField, Range(0f, 1f)] float closedAlpha = 0.85f;
        [SerializeField] float flickerRate = 14f;

        Enemy _enemy;
        Phase _phase;
        float _timer;
        Color _color;

        public PulseShieldConfig Config => config;
        public bool Closed => _phase == Phase.Closed;
        public bool Closing => _phase == Phase.Closing;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _color = bubble.color;
        }

        public void Arm(in EnemyContext context) => Begin(Phase.Open, config.firstDelay);

        void Update()
        {
            _timer -= Time.deltaTime;
            if (_phase == Phase.Closed) _enemy.Shield();
            if (_phase == Phase.Closing)
            {
                Color c = _color;
                c.a *= Mathf.PingPong(Time.time * flickerRate, 1f) * 0.6f;
                bubble.color = c;
            }
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Open: Begin(Phase.Closing, config.warnTime); break;
                case Phase.Closing: Begin(Phase.Closed, config.onTime); break;
                default: Begin(Phase.Open, config.offTime); break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            bubble.gameObject.SetActive(phase != Phase.Open);
            if (phase == Phase.Closed)
            {
                Color c = _color;
                c.a *= closedAlpha;
                bubble.color = c;
                _enemy.Shield();
            }
        }
    }
}
