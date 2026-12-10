using UnityEngine;

namespace Game
{
    /// <summary>
    /// Star layers streaming down the screen (the ship flies up through them), nearer layers faster. At warp speed
    /// streaks of light show over them.
    /// </summary>
    public class StarStream : MonoBehaviour
    {
        [Tooltip("Each layer holds two screen-high copies of its picture, one above the other.")]
        [SerializeField] Transform[] layers;
        [Tooltip("How fast each layer moves, times Speed.")]
        [SerializeField] float[] depth;
        [Tooltip("Height of one copy (world units).")]
        [SerializeField] float height = 26.67f;
        [Tooltip("The light streaks: a layer like the others, shown more the closer Speed comes to warpSpeed. Optional.")]
        [SerializeField] Transform streakLayer;
        [SerializeField] SpriteRenderer[] streakCopies;
        [SerializeField] float streakDepth = 1.6f;
        [SerializeField] float warpSpeed = 70f;

        /// <summary>World units a second for a layer of depth 1.</summary>
        public float Speed { get; set; }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < layers.Length; i++) Scroll(layers[i], depth[i], dt);
            if (streakLayer == null) return;
            Scroll(streakLayer, streakDepth, dt);
            float warp = Mathf.Clamp01((Speed - warpSpeed * 0.25f) / (warpSpeed * 0.75f));
            foreach (SpriteRenderer copy in streakCopies)
            {
                Color c = copy.color;
                c.a = warp;
                copy.color = c;
            }
        }

        void Scroll(Transform layer, float layerDepth, float dt)
        {
            Vector3 p = layer.localPosition;
            p.y -= Speed * layerDepth * dt;
            if (p.y <= -height) p.y += height * Mathf.Floor(-p.y / height);
            layer.localPosition = p;
        }
    }
}
