using UnityEngine;

namespace Game
{
    /// <summary>
    /// One plane of the Fleet (owner, 2026-12-11): its pilot, price, how it handles, its main gun and its pictures.
    /// What makes it fight its own way (its special and any extra gun) is built onto the player ship and switched on
    /// by <see cref="PlaneLoadout"/> when this plane is flown.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Plane")]
    public class PlaneDefinition : ScriptableObject
    {
        [Tooltip("Saved in the profile: never change it once players own the plane.")]
        public string id;
        public string title;
        public string pilot;
        [Tooltip("How it fights, one line on the Fleet screen.")]
        [TextArea] public string style;
        [Tooltip("The special's name, shouted when it fires and shown on the Fleet screen.")]
        public string specialName;
        [Tooltip("What the special does, one line on the Fleet screen.")]
        [TextArea] public string specialText;
        [Tooltip("The word on the special button in a level.")]
        public string specialLabel;
        public Sprite specialIcon;
        [Tooltip("Gold to buy it in the Fleet screen; 0 = owned from the start.")]
        [Min(0)] public int price;

        [Header("Handling")]
        [Tooltip("Multiplies the ship's speed.")]
        [Min(0.1f)] public float speedScale = 1f;
        [Tooltip("Health points added to (or taken from) the standard ones.")]
        public int health;
        [Tooltip("Multiplies the hitbox radius.")]
        [Min(0.1f)] public float hitboxScale = 1f;
        [Tooltip("The main gun. Empty = the hero's Falcon Beam.")]
        public WeaponConfig gun;

        [Header("Fleet screen bars, 1 to 5")]
        [Range(1, 5)] public int speedBar = 3;
        [Range(1, 5)] public int armourBar = 3;
        [Range(1, 5)] public int firepowerBar = 3;

        [Header("Pictures (made by the level build)")]
        public Sprite[] level;
        public Sprite[] halfLeft;
        public Sprite[] fullLeft;
        public Sprite[] halfRight;
        public Sprite[] fullRight;
        [Tooltip("Every frame above in that order, and its outline at the same index.")]
        public Sprite[] allFrames;
        public Sprite[] outlines;

        public bool IsFree => price <= 0;
    }
}
