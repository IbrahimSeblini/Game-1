using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Tractor saucer: while it holds still it shows a faint cone under it, then drags the ship up the cone towards
    /// itself for a while. The cone does no harm; what waits at the top does.
    /// </summary>
    public class TractorBeam : MonoBehaviour, IEnemyPart
    {
        enum Phase { Pause, Warn, Pull }

        [SerializeField] TractorConfig config;
        [SerializeField] SpriteRenderer cone;

        IHoldsStill _hold;
        Transform _target;
        PlayerMovement _ship;
        Phase _phase;
        float _timer;

        public TractorConfig Config => config;
        public bool Pulling => _phase == Phase.Pull;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _ship = _target != null ? _target.GetComponent<PlayerMovement>() : null;
            Begin(Phase.Pause, config.firstDelay);
        }

        void OnDisable() => cone.enabled = false;

        /// <summary>Whether a point is inside the cone, which widens downwards from the saucer.</summary>
        public bool Catches(Vector2 point)
        {
            Vector2 from = transform.position;
            float below = from.y - point.y;
            if (below <= 0f || below > config.length) return false;
            return Mathf.Abs(point.x - from.x) <= config.halfWidth * (below / config.length * 0.5f + 0.5f);
        }

        void Update()
        {
            if (!_hold.IsHolding)
            {
                if (_phase != Phase.Pause) Begin(Phase.Pause, config.pause);
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                if (_phase == Phase.Pause) Begin(Phase.Warn, config.warnTime);
                else if (_phase == Phase.Warn) Begin(Phase.Pull, config.pullTime);
                else Begin(Phase.Pause, config.pause);
            }

            if (_phase == Phase.Warn)
                SetAlpha(config.warnAlpha * (Mathf.Sin(Time.time * config.warnFlicker) > 0f ? 1f : 0.5f));
            else if (_phase == Phase.Pull) Pull();
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            cone.enabled = phase != Phase.Pause;
            if (phase == Phase.Pull) SetAlpha(1f);
        }

        void Pull()
        {
            if (_ship == null || !_target.gameObject.activeSelf || !Catches(_target.position)) return;
            Vector2 towards = (Vector2)transform.position - (Vector2)_target.position;
            _ship.Drag(towards.normalized * (config.pullSpeed * Time.deltaTime));
        }

        void SetAlpha(float alpha)
        {
            Color c = cone.color;
            c.a = alpha;
            cone.color = c;
        }
    }
}
