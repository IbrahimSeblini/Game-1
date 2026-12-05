using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Lancer: while it hovers, marks the column below it, then fires a beam down it. Higher fire rates shorten
    /// only the pause, never the warning.
    /// </summary>
    [RequireComponent(typeof(HoverMovement))]
    public class BeamAttack : MonoBehaviour, IEnemyPart
    {
        enum Phase { Pause, Warn, Fire }

        [SerializeField] BeamConfig config;
        [SerializeField] ColumnWarning column;
        [SerializeField] GameObject beam;

        HoverMovement _hover;
        Action _fired;
        Phase _phase;
        float _timer, _fireRate = 1f;

        public bool Firing => beam.activeSelf;

        void Awake() => _hover = GetComponent<HoverMovement>();

        public void Arm(in EnemyContext context)
        {
            _fired = context.ShotFired;
            _fireRate = context.Difficulty.fireRate;
            _phase = Phase.Pause;
            _timer = config.firstDelay;
            column.Show(false);
            beam.SetActive(false);
        }

        void Update()
        {
            if (!_hover.IsHolding)
            {
                column.Show(false);
                beam.SetActive(false);
                _phase = Phase.Pause;
                return;
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Pause:
                    _phase = Phase.Warn;
                    _timer = config.warnTime;
                    column.Show(true);
                    break;
                case Phase.Warn:
                    _phase = Phase.Fire;
                    _timer = config.fireTime;
                    column.Show(false);
                    beam.SetActive(true);
                    _fired?.Invoke();
                    break;
                default:
                    _phase = Phase.Pause;
                    _timer = config.pause / Mathf.Max(0.1f, _fireRate);
                    beam.SetActive(false);
                    break;
            }
        }
    }
}
