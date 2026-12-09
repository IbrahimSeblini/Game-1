using UnityEngine;

namespace Game
{
    /// <summary>Scrolls the level's background layers and fades them in and out with level time.</summary>
    public class ScrollingBackdrop : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] DisplayConfig display;
        [SerializeField] Material material;
        [SerializeField] Camera view;

        struct Live
        {
            public Transform Root;
            public SpriteRenderer[] Renderers;
            public float Height;
            public float Alpha;
        }

        LevelDefinition.Layer[] _layers;
        Live[] _live;

        void Start()
        {
            _layers = director.Level.layers;
            _live = new Live[_layers.Length];
            for (int i = 0; i < _layers.Length; i++)
            {
                LevelDefinition.Layer layer = _layers[i];
                var root = new GameObject("Layer" + i).transform;
                root.SetParent(transform, false);
                root.localScale = Vector3.one * layer.scale;
                float height = layer.sprite.bounds.size.y * layer.scale;

                // A repeating layer needs enough copies to cover the screen while one wraps around.
                int copies = layer.repeat ? Mathf.CeilToInt(display.WorldHeight / height) + 1 : 1;
                var renderers = new SpriteRenderer[copies];
                for (int c = 0; c < copies; c++)
                {
                    var r = new GameObject("Copy" + c).AddComponent<SpriteRenderer>();
                    r.transform.SetParent(root, false);
                    r.transform.localPosition = new Vector3(0f, layer.sprite.bounds.size.y * c, 0f);
                    r.sprite = layer.sprite;
                    r.sharedMaterial = material;
                    r.sortingOrder = layer.sortingOrder;
                    renderers[c] = r;
                }
                _live[i] = new Live { Root = root, Renderers = renderers, Height = height, Alpha = -1f };
            }
            Update();
        }

        void Update()
        {
            float time = director.Elapsed;
            LevelDefinition level = director.Level;
            view.backgroundColor = level.sky.Evaluate(level.Duration > 0f ? Mathf.Clamp01(time / level.Duration) : 0f);

            float snap = 1f / display.pixelsPerUnit;
            for (int i = 0; i < _layers.Length; i++)
            {
                LevelDefinition.Layer layer = _layers[i];
                ref Live live = ref _live[i];
                float alpha = LevelDefinition.Visibility(time, layer.visibleFrom, layer.visibleUntil, layer.fadeTime);
                SetAlpha(ref live, layer.tint, alpha);
                if (alpha <= 0f) continue;

                float travelled = layer.speed * time;
                float y = layer.repeat ? RepeatY(travelled, live.Height, display.WorldHeight) : layer.start.y - travelled;
                // Whole art pixels only, so the picture does not shimmer while scrolling.
                y = Mathf.Round(y / (snap * layer.scale)) * snap * layer.scale;
                live.Root.localPosition = new Vector3(layer.start.x, y, 0f);
            }
        }

        /// <summary>
        /// Centre height of a repeating layer's first copy after it has scrolled <paramref name="travelled"/> units; the
        /// next copies sit one <paramref name="height"/> above each other.
        /// </summary>
        public static float RepeatY(float travelled, float height, float worldHeight) =>
            -worldHeight / 2f - Mathf.Repeat(travelled, height) + height / 2f;

        static void SetAlpha(ref Live live, Color tint, float alpha)
        {
            if (Mathf.Approximately(alpha, live.Alpha)) return;
            live.Alpha = alpha;
            bool show = alpha > 0f;
            Color c = tint;
            c.a *= alpha;
            foreach (SpriteRenderer r in live.Renderers)
            {
                r.enabled = show;
                r.color = c;
            }
        }
    }
}
