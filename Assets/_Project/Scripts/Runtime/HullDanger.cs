using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// A long hull that hurts to touch (the Emperor's): marks the whole capsule on its root as danger, so that what reads
    /// danger sees more than the round weak point. Follows the hull as it moves and leans.
    /// </summary>
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class HullDanger : MonoBehaviour, IMarksDanger
    {
        CapsuleCollider2D _hull;
        Vector3 _last;
        Vector2 _velocity;

        void Awake() => _hull = GetComponent<CapsuleCollider2D>();

        void OnEnable() => _last = transform.position;

        void LateUpdate()
        {
            _velocity = (transform.position - _last) / Mathf.Max(Time.deltaTime, 0.0001f);
            _last = transform.position;
        }

        public void AddDanger(List<DangerSpot> into)
        {
            if (!_hull.enabled) return;
            bool upright = _hull.direction == CapsuleDirection2D.Vertical;
            float radius = (upright ? _hull.size.x : _hull.size.y) / 2f;
            float half = Mathf.Max(0f, (upright ? _hull.size.y : _hull.size.x) / 2f - radius);
            Vector2 along = upright ? Vector2.up : Vector2.right;
            // Circles of the capsule's width, a radius apart, from end to end.
            for (float d = -half; d <= half + 0.001f; d += Mathf.Max(0.2f, radius))
                into.Add(new DangerSpot
                {
                    Position = transform.TransformPoint(_hull.offset + along * d), Velocity = _velocity, Radius = radius
                });
        }
    }
}
