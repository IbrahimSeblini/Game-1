using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Admiral Minos's eight tentacles. At rest they sway on his shell. To lash, a tentacle blinks red while a faint line
    /// shows the path it will take; then it shoots out long, level with his side, sweeps down and in under his body,
    /// and pulls back. Count: tentacles per side, lowest first; volleys 2: both sides at once.
    /// </summary>
    public class MinosTentacles : MonoBehaviour, IEnemyPart, IBossAttack, IMarksDanger
    {
        [SerializeField] MinosTentacleConfig config;
        [Tooltip("Each tentacle's root on his shell (it turns about it); the picture sits under it.")]
        [SerializeField] Transform[] roots;
        [SerializeField] SpriteRenderer[] pictures;
        [Tooltip("Each tentacle's lash: a root at the same place on his body, turned to point where it lashes.")]
        [SerializeField] Transform[] lashes;
        [Tooltip("The long tentacle under each lash root (tiled along its length), with its hitbox.")]
        [SerializeField] SpriteRenderer[] bodies;
        [SerializeField] Transform[] tips;
        [Tooltip("The faint line showing where each lash will go.")]
        [SerializeField] GameObject[] warnings;

        // How the bot reads a lash: spots this far apart along it, and over the path it will sweep.
        const float SpotStep = 0.8f, PathStep = 1.2f, PathAngleStep = 15f, SoftRadius = 0.8f;
        // Share of the warning the line takes to travel the path; in the rest it comes back to the start.
        const float PathShown = 0.6f;

        enum Phase { Rest, Warn, Out }

        Transform _target;
        Phase[] _phase;
        float[] _angle, _length, _turnSpeed;
        int _running;
        float _sway;

        public MinosTentacleConfig Config => config;
        public int Count => roots.Length;
        /// <summary>A tentacle is lashing (out of its socket, long).</summary>
        public bool IsOut(int i) => _phase != null && _phase[i] == Phase.Out;
        public bool IsWarning(int i) => _phase != null && _phase[i] == Phase.Warn;
        /// <summary>-1 on his left, 1 on his right.</summary>
        public float Side(int i) => roots[i].localPosition.x < 0f ? -1f : 1f;
        public float Length(int i) => _length?[i] ?? 0f;
        public float Angle(int i) => _angle?[i] ?? 0f;
        public Transform Lash(int i) => lashes[i];

        void Awake()
        {
            _phase = new Phase[roots.Length];
            _angle = new float[roots.Length];
            _length = new float[roots.Length];
            _turnSpeed = new float[roots.Length];
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            StopAllCoroutines();
            ResetAll();
        }

        void OnDisable() => ResetAll();

        void ResetAll()
        {
            _running = 0;
            for (int i = 0; i < roots.Length; i++)
            {
                _phase[i] = Phase.Rest;
                _length[i] = 0f;
                _turnSpeed[i] = 0f;
                pictures[i].enabled = true;
                pictures[i].color = Color.white;
                warnings[i].SetActive(false);
                SetLength(i, 0f);
            }
        }

        void Update()
        {
            _sway += Time.deltaTime * config.swaySpeed;
            for (int i = 0; i < roots.Length; i++)
            {
                if (_phase[i] == Phase.Out) continue;
                float wave = Mathf.Sin(_sway + i * 1.3f) * config.swayAngle * Side(i);
                roots[i].localRotation = Quaternion.Euler(0f, 0f, wave);
            }
        }

        public bool Performs(BossAttackKind kind) => kind == BossAttackKind.Lash;

        public IEnumerator Perform(BossConfig.Attack attack)
        {
            if (_target == null) yield break;
            float shipSide = _target.position.x < transform.position.x ? -1f : 1f;
            var chosen = new List<int>();
            foreach (float side in attack.volleys >= 2 ? new[] { shipSide, -shipSide } : new[] { shipSide })
                chosen.AddRange(Lowest(side, attack.count));
            // One side's tentacles follow each other; both sides start together.
            var onSide = new Dictionary<float, int>();
            foreach (int i in chosen)
            {
                onSide.TryGetValue(Side(i), out int before);
                onSide[Side(i)] = before + 1;
                StartCoroutine(LashOne(i, before * attack.volleyGap, attack.telegraph, attack.duration));
            }
            while (_running > 0) yield return null;
        }

        /// <summary>The tentacles on a side, lowest first (they sweep lowest), that are not lashing already.</summary>
        IEnumerable<int> Lowest(float side, int count)
        {
            var list = new List<int>();
            for (int i = 0; i < roots.Length; i++)
                if (Mathf.Approximately(Side(i), side) && _phase[i] == Phase.Rest) list.Add(i);
            list.Sort((a, b) => roots[a].localPosition.y.CompareTo(roots[b].localPosition.y));
            if (list.Count > count) list.RemoveRange(count, list.Count - count);
            return list;
        }

        IEnumerator LashOne(int i, float delay, float warn, float sweep)
        {
            _running++;
            _phase[i] = Phase.Warn;
            for (float t = 0f; t < delay; t += Time.deltaTime) yield return null;

            // Warning: it blinks red and the line travels the path, then comes back to the start.
            warnings[i].SetActive(true);
            for (float t = 0f; t < warn; t += Time.deltaTime)
            {
                float shown = warn > 0f ? t / warn : 1f;
                Point(i, Mathf.Lerp(config.outAngle, config.inAngle,
                    Mathf.SmoothStep(0f, 1f, shown < PathShown ? shown / PathShown : (1f - shown) / (1f - PathShown))));
                bool red = Mathf.Repeat(t, config.flickerPeriod) < config.flickerPeriod * 0.6f;
                pictures[i].color = red ? config.warnTint : Color.white;
                yield return null;
            }
            warnings[i].SetActive(false);
            pictures[i].color = Color.white;

            // Out of its socket, long and level with his side.
            _phase[i] = Phase.Out;
            pictures[i].enabled = false;
            Point(i, config.outAngle);
            for (float t = 0f; t < config.extendTime; t += Time.deltaTime)
            {
                SetLength(i, config.reach * t / config.extendTime);
                yield return null;
            }
            SetLength(i, config.reach);

            // The sweep, down and in under his body.
            float last = config.outAngle;
            for (float t = 0f; t < sweep; t += Time.deltaTime)
            {
                float a = Mathf.Lerp(config.outAngle, config.inAngle, Mathf.SmoothStep(0f, 1f, t / sweep));
                _turnSpeed[i] = Time.deltaTime > 0f ? (a - last) / Time.deltaTime : 0f;
                last = a;
                Point(i, a);
                yield return null;
            }
            _turnSpeed[i] = 0f;
            Point(i, config.inAngle);

            for (float t = 0f; t < config.retractTime; t += Time.deltaTime)
            {
                SetLength(i, config.reach * (1f - t / config.retractTime));
                yield return null;
            }
            SetLength(i, 0f);
            pictures[i].enabled = true;
            _phase[i] = Phase.Rest;
            _running--;
        }

        /// <summary>Where a lash points: <paramref name="degrees"/> from straight down, outwards from his side.</summary>
        Vector2 Direction(int i, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector2(Side(i) * Mathf.Sin(a), -Mathf.Cos(a));
        }

        void Point(int i, float degrees)
        {
            _angle[i] = degrees;
            Vector2 d = Direction(i, degrees);
            lashes[i].rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        void SetLength(int i, float length)
        {
            _length[i] = length;
            bool shown = length > 0.05f;
            bodies[i].gameObject.SetActive(shown);
            tips[i].gameObject.SetActive(shown);
            if (!shown) return;
            // The body is drawn at his scale (its pixels as big as his); its size and hitbox are in its own units.
            float own = length / bodies[i].transform.localScale.x;
            bodies[i].size = new Vector2(own, bodies[i].size.y);
            bodies[i].transform.localPosition = new Vector3(length / 2f, 0f, 0f);
            var box = bodies[i].GetComponent<BoxCollider2D>();
            box.size = new Vector2(own, box.size.y);
            tips[i].localPosition = new Vector3(length, 0f, 0f);
        }

        public void AddDanger(List<DangerSpot> into)
        {
            for (int i = 0; i < roots.Length; i++)
            {
                if (_phase[i] == Phase.Rest) continue;
                Vector2 from = lashes[i].position;
                if (_phase[i] == Phase.Warn)
                {
                    // What a player sees coming: the start of the path is about to be hit, the rest soon.
                    AddLine(into, i, from, config.outAngle, config.reach, 0f);
                    AddPath(into, i, from, config.outAngle);
                    continue;
                }
                AddLine(into, i, from, _angle[i], _length[i], _turnSpeed[i]);
                AddPath(into, i, from, _angle[i]);
            }
        }

        void AddLine(List<DangerSpot> into, int i, Vector2 from, float degrees, float length, float turnSpeed)
        {
            Vector2 d = Direction(i, degrees);
            // The way the line moves as it turns: across it, faster further out.
            Vector2 across = new Vector2(Side(i) * Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad)) *
                             (turnSpeed * Mathf.Deg2Rad);
            for (float r = SpotStep * 0.5f; r <= length; r += SpotStep)
                into.Add(new DangerSpot { Position = from + d * r, Velocity = across * r, Radius = config.width * 0.6f });
        }

        /// <summary>The ground still to be swept, from just past the lash to where it stops, marked evenly all over.</summary>
        void AddPath(List<DangerSpot> into, int i, Vector2 from, float fromDegrees)
        {
            for (float r = PathStep; r <= config.reach; r += PathStep)
            {
                // Spots as far apart along each arc as between arcs, so far out is marked as closely as near him.
                float step = Mathf.Min(PathAngleStep, PathStep / r * Mathf.Rad2Deg);
                for (float a = fromDegrees - step; a >= config.inAngle; a -= step)
                    into.Add(new DangerSpot { Position = from + Direction(i, a) * r, Radius = SoftRadius, Soft = true });
                into.Add(new DangerSpot { Position = from + Direction(i, config.inAngle) * r, Radius = SoftRadius, Soft = true });
            }
        }
    }
}
