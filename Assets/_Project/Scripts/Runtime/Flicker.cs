using UnityEngine;

namespace Game
{
    /// <summary>Engine flames and glows: random size and brightness flicker.</summary>
    public class Flicker : MonoBehaviour
    {
        [SerializeField] SpriteRenderer[] targets;
        [SerializeField] float amount = 0.25f;
        [SerializeField] float speed = 18f;

        Vector3[] _baseScales;
        float _seed;

        void Awake()
        {
            _baseScales = new Vector3[targets.Length];
            for (int i = 0; i < targets.Length; i++) _baseScales[i] = targets[i].transform.localScale;
            _seed = Random.value * 100f;
        }

        void Update()
        {
            float t = Time.time * speed;
            for (int i = 0; i < targets.Length; i++)
            {
                float n = Mathf.PerlinNoise(t, _seed + i * 7.3f);
                float k = 1f + (n - 0.5f) * 2f * amount;
                targets[i].transform.localScale = new Vector3(_baseScales[i].x * (0.85f + 0.15f * k), _baseScales[i].y * k, 1f);
                Color c = targets[i].color;
                c.a = Mathf.Clamp01(0.65f + 0.35f * n);
                targets[i].color = c;
            }
        }
    }
}
