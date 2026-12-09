using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Welder: while it holds at the screen's edge its torch sputters, then a cone of flame burns out across the
    /// screen for a moment. The flame (a child with its own hurting body) points along the Welder's front (local down).
    /// </summary>
    public class SparkCone : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, Burn }

        [SerializeField] SparkConfig config;
        [SerializeField] GameObject flame;
        [SerializeField] GameObject warning;

        /// <summary>The bot sees the flame as a row of spots this far apart.</summary>
        const float SpotStep = 0.9f, SmallestSpot = 0.3f;
        IHoldsStill _hold;
        Phase _phase;
        float _timer, _fireRate = 1f;

        public SparkConfig Config => config;
        public bool Burning => _phase == Phase.Burn;
        public bool Warning => _phase == Phase.Warn;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            Begin(Phase.Rest, config.firstDelay);
        }

        void Update()
        {
            if (_hold != null && !_hold.IsHolding)
            {
                if (_phase != Phase.Rest) Begin(Phase.Rest, config.warnTime);
                return;
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest: Begin(Phase.Warn, config.warnTime); break;
                case Phase.Warn: Begin(Phase.Burn, config.burnTime); break;
                default: Begin(Phase.Rest, config.pause / _fireRate); break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            flame.SetActive(phase == Phase.Burn);
            warning.SetActive(phase == Phase.Warn);
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (_phase == Phase.Rest) return;
            Vector2 torch = transform.position, along = -transform.up;
            for (float d = SpotStep; d <= config.length; d += SpotStep)
                into.Add(new DangerSpot
                {
                    Position = torch + along * d, Radius = Mathf.Max(SmallestSpot, config.halfWidth * d / config.length)
                });
        }
    }
}
