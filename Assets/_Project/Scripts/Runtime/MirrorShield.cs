using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Mirrorback's crystal mirror: while closed it blocks the player's shots in front of the enemy and sends some
    /// back as enemy shards. It swings open around each volley the enemy fires: the moment to hit it.
    /// </summary>
    [RequireComponent(typeof(EnemyShooter))]
    public class MirrorShield : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] MirrorConfig config;
        [SerializeField] MirrorSurface surface;
        [Tooltip("The gleam on the mirror, shown while it is closed.")]
        [SerializeField] GameObject gleam;

        EnemyShooter _shooter;
        Collider2D _surfaceCollider;
        Pool<Bullet> _shards;
        LevelDefinition.Difficulty _difficulty;
        float _sinceFired = float.MaxValue, _sinceReflected = float.MaxValue;

        public MirrorConfig Config => config;
        public Bullet BulletPrefab => config.shardPrefab;
        /// <summary>The mirror is open: shots reach the enemy.</summary>
        public bool IsOpen { get; private set; }

        void Awake()
        {
            _shooter = GetComponent<EnemyShooter>();
            _surfaceCollider = surface.GetComponent<Collider2D>();
        }

        void OnEnable()
        {
            surface.Struck += OnStruck;
            _shooter.Fired += OnFired;
        }

        void OnDisable()
        {
            surface.Struck -= OnStruck;
            _shooter.Fired -= OnFired;
        }

        public void Arm(in EnemyContext context)
        {
            _shards = context.Pools.For(config.shardPrefab);
            _difficulty = context.Difficulty;
            _sinceFired = _sinceReflected = float.MaxValue;
            SetOpen(false);
        }

        void OnFired() => _sinceFired = 0f;

        void Update()
        {
            _sinceFired += Time.deltaTime;
            _sinceReflected += Time.deltaTime;
            SetOpen(_shooter.TimeToShot <= config.openBefore || _sinceFired <= config.openAfter);
        }

        void SetOpen(bool open)
        {
            IsOpen = open;
            if (_surfaceCollider.enabled == open) _surfaceCollider.enabled = !open;
            if (gleam != null && gleam.activeSelf == open) gleam.SetActive(!open);
        }

        void OnStruck(Bullet shot)
        {
            if (IsOpen) return;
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
