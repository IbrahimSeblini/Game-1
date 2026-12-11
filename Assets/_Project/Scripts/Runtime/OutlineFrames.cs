using UnityEngine;

namespace Game
{
    /// <summary>
    /// Keeps an animated ship's red edge on its current frame: shows the outline drawn for whichever frame the body
    /// shows.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class OutlineFrames : MonoBehaviour
    {
        [SerializeField] SpriteRenderer source;
        [Tooltip("The body's frames, in order.")]
        [SerializeField] Sprite[] frames;
        [Tooltip("The outline of each of those frames.")]
        [SerializeField] Sprite[] outlines;

        SpriteRenderer _renderer;
        Sprite _shown;

        void Awake() => _renderer = GetComponent<SpriteRenderer>();

        /// <summary>Another plane's frames and their outlines (PlaneLoadout).</summary>
        public void Use(Sprite[] frames, Sprite[] outlines)
        {
            this.frames = frames;
            this.outlines = outlines;
            _shown = null;
        }

        void LateUpdate()
        {
            Sprite now = source.sprite;
            if (now == _shown) return;
            _shown = now;
            int i = System.Array.IndexOf(frames, now);
            if (i >= 0 && i < outlines.Length) _renderer.sprite = outlines[i];
        }
    }
}
