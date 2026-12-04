using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>One pip per point of health.</summary>
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;
        [SerializeField] Image pipTemplate;
        [SerializeField] Color full = new(0.82f, 0.16f, 0.16f);
        [SerializeField] Color empty = new(0.1f, 0.1f, 0.16f, 0.8f);

        Image[] _pips;

        void Start()
        {
            _pips = new Image[health.Max];
            for (int i = 0; i < _pips.Length; i++)
                _pips[i] = i == 0 ? pipTemplate : Instantiate(pipTemplate, pipTemplate.transform.parent);
            Show(health.Current);
        }

        void OnEnable() => health.HealthChanged += Show;

        void OnDisable() => health.HealthChanged -= Show;

        void Show(int current)
        {
            if (_pips == null) return;
            for (int i = 0; i < _pips.Length; i++) _pips[i].color = i < current ? full : empty;
        }
    }
}
