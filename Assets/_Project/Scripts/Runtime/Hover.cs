using UnityEngine;

namespace Game
{
    /// <summary>Gentle bob and breathing for enemies, out of step with each other.</summary>
    public class Hover : MonoBehaviour
    {
        [SerializeField] Transform visual;
        [SerializeField] float height = 0.06f;
        [SerializeField] float speed = 2.6f;
        [SerializeField] float breathe = 0.025f;

        float _phase;

        void OnEnable() => _phase = Random.value * 10f;

        void Update()
        {
            _phase += Time.deltaTime * speed;
            float s = Mathf.Sin(_phase);
            visual.localPosition = new Vector3(0f, s * height, 0f);
            float b = 1f + Mathf.Sin(_phase * 0.5f) * breathe;
            visual.localScale = new Vector3(b, b, 1f);
        }
    }
}
