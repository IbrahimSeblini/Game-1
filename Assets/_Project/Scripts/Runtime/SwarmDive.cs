using UnityEngine;

namespace Game
{
    /// <summary>
    /// A swarm drone: it comes in heading down and turns towards the ship, but only so fast, so it can be led and
    /// dodged; once it is close above the ship (or past it) it stops turning and flies straight on, off the screen.
    /// Faces the way it flies (drawn nose down).
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class SwarmDive : MonoBehaviour, IEnemyPart
    {
        [SerializeField] SwarmConfig config;

        Transform _target;
        Vector2 _heading;
        float _speed;
        bool _committed;

        public SwarmConfig Config => config;
        public Vector2 Heading => _heading;
        public bool Committed => _committed;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _heading = Vector2.down;
            _speed = config.speed * (1f + Random.Range(-config.speedSpread, config.speedSpread));
            _committed = false;
            transform.rotation = Quaternion.identity;
        }

        void OnDisable() => transform.rotation = Quaternion.identity;

        void Update()
        {
            if (!_committed && _target != null && _target.gameObject.activeSelf)
            {
                Vector2 to = _target.position - transform.position;
                if (to.y > -config.commitHeight) _committed = true;
                else
                {
                    float angle = Vector2.SignedAngle(_heading, to);
                    float step = config.turnRate * Time.deltaTime;
                    _heading = (Quaternion.Euler(0f, 0f, Mathf.Clamp(angle, -step, step)) * _heading).normalized;
                }
            }
            // Never climbs back up the screen: a drone that has passed the ship leaves.
            if (_heading.y > -0.2f) _heading = new Vector2(_heading.x, -0.2f).normalized;
            transform.position += (Vector3)(_heading * (_speed * Time.deltaTime));
            transform.rotation = Quaternion.FromToRotation(Vector3.down, _heading);
        }
    }
}
