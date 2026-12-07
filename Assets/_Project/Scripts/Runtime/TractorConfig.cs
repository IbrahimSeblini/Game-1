using UnityEngine;

namespace Game
{
    /// <summary>The timing and strength of a tractor beam.</summary>
    [CreateAssetMenu(menuName = "Game/Tractor")]
    public class TractorConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 0.6f;
        [Tooltip("The beam shows faintly this long before it pulls.")]
        [Min(0)] public float warnTime = 0.8f;
        [Min(0)] public float pullTime = 2.2f;
        [Min(0)] public float pause = 1.4f;
        [Tooltip("Half the beam's width at its far end; it starts narrow at the emitter.")]
        [Min(0.1f)] public float halfWidth = 2f;
        [Min(1)] public float length = 24f;
        [Tooltip("How fast the ship is dragged. Below the ship's own speed, so it can always fight its way out.")]
        [Min(0)] public float pullSpeed = 4f;
        [Range(0, 1)] public float warnAlpha = 0.35f;
        [Min(0)] public float warnFlicker = 12f;

        /// <summary>Whether a point is inside the cone below an emitter; it widens downwards.</summary>
        public bool Catches(Vector2 from, Vector2 point)
        {
            float below = from.y - point.y;
            if (below <= 0f || below > length) return false;
            return Mathf.Abs(point.x - from.x) <= halfWidth * (below / length * 0.5f + 0.5f);
        }
    }
}
