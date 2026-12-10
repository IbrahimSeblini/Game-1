using System;
using System.Collections;
using UnityEngine;

namespace Game
{
    /// <summary>Smooth changes over time for the ending film (run as coroutines).</summary>
    public static class Tween
    {
        /// <summary>Calls <paramref name="step"/> every frame with 0 to 1 (eased), ending on 1.</summary>
        public static IEnumerator Run(float duration, Action<float> step, bool ease = true)
        {
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                step(ease ? Smooth(k) : k);
                yield return null;
            }
            step(1f);
        }

        public static float Smooth(float t) => t * t * (3f - 2f * t);

        /// <summary>Starts slow, ends fast (a ship speeding away).</summary>
        public static float In(float t) => t * t * t;

        public static IEnumerator Move(Transform target, Vector3 to, float duration) =>
            MoveFrom(target, target.position, to, duration);

        public static IEnumerator MoveFrom(Transform target, Vector3 from, Vector3 to, float duration) =>
            Run(duration, k => target.position = Vector3.LerpUnclamped(from, to, k));

        public static IEnumerator Fade(SpriteRenderer renderer, float to, float duration)
        {
            Color start = renderer.color;
            return Run(duration, k =>
            {
                Color c = start;
                c.a = Mathf.Lerp(start.a, to, k);
                renderer.color = c;
            });
        }
    }
}
