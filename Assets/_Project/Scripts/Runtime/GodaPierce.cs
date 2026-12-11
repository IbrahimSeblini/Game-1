using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Goda Goda's piercer (owner): his drill, a projectile on no arm, marks a lane at the ship, flies down it at high
    /// speed and then curves back to him on its own, as many times as the attack's count. It hurts on touch; knocked
    /// out, it tumbles home.
    /// </summary>
    public class GodaPierce : MonoBehaviour, IEnemyPart, IBossAttack
    {
        [SerializeField] GodaPierceConfig config;

        GodaArms _arms;
        Transform _target;

        public GodaPierceConfig Config => config;

        void Awake() => _arms = GetComponent<GodaArms>();

        public void Arm(in EnemyContext context) => _target = context.Target;

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Pierce;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            GodaLimb drill = _arms.Drill;
            if (drill == null) yield break;
            for (int i = 0; i < attack.count; i++)
            {
                float flown = 0f;
                for (float waited = 0f; !drill.Ready; waited += Time.deltaTime)
                {
                    if (waited > config.waitForDrill) yield break;
                    yield return null;
                }
                if (_target == null || !_target.gameObject.activeSelf) yield break;
                drill.Send();
                Brain.Cue(BossAttackKind.Pierce, BossCue.Charge, attack.telegraph);
                yield return drill.TakeAim(_target, attack.telegraph, config.lockTime, config.pullBack);
                Vector2 from = drill.Position, way = drill.Aim;
                Brain.Cue(BossAttackKind.Pierce, BossCue.Fire);
                for (float gone = 0f; gone < config.reach && drill.IsOut;)
                {
                    gone += config.rushSpeed * drill.Launch(flown) * Time.deltaTime;
                    flown += Time.deltaTime;
                    Vector2 at = from + way * gone;
                    if (Mathf.Abs(at.x) > config.bounds.x || Mathf.Abs(at.y) > config.bounds.y) break;
                    drill.MoveTo(at);
                    yield return null;
                }
                for (float t = 0f; t < config.stuckTime && drill.IsOut; t += Time.deltaTime) yield return null;
                // The last flight home goes on while his next attack starts (owner: no waiting).
                if (i + 1 < attack.count) yield return drill.FlyHome(config.returnSpeed, config.returnBend, config.bounds.x);
                else StartCoroutine(drill.FlyHome(config.returnSpeed, config.returnBend, config.bounds.x));
            }
        }
    }
}
