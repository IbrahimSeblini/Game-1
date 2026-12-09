using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Stasis: its crystal glows, then it fires a fan of shots that fly out a little way and stop dead. They hang
    /// there while the crystal glows again, then every one of them turns and flies at where the ship is. Keep moving
    /// while they hang, and take the gap they leave.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class StasisVolley : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        enum Phase { Rest, Warn, Travel, Hold }

        [SerializeField] StasisConfig config;
        [Tooltip("Lights up while it gets ready to fire and while its shots hang still.")]
        [SerializeField] GameObject glow;

        readonly List<Bullet> _shots = new();
        readonly List<int> _serials = new();
        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _pool;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Phase _phase;
        float _timer;

        public StasisConfig Config => config;
        public Bullet BulletPrefab => config.bullet;
        public bool Warning => _phase == Phase.Warn;
        /// <summary>Its last volley is hanging still, about to turn on the ship.</summary>
        public bool Holding => _phase == Phase.Hold;
        /// <summary>The shots of its volley still in play.</summary>
        public int ShotsInPlay
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _shots.Count; i++) if (Alive(i)) n++;
                return n;
            }
        }

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _pool = context.Pools.For(config.bullet);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _shots.Clear();
            _serials.Clear();
            Begin(Phase.Rest, config.firstDelay);
        }

        void OnDisable()
        {
            // Destroyed with its shots still hanging: they drop away instead of staying in the air for ever.
            if (_phase == Phase.Hold || _phase == Phase.Travel) Release(Vector2.down);
            _phase = Phase.Rest;
            if (glow != null) glow.SetActive(false);
        }

        void Update()
        {
            bool ready = _hold == null || _hold.IsHolding;
            bool targetLive = _target != null && _target.gameObject.activeSelf;
            if (_phase == Phase.Rest || _phase == Phase.Warn)
            {
                // No new volley from below the ship, while it moves in or out, or with the ship gone.
                if (!ready || !targetLive || transform.position.y <= _target.position.y)
                {
                    if (_phase == Phase.Warn) Begin(Phase.Rest, config.warnTime);
                    return;
                }
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest:
                    Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    Fire();
                    Begin(Phase.Travel, config.travelTime);
                    break;
                case Phase.Travel:
                    Stop();
                    Begin(Phase.Hold, config.holdTime);
                    break;
                default:
                    Vector2 at = targetLive ? (Vector2)_target.position : (Vector2)transform.position + Vector2.down;
                    Turn(at);
                    Begin(Phase.Rest, config.pause / Mathf.Max(0.1f, _difficulty.fireRate));
                    break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            glow.SetActive(phase == Phase.Warn || phase == Phase.Hold);
        }

        void Fire()
        {
            _shots.Clear();
            _serials.Clear();
            Vector2 aim = ((Vector2)(_target.position - transform.position)).normalized;
            float speed = config.speed * _difficulty.bulletSpeed;
            for (int i = 0; i < config.count; i++)
            {
                Bullet shot = _pool.Get(transform.position);
                shot.Launch(BulletPatterns.Fan(aim, i, config.count, config.spreadAngle) * speed, config.damage,
                    _pool.ReleaseAction);
                _shots.Add(shot);
                _serials.Add(shot.Serial);
            }
            _fired?.Invoke();
        }

        /// <summary>A shot of the volley is still the same shot in play (not gone, nor reused by the pool).</summary>
        bool Alive(int i) => _shots[i].gameObject.activeSelf && _shots[i].Serial == _serials[i];

        void Stop()
        {
            for (int i = 0; i < _shots.Count; i++)
                if (Alive(i)) _shots[i].Steer(Vector2.zero);
        }

        /// <summary>Every hanging shot flies straight at <paramref name="at"/>.</summary>
        void Turn(Vector2 at)
        {
            float speed = config.aimedSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < _shots.Count; i++)
            {
                if (!Alive(i)) continue;
                Vector2 to = at - (Vector2)_shots[i].transform.position;
                _shots[i].Steer((to.sqrMagnitude > 0.0001f ? to.normalized : Vector2.down) * speed);
            }
            _shots.Clear();
            _serials.Clear();
            _fired?.Invoke();
        }

        void Release(Vector2 direction)
        {
            float speed = config.aimedSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < _shots.Count; i++)
                if (Alive(i)) _shots[i].Steer(direction * speed);
            _shots.Clear();
            _serials.Clear();
        }
    }
}
