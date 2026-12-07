using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Flail: swings a spiked ball round itself on a chain. The ball hurts to touch and cannot be shot; shoot the
    /// saucer. Turns the other way on the other half of the screen.
    /// </summary>
    public class FlailSwing : MonoBehaviour, IEnemyPart
    {
        [SerializeField] FlailConfig config;
        [SerializeField] Transform ball;
        [Tooltip("A picture one unit long, stretched from the saucer to the ball.")]
        [SerializeField] Transform chain;

        float _angle, _reach, _turn;

        public FlailConfig Config => config;
        public Transform Ball => ball;
        public Vector2 BallVelocity =>
            (Vector2)(Quaternion.Euler(0f, 0f, 90f) * (ball.position - transform.position)) * (_turn * Mathf.Deg2Rad);

        public void Arm(in EnemyContext context)
        {
            _turn = transform.position.x <= 0f ? config.turnSpeed : -config.turnSpeed;
            _angle = Random.value * 360f;
            _reach = 0f;
            Lay();
        }

        void Update()
        {
            _angle += _turn * Time.deltaTime;
            _reach = Mathf.MoveTowards(_reach, config.radius, config.extendSpeed * Time.deltaTime);
            Lay();
        }

        void Lay()
        {
            float a = _angle * Mathf.Deg2Rad;
            var arm = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            ball.position = transform.position + arm * _reach;
            ball.Rotate(0f, 0f, _turn * Time.deltaTime);
            chain.position = transform.position + arm * (_reach * 0.5f);
            chain.rotation = Quaternion.FromToRotation(Vector3.up, arm);
            chain.localScale = new Vector3(1f, _reach, 1f);
        }
    }
}
