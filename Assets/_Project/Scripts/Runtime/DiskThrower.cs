using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Throws a spinning disk now and then (after its warning orb) that bursts into pieces. A holding enemy throws
    /// only while it holds; nothing is thrown from below the ship.
    /// </summary>
    public class DiskThrower : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] DiskConfig config;
        [SerializeField] GameObject warning;

        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _disks;
        Pool<Bullet> _pieces;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        float _timer;

        public DiskConfig Config => config;
        public Bullet BulletPrefab => config.diskPrefab;

        /// <summary>A disk was thrown.</summary>
        public event Action Thrown;

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _disks = context.Pools.For(config.diskPrefab);
            _pieces = context.Pools.For(config.piecePrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _timer = config.firstDelay;
            warning.SetActive(false);
        }

        void Update()
        {
            bool ready = _target != null && _target.gameObject.activeSelf && transform.position.y > _target.position.y &&
                         Mathf.Abs(transform.position.x) <= config.throwWithinX && (_hold == null || _hold.IsHolding);
            if (!ready)
            {
                warning.SetActive(false);
                _timer = Mathf.Max(_timer, config.telegraphTime);
                return;
            }
            _timer -= Time.deltaTime;
            warning.SetActive(_timer > 0f && _timer <= config.telegraphTime);
            if (_timer > 0f) return;
            Throw();
            _timer = config.interval / Mathf.Max(0.1f, _difficulty.fireRate);
        }

        void Throw()
        {
            Vector2 from = transform.position;
            Vector2 to = config.aim == DiskAim.AtShip ? (Vector2)_target.position : new Vector2(from.x, _target.position.y);
            Vector2 way = to - from;
            float distance = Mathf.Max(way.magnitude, config.minFlight);
            Vector2 direction = way.sqrMagnitude > 0.0001f ? way.normalized : Vector2.down;
            float speed = config.diskSpeed * _difficulty.bulletSpeed;
            Bullet disk = _disks.Get(from);
            disk.Launch(direction * speed, config.diskDamage, _disks.ReleaseAction);
            disk.GetComponent<DiskSplit>().Arm(config, distance / speed, _pieces, _difficulty.bulletSpeed, _fired);
            warning.SetActive(false);
            _fired?.Invoke();
            Thrown?.Invoke();
        }
    }
}
