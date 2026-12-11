using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Emperor's electro grid: lightning bars across the whole screen, each with one gap, are marked faintly at the
    /// top, then sweep down the screen one after another. Each gap is well away from the last, so the ship has to
    /// cross to it between bars.
    /// </summary>
    public class EmperorGrid : MonoBehaviour, IEnemyPart, IBossAttack, IMarksDanger
    {
        [SerializeField] EmperorStormConfig config;
        [Tooltip("The bars, each with two halves (children 0 and 1): a lightning picture drawn along +x with a hurting " +
                 "box. Hidden until used.")]
        [SerializeField] Transform[] bars;

        const float SpotStep = 0.6f;

        public EmperorStormConfig Config => config;

        struct Bar
        {
            public bool Used, Moving;
            public float Y, GapX, Speed;
        }

        Bar[] _state;
        SpriteRenderer[,] _pictures;
        Collider2D[,] _bodies;
        Color[] _colors;
        float _lastGap;
        int _running;

        public int BarsMoving
        {
            get
            {
                int n = 0;
                foreach (Bar b in _state) if (b.Moving) n++;
                return n;
            }
        }

        /// <summary>The gap of bar <paramref name="i"/> (world x), and its height.</summary>
        public float GapX(int i) => _state[i].GapX;
        public float BarY(int i) => _state[i].Y;
        public bool Moving(int i) => _state[i].Moving;

        void Awake()
        {
            _state = new Bar[bars.Length];
            _pictures = new SpriteRenderer[bars.Length, 2];
            _bodies = new Collider2D[bars.Length, 2];
            _colors = new Color[bars.Length];
            for (int i = 0; i < bars.Length; i++)
                for (int half = 0; half < 2; half++)
                {
                    Transform t = bars[i].GetChild(half);
                    _pictures[i, half] = t.GetComponent<SpriteRenderer>();
                    _bodies[i, half] = t.GetComponent<Collider2D>();
                    _colors[i] = _pictures[i, half].color;
                }
        }

        public void Arm(in EnemyContext context)
        {
            StopAllCoroutines();
            Clear();
        }

        void OnDisable()
        {
            if (_state != null) Clear();
        }

        void Clear()
        {
            _running = 0;
            _lastGap = 0f;
            for (int i = 0; i < bars.Length; i++)
            {
                _state[i] = default;
                bars[i].gameObject.SetActive(false);
            }
        }

        // Calls out the attack's moments, for its sounds.
        BossBrain _brain;
        BossBrain Brain => _brain ??= GetComponent<BossBrain>();

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Grid;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            float speed = Mathf.Max(0.5f, attack.bulletSpeed);
            Brain.Cue(BossAttackKind.Grid, BossCue.Charge, attack.telegraph);
            for (int v = 0; v < attack.volleys; v++)
            {
                int slot = Free();
                if (slot >= 0) StartCoroutine(Sweep(slot, NextGap(), attack.telegraph, speed));
                if (v + 1 < attack.volleys)
                    for (float t = 0f; t < attack.volleyGap; t += Time.deltaTime) yield return null;
            }
            while (_running > 0) yield return null;
        }

        int Free()
        {
            for (int i = 0; i < bars.Length; i++) if (!_state[i].Used) return i;
            return -1;
        }

        /// <summary>A gap well away from the last one, inside the field.</summary>
        float NextGap()
        {
            float edge = config.fieldHalfWidth - config.gapMargin;
            float gap = Random.Range(-edge, edge);
            for (int tries = 0; tries < 8 && Mathf.Abs(gap - _lastGap) < config.barGapShift; tries++)
                gap = Random.Range(-edge, edge);
            if (Mathf.Abs(gap - _lastGap) < config.barGapShift)
                gap = Mathf.Clamp(_lastGap + (_lastGap > 0f ? -1f : 1f) * config.barGapShift, -edge, edge);
            _lastGap = gap;
            return gap;
        }

        IEnumerator Sweep(int i, float gap, float warn, float speed)
        {
            _running++;
            _state[i] = new Bar { Used = true, Y = config.topY - 1f, GapX = gap, Speed = speed };
            bars[i].gameObject.SetActive(true);
            Show(i, false);
            for (float t = 0f; t < warn; t += Time.deltaTime)
            {
                Place(i);
                yield return null;
            }
            _state[i].Moving = true;
            Brain.Cue(BossAttackKind.Grid, BossCue.Fire);
            Show(i, true);
            while (_state[i].Y > config.bottomY)
            {
                _state[i].Y -= speed * Time.deltaTime;
                Place(i);
                yield return null;
            }
            _state[i] = default;
            bars[i].gameObject.SetActive(false);
            _running--;
        }

        /// <summary>Faint and harmless while marked; full and burning once it sweeps.</summary>
        void Show(int i, bool burning)
        {
            Color c = _colors[i];
            c.a *= burning ? 1f : config.warnAlpha;
            for (int half = 0; half < 2; half++)
            {
                _pictures[i, half].color = c;
                _bodies[i, half].enabled = burning;
            }
        }

        /// <summary>The two halves of bar <paramref name="i"/>: from the field's edges to the edges of its gap.</summary>
        void Place(int i)
        {
            Bar b = _state[i];
            float left = -config.fieldHalfWidth, right = config.fieldHalfWidth;
            float gapLeft = b.GapX - config.gapHalfWidth, gapRight = b.GapX + config.gapHalfWidth;
            PlaceHalf(i, 0, left, gapLeft, b.Y);
            PlaceHalf(i, 1, gapRight, right, b.Y);
        }

        void PlaceHalf(int i, int half, float from, float to, float y)
        {
            Transform t = bars[i].GetChild(half);
            float length = Mathf.Max(0.05f, to - from);
            t.SetPositionAndRotation(new Vector3((from + to) / 2f, y, 0f), Quaternion.identity);
            float across = Mathf.Max(0.01f, _pictures[i, half].sprite.bounds.size.x);
            t.localScale = new Vector3(length / across, 1f, 1f);
        }

        public void AddDanger(List<DangerSpot> into)
        {
            for (int i = 0; i < _state.Length; i++)
            {
                Bar b = _state[i];
                if (!b.Moving) continue;
                for (float x = -config.fieldHalfWidth; x <= config.fieldHalfWidth; x += SpotStep)
                    if (Mathf.Abs(x - b.GapX) >= config.gapHalfWidth)
                        into.Add(new DangerSpot
                        {
                            Position = new Vector2(x, b.Y), Velocity = Vector2.down * b.Speed,
                            Radius = config.barHalfHeight + 0.1f
                        });
            }
        }
    }
}
