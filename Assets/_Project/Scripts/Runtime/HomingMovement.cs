using UnityEngine;

namespace Game
{
    /// <summary>Drifts down at first, then turns slowly towards the ship and follows it.</summary>
    [RequireComponent(typeof(Enemy))]
    public class HomingMovement : MonoBehaviour, IEnemyPart
    {
        [SerializeField] HomingConfig config;

        Transform _target;
        Vector2 _heading;

        public HomingConfig Config => config;
        public Vector2 Heading => _heading;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _heading = Vector2.down;
        }

        void Update()
        {
            if (_target != null && _target.gameObject.activeSelf)
            {
                Vector2 want = ((Vector2)(_target.position - transform.position)).normalized;
                float angle = Vector2.SignedAngle(_heading, want);
                float turn = Mathf.Clamp(angle, -config.turnRate * Time.deltaTime, config.turnRate * Time.deltaTime);
                _heading = (Quaternion.Euler(0f, 0f, turn) * _heading).normalized;
            }
            transform.position += (Vector3)(_heading * (config.speed * Time.deltaTime));
        }
    }
}
