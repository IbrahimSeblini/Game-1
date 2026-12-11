using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The wingman squad: the one chosen in the hangar joins from a pickup and leaves as soon as the ship is hit,
    /// unless their armour (an upgrade) holds. Every squad's craft is built in; only the chosen one flies.
    /// </summary>
    public class Wingmen : MonoBehaviour
    {
        [Serializable]
        public class Squad
        {
            public SquadDefinition definition;
            [Tooltip("Its craft, left first.")]
            public WingmanCraft[] craft = Array.Empty<WingmanCraft>();
            [Tooltip("Place beside the ship for each craft.")]
            public Vector2[] offsets = Array.Empty<Vector2>();
        }

        [SerializeField] PlayerHealth health;
        [Tooltip("Every squad, the free escort first.")]
        [SerializeField] Squad[] squads = Array.Empty<Squad>();

        int _armourLeft;
        Squad _flying;

        public bool Active { get; private set; }
        /// <summary>Hits they stay through before leaving, renewed each time they join (Wingman armour upgrade).</summary>
        public int Armour { get; set; }
        /// <summary>Multiplies the escort's damage (Wingman guns upgrade).</summary>
        public float DamageScale { get; set; } = 1f;
        /// <summary>Multiplies the escort's rate of fire (Rapid wingmen upgrade).</summary>
        public float FireRateScale { get; set; } = 1f;

        /// <summary>The upgrades of one squad each (owner, 2026-12-11: "based on his abilities and what he does").</summary>
        public static readonly UpgradeStat[] SquadStats =
        {
            UpgradeStat.GunshipShells, UpgradeStat.GunshipBurst, UpgradeStat.ShieldArcs, UpgradeStat.ShieldRecharge,
            UpgradeStat.BomberWarheads, UpgradeStat.BomberTurnaround
        };

        readonly System.Collections.Generic.Dictionary<UpgradeStat, float> _bonus = new();

        /// <summary>What a squad's own upgrade adds (its value at the level bought); 0 when none.</summary>
        public float Bonus(UpgradeStat stat) => _bonus.TryGetValue(stat, out float value) ? value : 0f;

        public void SetBonus(UpgradeStat stat, float value) => _bonus[stat] = value;

        /// <summary>The squad flying, or the one that would join now (the hangar's choice).</summary>
        public SquadDefinition Current => (Active ? _flying : Chosen)?.definition;

        /// <summary>Every squad built in, the escort first.</summary>
        public System.Collections.Generic.IEnumerable<SquadDefinition> Squads
        {
            get { foreach (Squad s in squads) yield return s.definition; }
        }

        /// <summary>The callout when they join from an item.</summary>
        public string Callout => Current != null ? Current.callout : "WINGMEN!";

        /// <summary>True when they join, false when they leave.</summary>
        public event Action<bool> Changed;
        /// <summary>The ship was hit and their armour kept them flying.</summary>
        public event Action HeldOn;

        Squad Chosen
        {
            get
            {
                foreach (Squad s in squads)
                    if (s.definition != null && s.definition.id == Profile.SelectedSquad) return s;
                return squads.Length > 0 ? squads[0] : null;
            }
        }

        Squad Shown => Active ? _flying : Chosen;

        void Awake()
        {
            foreach (Squad s in squads)
                foreach (WingmanCraft c in s.craft)
                    c.gameObject.SetActive(false);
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

        /// <summary>Calls in the chosen squad. Returns false when one is already flying.</summary>
        public bool Summon()
        {
            if (Active || health.IsDead) return false;
            _flying = Chosen;
            if (_flying == null) return false;
            Active = true;
            _armourLeft = Armour;
            for (int i = 0; i < _flying.craft.Length; i++)
            {
                WingmanCraft craft = _flying.craft[i];
                craft.Assign(this);
                craft.Join(transform, _flying.offsets[i % _flying.offsets.Length]);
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
            if (_flying == null) return;
            foreach (WingmanCraft c in _flying.craft)
                if (c != null) c.gameObject.SetActive(false);
        }

        /// <summary>Where each craft is, for effects when they join or leave.</summary>
        public Vector3 PositionOf(int index) => Shown.craft[index].transform.position;

        public int Count => Shown?.craft.Length ?? 0;
    }
}
