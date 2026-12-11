using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Red Comet's special: a burst of speed the way the ship is moving (up when it is still). Nothing can hit
    /// it meanwhile, it strikes every enemy it passes through, and it leaves fading copies of itself behind.
    /// </summary>
    public class AfterburnerDash : PlaneSpecial
    {
        [SerializeField] AfterburnerConfig config;
        [SerializeField] PlayerMovement movement;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] ShipVelocity motion;
        [Tooltip("The ship's picture, copied into the afterimages.")]
        [SerializeField] SpriteRenderer body;
        [Tooltip("Copies left along the dash (not children of the ship, so they stay where they were left).")]
        [SerializeField] SpriteRenderer[] afterimages;
        [SerializeField] LayerMask enemies;

        readonly HashSet<Enemy> _struck = new();
        readonly List<Collider2D> _found = new();
        float[] _imageAge;
        float _imageTimer;
        int _nextImage;

        public AfterburnerConfig Config => config;
        /// <summary>Which way the last dash went.</summary>
        public Vector2 Direction { get; private set; } = Vector2.up;

        /// <summary>Seconds off the cooldown (Quick burner upgrade).</summary>
        public float CooldownCut { get; set; }
        /// <summary>Multiplies the burn's damage (Hot trail upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>World units added to the dash (Long dash upgrade).</summary>
        public float ExtraDistance { get; set; }
        /// <summary>Extra fire rate after a dash, 0.3 = +30% (Slipstream upgrade).</summary>
        public float Slipstream { get; set; }
        public float Distance => config.distance + ExtraDistance;

        protected override float Duration => config.duration;
        protected override float CooldownTime => Mathf.Max(0.5f, config.cooldown - CooldownCut);

        protected override void Awake()
        {
            base.Awake();
            _imageAge = new float[afterimages.Length];
            foreach (SpriteRenderer image in afterimages) image.gameObject.SetActive(false);
        }

        protected override void Begin()
        {
            Vector2 v = motion.Velocity;
            Direction = v.sqrMagnitude > config.minimumSpeed * config.minimumSpeed ? v.normalized : Vector2.up;
            _struck.Clear();
            health.Phased = true;
            _imageTimer = 0f;
            if (Slipstream > 0f) weapon.Boost(1f + Slipstream, config.duration + config.slipstreamTime);
        }

        protected override void Act(float deltaTime)
        {
            movement.Drag(Direction * (Distance / config.duration * deltaTime));
            Strike();
            _imageTimer -= deltaTime;
            if (_imageTimer > 0f || afterimages.Length == 0) return;
            _imageTimer += config.duration / afterimages.Length;
            LeaveImage();
        }

        protected override void End()
        {
            Strike();
            health.Phased = false;
        }

        protected override void Update()
        {
            base.Update();
            for (int i = 0; i < afterimages.Length; i++)
            {
                if (!afterimages[i].gameObject.activeSelf) continue;
                _imageAge[i] += Time.deltaTime;
                float left = 1f - _imageAge[i] / config.afterimageLife;
                if (left <= 0f)
                {
                    afterimages[i].gameObject.SetActive(false);
                    continue;
                }
                Color c = afterimages[i].color;
                c.a = config.afterimageAlpha * left;
                afterimages[i].color = c;
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            foreach (SpriteRenderer image in afterimages)
                if (image != null) image.gameObject.SetActive(false);
        }

        void Strike()
        {
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true, layerMask = enemies };
            Physics2D.OverlapCircle(transform.position, config.hitRadius, filter, _found);
            float damage = config.damage * weapon.DamageScale * DamageScale;
            foreach (Collider2D found in _found)
                if (found.TryGetComponent(out Enemy enemy) && enemy.gameObject.activeSelf && _struck.Add(enemy))
                    enemy.TakeDamage(damage, enemy.transform.position);
        }

        void LeaveImage()
        {
            SpriteRenderer image = afterimages[_nextImage];
            _imageAge[_nextImage] = 0f;
            _nextImage = (_nextImage + 1) % afterimages.Length;
            image.sprite = body.sprite;
            image.transform.SetPositionAndRotation(body.transform.position, body.transform.rotation);
            image.transform.localScale = body.transform.lossyScale;
            image.gameObject.SetActive(true);
        }
    }
}
