using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Mender: holds a beam on the most damaged ship near it and repairs it. Shoot the Mender first. It does not
    /// repair bosses or other Menders.
    /// </summary>
    public class RepairBeam : MonoBehaviour, IEnemyPart
    {
        [SerializeField] RepairConfig config;
        [Tooltip("A picture one unit long, stretched from the Mender to the ship it repairs.")]
        [SerializeField] Transform beam;

        EnemySpawner _spawner;
        Enemy _self, _patient;

        public RepairConfig Config => config;
        public Enemy Patient => _patient;

        void Awake() => _self = GetComponent<Enemy>();

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _patient = null;
            beam.gameObject.SetActive(false);
        }

        void Update()
        {
            if (_spawner == null) return;
            if (!NeedsHelp(_patient)) _patient = MostDamaged();
            beam.gameObject.SetActive(_patient != null);
            if (_patient == null) return;
            _patient.Heal(_patient.MaxHitPoints * config.healShare * Time.deltaTime);

            Vector2 to = _patient.transform.position - transform.position;
            beam.rotation = Quaternion.FromToRotation(Vector3.up, to);
            beam.position = transform.position + (Vector3)(to * 0.5f);
            beam.localScale = new Vector3(1f, to.magnitude, 1f);
        }

        bool NeedsHelp(Enemy other) =>
            other != null && other != _self && other.gameObject.activeSelf && other.Health01 < 1f &&
            Vector2.Distance(other.transform.position, transform.position) <= config.range;

        Enemy MostDamaged()
        {
            Enemy found = null;
            foreach (Enemy other in _spawner.Alive)
            {
                if (!NeedsHelp(other) || found != null && other.Health01 >= found.Health01) continue;
                if (other.TryGetComponent(out RepairBeam _) || other.TryGetComponent(out BossBrain _) ||
                    other.TryGetComponent(out BossPart _)) continue;
                found = other;
            }
            return found;
        }
    }
}
