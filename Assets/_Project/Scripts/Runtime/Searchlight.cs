using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Watcher: while it holds still, a searchlight sweeps under it. If the light stays on the ship for a moment the
    /// alarm sounds and every enemy on screen (the nearest few) fires one shot at the ship together. Shoot it first,
    /// or keep out of the light.
    /// </summary>
    public class Searchlight : MonoBehaviour, IEnemyPart, IFiresBullets, IMarksDanger
    {
        [SerializeField] SearchlightConfig config;
        [Tooltip("The light's picture, pivot at the lamp, pointing down; turned as it sweeps.")]
        [SerializeField] Transform beam;
        [SerializeField] SpriteRenderer beamPicture;
        [SerializeField] Color calm = new(1f, 0.95f, 0.6f, 0.35f);
        [SerializeField] Color alarmed = new(1f, 0.3f, 0.35f, 0.6f);

        /// <summary>Any Watcher's alarm went off (for the shouted callout).</summary>
        public static event Action Alarmed;

        static readonly List<Enemy> Shooters = new();
        /// <summary>An enemy must be at least this far above the ship to fire at the alarm (none fire from below).</summary>
        const float ShooterAbove = 0.5f;
        /// <summary>The bot sees the light as a row of soft spots this far apart.</summary>
        const float SpotStep = 1.5f;
        IHoldsStill _hold;
        Enemy _self;
        Transform _target;
        EnemySpawner _spawner;
        Pool<Bullet> _bullets;
        Action _fired;
        float _speedScale = 1f, _sweepClock, _caught, _cooldown, _alarmTimer = -1f;

        public SearchlightConfig Config => config;
        public Bullet BulletPrefab => config.alarmBullet;
        public bool Shining => beam.gameObject.activeSelf;
        /// <summary>Share of the catch time the light has been on the ship (1 = alarm).</summary>
        public float CatchShare => Mathf.Clamp01(_caught / config.catchTime);
        /// <summary>The light's direction now, in degrees from straight down (positive: towards +x).</summary>
        public float Angle { get; private set; }

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _self = GetComponent<Enemy>();
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _spawner = context.Spawner;
            _bullets = context.Pools.For(config.alarmBullet);
            _fired = context.ShotFired;
            _speedScale = context.Difficulty.bulletSpeed;
            _sweepClock = UnityEngine.Random.value * config.sweepPeriod;
            _caught = 0f;
            _cooldown = 0f;
            _alarmTimer = -1f;
            beam.gameObject.SetActive(false);
        }

        void Update()
        {
            if (_alarmTimer >= 0f)
            {
                _alarmTimer -= Time.deltaTime;
                if (_alarmTimer < 0f) Fire();
                return;
            }
            bool on = _hold.IsHolding && _cooldown <= 0f && _target != null && _target.gameObject.activeSelf;
            _cooldown -= Time.deltaTime;
            beam.gameObject.SetActive(on);
            if (!on)
            {
                _caught = 0f;
                return;
            }

            _sweepClock += Time.deltaTime;
            Angle = Mathf.Sin(_sweepClock * 2f * Mathf.PI / config.sweepPeriod) * config.sweep;
            beam.localRotation = Quaternion.Euler(0f, 0f, Angle);
            _caught = Lit(_target.position) ? _caught + Time.deltaTime : Mathf.Max(0f, _caught - Time.deltaTime);
            beamPicture.color = Color.Lerp(calm, alarmed, CatchShare);
            if (_caught < config.catchTime) return;

            _alarmTimer = config.alarmDelay;
            beamPicture.color = alarmed;
            Alarmed?.Invoke();
        }

        /// <summary>Whether a point is in the light now.</summary>
        public bool Lit(Vector2 point)
        {
            Vector2 to = point - (Vector2)beam.position;
            float distance = to.magnitude;
            if (distance > config.length || distance < 0.01f) return false;
            return Vector2.Angle(-beam.up, to) <= config.halfAngle;
        }

        void Fire()
        {
            _caught = 0f;
            _cooldown = config.cooldown;
            beam.gameObject.SetActive(false);
            if (_target == null || !_target.gameObject.activeSelf) return;

            // The Watcher and the nearest enemies above the ship (none fire from below it).
            Vector2 ship = _target.position;
            Shooters.Clear();
            foreach (Enemy enemy in _spawner.Alive)
                // Machines only: a dock wall has no body of its own (and no guns).
                if (enemy.transform.position.y > ship.y + ShooterAbove && enemy.TryGetComponent(out Collider2D _))
                    Shooters.Add(enemy);
            Shooters.Sort((a, b) => Vector2.Distance(a.transform.position, ship)
                .CompareTo(Vector2.Distance(b.transform.position, ship)));
            if (!Shooters.Contains(_self)) Shooters.Insert(0, _self);
            float speed = config.alarmBulletSpeed * _speedScale;
            for (int i = 0; i < Shooters.Count && i < config.maxShooters; i++)
            {
                Vector2 from = Shooters[i].transform.position;
                _bullets.Get(from).Launch((ship - from).normalized * speed, config.alarmBulletDamage,
                    _bullets.ReleaseAction);
            }
            _fired?.Invoke();
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (!Shining) return;
            Vector2 lamp = beam.position, down = -beam.up;
            float spread = Mathf.Tan(config.halfAngle * Mathf.Deg2Rad);
            for (float d = SpotStep; d <= config.length; d += SpotStep)
                into.Add(new DangerSpot { Position = lamp + down * d, Radius = d * spread, Soft = true });
        }
    }
}
