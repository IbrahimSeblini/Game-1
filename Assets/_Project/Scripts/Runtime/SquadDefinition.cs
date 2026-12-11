using UnityEngine;

namespace Game
{
    /// <summary>
    /// A kind of wingman squad (owner, 2026-12-11): bought with gold in the hangar's Wingmen tab and chosen there; the
    /// Wingmen item calls in the chosen one.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Squad")]
    public class SquadDefinition : ScriptableObject
    {
        [Tooltip("Saved in the profile; never change it once players own the squad.")]
        public string id;
        public string title;
        [Tooltip("One line in the hangar: what the squad does.")]
        public string description;
        [Tooltip("Gold; 0 = owned from the start.")]
        [Min(0)] public int price;
        [Tooltip("Shown in the hangar.")]
        public Sprite picture;
        [Tooltip("The callout when the squad joins from an item, e.g. GUNSHIPS!")]
        public string callout = "WINGMEN!";

        public bool IsFree => price <= 0;
    }
}
