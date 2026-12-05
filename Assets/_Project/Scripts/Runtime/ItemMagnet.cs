using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Item magnet upgrade: items that come within reach glide to the ship.</summary>
    public class ItemMagnet : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;
        [SerializeField] LayerMask items;

        readonly List<Collider2D> _found = new();

        /// <summary>Reach in world units; 0 = no magnet.</summary>
        public float Radius { get; set; }

        void Update()
        {
            if (Radius <= 0f || health.IsDead) return;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = items, useTriggers = true };
            Physics2D.OverlapCircle(transform.position, Radius, filter, _found);
            foreach (Collider2D found in _found)
                if (found.TryGetComponent(out Pickup pickup) && pickup.gameObject.activeSelf) pickup.Attract(transform);
        }
    }
}
