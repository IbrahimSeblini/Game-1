using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's fin glaives: both blade fins glow, break off his sides and fly out at the ship as huge
    /// boomerangs, one looping wide to each side, then come back to their places on his hull.
    /// </summary>
    public class EmperorFins : MonoBehaviour, IEnemyPart, IBossAttack, IMarksDanger
    {
        [SerializeField] BladeConfig config;
        [Tooltip("The two fins, left then right: each with a hurting body that is on only while it flies.")]
        [SerializeField] Transform[] fins;
        [SerializeField] GameObject[] glows;

        Transform _target;
        Vector3[] _restPosition;
        Quaternion[] _restRotation;
        Collider2D[] _bodies;
        readonly Vector2[] _velocity = new Vector2[2];
        // Each fin's own aim, from its place on the hull to where the ship was: both loops pass through the ship.
        readonly Vector2[] _aim = new Vector2[2];

        public bool Flying { get; private set; }
        public Transform[] Fins => fins;

        void Awake()
        {
            _restPosition = new Vector3[fins.Length];
            _restRotation = new Quaternion[fins.Length];
            _bodies = new Collider2D[fins.Length];
            for (int i = 0; i < fins.Length; i++)
            {
                _restPosition[i] = fins[i].localPosition;
                _restRotation[i] = fins[i].localRotation;
                _bodies[i] = fins[i].GetComponent<Collider2D>();
            }
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            StopAllCoroutines();
            Rest();
        }

        void OnDisable()
        {
            if (_restPosition != null) Rest();
        }

        void Rest()
        {
            Flying = false;
            for (int i = 0; i < fins.Length; i++)
            {
                fins[i].localPosition = _restPosition[i];
                fins[i].localRotation = _restRotation[i];
                _bodies[i].enabled = false;
                _velocity[i] = Vector2.zero;
            }
            foreach (GameObject glow in glows) glow.SetActive(false);
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.FinGlaives;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            foreach (GameObject glow in glows) glow.SetActive(true);
            Brain.Cue(BossAttackKind.FinGlaives, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
            foreach (GameObject glow in glows) glow.SetActive(false);
            if (_target == null || !_target.gameObject.activeSelf) yield break;

            for (int i = 0; i < fins.Length; i++)
                _aim[i] = Vector2.ClampMagnitude((Vector2)_target.position - (Vector2)fins[i].position, config.maxReach);
            Flying = true;
            Brain.Cue(BossAttackKind.FinGlaives, BossCue.Fire);
            foreach (Collider2D body in _bodies) body.enabled = true;
            for (float t = 0f; t < config.flightTime; t += Time.deltaTime)
            {
                float progress = t / config.flightTime;
                for (int i = 0; i < fins.Length; i++)
                {
                    Vector2 before = fins[i].position;
                    fins[i].position = Loop(i, progress, i == 0 ? -1f : 1f);
                    fins[i].Rotate(0f, 0f, config.spin * Time.deltaTime);
                    _velocity[i] = ((Vector2)fins[i].position - before) / Mathf.Max(Time.deltaTime, 0.0001f);
                }
                yield return null;
            }
            Rest();
        }

        /// <summary>
        /// Where a fin is at <paramref name="t"/> (0 to 1) of its flight: an oval from its place on the hull (as the
        /// hull is now) to the aimed point and back, swinging out to <paramref name="side"/>.
        /// </summary>
        Vector2 Loop(int fin, float t, float side)
        {
            Vector2 start = transform.TransformPoint(_restPosition[fin]);
            Vector2 aim = _aim[fin];
            float half = aim.magnitude / 2f;
            if (half < 0.01f) return start;
            Vector2 along = aim / (half * 2f), across = new Vector2(-along.y, along.x);
            float angle = t * 2f * Mathf.PI;
            // Aimed down, 'across' points right: the left fin (side -1) swings out to the left.
            return start + along * (half - half * Mathf.Cos(angle)) + across * (side * config.swing * Mathf.Sin(angle));
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (!Flying) return;
            for (int i = 0; i < fins.Length; i++)
                into.Add(new DangerSpot { Position = fins[i].position, Velocity = _velocity[i], Radius = config.radius });
        }
    }
}
