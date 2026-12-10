using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Crossfire: while it holds still, an X of two beams shows faintly through it, one arm a little behind the
    /// ship; then the beams light and the X turns, so that arm sweeps through where the ship was. Leave the arm's way,
    /// or get out of its reach.
    /// </summary>
    public class CrossfireBeams : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, Fire }

        [SerializeField] CrossfireConfig config;
        [Tooltip("The X's root, at the middle: its arms point along +x of their own children, turned 90 degrees apart.")]
        [SerializeField] Transform cross;
        [SerializeField] SpriteRenderer[] arms;
        [SerializeField] Collider2D[] armBodies;
        [Tooltip("The hull picture, turned with the X so its barrels line up with the arms. Optional.")]
        [SerializeField] Transform hull;
        [Tooltip("The hull's barrels point this many degrees off its first arm when it is not turned.")]
        [SerializeField] float hullOffset = -45f;
        [SerializeField, Range(0f, 1f)] float warnAlpha = 0.3f;

        IHoldsStill _hold;
        Transform _target;
        Phase _phase;
        float _timer, _fireRate = 1f, _angle, _turn = 1f;
        Color _color;

        public CrossfireConfig Config => config;
        public bool Warning => _phase == Phase.Warn;
        public bool Firing => _phase == Phase.Fire;
        /// <summary>The first arm's direction, in degrees (0: to the right); the others are 90, 180 and 270 on.</summary>
        public float Angle => _angle;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _color = arms[0].color;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            if (hull != null) hull.localRotation = Quaternion.identity;
            Begin(Phase.Rest, config.firstDelay);
        }

        void OnDisable()
        {
            if (cross != null) cross.gameObject.SetActive(false);
        }

        void Update()
        {
            if (_phase != Phase.Fire && (!_hold.IsHolding || _target == null || !_target.gameObject.activeSelf))
            {
                if (_phase == Phase.Warn) Begin(Phase.Rest, config.warnTime);
                return;
            }
            if (_phase == Phase.Fire)
            {
                _angle += _turn * config.turn / Mathf.Max(0.01f, config.fireTime) * Time.deltaTime;
                Point();
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest:
                    // The arm nearest the ship starts behind it, so the turn sweeps through it.
                    Vector2 to = _target.position - cross.position;
                    _turn = Random.value < 0.5f ? -1f : 1f;
                    _angle = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg - _turn * config.lead;
                    Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    Begin(Phase.Fire, config.fireTime);
                    break;
                default:
                    Begin(Phase.Rest, config.pause / _fireRate);
                    break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            cross.gameObject.SetActive(phase != Phase.Rest);
            Color c = _color;
            c.a *= phase == Phase.Fire ? 1f : warnAlpha;
            foreach (SpriteRenderer arm in arms) arm.color = c;
            foreach (Collider2D body in armBodies) body.enabled = phase == Phase.Fire;
            if (phase != Phase.Rest) Point();
        }

        /// <summary>Turns the X in the world, whatever way the Crossfire itself is turned.</summary>
        void Point()
        {
            cross.rotation = Quaternion.Euler(0f, 0f, _angle);
            if (hull != null) hull.rotation = Quaternion.Euler(0f, 0f, _angle - hullOffset);
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (_phase == Phase.Rest) return;
            Vector2 from = cross.position;
            // While it fires, where the arms are and where they will be a moment later.
            float ahead = _phase == Phase.Fire ? _turn * config.turn / Mathf.Max(0.01f, config.fireTime) * 0.35f : 0f;
            for (int arm = 0; arm < 4; arm++)
                for (int look = 0; look < (_phase == Phase.Fire ? 2 : 1); look++)
                {
                    float a = (_angle + arm * 90f + look * ahead) * Mathf.Deg2Rad;
                    var along = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    for (float d = 0.6f; d <= config.length; d += 0.5f)
                        into.Add(new DangerSpot { Position = from + along * d, Radius = config.halfWidth + 0.15f });
                }
        }
    }
}
