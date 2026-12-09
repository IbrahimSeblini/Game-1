using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Reaper: while it holds still, its two sickle blades glow, then fly out to where the ship is, one looping to
    /// each side, and come back to its wingtips, crossing the ship's path twice.
    /// </summary>
    public class BladeThrower : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, Fly }

        [SerializeField] BladeConfig config;
        [Tooltip("The two blades: each has a hurting body of its own; they rest at the wingtips.")]
        [SerializeField] Transform[] blades;
        [SerializeField] GameObject[] glows;

        IHoldsStill _hold;
        Transform _target;
        Phase _phase;
        float _timer, _fireRate = 1f;
        Vector2 _aim;
        Vector3[] _rest;
        readonly Vector2[] _velocity = new Vector2[2];

        public BladeConfig Config => config;
        public bool Flying => _phase == Phase.Fly;
        public bool Warning => _phase == Phase.Warn;
        public Transform[] Blades => blades;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _rest = new Vector3[blades.Length];
            for (int i = 0; i < blades.Length; i++) _rest[i] = blades[i].localPosition;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            Begin(Phase.Rest, config.firstDelay);
        }

        void Update()
        {
            switch (_phase)
            {
                case Phase.Rest:
                case Phase.Warn:
                    foreach (Transform blade in blades) blade.Rotate(0f, 0f, config.spin * 0.1f * Time.deltaTime);
                    if (!_hold.IsHolding || _target == null || !_target.gameObject.activeSelf)
                    {
                        if (_phase == Phase.Warn) Begin(Phase.Rest, config.warnTime);
                        return;
                    }
                    _timer -= Time.deltaTime;
                    if (_timer > 0f) return;
                    if (_phase == Phase.Rest) Begin(Phase.Warn, config.warnTime);
                    else Throw();
                    break;
                default:
                    _timer += Time.deltaTime;
                    float t = Mathf.Clamp01(_timer / config.flightTime);
                    for (int i = 0; i < blades.Length; i++)
                    {
                        Vector2 before = blades[i].position;
                        blades[i].position = Loop(t, i == 0 ? -1f : 1f);
                        blades[i].Rotate(0f, 0f, config.spin * Time.deltaTime);
                        _velocity[i] = ((Vector2)blades[i].position - before) / Mathf.Max(Time.deltaTime, 0.0001f);
                    }
                    if (t >= 1f) Begin(Phase.Rest, config.pause / _fireRate);
                    break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            foreach (GameObject glow in glows) glow.SetActive(phase == Phase.Warn);
            if (phase != Phase.Rest) return;
            for (int i = 0; i < blades.Length; i++)
            {
                blades[i].localPosition = _rest[i];
                _velocity[i] = Vector2.zero;
            }
        }

        void Throw()
        {
            Vector2 from = transform.position, to = (Vector2)_target.position - from;
            _aim = Vector2.ClampMagnitude(to, config.maxReach);
            _phase = Phase.Fly;
            _timer = 0f;
            foreach (GameObject glow in glows) glow.SetActive(false);
        }

        /// <summary>
        /// Where a blade is at <paramref name="t"/> (0 to 1) of its flight: an oval from the Reaper (as it is now) to
        /// the aimed point and back, swinging out to <paramref name="side"/>.
        /// </summary>
        Vector2 Loop(float t, float side)
        {
            Vector2 start = transform.position;
            float half = _aim.magnitude / 2f;
            if (half < 0.01f) return start;
            Vector2 along = _aim / (half * 2f), across = new Vector2(-along.y, along.x);
            float angle = t * 2f * Mathf.PI;
            return start + along * (half - half * Mathf.Cos(angle)) + across * (side * config.swing * Mathf.Sin(angle));
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (_phase != Phase.Fly) return;
            for (int i = 0; i < blades.Length; i++)
                into.Add(new DangerSpot { Position = blades[i].position, Velocity = _velocity[i], Radius = config.radius });
        }
    }
}
