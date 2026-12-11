using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A player-side explosion (gunship shells, bombers): hurts every enemy within a radius once, a boss of many
    /// colliders included, and shows a pooled blast.
    /// </summary>
    public class AreaBlast : MonoBehaviour
    {
        [SerializeField] Pools pools;
        [SerializeField] SpriteAnimation explosion;
        [SerializeField] LayerMask enemies;
        [SerializeField] int prewarm = 6;

        readonly List<Collider2D> _found = new();
        readonly HashSet<Enemy> _struck = new();

        void Start() => pools.For(explosion).Prewarm(prewarm);

        /// <summary>Hurts the enemies within <paramref name="radius"/> of <paramref name="at"/>; returns how many.</summary>
        public int Blast(Vector3 at, float radius, float damage, float effectScale)
        {
            var filter = new ContactFilter2D { useLayerMask = true, useTriggers = true, layerMask = enemies };
            Physics2D.OverlapCircle(at, radius, filter, _found);
            _struck.Clear();
            foreach (Collider2D c in _found)
            {
                Enemy enemy = c.GetComponentInParent<Enemy>();
                if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.Defeated || !_struck.Add(enemy)) continue;
                enemy.TakeDamage(damage, enemy.transform.position);
            }
            Pool<SpriteAnimation> pool = pools.For(explosion);
            SpriteAnimation effect = pool.Get(at);
            effect.transform.localScale = Vector3.one * effectScale;
            effect.Play(pool.ReleaseAction);
            return _struck.Count;
        }
    }
}
