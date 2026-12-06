using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A wreck: dark and silent until the ship comes near, then it wakes (lights up, blinks its warning) and fires a
    /// few rings of shots. Left alone, it is just a drifting hull.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class WreckWake : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        enum State { Asleep, Waking, Awake }

        [SerializeField] WreckConfig config;
        [SerializeField] GameObject warning;
        [Tooltip("Shown while it sleeps: a dark cover over the hull.")]
        [SerializeField] GameObject dim;

        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        State _state;
        float _timer, _turn;
        int _volleysLeft;

        public WreckConfig Config => config;
        public Bullet BulletPrefab => config.bulletPrefab;
        public bool IsAsleep => _state == State.Asleep;

        /// <summary>A ring was fired.</summary>
        public event Action Fired;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _bullets = context.Pools.For(config.bulletPrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _state = State.Asleep;
            _turn = 0f;
            dim.SetActive(true);
            warning.SetActive(false);
        }

        void Update()
        {
            switch (_state)
            {
                case State.Asleep:
                    if (_target == null || !_target.gameObject.activeSelf) return;
                    if (Vector2.Distance(_target.position, transform.position) > config.wakeRadius) return;
                    _state = State.Waking;
                    _timer = config.wakeTime;
                    _volleysLeft = config.volleys;
                    dim.SetActive(false);
                    break;
                case State.Waking:
                    _timer -= Time.deltaTime;
                    warning.SetActive(Mathf.Repeat(_timer * 8f, 1f) > 0.4f);
                    if (_timer > 0f) return;
                    warning.SetActive(false);
                    _state = State.Awake;
                    Volley();
                    break;
                default:
                    if (_volleysLeft <= 0) return;
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f) Volley();
                    break;
            }
        }

        void Volley()
        {
            float speed = config.speed * _difficulty.bulletSpeed;
            for (int i = 0; i < config.bullets; i++)
                _bullets.Get(transform.position).Launch(BulletPatterns.Ring(i, config.bullets, _turn) * speed,
                    config.damage, _bullets.ReleaseAction);
            _turn += config.twist;
            _volleysLeft--;
            _timer = config.volleyGap / Mathf.Max(0.1f, _difficulty.fireRate);
            _fired?.Invoke();
            Fired?.Invoke();
        }
    }
}
