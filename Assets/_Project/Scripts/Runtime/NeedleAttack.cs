using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Needler: while it holds still, turns to follow the ship with a thin warning line, holds the line still for a
    /// moment, then fires one fast needle down it. Higher fire rates shorten only the pause.
    /// </summary>
    public class NeedleAttack : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        enum Phase { Pause, Track, Lock }

        [SerializeField] NeedleConfig config;
        [SerializeField] ColumnWarning column;
        [Tooltip("Where the needle leaves, along the enemy's own down.")]
        [SerializeField] float muzzle = 0.6f;

        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _needles;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Phase _phase;
        float _timer;

        public Bullet BulletPrefab => config.needlePrefab;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _needles = context.Pools.For(config.needlePrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _phase = Phase.Pause;
            _timer = config.firstDelay;
            transform.rotation = Quaternion.identity;
        }

        void OnDisable() => transform.rotation = Quaternion.identity;

        bool TargetAlive => _target != null && _target.gameObject.activeSelf;

        void Update()
        {
            if (!_hold.IsHolding || !TargetAlive)
            {
                column.Show(false);
                _phase = Phase.Pause;
                if (!_hold.IsHolding) Turn(Vector2.down);
                return;
            }
            if (_phase == Phase.Track) Turn(_target.position - transform.position);
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Pause:
                    _phase = Phase.Track;
                    _timer = config.trackTime;
                    column.Show(true);
                    break;
                case Phase.Track:
                    _phase = Phase.Lock;
                    _timer = config.lockTime;
                    break;
                default:
                    column.Show(false);
                    Fire();
                    _phase = Phase.Pause;
                    _timer = config.pause / Mathf.Max(0.1f, _difficulty.fireRate);
                    break;
            }
        }

        /// <summary>Turns its own down towards <paramref name="direction"/>, no faster than its turn speed.</summary>
        void Turn(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
            Quaternion want = Quaternion.Euler(0f, 0f, angle);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, config.turnSpeed * Time.deltaTime);
        }

        void Fire()
        {
            Vector2 down = -transform.up;
            Bullet needle = _needles.Get((Vector2)transform.position + down * muzzle);
            needle.transform.rotation = transform.rotation;
            needle.Launch(down * (config.needleSpeed * _difficulty.bulletSpeed), config.needleDamage, _needles.ReleaseAction);
            _fired?.Invoke();
        }
    }
}
