using UnityEngine;

namespace Game
{
    /// <summary>Endlessly scrolls the level's backdrop layers downwards.</summary>
    public class ScrollingBackdrop : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] Material material;
        [SerializeField] int sortingOrder = -100;

        Transform[] _layers;
        float[] _heights;
        float[] _offsets;
        LevelDefinition.Backdrop[] _backdrops;

        void Start()
        {
            _backdrops = director.Level.backdrops;
            _layers = new Transform[_backdrops.Length];
            _heights = new float[_backdrops.Length];
            _offsets = new float[_backdrops.Length];

            for (int i = 0; i < _backdrops.Length; i++)
            {
                var layer = new GameObject("Backdrop" + i).transform;
                layer.SetParent(transform, false);
                _layers[i] = layer;
                _heights[i] = _backdrops[i].sprite.bounds.size.y;

                // Two copies stacked vertically cover the screen while one wraps around.
                for (int copy = 0; copy < 2; copy++)
                {
                    var renderer = new GameObject("Copy" + copy).AddComponent<SpriteRenderer>();
                    renderer.transform.SetParent(layer, false);
                    renderer.transform.localPosition = new Vector3(0f, _heights[i] * copy, 0f);
                    renderer.sprite = _backdrops[i].sprite;
                    renderer.color = _backdrops[i].tint;
                    renderer.sharedMaterial = material;
                    renderer.sortingOrder = sortingOrder + i;
                }
            }
        }

        void Update()
        {
            for (int i = 0; i < _layers.Length; i++)
            {
                _offsets[i] = Mathf.Repeat(_offsets[i] + _backdrops[i].speed * Time.deltaTime, _heights[i]);
                _layers[i].localPosition = new Vector3(0f, -_offsets[i], 0f);
            }
        }
    }
}
