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

        protected override float Duration => config.ringTime;
        protected override float CooldownTime => config.cooldown;

        protected override void Awake()
        {
            base.Awake();
            ring.gameObject.SetActive(false);
        }

        protected override void Begin()
        {
            float damage = config.damage * weapon.DamageScale;
            foreach (Collider2D found in Overlap(config.radius, enemies))
                if (found.TryGetComponent(out Enemy enemy) && enemy.gameObject.activeSelf)
                    enemy.TakeDamage(damage, enemy.transform.position);
            ClearShots(config.radius * 0.25f);
            if (shake != null) shake.Shake(config.shake);
            ring.gameObject.SetActive(true);
            Show(0f);
        }

        protected override void Act(float deltaTime)
        {
            float spread = 1f - (1f - Progress) * (1f - Progress); // fast, then slowing
            Show(spread);
            ClearShots(config.radius * Mathf.Max(0.25f, spread));
        }

        protected override void End() => ring.gameObject.SetActive(false);

        void Show(float spread)
        {
            ring.transform.localScale = Vector3.one * Mathf.Lerp(0.15f, 1f, spread);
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
