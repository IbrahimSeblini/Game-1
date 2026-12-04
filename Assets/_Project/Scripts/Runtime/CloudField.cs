using UnityEngine;

namespace Game
{
    /// <summary>Drifting scenery pieces (nebulae, asteroids, clouds), recycled from the bottom of the screen back to the top.</summary>
    public class CloudField : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] DisplayConfig display;
        [SerializeField] Material material;
        [SerializeField] Vector2 shadowOffset = new(1.2f, -1.8f);
        [SerializeField] Color shadowColor = new(0.02f, 0.04f, 0.12f, 0.3f);

        struct Cloud
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public SpriteRenderer Shadow;
            public int Layer;
            public float Spin;
            public float Angle;
            // Unsnapped position; the drawn one is rounded to whole art pixels.
            public Vector2 Position;
        }

        // Scenery has its own random numbers so it never changes the game's random stream.
        readonly System.Random _random = new();
        LevelDefinition.CloudLayer[] _layers;
        Cloud[] _clouds;
        float[] _alpha;
        float _top, _halfWidth;

        void Start()
        {
            _layers = director.Level.clouds;
            _alpha = new float[_layers.Length];
            _top = display.WorldHeight / 2f + 3f;
            _halfWidth = display.WorldWidth / 2f;

            int total = 0;
            foreach (LevelDefinition.CloudLayer layer in _layers) total += layer.count;
            _clouds = new Cloud[total];
            int n = 0;
            for (int l = 0; l < _layers.Length; l++)
                for (int i = 0; i < _layers[l].count; i++, n++)
                {
                    var t = new GameObject("Cloud").transform;
                    t.SetParent(transform, false);
                    var cloud = new Cloud { Transform = t, Layer = l, Renderer = MakeRenderer(t, _layers[l].sortingOrder) };
                    if (_layers[l].shadow)
                    {
                        var s = new GameObject("Shadow").transform;
                        s.SetParent(t, false);
                        s.localPosition = shadowOffset;
                        cloud.Shadow = MakeRenderer(s, _layers[l].sortingOrder - 1);
                    }
                    // Spread over the whole screen at the start.
                    Place(ref cloud, Mathf.Lerp(-_top, _top, (i + Value()) / _layers[l].count));
                    _clouds[n] = cloud;
                }
        }

        float Value() => (float)_random.NextDouble();
        float Range(float min, float max) => Mathf.Lerp(min, max, Value());

        SpriteRenderer MakeRenderer(Transform t, int order)
        {
            var r = t.gameObject.AddComponent<SpriteRenderer>();
            r.sharedMaterial = material;
            r.sortingOrder = order;
            return r;
        }

        void Place(ref Cloud cloud, float y)
        {
            LevelDefinition.CloudLayer layer = _layers[cloud.Layer];
            cloud.Renderer.sprite = layer.sprites[_random.Next(layer.sprites.Length)];
            cloud.Renderer.flipX = Value() < 0.5f;
            float scale = Range(layer.scaleRange.x, layer.scaleRange.y);
            cloud.Transform.localScale = new Vector3(scale, scale, 1f);
            cloud.Position = new Vector2(Range(-_halfWidth, _halfWidth), y);
            cloud.Spin = Range(-layer.spin, layer.spin);
            cloud.Angle = Range(0f, 360f);
            if (cloud.Shadow != null)
            {
                cloud.Shadow.sprite = cloud.Renderer.sprite;
                cloud.Shadow.flipX = cloud.Renderer.flipX;
            }
        }

        void Update()
        {
            float time = director.Elapsed;
            for (int l = 0; l < _layers.Length; l++)
                _alpha[l] = LevelDefinition.Visibility(time, _layers[l].visibleFrom, _layers[l].visibleUntil,
                    _layers[l].fadeTime);

            float snap = 1f / display.pixelsPerUnit;
            for (int i = 0; i < _clouds.Length; i++)
            {
                ref Cloud cloud = ref _clouds[i];
                LevelDefinition.CloudLayer layer = _layers[cloud.Layer];
                cloud.Position.y -= layer.speed * Time.deltaTime;
                if (cloud.Position.y < -_top)
                {
                    // Only come back while the layer is still visible, so clouds thin out naturally.
                    Place(ref cloud, _top);
                    cloud.Renderer.enabled = _alpha[cloud.Layer] > 0f;
                }
                cloud.Transform.localPosition = new Vector3(Mathf.Round(cloud.Position.x / snap) * snap,
                    Mathf.Round(cloud.Position.y / snap) * snap, 0f);
                if (cloud.Spin != 0f)
                {
                    cloud.Angle += cloud.Spin * Time.deltaTime;
                    cloud.Transform.localRotation = Quaternion.Euler(0f, 0f, cloud.Angle);
                }

                float a = layer.alpha * _alpha[cloud.Layer];
                cloud.Renderer.color = new Color(layer.tint.r, layer.tint.g, layer.tint.b, a);
                if (cloud.Shadow != null) cloud.Shadow.color = new Color(shadowColor.r, shadowColor.g, shadowColor.b,
                    shadowColor.a * _alpha[cloud.Layer]);
            }
        }
    }
}
