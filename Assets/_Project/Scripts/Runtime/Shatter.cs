using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Breaks pictures into pieces (see <see cref="SpriteCuts"/>) and flies them: they hold together while cracks glow
    /// between them, then burst outwards from a centre, spinning, burning darker and fading, some blowing up again.
    /// </summary>
    public class Shatter : MonoBehaviour
    {
        [SerializeField] ShatterConfig config;
        [SerializeField] ShatterPiece piecePrefab;
        [Tooltip("For the small blasts of pieces blowing up in flight. Optional.")]
        [SerializeField] Pools pools;
        [SerializeField] SpriteAnimation pop;

        struct Fragment
        {
            public ShatterPiece Piece;
            public ShatterConfig Config;
            public Vector3 Home;
            public Vector2 Out;
            public Vector2 Velocity;
            public float Spin;
            public float Hold;
            public float Age;
            public float PopAt;
            public float Size;
            public Color Body;
            public Color Outline;
        }

        readonly List<Fragment> _flying = new();
        readonly List<SpriteRenderer> _renderers = new();
        readonly List<FrameLoop> _loops = new();
        Pool<ShatterPiece> _pool;
        float _heatSpriteSize = 1f;

        public ShatterConfig Config => config;
        /// <summary>Pieces still on screen.</summary>
        public int InFlight => _flying.Count;

        void Awake()
        {
            _pool = new Pool<ShatterPiece>(piecePrefab, transform, config.prewarm);
            Sprite heat = piecePrefab.Heat.sprite;
            if (heat != null) _heatSpriteSize = Mathf.Max(0.01f, heat.bounds.size.x);
        }

        /// <summary>Cuts every picture under <paramref name="root"/> ahead of time (a prefab), animation frames too.</summary>
        public void Prepare(GameObject root, ShatterConfig settings = null)
        {
            settings ??= config;
            root.GetComponentsInChildren(true, _renderers);
            foreach (SpriteRenderer renderer in _renderers)
            {
                if (!Breaks(renderer, settings)) continue;
                SpriteRenderer outline = OutlineOf(renderer);
                SpriteCuts.Cut(renderer.sprite, outline != null ? outline.sprite : null, Count(renderer, settings));
            }
            root.GetComponentsInChildren(true, _loops);
            foreach (FrameLoop loop in _loops)
            {
                if (!loop.TryGetComponent(out SpriteRenderer renderer)) continue;
                foreach (Sprite frame in loop.Frames)
                    if (frame != null && Breaks(frame, settings)) SpriteCuts.Cut(frame, null, Count(renderer, settings, frame));
            }
        }

        /// <summary>Breaks every picture showing under <paramref name="root"/>; the pieces fly out from <paramref name="centre"/>.</summary>
        /// <param name="hold">Seconds they hold together first; below 0: the config's.</param>
        public void Break(GameObject root, Vector3 centre, float hold = -1f, ShatterConfig settings = null)
        {
            root.GetComponentsInChildren(false, _renderers);
            // A copy of the list: Break(renderer) uses it again.
            SpriteRenderer[] renderers = _renderers.ToArray();
            foreach (SpriteRenderer renderer in renderers) Break(renderer, centre, hold, settings);
        }

        /// <summary>Breaks one picture (and its outline).</summary>
        public void Break(SpriteRenderer renderer, Vector3 centre, float hold = -1f, ShatterConfig settings = null)
        {
            settings ??= config;
            if (!renderer.enabled || renderer.color.a < 0.2f || !Breaks(renderer, settings)) return;
            SpriteRenderer outline = OutlineOf(renderer);
            bool withOutline = outline != null && outline.enabled && outline.gameObject.activeInHierarchy;
            SpriteCuts.Piece[] pieces = SpriteCuts.Cut(renderer.sprite, withOutline ? outline.sprite : null,
                Count(renderer, settings));

            Transform from = renderer.transform;
            Vector3 scale = from.lossyScale;
            foreach (SpriteCuts.Piece cut in pieces)
            {
                Vector2 anchor = cut.Anchor;
                if (renderer.flipX) anchor.x = -anchor.x;
                if (renderer.flipY) anchor.y = -anchor.y;
                Vector3 home = from.TransformPoint(anchor);

                ShatterPiece piece = _pool.Get(home);
                piece.transform.rotation = from.rotation;
                piece.transform.localScale = scale;
                Copy(renderer, piece.Body, cut.Body);
                piece.Outline.enabled = withOutline && cut.Outline != null;
                if (piece.Outline.enabled) Copy(outline, piece.Outline, cut.Outline);

                SpriteRenderer heat = piece.Heat;
                heat.sortingLayerID = renderer.sortingLayerID;
                heat.sortingOrder = (withOutline ? Mathf.Min(outline.sortingOrder, renderer.sortingOrder) : renderer.sortingOrder) - 1;
                heat.transform.localScale = Vector3.one * (cut.Size * settings.heatSize / _heatSpriteSize);
                heat.color = Color.clear;

                Vector2 away = (Vector2)(home - centre);
                Vector2 outwards = away.sqrMagnitude > 1e-4f ? away.normalized : Random.insideUnitCircle.normalized;
                float size = cut.Size * Mathf.Abs(scale.x);
                // Small pieces fly faster than big ones.
                float speed = Random.Range(settings.minSpeed, settings.maxSpeed) / Mathf.Clamp(Mathf.Sqrt(size), 0.6f, 2f);
                _flying.Add(new Fragment
                {
                    Piece = piece,
                    Config = settings,
                    Home = home,
                    Out = outwards,
                    Velocity = (outwards + Random.insideUnitCircle * 0.35f) * speed,
                    Spin = Random.Range(-settings.maxSpin, settings.maxSpin),
                    Hold = hold >= 0f ? hold : settings.holdTime,
                    PopAt = Random.value < settings.popShare ? Random.Range(0.1f, settings.flyTime * settings.fadeFrom) : -1f,
                    Size = size,
                    Body = piece.Body.color,
                    Outline = piece.Outline.color
                });
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                Fragment f = _flying[i];
                f.Age += dt;
                ShatterConfig c = f.Config;
                Transform t = f.Piece.transform;
                if (f.Age < f.Hold)
                {
                    // Holding together: the cracks open and glow, the whole thing shakes harder and harder.
                    float k = f.Age / f.Hold;
                    t.position = f.Home + (Vector3)(f.Out * (c.crackOpen * k * k) + Random.insideUnitCircle * (c.shake * k));
                    f.Piece.Heat.color = Faded(c.heatColor, k * (0.7f + 0.3f * Mathf.Sin(f.Age * 40f)));
                }
                else
                {
                    float flown = f.Age - f.Hold;
                    if (flown >= c.flyTime)
                    {
                        _pool.Release(f.Piece);
                        _flying[i] = _flying[^1];
                        _flying.RemoveAt(_flying.Count - 1);
                        continue;
                    }
                    f.Velocity *= Mathf.Max(0f, 1f - c.drag * dt);
                    t.position += (Vector3)(f.Velocity * dt);
                    t.Rotate(0f, 0f, f.Spin * dt);

                    float burnt = flown / c.flyTime;
                    float alpha = 1f - Mathf.InverseLerp(c.fadeFrom * c.flyTime, c.flyTime, flown);
                    f.Piece.Body.color = Faded(f.Body * Color.Lerp(Color.white, c.burntColor, burnt), alpha);
                    if (f.Piece.Outline.enabled) f.Piece.Outline.color = Faded(f.Outline, alpha * (1f - burnt));
                    float flicker = 0.75f + 0.25f * Mathf.Sin(f.Age * 31f + i);
                    float burning = c.heatTime > 0f ? 1f - Mathf.Clamp01(flown / c.heatTime) : 1f - burnt;
                    f.Piece.Heat.color = Faded(c.heatColor, burning * burning * flicker * alpha);

                    if (f.PopAt >= 0f && flown >= f.PopAt)
                    {
                        f.PopAt = -1f;
                        Pop(t.position, f.Size * c.popScale);
                    }
                }
                _flying[i] = f;
            }
        }

        void Pop(Vector3 at, float scale)
        {
            if (pools == null || pop == null) return;
            Pool<SpriteAnimation> pool = pools.For(pop);
            SpriteAnimation blast = pool.Get(at);
            blast.transform.localScale = Vector3.one * Mathf.Clamp(scale, 0.4f, 2.5f);
            blast.Play(pool.ReleaseAction);
        }

        static void Copy(SpriteRenderer from, SpriteRenderer to, Sprite sprite)
        {
            to.sprite = sprite;
            to.flipX = from.flipX;
            to.flipY = from.flipY;
            to.sharedMaterial = from.sharedMaterial;
            to.sortingLayerID = from.sortingLayerID;
            to.sortingOrder = from.sortingOrder;
            to.color = from.color;
        }

        static Color Faded(Color color, float alpha) => new(color.r, color.g, color.b, color.a * Mathf.Clamp01(alpha));

        static SpriteRenderer OutlineOf(SpriteRenderer renderer)
        {
            Transform child = renderer.transform.Find("Outline");
            return child != null && child.TryGetComponent(out SpriteRenderer outline) ? outline : null;
        }

        /// <summary>Outlines and shadows go with their picture; effects (glows, warnings) and small bits do not break.</summary>
        static bool Breaks(SpriteRenderer renderer, ShatterConfig settings)
        {
            string name = renderer.gameObject.name;
            if (name == "Outline" || name == "Shadow") return false;
            return renderer.sprite != null && Breaks(renderer.sprite, settings);
        }

        static bool Breaks(Sprite sprite, ShatterConfig settings)
        {
            Rect rect = sprite.rect;
            if (rect.width < settings.minPixels || rect.height < settings.minPixels) return false;
            foreach (string prefix in settings.skipPrefixes)
                if (sprite.name.StartsWith(prefix, System.StringComparison.Ordinal)) return false;
            return true;
        }

        static int Count(SpriteRenderer renderer, ShatterConfig settings, Sprite sprite = null)
        {
            sprite ??= renderer.sprite;
            Vector3 scale = renderer.transform.lossyScale;
            Vector2 size = sprite.rect.size / sprite.pixelsPerUnit;
            float area = Mathf.Abs(size.x * scale.x * size.y * scale.y);
            return Mathf.Clamp(Mathf.RoundToInt(area * settings.piecesPerArea), settings.minPieces, settings.maxPieces);
        }
    }
}
