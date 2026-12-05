using UnityEngine;

namespace Game
{
    /// <summary>Flies in, brakes, strafes from side to side for a while, then leaves sideways.</summary>
    [RequireComponent(typeof(Enemy))]
    public class HoverMovement : MonoBehaviour, IHoldsStill
    {
        enum Phase { Arrive, Hold, Leave }

        [SerializeField] HoverConfig config;

        Enemy _enemy;
        Phase _phase;
        float _stopY, _centreX, _timer, _strafe;
        Vector2 _exit;

        public bool IsHolding => _phase == Phase.Hold;
        public bool IsLeaving => _phase == Phase.Leave;

        void Awake() => _enemy = GetComponent<Enemy>();

        void OnEnable()
        {
            _phase = Phase.Arrive;
            _stopY = Random.Range(config.stopHeight.x, config.stopHeight.y);
            _strafe = 0f;
        }

        void Update()
        {
            Vector3 p = transform.position;
            switch (_phase)
            {
                case Phase.Arrive:
                    // Slows down over the last stretch instead of stopping dead.
                    float brake = Mathf.Clamp01((p.y - _stopY) / config.brakeDistance);
                    float speed = _enemy.Config.fallSpeed * Mathf.Max(0.15f, brake);
                    p.y = Mathf.Max(_stopY, p.y - speed * Time.deltaTime);
                    p.x = Mathf.MoveTowards(p.x, Mathf.Clamp(p.x, -config.maxCentreX, config.maxCentreX), speed * Time.deltaTime);
                    if (p.y <= _stopY)
                    {
                        _phase = Phase.Hold;
                        _centreX = p.x;
                        _timer = config.stayTime;
                    }
                    break;
                case Phase.Hold:
                    _strafe += Time.deltaTime;
                    p.x = _centreX + Mathf.Sin(_strafe * config.strafeFrequency) * config.strafeAmplitude;
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _phase = Phase.Leave;
                        float side = p.x >= 0f ? 1f : -1f;
                        _exit = new Vector2(side, -config.leaveSink).normalized * config.leaveSpeed;
                    }
                    break;
                default:
                    p += (Vector3)(_exit * Time.deltaTime);
                    break;
            }
            transform.position = p;
        }
    }
}
