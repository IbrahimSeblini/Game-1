using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Lasher: while it holds still, the lines beside it flicker, then its whip tendrils lash out sideways, hang
    /// there for a moment and pull back. Keep away from its flanks.
    /// </summary>
    public class WhipLash : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, Out, Hold, Back }

        [SerializeField] WhipConfig config;
        [Tooltip("One root per whip at the enemy's side, pointing outwards; scaled along x as the whip lashes out.")]
        [SerializeField] Transform[] whips;
        [SerializeField] GameObject[] warnings;

        IHoldsStill _hold;
        Phase _phase;
        float _timer, _fireRate = 1f, _flicker;

        public WhipConfig Config => config;
        /// <summary>How far out the whips are, 0 (in) to 1 (full reach).</summary>
        public float Extension { get; private set; }
        public bool Warning => _phase == Phase.Warn;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            Begin(Phase.Rest, config.firstDelay);
        }

        void Update()
        {
            if (_hold != null && !_hold.IsHolding && _phase is Phase.Rest or Phase.Warn)
            {
                Begin(Phase.Rest, Mathf.Max(_timer, config.warnTime));
                return;
            }
            _timer -= Time.deltaTime;
            switch (_phase)
            {
                case Phase.Rest:
                    if (_timer <= 0f) Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    _flicker += Time.deltaTime;
                    bool on = Mathf.Repeat(_flicker, 0.16f) < 0.1f;
                    foreach (GameObject w in warnings) w.SetActive(on);
                    if (_timer <= 0f) Begin(Phase.Out, config.outTime);
                    break;
                case Phase.Out:
                    SetExtension(1f - Mathf.Clamp01(_timer / config.outTime));
                    if (_timer <= 0f) Begin(Phase.Hold, config.holdTime);
                    break;
                case Phase.Hold:
                    if (_timer <= 0f) Begin(Phase.Back, config.backTime);
                    break;
                default:
                    SetExtension(Mathf.Clamp01(_timer / config.backTime));
                    if (_timer <= 0f) Begin(Phase.Rest, config.pause / _fireRate);
                    break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            _flicker = 0f;
            foreach (GameObject w in warnings) w.SetActive(false);
            if (phase == Phase.Rest) SetExtension(0f);
            else if (phase == Phase.Hold) SetExtension(1f);
        }

        void SetExtension(float share)
        {
            Extension = share;
            foreach (Transform whip in whips)
            {
                whip.gameObject.SetActive(share > 0.01f);
                whip.localScale = new Vector3(Mathf.Max(0.01f, share), 1f, 1f);
            }
        }

        public void AddDanger(List<DangerSpot> into)
        {
            // Marked lines count as whips already out: that is what a player sees coming.
            float reach = _phase == Phase.Warn ? 1f : Extension;
            if (reach <= 0.01f) return;
            float step = config.width * 1.5f;
            foreach (Transform whip in whips)
            {
                Vector2 from = whip.position, along = whip.right;
                for (float d = step * 0.5f; d <= config.reach * reach; d += step)
                    into.Add(new DangerSpot { Position = from + along * d, Radius = config.width * 0.75f });
            }
        }
    }
}
