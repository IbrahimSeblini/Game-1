using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's band broadsides: the rivets of his purple bands glow, then fire rows of shots out sideways from
    /// both sides that bend down as they fly. The rows leave a lane under him and gaps between them.
    /// </summary>
    public class EmperorBroadside : MonoBehaviour, IEnemyPart, IBossAttack, IFiresBullets
    {
        [Tooltip("A shot that bends down (BendingShot).")]
        [SerializeField] Bullet shot;
        [Tooltip("Lights up on his bands while they get ready to fire.")]
        [SerializeField] GameObject glow;
        [SerializeField, Min(1)] int damage = 1;

        Pool<Bullet> _pool;
        Action _fired;
        LevelDefinition.Difficulty _difficulty;

        public Bullet BulletPrefab => shot;

        public void Arm(in EnemyContext context)
        {
            _pool = context.Pools.For(shot);
            _fired = context.ShotFired;
            _difficulty = context.Difficulty;
            StopAllCoroutines();
            glow.SetActive(false);
        }

        void OnDisable()
        {
            if (glow != null) glow.SetActive(false);
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Broadside;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            glow.SetActive(true);
            Brain.Cue(BossAttackKind.Broadside, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
            glow.SetActive(false);
            float speed = attack.bulletSpeed * _difficulty.bulletSpeed, down = attack.angle * Mathf.Deg2Rad;
            float gap = attack.volleyGap / Mathf.Max(0.1f, _difficulty.fireRate);
            for (int v = 0; v < attack.volleys; v++)
            {
                if (v == 0) Brain.Cue(BossAttackKind.Broadside, BossCue.Fire);
                foreach (Vector2 muzzle in attack.muzzles)
                {
                    float side = muzzle.x < 0f ? -1f : 1f;
                    Vector2 from = transform.TransformPoint(muzzle);
                    _pool.Get(from).Launch(new Vector2(side * Mathf.Cos(down), -Mathf.Sin(down)) * speed, damage,
                        _pool.ReleaseAction);
                }
                _fired?.Invoke();
                if (v + 1 < attack.volleys)
                    for (float t = 0f; t < gap; t += Time.deltaTime) yield return null;
            }
        }
    }
}
