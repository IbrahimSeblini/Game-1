using UnityEngine;

namespace Game
{
    /// <summary>The Iron Anvil's Charge Cannon and its Surge special.</summary>
    [CreateAssetMenu(menuName = "Game/Plane Specials/Charge Cannon")]
    public class ChargeCannonConfig : ScriptableObject
    {
        public Bullet slugPrefab;
        [Min(0)] public int prewarm = 8;
        [Tooltip("Seconds to charge one slug while moving.")]
        [Min(0.05f)] public float chargeTime = 1.4f;
        [Tooltip("Charges this many times faster while the ship holds still.")]
        [Min(1f)] public float stillChargeScale = 2f;
        [Tooltip("Slower than this (units a second) counts as holding still.")]
        [Min(0f)] public float stillSpeed = 0.5f;
        [Tooltip("Damage of a slug at power 1 (the gun's damage upgrades apply).")]
        [Min(0f)] public float damage = 12f;
        [Tooltip("Extra damage for each power level above 1, as a share of the base (0.15 = +15%).")]
        [Min(0f)] public float damagePerPower = 0.1f;
        [Tooltip("Enemies a slug goes through.")]
        [Min(0)] public int pierce = 99;
        [Min(0.1f)] public float speed = 15f;
        [Tooltip("World units above the ship's centre the slug leaves from.")]
        public float muzzleOffset = 1.3f;
        [Tooltip("The nose glow's size when fully charged.")]
        [Min(0f)] public float glowScale = 1.4f;

        [Tooltip("With the Twin barrel upgrade: how far apart the two slugs fly, and each one's share of the damage.")]
        [Min(0f)] public float twinSpacing = 0.55f;
        [Range(0.1f, 1f)] public float twinDamageShare = 0.65f;

        [Header("Surge (special)")]
        [Min(0.1f)] public float surgeDuration = 4f;
        [Tooltip("Seconds per slug while it surges.")]
        [Min(0.05f)] public float surgeInterval = 0.3f;
        [Min(0f)] public float surgeCooldown = 20f;
    }
}
