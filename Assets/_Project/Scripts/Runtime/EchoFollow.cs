using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Echo: it remembers where the ship has been and flies there, a moment late, so it hunts the ship along its own
    /// path. Stopping lets it catch up; turning sharply makes it cut the corner. After a while it drops away.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class EchoFollow : MonoBehaviour, IEnemyPart
    {
        [SerializeField] EchoConfig config;

        Transform _target;
        Vector2[] _path;
        int _newest;
        float _sampleTimer, _followTimer;

        public EchoConfig Config => config;
        public bool Following => _followTimer > 0f;
        /// <summary>Where it is heading: the ship's position one delay ago.</summary>
        public Vector2 Goal => _path == null ? (Vector2)transform.position : _path[(_newest + 1) % _path.Length];

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _path ??= new Vector2[Mathf.CeilToInt(config.delay / config.sampleGap) + 1];
            // Until the ship has a path behind it, it heads for where the ship is now.
            Vector2 start = _target != null ? (Vector2)_target.position : (Vector2)transform.position + Vector2.down * 10f;
            for (int i = 0; i < _path.Length; i++) _path[i] = start;
            _newest = 0;
            _sampleTimer = 0f;
            _followTimer = config.followTime;
            transform.rotation = Quaternion.identity;
        }

        void OnDisable() => transform.rotation = Quaternion.identity;

        void Update()
        {
            Vector2 velocity;
            if (_followTimer > 0f && _target != null && _target.gameObject.activeSelf)
            {
                _followTimer -= Time.deltaTime;
                _sampleTimer -= Time.deltaTime;
                if (_sampleTimer <= 0f)
                {
                    _sampleTimer += config.sampleGap;
                    _newest = (_newest + 1) % _path.Length;
                    _path[_newest] = _target.position;
                }
                Vector2 now = transform.position;
                Vector2 next = Vector2.MoveTowards(now, Goal, config.speed * Time.deltaTime);
                velocity = (next - now) / Mathf.Max(Time.deltaTime, 0.0001f);
                transform.position = next;
            }
            else
            {
                _followTimer = 0f;
                velocity = Vector2.down * config.leaveSpeed;
                transform.position += (Vector3)(velocity * Time.deltaTime);
            }
            if (velocity.sqrMagnitude < 0.01f) return;
            Quaternion facing = Quaternion.FromToRotation(Vector3.down, velocity);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, config.faceRate * Time.deltaTime);
        }
    }
}
