using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's exhaust embers: his tail blasts, then curtains of embers rain down from the top of the screen,
    /// row after row, each with a gap that wanders a little from one row to the next. Follow the gap.
    /// </summary>
    public class EmperorEmbers : MonoBehaviour, IEnemyPart, IBossAttack, IFiresBullets
    {
        [SerializeField] EmperorStormConfig config;
        [SerializeField] Bullet ember;
        [Tooltip("His exhaust blasting while the embers come.")]
        [SerializeField] GameObject blast;

        Transform _target;
        Pool<Bullet> _pool;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;

        public Bullet BulletPrefab => ember;
        public EmperorStormConfig Config => config;
        /// <summary>The middle of the last row's gap (world x).</summary>
        public float GapX { get; private set; }
        public int RowsFired { get; private set; }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _pool = context.Pools.For(ember);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            StopAllCoroutines();
            RowsFired = 0;
            blast.SetActive(false);
        }

        void OnDisable()
        {
            if (blast != null) blast.SetActive(false);
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Embers;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            blast.SetActive(true);
            Brain.Cue(BossAttackKind.Embers, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
            float edge = config.fieldHalfWidth - config.gapMargin;
            // The first gap is a little off the ship, so the curtain makes it move.
            float shipX = _target != null ? _target.position.x : 0f;
            GapX = Mathf.Clamp(shipX + (UnityEngine.Random.value < 0.5f ? -1f : 1f) * config.emberGapDrift, -edge, edge);
            float speed = attack.bulletSpeed * _difficulty.bulletSpeed;
            Brain.Cue(BossAttackKind.Embers, BossCue.Fire);
            for (int row = 0; row < attack.volleys; row++)
            {
                // Each later row's gap drifts a little from the one before.
                if (row > 0)
                    GapX = Mathf.Clamp(GapX + UnityEngine.Random.Range(-config.emberGapDrift, config.emberGapDrift), -edge,
                        edge);
                Row(attack.count, speed);
                RowsFired++;
                if (row + 1 < attack.volleys)
                    for (float t = 0f; t < attack.volleyGap; t += Time.deltaTime) yield return null;
            }
            blast.SetActive(false);
        }

        /// <summary>A row of embers across the field, none in the gap.</summary>
        void Row(int count, float speed)
        {
            float step = config.fieldHalfWidth * 2f / Mathf.Max(1, count - 1);
            for (int i = 0; i < count; i++)
            {
                float x = -config.fieldHalfWidth + i * step;
                if (Mathf.Abs(x - GapX) < config.gapHalfWidth) continue;
                _pool.Get(new Vector3(x, config.topY, 0f)).Launch(Vector2.down * speed, config.emberDamage, _pool.ReleaseAction);
            }
            _fired?.Invoke();
        }
    }
}
