using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The pair of wingmen: they join from a pickup and leave as soon as the ship is hit, unless their armour (an
    /// upgrade) holds.
    /// </summary>
    public class Wingmen : MonoBehaviour
    {
        [SerializeField] WingmanConfig config;
        [SerializeField] PlayerHealth health;
        [SerializeField] Wingman[] craft;

        int _armourLeft;

        public bool Active { get; private set; }
        /// <summary>Hits they stay through before leaving, renewed each time they join (Wingman armour upgrade).</summary>
        public int Armour { get; set; }
        /// <summary>Multiplies their damage (Wingman guns upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>Multiplies their rate of fire (Wingman fire rate upgrade).</summary>
        public float FireRateScale { get; set; } = 1f;

        /// <summary>True when they join, false when they leave.</summary>
        public event Action<bool> Changed;
        /// <summary>The ship was hit and their armour kept them flying.</summary>
        public event Action HeldOn;

        void Awake()
        {
            foreach (Wingman w in craft) w.gameObject.SetActive(false);
        }

        void OnEnable()
        {
            health.Damaged += OnHit;
            health.Died += Dismiss;
        }

        void OnDisable()
        {
            health.Damaged -= OnHit;
            health.Died -= Dismiss;
            // The ship is switched off when it dies, before Died is raised. No event: the level is ending.
            Hide();
        }

        /// <summary>Returns false when they are already flying.</summary>
        public bool Summon()
        {
            if (Active || health.IsDead) return false;
            Active = true;
            _armourLeft = Armour;
            for (int i = 0; i < craft.Length; i++)
            {
                craft[i].DamageScale = DamageScale;
                craft[i].FireRateScale = FireRateScale;
                craft[i].Join(transform, config.offsets[i % config.offsets.Length]);
            }
            Changed?.Invoke(true);
            return true;
        }

        void OnHit()
        {
            if (!Active) return;
            if (_armourLeft <= 0)
            {
                Dismiss();
                return;
            }
            _armourLeft--;
            HeldOn?.Invoke();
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
