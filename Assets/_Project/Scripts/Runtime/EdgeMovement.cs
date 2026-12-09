using UnityEngine;

namespace Game
{
    /// <summary>
    /// Slides in from the side its wave position points to, turned to face across the screen, holds just inside the
    /// edge for a while, then slides back out (the Cutter).
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class EdgeMovement : MonoBehaviour, IHoldsStill, IEnemyPart
    {
        enum Phase { Arrive, Hold, Leave }

        [SerializeField] EdgeConfig config;

        Phase _phase;
        float _side, _timer;
        Transform _target;

        public bool IsHolding => _phase == Phase.Hold;
        public EdgeConfig Config => config;

        // In Arm, not OnEnable: the spawner sets the rotation after enabling an enemy.
        public void Arm(in EnemyContext context)
        {
            _side = transform.position.x < 0f ? -1f : 1f;
            _phase = Phase.Arrive;
            _target = config.followTarget ? context.Target : null;
            float y = _target != null
                ? Mathf.Clamp(_target.position.y, config.height.x, config.height.y)
                : Random.Range(config.height.x, config.height.y);
            transform.position = new Vector3(_side * config.entryX, y, 0f);
            // Its front (local down) faces the middle of the screen.
            transform.rotation = Quaternion.Euler(0f, 0f, -_side * 90f);
        }

        void OnDisable() => transform.rotation = Quaternion.identity;

        void Update()
        {
            Vector3 p = transform.position;
            float step = config.speed * Time.deltaTime;
            switch (_phase)
            {
                case Phase.Arrive:
                    p.x = Mathf.MoveTowards(p.x, _side * config.holdX, step);
                    if (Mathf.Approximately(p.x, _side * config.holdX))
                    {
                        _phase = Phase.Hold;
                        _timer = config.stayTime;
                    }
                    break;
                case Phase.Hold:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f) _phase = Phase.Leave;
                    if (_target != null && _target.gameObject.activeSelf)
                        p.y = Mathf.MoveTowards(p.y,
                            Mathf.Clamp(_target.position.y, config.height.x, config.height.y),
                            config.trackSpeed * Time.deltaTime);
                    break;
                default:
                    p.x += _side * step;
                    break;
            }
            transform.position = p;
        }
    }
}
