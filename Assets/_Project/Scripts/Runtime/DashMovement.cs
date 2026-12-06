using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Bladewing: slides in at a side edge at the ship's height, marks the lane across, dashes along it leaving
    /// falling shards, and comes back the other way before leaving.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class DashMovement : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        enum Phase { Arrive, Warn, Dash }

        [SerializeField] DashConfig config;
        [SerializeField] ColumnWarning column;

        Enemy _enemy;
        Transform _target;
        Pool<Bullet> _shards;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Phase _phase;
        float _side, _timer, _sinceShard;
        int _dashesLeft;

        public DashConfig Config => config;
        public Bullet BulletPrefab => config.shardPrefab;
        public bool IsDashing => _phase == Phase.Dash;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _shards = context.Pools.For(config.shardPrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _side = transform.position.x < 0f ? -1f : 1f;
            _dashesLeft = config.dashes;
            _phase = Phase.Arrive;
            transform.position = new Vector3(_side * config.entryX, DashHeight(), 0f);
            Face();
            column.Show(false);
        }

        void OnDisable() => transform.rotation = Quaternion.identity;

        float DashHeight()
        {
            float y = _target != null && _target.gameObject.activeSelf ? _target.position.y : 0f;
            return Mathf.Clamp(y, config.height.x, config.height.y);
        }

        /// <summary>Its front (local down) faces the way it will dash.</summary>
        void Face() => transform.rotation = Quaternion.Euler(0f, 0f, -_side * 90f);

        void Update()
        {
            Vector3 p = transform.position;
            switch (_phase)
            {
                case Phase.Arrive:
                    p.x = Mathf.MoveTowards(p.x, _side * config.holdX, config.enterSpeed * Time.deltaTime);
                    if (Mathf.Approximately(p.x, _side * config.holdX)) Warn();
                    break;
                case Phase.Warn:
                    _timer -= Time.deltaTime;
                    if (_timer > 0f) break;
                    _phase = Phase.Dash;
                    _sinceShard = 0f;
                    _fired?.Invoke();
                    break;
                default:
                    // The last dash carries it off the far side. The lane stays marked while it flies down it.
                    float goal = -_side * (_dashesLeft > 1 ? config.holdX : config.entryX);
                    float before = p.x;
                    p.x = Mathf.MoveTowards(p.x, goal, config.dashSpeed * Time.deltaTime);
                    _sinceShard += Mathf.Abs(p.x - before);
                    if (_sinceShard >= config.shardEvery && Mathf.Abs(p.x) < config.holdX) DropShard(p);
                    if (!Mathf.Approximately(p.x, goal)) break;
                    column.Show(false);
                    if (--_dashesLeft <= 0)
                    {
                        _enemy.Despawn();
                        return;
                    }
                    _side = -_side;
                    p.y = DashHeight();
                    Face();
                    Warn();
                    break;
            }
            transform.position = p;
        }

        void Warn()
        {
            _phase = Phase.Warn;
            _timer = config.warnTime;
            column.Show(true);
        }

        void DropShard(Vector3 at)
        {
            _sinceShard = 0f;
            _shards.Get(at).Launch(Vector2.down * (config.shardSpeed * _difficulty.bulletSpeed), config.shardDamage,
                _shards.ReleaseAction);
        }
    }
}
