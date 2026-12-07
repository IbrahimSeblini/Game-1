using UnityEngine;

namespace Game
{
    /// <summary>
    /// Hybrid difficulty (owner choice): each level states the ship strength it is built for. A ship stronger than that
    /// meets enemies with a share of its advantage; a weaker one meets the level as designed, never an easier one.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Balance Config")]
    public class BalanceConfig : ScriptableObject
    {
        [Header("How much of the ship's advantage the enemies get back")]
        [Tooltip("Of extra firepower, as extra enemy hit points.")]
        [Range(0, 1)] public float healthShare = 0.5f;
        [Tooltip("Of extra toughness, as enemies shooting more often.")]
        [Range(0, 1)] public float fireRateShare = 0.25f;
        [Min(1)] public float maxHealthBoost = 2.5f;
        [Min(1)] public float maxFireRateBoost = 1.25f;

        [Header("Firepower of upgrades that don't scale damage or rate (share added per unit)")]
        [Tooltip("Per extra power level opened (Overdrive).")]
        [Min(0)] public float overdriveWeight = 0.15f;
        [Tooltip("Per power level the ship starts above 1 (Hot start).")]
        [Min(0)] public float hotStartWeight = 0.08f;
        [Tooltip("For starting each level with wingmen (Escort).")]
        [Min(0)] public float escortWeight = 0.2f;
        [Tooltip("Of the Star Lance's extra damage and charge rate.")]
        [Min(0)] public float lanceWeight = 0.15f;

        [Header("Toughness, in health points")]
        [Tooltip("Self-repair counts as this many extra health points.")]
        [Min(0)] public float selfRepairPoints = 1f;
        [Tooltip("Health points per second of extra safe time after a hit.")]
        [Min(0)] public float recoveryPointsPerSecond = 1f;
        [Tooltip("Each Energy shield counts as this many health points.")]
        [Min(0)] public float shieldPoints = 1f;
        [Tooltip("Each Field repair counts as this many health points (it needs a spare item to work).")]
        [Min(0)] public float fieldRepairPoints = 0.5f;
    }
}
