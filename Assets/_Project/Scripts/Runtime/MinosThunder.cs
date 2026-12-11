using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Admiral Minos's thunder: his antennae crackle while lanes round the ship are marked, then pink lightning strikes
    /// down each lane. Lanes are aimed anew each wave, so several waves chase the ship. The lanes stay where they were
    /// marked while he sways.
    /// </summary>
    public class MinosThunder : MonoBehaviour, IEnemyPart, IBossAttack, IMarksDanger
    {
        [SerializeField] MinosThunderConfig config;
        [Tooltip("One per lane: its marked line (child 'Warning') and its bolt (child 'Bolt', which hurts).")]
        [SerializeField] Transform[] lanes;
        [SerializeField] GameObject[] warnings;
        [SerializeField] GameObject[] bolts;
        [Tooltip("Glows on his antennae while the lanes are marked.")]
        [SerializeField] GameObject antennaGlow;

        // How the bot reads a lane: spots this far apart down it.
        const float SpotStep = 0.8f;

        Transform _target;
        float[] _x;
        int _used;
        bool _marked, _striking;

        public MinosThunderConfig Config => config;
        /// <summary>Lanes are marked (not striking yet).</summary>
        public bool Marked => _marked;
        public bool Striking => _striking;
        public int LanesUsed => _used;
        /// <summary>Where lane <paramref name="i"/> is (world x).</summary>
        public float LaneX(int i) => _x[i];

        void Awake() => _x = new float[lanes.Length];

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            StopAllCoroutines();
            Clear();
        }

        void OnDisable() => Clear();

        void Clear()
        {
            _used = 0;
            _marked = _striking = false;
            for (int i = 0; i < lanes.Length; i++)
            {
                warnings[i].SetActive(false);
                bolts[i].SetActive(false);
            }
            antennaGlow.SetActive(false);
        }

        void LateUpdate()
        {
            // The lanes stay put on screen while he sways.
            for (int i = 0; i < _used; i++) lanes[i].position = new Vector3(_x[i], 0f, 0f);
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Thunder;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            int count = Mathf.Clamp(attack.count, 1, lanes.Length);
            for (int wave = 0; wave < attack.volleys && _target != null; wave++)
            {
                Aim(count);
                _marked = true;
                antennaGlow.SetActive(true);
                for (int i = 0; i < _used; i++) warnings[i].SetActive(true);
                LateUpdate();
                Brain.Cue(BossAttackKind.Thunder, BossCue.Charge, attack.telegraph);
                for (float t = 0f; t < attack.telegraph; t += Time.deltaTime) yield return null;

                _marked = false;
                _striking = true;
                Brain.Cue(BossAttackKind.Thunder, BossCue.Fire);
                antennaGlow.SetActive(false);
                for (int i = 0; i < _used; i++)
                {
                    warnings[i].SetActive(false);
                    bolts[i].SetActive(true);
                }
                for (float t = 0f; t < config.strikeTime; t += Time.deltaTime) yield return null;
                for (int i = 0; i < _used; i++) bolts[i].SetActive(false);
                _striking = false;
                _used = 0;
                if (wave + 1 < attack.volleys)
                    for (float t = 0f; t < attack.volleyGap; t += Time.deltaTime) yield return null;
            }
        }

        /// <summary>The middle lane on the ship, the others spread evenly round it, all inside the field.</summary>
        void Aim(int count)
        {
            float edge = config.fieldHalfWidth - config.edgeMargin;
            float span = (count - 1) * config.laneSpacing;
            float centre = Mathf.Clamp(_target.position.x, -edge + span / 2f, edge - span / 2f);
            if (span > 2f * edge) centre = 0f;
            for (int i = 0; i < count; i++) _x[i] = centre - span / 2f + i * config.laneSpacing;
            _used = count;
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (!_marked && !_striking) return;
            for (int i = 0; i < _used; i++)
                for (float y = -config.halfHeight; y <= config.halfHeight; y += SpotStep)
                    into.Add(new DangerSpot { Position = new Vector2(_x[i], y), Radius = config.laneHalfWidth, Area = true });
        }
    }
}
