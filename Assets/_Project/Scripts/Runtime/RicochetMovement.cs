using UnityEngine;

namespace Game
{
    /// <summary>The Sawblade: flies down on a slant and bounces off the sides of the screen a few times.</summary>
    [RequireComponent(typeof(Enemy))]
    public class RicochetMovement : MonoBehaviour, IEnemyPart
    {
        [SerializeField] RicochetConfig config;

        Vector2 _velocity;
        int _bouncesLeft;

        public RicochetConfig Config => config;
        public int BouncesLeft => _bouncesLeft;

        public void Arm(in EnemyContext context)
        {
            // Sets off across the screen, away from the side it entered on.
            float side = transform.position.x <= 0f ? 1f : -1f;
            float a = config.angle * Mathf.Deg2Rad;
            _velocity = new Vector2(side * Mathf.Sin(a), -Mathf.Cos(a)) * config.speed;
            _bouncesLeft = config.bounces;
        }

        void Update()
        {
            Vector2 p = (Vector2)transform.position + _velocity * Time.deltaTime;
            if (_bouncesLeft > 0 && Mathf.Abs(p.x) > config.halfWidth && p.x * _velocity.x > 0f)
            {
                p.x = Mathf.Sign(p.x) * config.halfWidth;
                _velocity.x = -_velocity.x;
                _bouncesLeft--;
            }
            transform.position = p;
        }
    }
}
