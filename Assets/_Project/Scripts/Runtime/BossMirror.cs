using UnityEngine;

namespace Game
{
    /// <summary>
    /// A crystal mirror over a boss's core (Commander Ruvane), once all its parts are destroyed: it closes and opens in
    /// turn. Closed, the core cannot be hit and shots that strike the mirror come back as shards; open, the core glows
    /// and can be hit. Before the parts are gone it does nothing (the parts already keep the core sealed).
    /// </summary>
    [RequireComponent(typeof(BossBrain))]
    public class BossMirror : MonoBehaviour, IEnemyPart, IFiresBullets, ISealsCore
    {
        [SerializeField] BossMirrorConfig config;
        [SerializeField] MirrorSurface surface;
        [Tooltip("The shine on the mirror, shown while it is closed.")]
        [SerializeField] GameObject gleam;

        BossBrain _brain;
        Collider2D _surfaceCollider;
        Pool<Bullet> _shards;
        LevelDefinition.Difficulty _difficulty;
        float _timer, _sinceReflected;
        bool _active, _closed;

        public BossMirrorConfig Config => config;
        public Bullet BulletPrefab => config.shardPrefab;
        /// <summary>The mirror is up: the core cannot be hit.</summary>
        public bool Closed => _active && _closed;
        public bool Sealed => Closed;

        void Awake()
        {
            _brain = GetComponent<BossBrain>();
            _surfaceCollider = surface.GetComponent<Collider2D>();
        }

        void OnEnable() => surface.Struck += OnStruck;
        void OnDisable() => surface.Struck -= OnStruck;

        public void Arm(in EnemyContext context)
        {
            _shards = context.Pools.For(config.shardPrefab);
            _difficulty = context.Difficulty;
            _active = false;
            _sinceReflected = float.MaxValue;
            Show(false);
        }

        void Update()
        {
            _sinceReflected += Time.deltaTime;
            if (!_active)
            {
                if (_brain.PartsLeft > 0 || !_brain.Engaged) return;
                // The parts are gone: it starts closed.
                _active = true;
                _closed = true;
                _timer = config.closedTime;
                Show(true);
                return;
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _closed = !_closed;
            _timer = _closed ? config.closedTime : config.openTime;
            Show(_closed);
        }

        void Show(bool closed)
        {
            if (_surfaceCollider.enabled != closed) _surfaceCollider.enabled = closed;
            if (gleam.activeSelf != closed) gleam.SetActive(closed);
        }

        void OnStruck(Bullet shot)
        {
            if (!Closed) return;
            Vector3 at = shot.transform.position;
            shot.Despawn();
            if (_shards == null || _sinceReflected < config.reflectCooldown) return;
            _sinceReflected = 0f;
            // Sent back the way it came, off the mirror's face.
            Vector2 face = -transform.up;
            Vector2 back = Vector2.Reflect(shot.Velocity, face).normalized;
            if (Vector2.Dot(back, face) <= 0f) back = face;
            _shards.Get(at).Launch(back * (config.shardSpeed * _difficulty.bulletSpeed), config.shardDamage,
                _shards.ReleaseAction);
        }
    }
}
