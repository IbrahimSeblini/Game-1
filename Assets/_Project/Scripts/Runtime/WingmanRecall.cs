using System;
using UnityEngine;

namespace Game
{
    /// <summary>Recall beacon upgrade: wingmen lost to a hit fly back in after a while.</summary>
    public class WingmanRecall : MonoBehaviour
    {
        [SerializeField] Wingmen wingmen;
        [SerializeField] PlayerHealth health;

        float _wait = -1f;

        /// <summary>Seconds before they come back; 0 = they don't.</summary>
        public float Delay { get; set; }

        public event Action Returned;

        void OnEnable() => wingmen.Changed += OnChanged;

        void OnDisable() => wingmen.Changed -= OnChanged;

        void OnChanged(bool joined) => _wait = joined || Delay <= 0f ? -1f : Delay;

        void Update()
        {
            if (_wait < 0f || health.IsDead) return;
            _wait -= Time.deltaTime;
            if (_wait > 0f) return;
            _wait = -1f;
            if (wingmen.Summon()) Returned?.Invoke();
        }
    }
}
