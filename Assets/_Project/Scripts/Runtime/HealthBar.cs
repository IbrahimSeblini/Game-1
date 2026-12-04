using UnityEngine;

namespace Game
{
    /// <summary>One pip per point of health.</summary>
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;
        [SerializeField] PipRow pips;

        void Start()
        {
            pips.Build(health.Max);
            pips.Show(health.Current);
        }

        void OnEnable() => health.HealthChanged += pips.Show;

        void OnDisable() => health.HealthChanged -= pips.Show;
    }
}
