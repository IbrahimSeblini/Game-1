using UnityEngine;

namespace Game
{
    /// <summary>The Driller: comes down over the player, marks the column below, then charges straight down it.</summary>
    [RequireComponent(typeof(Enemy))]
    public class ChargeMovement : MonoBehaviour, IEnemyPart
    {
        enum Phase { Approach, Warn, Charge }

        [SerializeField] ChargeConfig config;
        [SerializeField] ColumnWarning column;
        [SerializeField] float maxX = 6.5f;

        Enemy _enemy;
        Transform _target;
        Phase _phase;
        float _timer;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _phase = Phase.Approach;
            column.Show(false);
        }

        void Update()
        {
            Vector3 p = transform.position;
            switch (_phase)
            {
                case Phase.Approach:
                    p.y -= _enemy.Config.fallSpeed * Time.deltaTime;
                    if (_target != null && _target.gameObject.activeSelf)
                        p.x = Mathf.MoveTowards(p.x, Mathf.Clamp(_target.position.x, -maxX, maxX),
                            config.trackSpeed * Time.deltaTime);
                    if (p.y <= config.stopHeight)
                    {
                        _phase = Phase.Warn;
                        _timer = config.warnTime;
                        column.Show(true);
                    }
                    break;
                case Phase.Warn:
                    _timer -= Time.deltaTime;
                    if (_timer > 0f) break;
                    column.Show(false);
                    _phase = Phase.Charge;
                    break;
                default:
                    p.y -= config.chargeSpeed * Time.deltaTime;
                    break;
            }
            transform.position = p;
        }
    }
}
