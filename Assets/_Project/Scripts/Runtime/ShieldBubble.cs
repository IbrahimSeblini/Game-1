using UnityEngine;

namespace Game
{
    /// <summary>
    /// Shows the Energy shield around the ship: one slowly turning ring per shield left, and a burst when the shield
    /// takes a hit.
    /// </summary>
    public class ShieldBubble : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;
        [Tooltip("Innermost first; ring n shows while more than n shields are left.")]
        [SerializeField] SpriteRenderer[] layers;
        [SerializeField] SpriteRenderer burst;
        [Tooltip("Degrees per second; each ring turns the opposite way to the one inside it.")]
        [SerializeField] float spin = 25f;
        [SerializeField] float pulseSpeed = 2.4f;
        [Range(0f, 1f)] [SerializeField] float pulseDepth = 0.25f;
        [SerializeField] float burstTime = 0.35f;
        [SerializeField] float burstScale = 1.7f;

        float _burstAge = float.MaxValue;
        Color[] _colours;

        void Awake()
        {
            _colours = new Color[layers.Length];
            for (int i = 0; i < layers.Length; i++) _colours[i] = layers[i].color;
            burst.enabled = false;
        }

        void OnEnable() => health.Blocked += OnBlocked;

        void OnDisable() => health.Blocked -= OnBlocked;

        void OnBlocked()
        {
            _burstAge = 0f;
            burst.enabled = true;
        }

        void Update()
        {
            int shields = health.IsDead ? 0 : health.Shields;
            float pulse = 1f - pulseDepth * (0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed));
            for (int i = 0; i < layers.Length; i++)
            {
                bool shown = i < shields;
                if (layers[i].enabled != shown) layers[i].enabled = shown;
                if (!shown) continue;
                layers[i].transform.localRotation = Quaternion.Euler(0f, 0f, Time.time * spin * (i % 2 == 0 ? 1f : -1f));
                Color c = _colours[i];
                c.a *= pulse;
                layers[i].color = c;
            }

            if (!burst.enabled) return;
            _burstAge += Time.deltaTime;
            float t = _burstAge / burstTime;
            if (t >= 1f)
            {
                burst.enabled = false;
                return;
            }
            float scale = Mathf.Lerp(1f, burstScale, t);
            burst.transform.localScale = new Vector3(scale, scale, 1f);
            Color b = burst.color;
            b.a = 1f - t;
            burst.color = b;
        }
    }
}
