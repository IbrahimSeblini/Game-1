using UnityEngine;

namespace Game
{
    /// <summary>Blinks the ship while it recovers from a hit.</summary>
    public class DamageBlink : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;
        [SerializeField] PlayerConfig config;
        [SerializeField] SpriteRenderer[] renderers;

        bool _shown = true;

        void Update()
        {
            bool show = !health.IsRecovering || Mathf.Repeat(Time.time * config.blinksPerSecond, 1f) < 0.5f;
            if (show == _shown) return;
            _shown = show;
            foreach (SpriteRenderer r in renderers) r.enabled = show;
        }
    }
}
