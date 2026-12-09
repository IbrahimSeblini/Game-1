using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Bellower: while it holds still it swells, then roars. A ring of sound spreads from where it roared, and when
    /// it passes over the ship it shoves the ship away, into whatever is behind it. It does no harm by itself.
    /// </summary>
    public class RoarPush : MonoBehaviour, IEnemyPart
    {
        [SerializeField] RoarConfig config;
        [SerializeField] Transform body;
        [SerializeField] GameObject warning;
        [Tooltip("The ring's picture; it stays where the roar began while it spreads.")]
        [SerializeField] Transform ring;
        [SerializeField] SpriteRenderer ringPicture;

        IHoldsStill _hold;
        Transform _target;
        PlayerMovement _ship;
        float _fireRate = 1f, _timer, _radius = -1f, _push;
        Vector2 _centre, _pushDirection;
        Vector3 _size;
        bool _shipHit;
        Color _ringColor;

        public RoarConfig Config => config;
        public bool WindingUp => warning.activeSelf;
        /// <summary>The ring is spreading.</summary>
        public bool Roaring => _radius >= 0f;

        public event Action Roared;

        void Awake()
        {
            _hold = GetComponent<IHoldsStill>();
            _size = body.localScale;
            _ringColor = ringPicture.color;
        }

        public void Arm(in EnemyContext context)
        {
            _target = context.Target;
            _ship = _target != null ? _target.GetComponent<PlayerMovement>() : null;
            _fireRate = Mathf.Max(0.1f, context.Difficulty.fireRate);
            _timer = config.firstDelay + config.windUp;
            _radius = -1f;
            _push = 0f;
            ring.gameObject.SetActive(false);
            Rest();
        }

        void OnDisable()
        {
            // The ring is parked in the world while it spreads: bring it home with the Bellower.
            if (ring != null) ring.gameObject.SetActive(false);
        }

        void Update()
        {
            Spread();
            Shove();
            if (!_hold.IsHolding || _target == null || !_target.gameObject.activeSelf)
            {
                Rest();
                _timer = Mathf.Max(_timer, config.windUp);
                return;
            }
            _timer -= Time.deltaTime;
            bool winding = _timer <= config.windUp;
            warning.SetActive(winding && _timer > 0f);
            body.localScale = winding
                ? _size * (1f + config.swell * (1f - Mathf.Clamp01(_timer / config.windUp)))
                : _size;
            if (_timer > 0f) return;
            Roar();
            _timer = config.pause / _fireRate + config.windUp;
        }

        void Rest()
        {
            warning.SetActive(false);
            body.localScale = _size;
        }

        void Roar()
        {
            Rest();
            _centre = transform.position;
            _radius = 0f;
            _shipHit = false;
            ring.gameObject.SetActive(true);
            Roared?.Invoke();
        }

        void Spread()
        {
            if (_radius < 0f) return;
            _radius += config.ringSpeed * Time.deltaTime;
            if (_radius >= config.maxRadius)
            {
                _radius = -1f;
                ring.gameObject.SetActive(false);
                return;
            }
            // In world space: the ring stays where the roar began even if the Bellower moves.
            ring.position = _centre;
            float across = Mathf.Max(0.01f, ringPicture.sprite.bounds.size.x * transform.lossyScale.x);
            ring.localScale = Vector3.one * (_radius * 2f / across);
            Color c = _ringColor;
            c.a *= 1f - _radius / config.maxRadius;
            ringPicture.color = c;

            if (_shipHit || _ship == null || !_ship.gameObject.activeSelf) return;
            Vector2 from = _centre, to = (Vector2)_ship.transform.position - from;
            if (to.magnitude > _radius) return;
            _shipHit = true;
            _pushDirection = to.sqrMagnitude > 0.0001f ? to.normalized : Vector2.down;
            _push = config.pushTime;
        }

        void Shove()
        {
            if (_push <= 0f || _ship == null || !_ship.gameObject.activeSelf) return;
            float step = Mathf.Min(Time.deltaTime, _push);
            _push -= step;
            _ship.Drag(_pushDirection * (config.pushDistance * step / config.pushTime));
        }
    }
}
