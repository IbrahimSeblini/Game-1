using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Beacon: a lighthouse. The circle its beam reaches is marked and the beam shows faintly, pointing away from
    /// the ship; then the beam lights and turns one full circle. Stay outside the circle, or slip round behind the beam.
    /// </summary>
    public class BeaconBeam : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, Sweep }

        [SerializeField] BeaconConfig config;
        [Tooltip("The beam's root, at the lamp: the beam is drawn along +x from it, with its own hurting body.")]
        [SerializeField] Transform beam;
        [SerializeField] SpriteRenderer beamPicture;
        [SerializeField] Collider2D beamBody;
        [Tooltip("The circle the beam will sweep, shown while it warns and sweeps.")]
        [SerializeField] GameObject reach;
        [SerializeField, Range(0f, 1f)] float warnAlpha = 0.3f;

        IHoldsStill _hold;
        Transform _target;
        Phase _phase;
        float _timer, _fireRate = 1f, _angle, _turn = 1f;
        Color _color;

        public BeaconConfig Config => config;
        public bool Warning => _phase == Phase.Warn;
        public bool Sweeping => _phase == Phase.Sweep;
        /// <summary>Where the beam points, in degrees (0: to the right).</summary>
        public float Angle => _angle;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _color = beamPicture.color;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            Begin(Phase.Rest, config.firstDelay);
        }

        void OnDisable()
        {
            if (beam != null) beam.gameObject.SetActive(false);
            if (reach != null) reach.SetActive(false);
        }

        void Update()
        {
            if (_phase != Phase.Sweep && (!_hold.IsHolding || _target == null || !_target.gameObject.activeSelf))
            {
                if (_phase == Phase.Warn) Begin(Phase.Rest, config.warnTime);
                return;
            }
            if (_phase == Phase.Sweep)
            {
                _angle += _turn * 360f / config.turnTime * Time.deltaTime;
                Point();
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest:
                    // Starts pointing away from the ship, so the beam comes round at it from behind.
                    Vector2 to = _target.position - beam.position;
                    _angle = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg + 180f;
                    _turn = Random.value < 0.5f ? -1f : 1f;
                    Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    Begin(Phase.Sweep, config.turnTime);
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
            beam.gameObject.SetActive(phase != Phase.Rest);
            reach.SetActive(phase != Phase.Rest);
            beamBody.enabled = phase == Phase.Sweep;
            Color c = _color;
            c.a *= phase == Phase.Sweep ? 1f : warnAlpha;
            beamPicture.color = c;
            if (phase != Phase.Rest) Point();
        }

        /// <summary>Turns the beam in the world, whatever way the Beacon itself is turned.</summary>
        void Point() => beam.rotation = Quaternion.Euler(0f, 0f, _angle);

        public void AddDanger(List<DangerSpot> into)
        {
            if (_phase == Phase.Rest) return;
            Vector2 from = beam.position;
            // The whole circle while it sweeps: the beam comes round faster than the ship can follow.
            if (_phase == Phase.Sweep || _phase == Phase.Warn)
                into.Add(new DangerSpot { Position = from, Radius = config.length, Soft = true, Area = true });
            Vector2 along = new(Mathf.Cos(_angle * Mathf.Deg2Rad), Mathf.Sin(_angle * Mathf.Deg2Rad));
            if (_phase != Phase.Sweep) return;
            for (float d = 0.5f; d <= config.length; d += 0.5f)
                into.Add(new DangerSpot { Position = from + along * d, Radius = config.halfWidth + 0.1f });
        }
    }
}
