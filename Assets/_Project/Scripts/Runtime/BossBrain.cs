using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Flies in from above the screen, sways along the top and runs the attacks of its current phase in a loop.
    /// A new phase starts when its health drops far enough: a short roar, then the new attacks.
    /// </summary>
    [RequireComponent(typeof(Enemy))]
    public class BossBrain : MonoBehaviour
    {
        [SerializeField] BossConfig config;
        [SerializeField] GameObject warning;
        [Tooltip("World height the boss starts at, above the top of the screen.")]
        [SerializeField] float entryHeight = 17.5f;

        static readonly Vector2[] Centre = { Vector2.zero };

        Enemy _enemy;
        Transform _target;
        EnemySpawner _spawner;
        Pool<Bullet> _bullets;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;
        float _sway, _swayScale = 1f;

        public BossConfig Config => config;
        public int Phase { get; private set; }
        /// <summary>True once it has flown in and started fighting.</summary>
        public bool Engaged { get; private set; }

        /// <summary>A new phase started (its index).</summary>
        public event Action<int> PhaseChanged;

        void Awake() => _enemy = GetComponent<Enemy>();

        public void Arm(Transform target, Pools pools, EnemySpawner spawner, Action fired, LevelDefinition.Difficulty difficulty)
        {
            _target = target;
            _spawner = spawner;
            _bullets = pools.For(config.bulletPrefab);
            _fired = fired;
            _difficulty = difficulty;
            Phase = 0;
            Engaged = false;
            _sway = 0f;
            _swayScale = config.phases.Length > 0 ? config.phases[0].moveScale : 1f;
            transform.position = new Vector3(0f, entryHeight, 0f);
            warning.SetActive(false);
            StopAllCoroutines();
            StartCoroutine(Fight());
        }

        void Update()
        {
            Vector3 p = transform.position;
            if (!Engaged)
            {
                p.y = Mathf.MoveTowards(p.y, config.hoverHeight, config.entrySpeed * Time.deltaTime);
                Engaged = p.y <= config.hoverHeight;
            }
            else
            {
                _sway += Time.deltaTime * config.swayFrequency * _swayScale;
                p.x = Mathf.Sin(_sway) * config.swayAmplitude;
            }
            transform.position = p;
        }

        bool PhaseDue => config.PhaseFor(_enemy.Health01) > Phase;

        bool TargetAlive => _target != null && _target.gameObject.activeSelf;

        IEnumerator Fight()
        {
            while (!Engaged) yield return null;
            while (true)
            {
                BossConfig.Attack[] attacks = config.phases[Phase].attacks;
                for (int a = 0; a < attacks.Length && !PhaseDue; a++)
                    yield return Perform(attacks[a]);
                // At least one frame per cycle, even if every attack is instant.
                yield return null;
                if (!PhaseDue) continue;

                Phase = config.PhaseFor(_enemy.Health01);
                _swayScale = config.phases[Phase].moveScale;
                PhaseChanged?.Invoke(Phase);
                warning.SetActive(true);
                yield return Wait(config.phaseChangePause);
                warning.SetActive(false);
            }
        }

        IEnumerator Perform(BossConfig.Attack attack)
        {
            if (attack.telegraph > 0f)
            {
                warning.SetActive(true);
                yield return Wait(attack.telegraph);
                warning.SetActive(false);
            }
            float turn = 0f;
            for (int v = 0; v < attack.volleys && !PhaseDue; v++)
            {
                if (TargetAlive) Volley(attack, turn);
                turn += attack.angle;
                if (v + 1 < attack.volleys) yield return Wait(attack.volleyGap / _difficulty.fireRate);
            }
            yield return Wait(attack.pauseAfter / _difficulty.fireRate);
        }

        void Volley(BossConfig.Attack attack, float turn)
        {
            Vector2[] muzzles = attack.muzzles != null && attack.muzzles.Length > 0 ? attack.muzzles : Centre;
            float speed = attack.bulletSpeed * _difficulty.bulletSpeed;
            foreach (Vector2 muzzle in muzzles)
            {
                Vector2 from = (Vector2)transform.position + muzzle;
                switch (attack.kind)
                {
                    case BossAttackKind.Summon:
                        if (attack.summon != null) _spawner.Spawn(attack.summon, from);
                        break;
                    case BossAttackKind.Ring:
                        for (int i = 0; i < attack.count; i++)
                            Shoot(from, BulletPatterns.Ring(i, attack.count, turn) * speed);
                        break;
                    default:
                        Vector2 aim = ((Vector2)_target.position - from).normalized;
                        for (int i = 0; i < attack.count; i++)
                            Shoot(from, BulletPatterns.Fan(aim, i, attack.count, attack.angle) * speed);
                        break;
                }
            }
            _fired?.Invoke();
        }

        void Shoot(Vector2 from, Vector2 velocity) =>
            _bullets.Get(from).Launch(velocity, config.bulletDamage, _bullets.ReleaseAction);

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
        }
    }
}
