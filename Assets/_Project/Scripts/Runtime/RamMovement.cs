using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Driller: comes down to a post, turns its drill on the ship, marks the line, rams down it at high speed and
    /// flies back to the post, a few times, then leaves. Higher fire rates shorten only the pause.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class RamMovement : MonoBehaviour, IEnemyPart, IHoldsStill
    {
        enum Phase { Arrive, Pause, Aim, Ram, Return, Leave }

        [SerializeField] RamConfig config;
        [SerializeField] ColumnWarning column;

        Enemy _enemy;
        Transform _target;
        float _fireRate = 1f, _timer, _rammed;
        int _ramsLeft;
        Vector2 _post, _exit;
        Phase _phase;

        public RamConfig Config => config;
        public bool IsHolding => _phase is Phase.Pause or Phase.Aim;
        public bool IsRamming => _phase == Phase.Ram;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            _phase = Phase.Arrive;
            _ramsLeft = config.rams;
            Vector2 p = transform.position;
            _post = new Vector2(Mathf.Clamp(p.x, -config.maxCentreX, config.maxCentreX),
                Random.Range(config.stopHeight.x, config.stopHeight.y));
        }

        void Update()
        {
            Vector2 p = transform.position;
            float dt = Time.deltaTime;
            switch (_phase)
            {
                case Phase.Arrive:
                    float brake = Mathf.Clamp01((p.y - _post.y) / config.brakeDistance);
                    p = Vector2.MoveTowards(p, _post, _enemy.Config.fallSpeed * Mathf.Max(0.15f, brake) * dt);
                    if (p == _post) Wait(config.firstDelay);
                    break;
                case Phase.Pause:
                    _timer -= dt;
                    if (_timer > 0f || !TargetAlive) break;
                    _phase = Phase.Aim;
                    _timer = config.warnTime;
                    column.Show(true);
                    break;
                case Phase.Aim:
                    _timer -= dt;
                    if (_timer > config.lockTime && TargetAlive) TurnTowards((Vector2)_target.position - p, config.turnRate);
                    if (_timer > 0f) break;
                    column.Show(false);
                    _phase = Phase.Ram;
                    _rammed = 0f;
                    break;
                case Phase.Ram:
                    float step = config.ramSpeed * dt;
                    p += (Vector2)(-transform.up) * step;
                    _rammed += step;
                    if (_rammed >= config.ramDistance || Mathf.Abs(p.x) > config.bounds.x || Mathf.Abs(p.y) > config.bounds.y)
                        _phase = Phase.Return;
                    break;
                case Phase.Return:
                    p = Vector2.MoveTowards(p, _post, config.returnSpeed * dt);
                    TurnTowards(Vector2.down, config.turnRate);
                    if (p != _post) break;
                    if (--_ramsLeft > 0)
                    {
                        Wait(config.pause / _fireRate);
                        break;
                    }
                    _phase = Phase.Leave;
                    _exit = new Vector2(p.x >= 0f ? 1f : -1f, 0.3f).normalized * config.leaveSpeed;
                    break;
                default:
                    TurnTowards(Vector2.down, config.turnRate);
                    p += _exit * dt;
                    break;
            }
            transform.position = p;
        }

        bool TargetAlive => _target != null && _target.gameObject.activeSelf;

        void Wait(float time)
        {
            _phase = Phase.Pause;
            _timer = time;
        }

        /// <summary>Turns so that its drill (its own down) points along the direction.</summary>
        void TurnTowards(Vector2 direction, float rate)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            Quaternion want = Quaternion.FromToRotation(Vector3.down, direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, rate * Time.deltaTime);
        }
    }
}
