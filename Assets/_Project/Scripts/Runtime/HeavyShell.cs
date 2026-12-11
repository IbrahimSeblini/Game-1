using System;
using UnityEngine;

namespace Game
{
    /// <summary>A gunship's shell: flies straight, and bursts on the first enemy it touches, hurting those around.</summary>
    public class HeavyShell : MonoBehaviour
    {
        [Tooltip("How close an enemy must come to set it off.")]
        [SerializeField] float hitRadius = 0.35f;
        [Tooltip("Gone once this far from the middle of the screen (half sizes).")]
        [SerializeField] Vector2 bounds = new(9f, 15f);
        [SerializeField] LayerMask enemies;

        readonly System.Collections.Generic.List<Collider2D> _found = new();
        Vector2 _velocity;
        float _damage, _blastDamage, _blastRadius, _effectScale;
        AreaBlast _blast;
        Action<HeavyShell> _release;

        public void Launch(Vector2 velocity, float damage, float blastDamage, float blastRadius, float effectScale,
            AreaBlast blast, Action<HeavyShell> release)
        {
            _velocity = velocity;
            _damage = damage;
            _blastDamage = blastDamage;
            _blastRadius = blastRadius;
            _effectScale = effectScale;
            _blast = blast;
            _release = release;
        }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            transform.position += (Vector3)(_velocity * Time.deltaTime);
            Vector3 p = transform.position;
            if (Mathf.Abs(p.x) > bounds.x || Mathf.Abs(p.y) > bounds.y)
            {
                _release?.Invoke(this);
                return;
            }
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true, layerMask = enemies };
            Physics2D.OverlapCircle(p, hitRadius, filter, _found);
            foreach (Collider2D c in _found)
            {
                Enemy enemy = c.GetComponentInParent<Enemy>();
                if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.Defeated) continue;
                enemy.TakeDamage(_damage, p);
                _blast.Blast(p, _blastRadius, _blastDamage, _effectScale);
                _release?.Invoke(this);
                return;
            }
        }
    }
}
