using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Halo: its core glows, then a ring of orbs appears round the ship, with a gap in it, and hangs still; then
    /// every orb closes in on the middle and flies on through it. Slip out through the gap, or get clear before they
    /// close.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class HaloRing : MonoBehaviour, IEnemyPart, IFiresBullets, IMarksDanger
    {
        enum Phase { Rest, Warn, Hold }

        [SerializeField] HaloConfig config;
        [Tooltip("Lights up while it gets ready and while its ring hangs.")]
        [SerializeField] GameObject glow;

        readonly List<Bullet> _orbs = new();
        readonly List<int> _serials = new();
        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _pool;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Phase _phase;
        float _timer;
        Vector2 _centre;

        public HaloConfig Config => config;
        public Bullet BulletPrefab => config.orb;
        public bool Warning => _phase == Phase.Warn;
        /// <summary>A ring is hanging round <see cref="Centre"/>, about to close.</summary>
        public bool Holding => _phase == Phase.Hold;
        public Vector2 Centre => _centre;
        public int OrbsInPlay
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _orbs.Count; i++) if (Alive(i)) n++;
                return n;
            }
        }

        void Awake() => _hold = GetComponent<IHoldsStill>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _pool = context.Pools.For(config.orb);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _orbs.Clear();
            _serials.Clear();
            Begin(Phase.Rest, config.firstDelay);
        }

        void OnDisable()
        {
            // Destroyed with its ring hanging: the ring still closes, rather than staying in the air for ever.
            if (_phase == Phase.Hold) Close();
            _phase = Phase.Rest;
            if (glow != null) glow.SetActive(false);
        }

        void Update()
        {
            bool targetLive = _target != null && _target.gameObject.activeSelf;
            if (_phase != Phase.Hold && (!(_hold == null || _hold.IsHolding) || !targetLive))
            {
                if (_phase == Phase.Warn) Begin(Phase.Rest, config.warnTime);
                return;
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest:
                    Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    Place(_target.position);
                    Begin(Phase.Hold, config.holdTime);
                    break;
                default:
                    Close();
                    Begin(Phase.Rest, config.pause / Mathf.Max(0.1f, _difficulty.fireRate));
                    break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            glow.SetActive(phase != Phase.Rest);
        }

        /// <summary>Hangs the ring round <paramref name="centre"/>, its gap turned at random.</summary>
        void Place(Vector2 centre)
        {
            _centre = centre;
            _orbs.Clear();
            _serials.Clear();
            int skip = UnityEngine.Random.Range(0, config.places);
            for (int i = 0; i < config.places; i++)
            {
                if ((i - skip + config.places) % config.places < config.gap) continue;
                float a = i * Mathf.PI * 2f / config.places;
                Bullet orb = _pool.Get(centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * config.radius);
                orb.Launch(Vector2.zero, config.damage, _pool.ReleaseAction);
                _orbs.Add(orb);
                _serials.Add(orb.Serial);
            }
            _fired?.Invoke();
        }

        bool Alive(int i) => _orbs[i].gameObject.activeSelf && _orbs[i].Serial == _serials[i];

        /// <summary>Every orb of the ring flies in through the middle.</summary>
        void Close()
        {
            float speed = config.closeSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < _orbs.Count; i++)
            {
                if (!Alive(i)) continue;
                Vector2 to = _centre - (Vector2)_orbs[i].transform.position;
                _orbs[i].Steer((to.sqrMagnitude > 0.0001f ? to.normalized : Vector2.down) * speed);
            }
            _orbs.Clear();
            _serials.Clear();
        }

        public void AddDanger(List<DangerSpot> into)
        {
            // While the ring hangs, its inside is a marked area to leave (through the gap).
            if (_phase == Phase.Hold)
                into.Add(new DangerSpot { Position = _centre, Radius = config.radius, Soft = true, Area = true });
        }
    }
}
