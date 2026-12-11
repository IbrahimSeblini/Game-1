using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The Thunder Hog's special: a shock ring around the ship. It hits every enemy within reach at once and wipes
    /// out enemy shots as it spreads.
    /// </summary>
    public class ThunderSlam : PlaneSpecial
    {
        [SerializeField] SlamConfig config;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] CameraShake shake;
        [Tooltip("The ring picture, drawn at the full radius; grown from small while it spreads.")]
        [SerializeField] SpriteRenderer ring;
        [SerializeField] LayerMask enemies;
        [SerializeField] LayerMask enemyShots;

        readonly List<Collider2D> _found = new();

        public SlamConfig Config => config;

        /// <summary>World units added to the ring (Wide slam upgrade).</summary>
        public float ExtraRadius { get; set; }
        /// <summary>Multiplies its damage (Heavy slam upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>Seconds off the cooldown (Quick slam upgrade).</summary>
        public float CooldownCut { get; set; }
        /// <summary>Seconds nothing can hit the ship after a slam (Iron hide upgrade).</summary>
        public float GuardTime { get; set; }
        public float Radius => config.radius + ExtraRadius;

        float _guardLeft;

        protected override float Duration => config.ringTime;
        protected override float CooldownTime => Mathf.Max(1f, config.cooldown - CooldownCut);

        protected override void Awake()
        {
            base.Awake();
            ring.gameObject.SetActive(false);
        }

        protected override void Begin()
        {
            float damage = config.damage * weapon.DamageScale * DamageScale;
            foreach (Collider2D found in Overlap(Radius, enemies))
                if (found.TryGetComponent(out Enemy enemy) && enemy.gameObject.activeSelf)
                    enemy.TakeDamage(damage, enemy.transform.position);
            ClearShots(Radius * 0.25f);
            if (GuardTime > 0f)
            {
                _guardLeft = config.ringTime + GuardTime;
                health.Phased = true;
            }
            if (shake != null) shake.Shake(config.shake);
            ring.gameObject.SetActive(true);
            Show(0f);
        }

        protected override void Act(float deltaTime)
        {
            float spread = 1f - (1f - Progress) * (1f - Progress); // fast, then slowing
            Show(spread);
            ClearShots(Radius * Mathf.Max(0.25f, spread));
        }

        protected override void End() => ring.gameObject.SetActive(false);

        protected override void Update()
        {
            base.Update();
            if (_guardLeft <= 0f) return;
            _guardLeft -= Time.deltaTime;
            if (_guardLeft <= 0f) health.Phased = false;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (_guardLeft > 0f) health.Phased = false;
            _guardLeft = 0f;
        }

        void Show(float spread)
        {
            // The picture is drawn at the standard radius.
            ring.transform.localScale = Vector3.one * (Mathf.Lerp(0.15f, 1f, spread) * Radius / config.radius);
            Color c = ring.color;
            c.a = 1f - spread * spread;
            ring.color = c;
        }

        void ClearShots(float radius)
        {
            foreach (Collider2D found in Overlap(radius, enemyShots))
                if (found.TryGetComponent(out Bullet bullet)) bullet.Despawn();
        }

        List<Collider2D> Overlap(float radius, LayerMask layers)
        {
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true, layerMask = layers };
            Physics2D.OverlapCircle(transform.position, radius, filter, _found);
            return _found;
        }
    }
}
