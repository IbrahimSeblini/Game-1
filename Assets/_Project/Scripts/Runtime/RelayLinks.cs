using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Relay: while it holds still it picks the enemies nearest to it; lightning flickers faintly between it and
    /// each of them, then the links close and burn for a while. The links hurt the ship; shoot the Relay, or one of
    /// the ships it links, to break them.
    /// </summary>
    public class RelayLinks : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        enum Phase { Rest, Warn, On }

        [SerializeField] RelayConfig config;
        [Tooltip("The links: each a lightning picture drawn along +x with a hurting body of its own. Hidden until used.")]
        [SerializeField] Transform[] links;
        [Tooltip("Alpha of a link while it only flickers.")]
        [SerializeField, Range(0f, 1f)] float warnAlpha = 0.35f;

        readonly List<Enemy> _partners = new();
        readonly List<Enemy> _candidates = new();
        SpriteRenderer[] _pictures;
        Collider2D[] _bodies;
        Color[] _colors;
        IHoldsStill _hold;
        EnemySpawner _spawner;
        Phase _phase;
        float _timer, _fireRate = 1f;

        public RelayConfig Config => config;
        public bool Warning => _phase == Phase.Warn;
        public bool Burning => _phase == Phase.On;
        /// <summary>The enemies linked now (warning or burning).</summary>
        public IReadOnlyList<Enemy> Partners => _partners;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _pictures = new SpriteRenderer[links.Length];
            _bodies = new Collider2D[links.Length];
            _colors = new Color[links.Length];
            for (int i = 0; i < links.Length; i++)
            {
                _pictures[i] = links[i].GetComponent<SpriteRenderer>();
                _bodies[i] = links[i].GetComponent<Collider2D>();
                _colors[i] = _pictures[i].color;
            }
        }

        public void Arm(in EnemyContext context)
        {
            _spawner = context.Spawner;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            Begin(Phase.Rest, config.firstDelay);
        }

        void OnDisable()
        {
            _partners.Clear();
            for (int i = 0; i < links.Length; i++) links[i].gameObject.SetActive(false);
        }

        void Update()
        {
            if (_phase != Phase.Rest)
            {
                DropLost();
                if (_partners.Count == 0 || (_phase == Phase.Warn && !_hold.IsHolding))
                {
                    Begin(Phase.Rest, config.pause / _fireRate);
                    return;
                }
                Place();
            }
            else if (!_hold.IsHolding) return;

            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            switch (_phase)
            {
                case Phase.Rest:
                    Choose();
                    // Nothing near to link: try again soon.
                    if (_partners.Count == 0) _timer = 0.5f;
                    else Begin(Phase.Warn, config.warnTime);
                    break;
                case Phase.Warn:
                    Begin(Phase.On, config.onTime);
                    break;
                default:
                    Begin(Phase.Rest, config.pause / _fireRate);
                    break;
            }
        }

        void Begin(Phase phase, float time)
        {
            _phase = phase;
            _timer = time;
            if (phase == Phase.Rest) _partners.Clear();
            for (int i = 0; i < links.Length; i++)
            {
                bool used = phase != Phase.Rest && i < _partners.Count;
                links[i].gameObject.SetActive(used);
                _bodies[i].enabled = phase == Phase.On;
                Color c = _colors[i];
                c.a *= phase == Phase.On ? 1f : warnAlpha;
                _pictures[i].color = c;
            }
            if (phase != Phase.Rest) Place();
        }

        /// <summary>The nearest enemies in reach, nearest first, up to the number of links.</summary>
        void Choose()
        {
            _partners.Clear();
            if (_spawner == null) return;
            _candidates.Clear();
            Vector2 at = transform.position;
            float reach = config.range * config.range;
            foreach (Enemy enemy in _spawner.Alive)
            {
                if (enemy.gameObject == gameObject || enemy.Defeated || !enemy.gameObject.activeSelf) continue;
                if (((Vector2)enemy.transform.position - at).sqrMagnitude <= reach) _candidates.Add(enemy);
            }
            _candidates.Sort((a, b) => ((Vector2)a.transform.position - at).sqrMagnitude
                .CompareTo(((Vector2)b.transform.position - at).sqrMagnitude));
            for (int i = 0; i < _candidates.Count && i < links.Length && i < config.maxLinks; i++)
                _partners.Add(_candidates[i]);
        }

        /// <summary>A linked enemy destroyed, gone, or drifted out of reach breaks its link.</summary>
        void DropLost()
        {
            Vector2 at = transform.position;
            float reach = config.range * config.range * 1.44f;
            for (int i = _partners.Count - 1; i >= 0; i--)
            {
                Enemy e = _partners[i];
                if (e == null || !e.gameObject.activeSelf || e.Defeated ||
                    ((Vector2)e.transform.position - at).sqrMagnitude > reach)
                    _partners.RemoveAt(i);
            }
        }

        void Place()
        {
            Vector2 from = transform.position;
            for (int i = 0; i < links.Length; i++)
            {
                if (i >= _partners.Count)
                {
                    links[i].gameObject.SetActive(false);
                    continue;
                }
                Vector2 to = _partners[i].transform.position, d = to - from;
                float length = Mathf.Max(0.05f, d.magnitude);
                links[i].SetPositionAndRotation(from + d / 2f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
                float across = Mathf.Max(0.01f, _pictures[i].sprite.bounds.size.x);
                links[i].localScale = new Vector3(length / across, 1f, 1f);
            }
        }

        /// <summary>Burning links (and those about to burn) along their length.</summary>
        public void AddDanger(List<DangerSpot> into)
        {
            if (_phase == Phase.Rest) return;
            Vector2 from = transform.position;
            for (int i = 0; i < _partners.Count; i++)
            {
                Vector2 to = _partners[i].transform.position;
                float length = Vector2.Distance(from, to);
                int steps = Mathf.Max(1, Mathf.CeilToInt(length / 0.5f));
                for (int s = 0; s <= steps; s++)
                    into.Add(new DangerSpot
                    {
                        Position = Vector2.Lerp(from, to, s / (float)steps), Radius = config.halfWidth + 0.1f
                    });
            }
        }
    }
}
