using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Lightning between a porthole mine and its right-hand neighbour in the line: it flickers faintly while they
    /// settle, then burns. The links make the line a wall; shoot a mine to break its links and open a gap.
    /// </summary>
    [RequireComponent(typeof(MineDrift))]
    public class MineLinks : MonoBehaviour, IEnemyPart, IMarksDanger
    {
        [Tooltip("The link to the right: a lightning picture drawn along +x with a hurting box. Hidden until used.")]
        [SerializeField] Transform link;
        [SerializeField, Range(0f, 1f)] float warnAlpha = 0.3f;

        static readonly List<MineLinks> Live = new();

        MineDrift _drift;
        MineLinks _partner;
        SpriteRenderer _picture;
        Collider2D _body;
        Color _color;
        float _burnAt;

        /// <summary>The mine its link runs to, if any.</summary>
        public MineLinks Partner => _partner;
        public bool Burning => _partner != null && _body.enabled;
        public MineDrift Drift => _drift;

        void Awake()
        {
            _drift = GetComponent<MineDrift>();
            _picture = link.GetComponent<SpriteRenderer>();
            _body = link.GetComponent<Collider2D>();
            _color = _picture.color;
        }

        public void Arm(in EnemyContext context)
        {
            if (!Live.Contains(this)) Live.Add(this);
            _partner = null;
            _burnAt = float.PositiveInfinity;
            link.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            Live.Remove(this);
            _partner = null;
            if (link != null) link.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (_partner == null || !_partner.isActiveAndEnabled || _partner._drift.Line != _drift.Line) _partner = Find();
            if (_partner == null)
            {
                if (link.gameObject.activeSelf) link.gameObject.SetActive(false);
                _burnAt = float.PositiveInfinity;
                return;
            }
            if (!link.gameObject.activeSelf) link.gameObject.SetActive(true);
            bool settled = _drift.Settled && _partner._drift.Settled;
            if (!settled) _burnAt = float.PositiveInfinity;
            else if (float.IsPositiveInfinity(_burnAt)) _burnAt = Time.time + _drift.Config.warnTime;
            bool burning = Time.time >= _burnAt;
            if (_body.enabled != burning) _body.enabled = burning;
            Color c = _color;
            c.a *= burning ? 1f : warnAlpha;
            _picture.color = c;

            Vector2 from = transform.position, d = (Vector2)_partner.transform.position - from;
            link.SetPositionAndRotation(from + d / 2f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            float across = Mathf.Max(0.01f, _picture.sprite.bounds.size.x);
            link.localScale = new Vector3(Mathf.Max(0.05f, d.magnitude) / across, 1f, 1f);
        }

        /// <summary>
        /// The mine in the next place to its right in the same line. Only the next place: once that mine is shot, the
        /// gap stays open instead of the link stretching across it.
        /// </summary>
        MineLinks Find()
        {
            foreach (MineLinks other in Live)
                if (other != this && other._drift.Line == _drift.Line && other._drift.Place == _drift.Place + 1)
                    return other;
            return null;
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (_partner == null || !link.gameObject.activeSelf) return;
            Vector2 from = transform.position, to = _partner.transform.position;
            float length = Vector2.Distance(from, to);
            int steps = Mathf.Max(1, Mathf.CeilToInt(length / 0.5f));
            for (int s = 0; s <= steps; s++)
                into.Add(new DangerSpot
                {
                    Position = Vector2.Lerp(from, to, s / (float)steps), Radius = _drift.Config.linkHalfWidth + 0.1f,
                    Velocity = Vector2.down * _drift.Config.sinkSpeed
                });
        }
    }
}
