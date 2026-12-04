using System;
using UnityEngine;

namespace Game
{
    /// <summary>The pair of wingmen: they join from a pickup and leave as soon as the ship is hit.</summary>
    public class Wingmen : MonoBehaviour
    {
        [SerializeField] WingmanConfig config;
        [SerializeField] PlayerHealth health;
        [SerializeField] Wingman[] craft;

        public bool Active { get; private set; }

        /// <summary>True when they join, false when they leave.</summary>
        public event Action<bool> Changed;

        void Awake()
        {
            foreach (Wingman w in craft) w.gameObject.SetActive(false);
        }

        void OnEnable()
        {
            health.Damaged += Dismiss;
            health.Died += Dismiss;
        }

        void OnDisable()
        {
            health.Damaged -= Dismiss;
            health.Died -= Dismiss;
            // The ship is switched off when it dies, before Died is raised. No event: the level is ending.
            Hide();
        }

        /// <summary>Returns false when they are already flying.</summary>
        public bool Summon()
        {
            if (Active || health.IsDead) return false;
            Active = true;
            for (int i = 0; i < craft.Length; i++) craft[i].Join(transform, config.offsets[i % config.offsets.Length]);
            Changed?.Invoke(true);
            return true;
        }

        public void Dismiss()
        {
            if (!Active) return;
            Hide();
            Changed?.Invoke(false);
        }

        void Hide()
        {
            Active = false;
            foreach (Wingman w in craft)
                if (w != null) w.gameObject.SetActive(false);
        }

        /// <summary>Where each wingman is, for effects when they join or leave.</summary>
        public Vector3 PositionOf(int index) => craft[index].transform.position;

        public int Count => craft.Length;
    }
}
