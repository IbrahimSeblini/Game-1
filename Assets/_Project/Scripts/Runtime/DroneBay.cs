using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Hive's drones: two to four (more with power) circle the ship, dart at nearby enemies, strike and come
    /// back. The gun's damage and fire-rate upgrades apply; while the gun is jammed they only circle.
    /// </summary>
    public class DroneBay : MonoBehaviour
    {
        [SerializeField] DroneBayConfig config;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] PowerLevel power;
        [SerializeField] EnemySpawner spawner;
        [Tooltip("The drones, as many as the most there can be (not children of the ship: they fly on their own).")]
        [SerializeField] Transform[] drones;

        readonly HashSet<Enemy> _taken = new();
        Enemy[] _targets;
        float[] _rest;
        float _angle;

        public DroneBayConfig Config => config;
        /// <summary>Drones added to the fewest and the most (Bigger hive upgrade).</summary>
        public int ExtraDrones { get; set; }
        /// <summary>Multiplies their damage (Stingers upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>Multiplies how fast they fly, and shortens their rest (Quick wings upgrade).</summary>
        public float SpeedScale { get; set; } = 1f;
        /// <summary>Drones flying now.</summary>
        public int Count => Mathf.Clamp(config.minDrones + ExtraDrones + (power.Current - 1) / config.powerPerDrone,
            config.minDrones + ExtraDrones, Mathf.Min(config.maxDrones + ExtraDrones, drones.Length));
        /// <summary>Strikes landed (tests and effects).</summary>
        public int Strikes { get; private set; }

        void Awake()
        {
            _targets = new Enemy[drones.Length];
            _rest = new float[drones.Length];
        }

        void OnEnable()
        {
            for (int i = 0; i < drones.Length; i++) drones[i].position = Home(i, drones.Length);
        }

        void OnDisable()
        {
            foreach (Transform drone in drones)
                if (drone != null) drone.gameObject.SetActive(false);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            int count = Count;
            bool armed = weapon.isActiveAndEnabled && !weapon.Jammed;
            _angle += config.orbitSpeed * dt;
            _taken.Clear();
            for (int i = 0; i < count; i++)
                if (Alive(_targets[i])) _taken.Add(_targets[i]);

            for (int i = 0; i < drones.Length; i++)
            {
                Transform drone = drones[i];
                bool flying = i < count;
                if (drone.gameObject.activeSelf != flying)
                {
                    drone.gameObject.SetActive(flying);
                    drone.position = Home(i, count);
                }
                if (!flying) continue;
                drone.Rotate(0f, 0f, config.spin * dt);
                _rest[i] -= dt;
                if (!Alive(_targets[i])) _targets[i] = null;
                if (!armed) _targets[i] = null;
                else if (_targets[i] == null && _rest[i] <= 0f)
                {
                    _targets[i] = EnemyPicks.NearestFree(spawner.Alive, transform.position, config.attackRange, _taken);
                    if (_targets[i] != null) _taken.Add(_targets[i]);
                }

                Vector3 goal = _targets[i] != null ? _targets[i].transform.position : Home(i, count);
                drone.position = Vector3.MoveTowards(drone.position, goal, config.flySpeed * SpeedScale * dt);
                if (_targets[i] == null || (drone.position - goal).sqrMagnitude > config.strikeDistance * config.strikeDistance)
                    continue;
                _targets[i].TakeDamage(config.damage * weapon.DamageScale * DamageScale, goal);
                Strikes++;
                _targets[i] = null;
                _rest[i] = config.rest / Mathf.Max(0.1f, weapon.FireRateScale * SpeedScale);
            }
        }

        Vector3 Home(int index, int count)
        {
            float a = (_angle + index * 360f / Mathf.Max(1, count)) * Mathf.Deg2Rad;
            return transform.position + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * config.orbitRadius;
        }

        static bool Alive(Enemy enemy) => enemy != null && enemy.gameObject.activeInHierarchy && !enemy.Defeated;
    }
}
