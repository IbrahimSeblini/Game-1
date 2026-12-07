using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Shows a warning orb, then fires: an aimed shot or fan, or a ring all around; optionally several volleys in a burst.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class EnemyShooter : MonoBehaviour
    {
        [SerializeField] GameObject warning;

        Enemy _enemy;
        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        float _timer;
        int _volleysLeft;
        Vector2 _aim;
        float _ringTurn;

        /// <summary>A volley was fired.</summary>
        public event Action Fired;

        /// <summary>Seconds until the next volley (0 during a burst).</summary>
        public float TimeToShot => _volleysLeft > 0 ? 0f : _timer;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _hold = GetComponent<IHoldsStill>();
        }

        public void Arm(Transform target, Pool<Bullet> bullets, Action fired, LevelDefinition.Difficulty difficulty)
        {
            _target = target;
            _bullets = bullets;
            _fired = fired;
            _difficulty = difficulty;
            _timer = _enemy.Config.firstShotDelay;
            _volleysLeft = 0;
            _ringTurn = 0f;
            warning.SetActive(false);
        }

        void Update()
        {
            // No shots once the player is gone, or from below the player (unfair to dodge).
            if (_target == null || !_target.gameObject.activeSelf || transform.position.y <= _target.position.y ||
                _enemy.Config.onlyWhileHolding && _hold is { IsHolding: false })
            {
                warning.SetActive(false);
                _volleysLeft = 0;
                return;
            }

            EnemyConfig config = _enemy.Config;
            _timer -= Time.deltaTime;
            bool inBurst = _volleysLeft > 0;
            warning.SetActive(!inBurst && _timer > 0f && _timer <= config.telegraphTime);
            if (_timer > 0f) return;

            if (!inBurst)
            {
                _volleysLeft = config.burstCount;
                _aim = ((Vector2)(_target.position - transform.position)).normalized;
            }
            Fire(config);
            _volleysLeft--;
            _timer = _volleysLeft > 0 ? config.burstGap : config.shotInterval / _difficulty.fireRate;
        }

        void Fire(EnemyConfig config)
        {
            float speed = config.bulletSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < config.bulletCount; i++)
            {
                Vector2 direction = config.pattern == ShotPattern.Ring
                    ? BulletPatterns.Ring(i, config.bulletCount, _ringTurn)
                    : BulletPatterns.Fan(_aim, i, config.bulletCount, config.spreadAngle);
                _bullets.Get(transform.position).Launch(direction * speed, config.bulletDamage, _bullets.ReleaseAction);
            }
            _ringTurn += config.ringTwist;
            _fired?.Invoke();
            Fired?.Invoke();
        }
    }
}
