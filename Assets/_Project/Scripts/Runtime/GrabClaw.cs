using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Grabber: while it holds still, turns to aim a line at the ship, then shoots its claw down the line on a
    /// cable. A caught ship loses health, cannot move while it is reeled in, then is let go blinking as after any hit.
    /// The saucer turns to aim; its picture stays upright. Higher fire rates shorten only the pause.
    /// </summary>
    public class GrabClaw : MonoBehaviour, IEnemyPart
    {
        enum Phase { Pause, Aim, Shoot, Reel }

        [SerializeField] GrabConfig config;
        [SerializeField] ColumnWarning column;
        [SerializeField] Transform claw;
        [Tooltip("A picture one unit long, stretched from the saucer to the claw.")]
        [SerializeField] Transform cable;
        [Tooltip("The saucer's picture, kept upright while the enemy turns.")]
        [SerializeField] Transform body;

        IHoldsStill _hold;
        Transform _target;
        PlayerHealth _health;
        PlayerMovement _ship;
        Action _fired;
        float _fireRate = 1f, _timer, _reach, _held;
        Phase _phase;
        bool _holding;

        public GrabConfig Config => config;
        /// <summary>The ship is caught in the claw.</summary>
        public bool Holding => _holding;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _health = _target != null ? _target.GetComponent<PlayerHealth>() : null;
            _ship = _target != null ? _target.GetComponent<PlayerMovement>() : null;
            _fired = context.ShotFired;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            _phase = Phase.Pause;
            _timer = config.firstDelay;
            _reach = 0f;
            Lay();
        }

        void OnDisable() => Release();

        void Update()
        {
            switch (_phase)
            {
                case Phase.Pause:
                    TurnTowards(Vector2.down);
                    _timer -= Time.deltaTime;
                    if (_timer > 0f || !_hold.IsHolding || !TargetAlive) break;
                    _phase = Phase.Aim;
                    _timer = config.warnTime;
                    column.Show(true);
                    break;
                case Phase.Aim:
                    if (!_hold.IsHolding)
                    {
                        column.Show(false);
                        _phase = Phase.Pause;
                        break;
                    }
                    _timer -= Time.deltaTime;
                    if (_timer > config.lockTime && TargetAlive) TurnTowards(_target.position - transform.position);
                    if (_timer > 0f) break;
                    // The line stays up while the claw flies down it.
                    _phase = Phase.Shoot;
                    _fired?.Invoke();
                    break;
                case Phase.Shoot:
                    _reach = Mathf.Min(config.reach, _reach + config.shootSpeed * Time.deltaTime);
                    Lay();
                    if (CanCatch()) Catch();
                    else if (_reach >= config.reach) _phase = Phase.Reel;
                    if (_phase == Phase.Reel) column.Show(false);
                    break;
                default:
                    _reach = Mathf.Max(0f, _reach - config.reelSpeed * Time.deltaTime);
                    Lay();
                    if (_holding)
                    {
                        _ship.Drag((Vector2)(claw.position - _target.position));
                        _held += Time.deltaTime;
                        if (_held >= config.holdTime) Release();
                    }
                    if (_reach > 0f) break;
                    Release();
                    _phase = Phase.Pause;
                    _timer = config.pause / _fireRate;
                    break;
            }
        }

        void LateUpdate() => body.rotation = Quaternion.identity;

        bool TargetAlive => _target != null && _target.gameObject.activeSelf;

        bool CanCatch() => TargetAlive && _health != null && _ship != null && !_ship.Held && _health.CanBeHurt &&
                           Vector2.Distance(claw.position, _target.position) <= config.catchRadius;

        void Catch()
        {
            _phase = Phase.Reel;
            int before = _health.Current;
            _health.TakeDamage(config.damage);
            // A shield took the hit, or the ship was destroyed: nothing to hold.
            if (_health.IsDead || _health.Current >= before) return;
            _holding = true;
            _held = 0f;
            _ship.Held = true;
        }

        void Release()
        {
            if (!_holding) return;
            _holding = false;
            _ship.Held = false;
            // Let go blinking, as after any hit.
            _health.Recover();
        }

        void TurnTowards(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            // The lane runs along the enemy's own down.
            Quaternion want = Quaternion.FromToRotation(Vector3.down, direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, config.turnRate * Time.deltaTime);
        }

        /// <summary>Puts the claw at the end of the cable and stretches the cable to it.</summary>
        void Lay()
        {
            float length = config.rest + _reach;
            claw.localPosition = new Vector3(0f, -length, 0f);
            cable.localPosition = new Vector3(0f, -length / 2f, 0f);
            cable.localScale = new Vector3(1f, Mathf.Max(0.01f, length), 1f);
        }
    }
}
