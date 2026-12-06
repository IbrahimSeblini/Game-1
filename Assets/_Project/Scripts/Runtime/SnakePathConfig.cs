using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The winding path a whole snake follows: a smooth curve through the points, for one coming in on the left
    /// (mirrored for one coming in on the right).
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Snake Path")]
    public class SnakePathConfig : ScriptableObject
    {
        const int StepsPerSpan = 24;

        [Tooltip("World points the path passes through, in order. The first and last should be off screen.")]
        public Vector2[] points = Array.Empty<Vector2>();
        [Min(0.1f)] public float speed = 5f;

        [NonSerialized] Vector2[] _samples;
        [NonSerialized] float[] _distances;

        public float Length
        {
            get
            {
                Bake();
                return _distances[^1];
            }
        }

        /// <summary>The point this far along the path (clamped to its ends).</summary>
        public Vector2 At(float distance)
        {
            Bake();
            if (distance <= 0f) return _samples[0];
            if (distance >= _distances[^1]) return _samples[^1];
            int next = Array.BinarySearch(_distances, distance);
            if (next < 0) next = ~next;
            next = Mathf.Max(1, next);
            float t = Mathf.InverseLerp(_distances[next - 1], _distances[next], distance);
            return Vector2.Lerp(_samples[next - 1], _samples[next], t);
        }

        void OnEnable() => _samples = null;
        void OnValidate() => _samples = null;

        // Measured once, so that every wagon moves at the same even speed without work each frame.
        void Bake()
        {
            if (_samples != null) return;
            int spans = Mathf.Max(1, points.Length - 1);
            _samples = new Vector2[spans * StepsPerSpan + 1];
            _distances = new float[_samples.Length];
            for (int i = 0; i < _samples.Length; i++)
            {
                int span = Mathf.Min(i / StepsPerSpan, spans - 1);
                float t = (i - span * StepsPerSpan) / (float)StepsPerSpan;
                _samples[i] = CatmullRom(Point(span - 1), Point(span), Point(span + 1), Point(span + 2), t);
                if (i > 0) _distances[i] = _distances[i - 1] + Vector2.Distance(_samples[i - 1], _samples[i]);
            }
        }

        Vector2 Point(int i) => points.Length == 0 ? Vector2.zero : points[Mathf.Clamp(i, 0, points.Length - 1)];

        static Vector2 CatmullRom(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t) =>
            0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) +
                    (3f * b - a - 3f * c + d) * (t * t * t));
    }
}
