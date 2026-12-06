using UnityEngine;

namespace Game
{
    /// <summary>
    /// Drops on a thread from above the screen to a spot over the ship, hangs there (firing), then climbs back up the
    /// thread and is gone. The thread is a picture stretched from the top down to it.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class ThreadDrop : MonoBehaviour, IEnemyPart, IHoldsStill
    {
        enum Phase { Drop, Hang, Climb }

        [SerializeField] ThreadConfig config;
        [Tooltip("The thread: a tiled picture that runs along its x, turned a quarter so it hangs; stretched in LateUpdate.")]
        [SerializeField] SpriteRenderer thread;

        Enemy _enemy;
        Phase _phase;
        float _stopY, _timer, _thickness;

        public ThreadConfig Config => config;
        public bool IsHolding => _phase == Phase.Hang;
        public bool IsClimbing => _phase == Phase.Climb;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _thickness = thread.size.y;
        }

        public void Arm(in EnemyContext context)
        {
            Vector3 p = transform.position;
            float shipX = context.Target != null ? context.Target.position.x : 0f;
            p.x = Mathf.Clamp(shipX + p.x, -config.maxX, config.maxX);
            transform.position = p;
            _stopY = Random.Range(config.stopHeight.x, config.stopHeight.y);
            _phase = Phase.Drop;
            Stretch();
        }

        void Update()
        {
            Vector3 p = transform.position;
            switch (_phase)
            {
                case Phase.Drop:
                    p.y = Mathf.Max(_stopY, p.y - config.dropSpeed * Time.deltaTime);
                    if (p.y <= _stopY)
                    {
                        _phase = Phase.Hang;
                        _timer = config.hangTime;
                    }
                    break;
                case Phase.Hang:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f) _phase = Phase.Climb;
                    break;
                default:
                    p.y += config.climbSpeed * Time.deltaTime;
                    if (p.y > config.anchorHeight) _enemy.Despawn();
                    break;
            }
            transform.position = p;
        }

        // After it has moved.
        void LateUpdate() => Stretch();

        void Stretch()
        {
            float length = Mathf.Max(0.01f, config.anchorHeight - transform.position.y);
            thread.size = new Vector2(length, _thickness);
            thread.transform.position = new Vector3(transform.position.x, transform.position.y + length * 0.5f, 0f);
        }
    }
}
