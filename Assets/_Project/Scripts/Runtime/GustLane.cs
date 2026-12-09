using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Gale: holds at the screen's edge with its turbine facing across. A lane at its height shows faintly, then a
    /// gust blows along it for a while, pushing the ship away from the Gale while it stays in the lane. It does no harm
    /// by itself: leave the lane, or fight the wind.
    /// </summary>
    public class GustLane : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, Blow }

        [SerializeField] GustConfig config;
        [Tooltip("The lane: a picture of wind streaks blowing to +x, spanning the screen.")]
        [SerializeField] SpriteRenderer lane;
        [Tooltip("Animates the streaks while the gust blows.")]
        [SerializeField] FrameLoop streaks;
        [Tooltip("Faint alpha of the lane while it is only marked.")]
        [SerializeField, Range(0f, 1f)] float warnAlpha = 0.35f;
        [SerializeField, Range(0f, 1f)] float blowAlpha = 0.85f;

        IHoldsStill _hold;
        Transform _target;
        PlayerMovement _ship;
        Phase _phase;
        float _timer, _fireRate = 1f, _height;
        Color _laneColor;

        public GustConfig Config => config;
        public bool Warning => _phase == Phase.Warn;
        public bool Blowing => _phase == Phase.Blow;
        /// <summary>The way the gust pushes: away from the Gale, across the screen.</summary>
        public Vector2 Push => new(transform.position.x < 0f ? 1f : -1f, 0f);
        /// <summary>The middle of the lane's height (where the Gale was when it marked it).</summary>
        public float LaneHeight => _height;

        public event Action Blew;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _laneColor = lane.color;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _ship = _target != null ? _target.GetComponent<PlayerMovement>() : null;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            Begin(Phase.Rest, config.firstDelay);
        }

        void OnDisable()
        {
            if (lane != null) lane.gameObject.SetActive(false);
        }

        void Update()
        {
            bool ready = _hold.IsHolding && _target != null && _target.gameObject.activeSelf;
            if (!ready && _phase != Phase.Blow)
            {
                if (_phase == Phase.Warn) Begin(Phase.Rest, config.warnTime);
                return;
            }
            if (_phase != Phase.Rest) PlaceLane();
            if (_phase == Phase.Blow) Blow();
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest:
                    _height = transform.position.y;
                    Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    Begin(Phase.Blow, config.blowTime);
                    Blew?.Invoke();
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
            lane.gameObject.SetActive(phase != Phase.Rest);
            if (phase == Phase.Rest) return;
            streaks.enabled = phase == Phase.Blow;
            Color c = _laneColor;
            c.a *= phase == Phase.Blow ? blowAlpha : warnAlpha;
            lane.color = c;
            PlaceLane();
        }

        /// <summary>The lane stays level across the screen at its marked height, whatever way the Gale is turned.</summary>
        void PlaceLane()
        {
            Transform t = lane.transform;
            t.SetPositionAndRotation(new Vector3(0f, _height, 0f), Quaternion.identity);
            lane.flipX = Push.x < 0f;
        }

        void Blow()
        {
            if (_ship == null || !_ship.gameObject.activeSelf) return;
            if (Mathf.Abs(_ship.transform.position.y - _height) > config.halfHeight) return;
            _ship.Drag(Push * (config.pushSpeed * Time.deltaTime));
        }

        /// <summary>The lane, marked or blowing: better left, though it does no harm by itself.</summary>
        public void AddDanger(List<DangerSpot> into)
        {
            if (_phase == Phase.Rest) return;
            for (float x = -config.halfLength + 0.75f; x < config.halfLength; x += 1.5f)
                into.Add(new DangerSpot
                {
                    Position = new Vector2(x, _height), Radius = config.halfHeight, Soft = true, Area = true
                });
        }
    }
}
