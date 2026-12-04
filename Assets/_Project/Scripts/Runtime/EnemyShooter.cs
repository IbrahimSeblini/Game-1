using UnityEngine;

namespace Game
{
    /// <summary>Shows a warning orb, then fires one aimed shot.</summary>
    [RequireComponent(typeof(Enemy))]
    public class EnemyShooter : MonoBehaviour
    {
        [SerializeField] GameObject warning;

        Enemy _enemy;
        Transform _target;
        Pool<Bullet> _bullets;
        float _timer;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(Transform target, Pool<Bullet> bullets)
        {
            _target = target;
            _bullets = bullets;
            _timer = _enemy.Config.firstShotDelay;
            warning.SetActive(false);
        }

        void Update()
        {
            // No shots once the player is gone, or from below the player (unfair to dodge).
            if (_target == null || !_target.gameObject.activeSelf || transform.position.y <= _target.position.y)
            {
                warning.SetActive(false);
                return;
            }

            EnemyConfig config = _enemy.Config;
            _timer -= Time.deltaTime;
            warning.SetActive(_timer > 0f && _timer <= config.telegraphTime);
            if (_timer > 0f) return;

            _timer = config.shotInterval;
            Vector2 direction = ((Vector2)(_target.position - transform.position)).normalized;
            _bullets.Get(transform.position).Launch(direction * config.bulletSpeed, 1, _bullets.Release);
        }
    }
}
