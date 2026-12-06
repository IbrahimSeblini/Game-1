using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Phantom: fades away and reappears elsewhere (a glint shows where), fires a fan, fades again. It can only be
    /// hit and only collides while it is fully there.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class PhantomBlink : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        enum Phase { Hidden, FadeIn, Solid, FadeOut, Leave }

        const float GoneAbove = 14f;

        [SerializeField] PhantomConfig config;
        [Tooltip("The pictures that fade: body, outline, shadow.")]
        [SerializeField] SpriteRenderer[] pictures = Array.Empty<SpriteRenderer>();
        [SerializeField] GameObject glint;

        Enemy _enemy;
        Collider2D _body;
        Transform _target;
        Pool<Bullet> _shards;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        float[] _alphas;
        Phase _phase;
        float _timer, _alpha;
        int _appearancesLeft;
        bool _shot;

        public PhantomConfig Config => config;
        public Bullet BulletPrefab => config.shardPrefab;
        /// <summary>Fully there: shots reach it.</summary>
        public bool IsSolid => _body.enabled;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _body = GetComponent<Collider2D>();
            _alphas = new float[pictures.Length];
            for (int i = 0; i < pictures.Length; i++) _alphas[i] = pictures[i].color.a;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _shards = context.Pools.For(config.shardPrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _appearancesLeft = config.appearances;
            Vanish();
        }

        void Vanish()
        {
            Next(Phase.Hidden, config.hiddenTime);
            _alpha = 0f;
            _body.enabled = false;
            transform.position = new Vector3(UnityEngine.Random.Range(-config.maxX, config.maxX),
                UnityEngine.Random.Range(config.height.x, config.height.y), 0f);
            glint.SetActive(true);
            Tint();
        }

        void Next(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
        }

        void Update()
        {
            _timer -= Time.deltaTime;
            switch (_phase)
            {
                case Phase.Hidden:
                    if (_timer <= 0f) Next(Phase.FadeIn, config.fadeTime);
                    break;
                case Phase.FadeIn:
                    _alpha = 1f - Mathf.Clamp01(_timer / config.fadeTime);
                    if (_timer > 0f) break;
                    _body.enabled = true;
                    glint.SetActive(false);
                    _shot = false;
                    _appearancesLeft--;
                    Next(Phase.Solid, config.solidTime);
                    break;
                case Phase.Solid:
                    if (!_shot && config.solidTime - _timer >= config.shotDelay / Mathf.Max(0.1f, _difficulty.fireRate))
                        Fire();
                    if (_timer > 0f) break;
                    if (_appearancesLeft <= 0) Next(Phase.Leave, 0f);
                    else
                    {
                        _body.enabled = false;
                        Next(Phase.FadeOut, config.fadeTime);
                    }
                    break;
                case Phase.FadeOut:
                    _alpha = Mathf.Clamp01(_timer / config.fadeTime);
                    if (_timer <= 0f) Vanish();
                    break;
                default:
                    // Solid to the last: it flies off the top.
                    transform.position += Vector3.up * (config.leaveSpeed * Time.deltaTime);
                    if (transform.position.y > GoneAbove) _enemy.Despawn();
                    break;
            }
        }

        // In LateUpdate, after HitFlash has set the body's colour.
        void LateUpdate()
        {
            if (_phase == Phase.Solid || _phase == Phase.Leave) _alpha = 1f;
            Tint();
        }

        void Tint()
        {
            for (int i = 0; i < pictures.Length; i++)
            {
                Color colour = pictures[i].color;
                colour.a = _alphas[i] * _alpha;
                pictures[i].color = colour;
            }
        }

        void Fire()
        {
            _shot = true;
            if (_target == null || !_target.gameObject.activeSelf || transform.position.y <= _target.position.y) return;
            Vector2 aim = ((Vector2)(_target.position - transform.position)).normalized;
            float speed = config.shardSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < config.shards; i++)
                _shards.Get(transform.position).Launch(
                    BulletPatterns.Fan(aim, i, config.shards, config.spreadAngle) * speed, config.shardDamage,
                    _shards.ReleaseAction);
            _fired?.Invoke();
        }
    }
}
