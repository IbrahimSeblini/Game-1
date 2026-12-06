using UnityEngine;

namespace Game
{
    /// <summary>
    /// Two pylons with a mirror wall between them: the wall blocks the player's shots and sends some back down.
    /// Destroying either pylon drops the wall. This sits on the first pylon and brings in the second.
    /// </summary>
    public class PylonPair : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] PylonConfig config;
        [SerializeField] MirrorConfig mirror;
        [SerializeField] MirrorSurface wall;

        EnemySpawner _spawner;
        Enemy _partner;
        Pool<Bullet> _shards;
        LevelDefinition.Difficulty _difficulty;
        float _sinceReflected;

        public PylonConfig Config => config;
        public Enemy Partner => _partner;
        public Bullet BulletPrefab => mirror.shardPrefab;
        public bool WallUp => wall.gameObject.activeSelf;

        void OnEnable() => wall.Struck += OnStruck;

        void OnDisable()
        {
            wall.Struck -= OnStruck;
            if (_spawner != null) _spawner.Removed -= OnRemoved;
            _spawner = null;
            _partner = null;
        }

        public void Arm(in EnemyContext context)
        {
            _shards = context.Pools.For(mirror.shardPrefab);
            _difficulty = context.Difficulty;
            _sinceReflected = float.MaxValue;
            _spawner = context.Spawner;
            _partner = _spawner.Spawn(config.partner, (Vector2)transform.position + new Vector2(config.gap, 0f));
            _spawner.Removed += OnRemoved;
            wall.gameObject.SetActive(true);
        }

        // The partner is pooled: it is let go the moment it leaves play, so a reused one is never mistaken for it.
        void OnRemoved(Enemy enemy)
        {
            if (enemy != _partner) return;
            _partner = null;
            wall.gameObject.SetActive(false);
        }

        void Update() => _sinceReflected += Time.deltaTime;

        void OnStruck(Bullet shot)
        {
            Vector3 at = shot.transform.position;
            shot.Despawn();
            if (_shards == null || _sinceReflected < mirror.reflectCooldown) return;
            _sinceReflected = 0f;
            _shards.Get(at).Launch(Vector2.down * (mirror.shardSpeed * _difficulty.bulletSpeed), mirror.shardDamage,
                _shards.ReleaseAction);
        }
    }
}
