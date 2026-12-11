using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's pendulum lance: he tilts on his tail while a thin bolt from his nose is marked, then swings from
    /// side to side like a pendulum, the short bolt sweeping a band below him. Get under it, low on the screen. He
    /// starts on the side away from the ship, so the first swing comes through it.
    /// </summary>
    [RequireComponent(typeof(BossBrain))]
    public class EmperorPendulum : MonoBehaviour, IEnemyPart, IBossAttack, IMarksDanger
    {
        [SerializeField] EmperorMotionConfig config;
        [Tooltip("The thin bolt from his nose (child of the boss, pointing down).")]
        [SerializeField] ColumnWarning bolt;
        [SerializeField, Min(0)] float reach = 30f;
        [Tooltip("The point he swings about: his tail, from his middle (world units).")]
        [SerializeField] Vector2 pivot;

        // How the bot reads the arc: rays this many degrees apart, spots this far apart along each.
        const float ArcStep = 4f, ArcSpotStep = 0.8f;

        BossBrain _brain;
        Transform _target;
        Vector3 _hang;
        float _angle, _swing;

        /// <summary>How far he leans now, degrees (positive: nose to the right).</summary>
        public float Angle => _angle;
        public bool Swinging { get; private set; }

        void Awake() => _brain = GetComponent<BossBrain>();

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            StopAllCoroutines();
            _angle = 0f;
            Swinging = false;
            transform.rotation = Quaternion.identity;
        }

        void OnDisable()
        {
            _angle = 0f;
            Swinging = false;
            transform.rotation = Quaternion.identity;
        }

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Pendulum;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            _brain.Steered = true;
            _hang = transform.position;
            _swing = Mathf.Abs(attack.angle);
            Swinging = true;
            float shipSide = _target != null && _target.position.x > _hang.x ? 1f : -1f;
            float start = -shipSide * attack.angle;

            bolt.Show(true);
            _brain.Cue(BossAttackKind.Pendulum, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime)
            {
                Pose(Mathf.Lerp(0f, start, Mathf.SmoothStep(0f, 1f, t / attack.telegraph)));
                yield return null;
            }
            Pose(start);
            bolt.Show(false);

            bolt.Fire(true);
            _brain.Cue(BossAttackKind.Pendulum, BossCue.Fire);
            float from = start;
            for (int swing = 0; swing < attack.volleys; swing++)
            {
                for (float t = 0f; t < attack.duration; t += Time.deltaTime)
                {
                    Pose(Mathf.Lerp(from, -from, Mathf.SmoothStep(0f, 1f, t / attack.duration)));
                    yield return null;
                }
                from = -from;
                Pose(from);
            }
            bolt.Fire(false);
            _brain.Cue(BossAttackKind.Pendulum, BossCue.End);

            while (!Mathf.Approximately(_angle, 0f))
            {
                Pose(Mathf.MoveTowards(_angle, 0f, config.uprightSpeed * Time.deltaTime));
                yield return null;
            }
            Swinging = false;
            Vector3 rest = _brain.RestPosition;
            while (transform.position != rest)
            {
                transform.position = Vector3.MoveTowards(transform.position, rest, config.returnSpeed * Time.deltaTime);
                yield return null;
            }
            _brain.Steered = false;
        }

        /// <summary>Leans <paramref name="degrees"/> about his tail.</summary>
        void Pose(float degrees)
        {
            _angle = degrees;
            Quaternion turn = Quaternion.Euler(0f, 0f, degrees);
            Vector3 about = _hang + (Vector3)pivot;
            transform.SetPositionAndRotation(about + turn * (_hang - about), turn);
        }

        /// <summary>
        /// The whole arc the bolt will sweep, from the moment it is marked: it swings too fast to dodge where it is now.
        /// </summary>
        public void AddDanger(List<DangerSpot> into)
        {
            if (!Swinging || (!bolt.Active && !bolt.Firing)) return;
            // He turns about this point, so the bolt's end stays this far from it.
            Vector2 about = _hang + (Vector3)pivot;
            float start = Vector2.Distance(about, bolt.transform.position);
            float spread = Mathf.Sin(ArcStep * Mathf.Deg2Rad / 2f);
            for (float a = -_swing; a <= _swing + 0.01f; a += ArcStep)
            {
                Vector2 down = Quaternion.Euler(0f, 0f, a) * Vector2.down;
                for (float d = 0f; d < reach; d += ArcSpotStep)
                {
                    // Wide enough to close the gaps between the rays, which open further out.
                    float r = bolt.HalfWidth + (start + d) * spread + ArcSpotStep / 2f;
                    into.Add(new DangerSpot { Position = about + down * (start + d), Radius = r, Area = true });
                }
            }
        }
    }
}
