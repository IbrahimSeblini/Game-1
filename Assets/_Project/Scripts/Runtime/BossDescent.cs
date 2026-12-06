using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A boss that comes down on its thread (Queen Mireth): it crosses the top of the screen to get over the ship, marks
    /// the column below it, drops down it, and later climbs back to its place. The brain fires while it hangs low.
    /// </summary>
    [RequireComponent(typeof(BossBrain))]
    public class BossDescent : MonoBehaviour, IEnemyPart
    {
        [SerializeField] DescentConfig config;
        [Tooltip("The column it is about to drop down (the test bot reads it too).")]
        [SerializeField] ColumnWarning lane;

        BossBrain _brain;

        public DescentConfig Config => config;
        /// <summary>It hangs at the bottom of a drop.</summary>
        public bool Low { get; private set; }

        void Awake() => _brain = GetComponent<BossBrain>();

        public void Arm(in EnemyContext context) => Low = false;

        /// <summary>Over the ship, a warning down the column for the attack's telegraph time, then down to its height.</summary>
        public IEnumerator Drop(BossConfig.Attack attack, Transform target)
        {
            _brain.Steered = true;
            Vector3 p = transform.position;
            float x = Mathf.Clamp(target != null ? target.position.x : p.x, -config.maxX, config.maxX);
            for (float t = 0f; t < config.maxCrossTime && !Mathf.Approximately(p.x, x); t += Time.deltaTime)
            {
                p.x = Mathf.MoveTowards(p.x, x, config.crossSpeed * Time.deltaTime);
                transform.position = p;
                yield return null;
            }
            lane.Show(true);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
            while (p.y > attack.height)
            {
                p.y = Mathf.MoveTowards(p.y, attack.height, config.dropSpeed * Time.deltaTime);
                transform.position = p;
                yield return null;
            }
            lane.Show(false);
            Low = true;
        }

        /// <summary>Back up to where it hangs; then the brain moves it again.</summary>
        public IEnumerator Climb()
        {
            Low = false;
            while (true)
            {
                Vector3 rest = _brain.RestPosition;
                transform.position = Vector3.MoveTowards(transform.position, rest, config.climbSpeed * Time.deltaTime);
                if (transform.position == rest) break;
                yield return null;
            }
            _brain.Steered = false;
        }

        void OnDisable()
        {
            Low = false;
            if (lane != null) lane.Show(false);
        }
    }
}
