using System;
using UnityEngine;

namespace Game
{
    /// <summary>Shows a warning orb, then fires a single aimed shot or a fan around the aim.</summary>
    [RequireComponent(typeof(Enemy))]
    public class EnemyShooter : MonoBehaviour
    {
        [SerializeField] GameObject warning;

        Enemy _enemy;
        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        float _timer;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(Transform target, Pool<Bullet> bullets, Action fired)
        {
            _target = target;
            _bullets = bullets;
            _fired = fired;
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
            Vector2 aim = ((Vector2)(_target.position - transform.position)).normalized;
            for (int i = 0; i < config.bulletCount; i++)
            {
                Vector2 direction = FanDirection(aim, i, config.bulletCount, config.spreadAngle);
                _bullets.Get(transform.position).Launch(direction * config.bulletSpeed, config.bulletDamage, _bullets.ReleaseAction);
            }
            _fired?.Invoke();
        }

        public static Vector2 FanDirection(Vector2 aim, int index, int count, float spreadAngle)
        {
            if (count <= 1) return aim;
            float angle = spreadAngle * ((float)index / (count - 1) - 0.5f);
            return Quaternion.Euler(0f, 0f, angle) * aim;
        }
    }
}
