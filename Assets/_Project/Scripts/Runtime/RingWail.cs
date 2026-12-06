using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Wails now and then (after its warning orb): rings of shots, each with a gap, the first one opening near the
    /// ship but off to one side. A holding enemy wails only while it holds; nothing is fired from below the ship.
    /// </summary>
    public class RingWail : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] WailConfig config;
        [SerializeField] GameObject warning;

        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _bullets;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        float _timer, _gap;
        int _ringsLeft, _ringIndex;

        public WailConfig Config => config;
        public Bullet BulletPrefab => config.bulletPrefab;

        /// <summary>A ring was fired.</summary>
        public event Action Wailed;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _bullets = context.Pools.For(config.bulletPrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _timer = config.firstDelay;
            _ringsLeft = 0;
            warning.SetActive(false);
        }

        void Update()
        {
            bool ready = _target != null && _target.gameObject.activeSelf && transform.position.y > _target.position.y &&
                         (_hold == null || _hold.IsHolding);
            if (!ready && _ringsLeft == 0)
            {
                warning.SetActive(false);
                _timer = Mathf.Max(_timer, config.telegraphTime);
                return;
            }
            _timer -= Time.deltaTime;
            bool inWail = _ringsLeft > 0;
            warning.SetActive(!inWail && _timer > 0f && _timer <= config.telegraphTime);
            if (_timer > 0f) return;
            if (!inWail) Begin();
            Ring();
            _ringsLeft--;
            _timer = _ringsLeft > 0 ? config.ringGap : config.interval / Mathf.Max(0.1f, _difficulty.fireRate);
        }

        void Begin()
        {
            _ringsLeft = config.rings;
            _ringIndex = 0;
            Vector2 toShip = _target.position - transform.position;
            float aim = Mathf.Atan2(toShip.y, toShip.x) * Mathf.Rad2Deg;
            _gap = aim + (UnityEngine.Random.value < 0.5f ? -1f : 1f) * UnityEngine.Random.Range(config.gapOffset * 0.6f, config.gapOffset);
        }

        void Ring()
        {
            float speed = config.speed * _difficulty.bulletSpeed;
            float centre = _gap + _ringIndex * config.gapTwist * (_ringIndex % 2 == 0 ? 1f : -1f) * 0.5f;
            for (int i = 0; i < config.bullets; i++)
            {
                float angle = 360f * i / config.bullets - 90f;
                if (Mathf.Abs(Mathf.DeltaAngle(angle, centre)) < config.gapDegrees * 0.5f) continue;
                float radians = angle * Mathf.Deg2Rad;
                _bullets.Get(transform.position).Launch(new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * speed,
                    config.damage, _bullets.ReleaseAction);
            }
            _ringIndex++;
            warning.SetActive(false);
            _fired?.Invoke();
            Wailed?.Invoke();
        }
    }
}
