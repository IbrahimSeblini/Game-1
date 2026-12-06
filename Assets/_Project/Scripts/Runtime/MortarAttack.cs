using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Mortar: while it holds still, marks the spot under the ship and lobs a crystal bomb onto it, which bursts
    /// into shards. Destroying the Mortar stops the bomb. Higher fire rates shorten only the pause.
    /// </summary>
    [RequireComponent(typeof(DangerCircle))]
    public class MortarAttack : MonoBehaviour, IEnemyPart, IFiresBullets
    {
        enum Phase { Pause, Flight, Blast }

        [SerializeField] MortarConfig config;
        [Tooltip("The bomb in the air.")]
        [SerializeField] Transform bomb;
        [Tooltip("The burst: a flash that hurts while it shows.")]
        [SerializeField] Transform blast;
        [Tooltip("The bomb looks this much bigger at the top of its flight.")]
        [SerializeField] float lob = 1.2f;

        DangerCircle _mark;
        IHoldsStill _hold;
        Transform _target;
        Pool<Bullet> _shards;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        Phase _phase;
        float _timer, _bombScale;
        Vector2 _from;

        public MortarConfig Config => config;
        public Bullet BulletPrefab => config.shardPrefab;

        void Awake()
        {
            _mark = GetComponent<DangerCircle>();
            _hold = GetComponent<IHoldsStill>();
            _bombScale = bomb.localScale.x;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _shards = context.Pools.For(config.shardPrefab);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            _phase = Phase.Pause;
            _timer = config.firstDelay;
            bomb.gameObject.SetActive(false);
            blast.gameObject.SetActive(false);
        }

        void Update()
        {
            _timer -= Time.deltaTime;
            switch (_phase)
            {
                case Phase.Pause:
                    if (_timer > 0f || !_hold.IsHolding || _target == null || !_target.gameObject.activeSelf) break;
                    _from = transform.position;
                    _mark.Show(_target.position, config.radius);
                    bomb.position = transform.position;
                    bomb.gameObject.SetActive(true);
                    _phase = Phase.Flight;
                    _timer = config.flightTime;
                    _fired?.Invoke();
                    break;
                case Phase.Flight:
                    if (_timer <= 0f) Land();
                    break;
                default:
                    if (_timer > 0f) break;
                    blast.gameObject.SetActive(false);
                    _phase = Phase.Pause;
                    _timer = config.pause / Mathf.Max(0.1f, _difficulty.fireRate);
                    break;
            }
        }

        // After the enemy has moved, so the bomb and blast keep their own course.
        void LateUpdate()
        {
            if (_phase == Phase.Flight)
            {
                float t = 1f - Mathf.Clamp01(_timer / config.flightTime);
                _mark.Fill(t);
                bomb.position = Vector2.Lerp(_from, _mark.Centre, t);
                bomb.localScale = Vector3.one * (_bombScale * (1f + lob * Mathf.Sin(t * Mathf.PI)));
            }
            else if (_phase == Phase.Blast) blast.position = _mark.Centre;
        }

        void Land()
        {
            bomb.gameObject.SetActive(false);
            _mark.Hide();
            blast.position = _mark.Centre;
            blast.gameObject.SetActive(true);
            float turn = UnityEngine.Random.value * 360f, speed = config.shardSpeed * _difficulty.bulletSpeed;
            for (int i = 0; i < config.shards; i++)
                _shards.Get(_mark.Centre).Launch(BulletPatterns.Ring(i, config.shards, turn) * speed,
                    config.shardDamage, _shards.ReleaseAction);
            _fired?.Invoke();
            _phase = Phase.Blast;
            _timer = config.blastTime;
        }
    }
}
