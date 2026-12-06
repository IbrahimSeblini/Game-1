using UnityEngine;

namespace Game
{
    /// <summary>Caught in a web: the ship moves slower for a moment, and shows the web on it.</summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class ShipSlow : MonoBehaviour
    {
        [SerializeField] GameObject webbed;

        PlayerMovement _movement;
        float _timer;

        public bool IsSlowed => _timer > 0f;

        void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            if (webbed != null) webbed.SetActive(false);
        }

        /// <summary>Slows the ship to <paramref name="factor"/> of its speed for <paramref name="seconds"/>.</summary>
        public void Slow(float factor, float seconds)
        {
            _timer = Mathf.Max(_timer, seconds);
            _movement.SlowScale = Mathf.Min(_movement.SlowScale, factor);
            if (webbed != null) webbed.SetActive(true);
        }

        void Update()
        {
            if (_timer <= 0f) return;
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _movement.SlowScale = 1f;
            if (webbed != null) webbed.SetActive(false);
        }

        void OnDisable()
        {
            _timer = 0f;
            _movement.SlowScale = 1f;
            if (webbed != null) webbed.SetActive(false);
        }
    }
}
