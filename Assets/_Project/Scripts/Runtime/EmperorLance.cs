using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's electro lance (owner): the spike on his nose crackles while a wide column below it is marked,
    /// then a huge electric beam fires down it. While it fires he follows the ship slowly (or, enraged, sweeps across
    /// the screen). The beam destroys everything in its way: his own ships (with <see cref="FriendlyFire"/>) and every
    /// shot, the ship's included.
    /// </summary>
    [RequireComponent(typeof(BossBrain))]
    public class EmperorLance : MonoBehaviour, IEnemyPart, IBossAttack, IMarksDanger
    {
        [SerializeField] EmperorMotionConfig config;
        [Tooltip("The lane under his nose spike, with the beam (child of the boss, pointing down).")]
        [SerializeField] ColumnWarning column;
        [Tooltip("How far the beam reaches down from the spike (world units).")]
        [SerializeField, Min(0)] float reach = 30f;
        [Tooltip("The crackling over his nose while the lance charges and fires.")]
        [SerializeField] GameObject charge;
        [Tooltip("Shots of both sides: the beam wipes them out.")]
        [SerializeField] LayerMask shots;

        // How the bot reads the column: spots this far apart down it.
        const float SpotStep = 0.8f;
        // How far ahead (seconds) the marked width allows for the beam creeping after the ship.
        const float CreepLookAhead = 0.5f;

        readonly List<Collider2D> _found = new();
        BossBrain _brain;
        Transform _target;
        ContactFilter2D _filter;

        public ColumnWarning Column => column;
        /// <summary>Shots the beam has wiped out since he entered play.</summary>
        public int ShotsWiped { get; private set; }

        void Awake()
        {
            _brain = GetComponent<BossBrain>();
            _filter = new ContactFilter2D { useLayerMask = true, layerMask = shots, useTriggers = true };
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            ShotsWiped = 0;
            StopAllCoroutines();
            charge.SetActive(false);
        }

        void OnDisable()
        {
            if (charge != null) charge.SetActive(false);
        }

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Lance;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            _brain.Steered = true;
            charge.SetActive(true);
            column.Show(true);
            _brain.Cue(BossAttackKind.Lance, BossCue.Charge, attack.telegraph);
            for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;
            column.Show(false);

            column.Fire(true);
            _brain.Cue(BossAttackKind.Lance, BossCue.Fire);
            bool sweep = !Mathf.Approximately(attack.sweepTo, 0f);
            float side = transform.position.x > 0f ? -1f : 1f;
            for (float t = 0f; t < attack.duration; t += Time.deltaTime)
            {
                Vector3 p = transform.position;
                float goal = sweep ? side * config.maxX : TargetX(p.x);
                p.x = Mathf.MoveTowards(p.x, goal, (sweep ? config.sweepSpeed : config.trackSpeed) * Time.deltaTime);
                transform.position = p;
                Wipe();
                yield return null;
            }
            column.Fire(false);
            _brain.Cue(BossAttackKind.Lance, BossCue.End);
            charge.SetActive(false);

            Vector3 rest = _brain.RestPosition;
            while (transform.position != rest)
            {
                transform.position = Vector3.MoveTowards(transform.position, rest, config.returnSpeed * Time.deltaTime);
                yield return null;
            }
            _brain.Steered = false;
        }

        float TargetX(float x) =>
            _target != null && _target.gameObject.activeSelf ? Mathf.Clamp(_target.position.x, -config.maxX, config.maxX) : x;

        /// <summary>Every shot inside the beam is gone.</summary>
        void Wipe()
        {
            Vector2 from = column.transform.position, along = column.Direction;
            float angle = Vector2.SignedAngle(Vector2.down, along);
            Physics2D.OverlapBox(from + along * (reach / 2f), new Vector2(column.HalfWidth * 2f, reach), angle, _filter, _found);
            foreach (Collider2D c in _found)
            {
                if (!c.TryGetComponent(out Bullet shot) || !shot.gameObject.activeSelf) continue;
                shot.Despawn();
                ShotsWiped++;
            }
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (!column.Active && !column.Firing) return;
            Vector2 from = column.transform.position, along = column.Direction;
            // While it fires it creeps after the ship: marked as wide as it can creep in the next moment.
            float width = column.HalfWidth + (column.Firing ? config.trackSpeed * CreepLookAhead : 0f);
            for (float d = 0f; d < reach; d += SpotStep)
                into.Add(new DangerSpot { Position = from + along * d, Radius = width, Area = true });
        }
    }
}
