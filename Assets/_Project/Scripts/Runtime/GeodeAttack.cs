using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Geode: an armoured shell that grows crystals while it lives, and fires bigger rings of shards the longer it
    /// is left. Break it early.
    /// </summary>
    public class GeodeAttack : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        [SerializeField] GeodeConfig config;
        [Tooltip("Scaled as it grows.")]
        [SerializeField] Transform shell;
        [Tooltip("The crystals that appear, one per stage.")]
        [SerializeField] GameObject[] growths = Array.Empty<GameObject>();
        [SerializeField] GameObject warning;

        Transform _target;
        Pool<Bullet> _shards;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        float _age, _timer;
        Vector3 _youngScale;

        public GeodeConfig Config => config;
        public Bullet BulletPrefab => config.shardPrefab;
        public int Stage { get; private set; }

        void Awake() => _youngScale = shell.localScale;

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _shards = context.Pools.For(config.shardPrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _age = 0f;
            _timer = config.firstDelay;
            warning.SetActive(false);
            Grow(0);
        }

        void Grow(int stage)
        {
            Stage = stage;
            float size = 1f + stage * config.scalePerStage;
            shell.localScale = Vector3.Scale(_youngScale, new Vector3(size, size, 1f));
            for (int i = 0; i < growths.Length; i++) growths[i].SetActive(i < stage);
        }

        void Update()
        {
            _age += Time.deltaTime;
            int stage = Mathf.Min(config.maxStage, (int)(_age / config.growEvery));
            if (stage != Stage) Grow(stage);

            // As the other shooters: not once the ship is gone, nor from below it.
            if (_target == null || !_target.gameObject.activeSelf || transform.position.y <= _target.position.y)
            {
                warning.SetActive(false);
                return;
            }
            _timer -= Time.deltaTime;
            warning.SetActive(_timer > 0f && _timer <= config.telegraphTime);
            if (_timer > 0f) return;
            _timer = config.interval / Mathf.Max(0.1f, _difficulty.fireRate);
            Fire();
        }

        void Fire()
        {
            int count = config.shards + Stage * config.shardsPerStage;
            float turn = UnityEngine.Random.value * 360f, speed = config.shardSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < count; i++)
                _shards.Get(transform.position)
                    .Launch(BulletPatterns.Ring(i, count, turn) * speed, config.shardDamage, _shards.ReleaseAction);
            _fired?.Invoke();
        }
    }
}
