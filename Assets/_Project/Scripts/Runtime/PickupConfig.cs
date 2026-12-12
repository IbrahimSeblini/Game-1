using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Pickup Config")]
    public class PickupConfig : ScriptableObject
    {
        [Tooltip("Units per second downwards.")]
        [Min(0)] public float fallSpeed = 2f;
        [Min(0)] public float swayAmplitude = 0.6f;
        [Min(0)] public float swayFrequency = 1.2f;
        [Tooltip("Removed once this far below the centre of the screen.")]
        public float despawnHeight = 14.5f;
        [Tooltip("Star Lance charge given instead when the item can't be used (already at top power or with wingmen).")]
        [Range(0, 1)] public float overflowCharge = 0.25f;
        [Tooltip("Chance that a kill drops a Star Lance charge, which fills the Lance (owner 2026-12-12: 3%). None while " +
                 "the Lance hasn't been bought.")]
        [Range(0, 1)] public float lanceDropChance = 0.03f;
        [Tooltip("Chance that a kill drops a weapon power item (owner 2026-12-12: 3%). Power items are no longer wave " +
                 "rewards.")]
        [Range(0, 1)] public float powerDropChance = 0.03f;
        [Tooltip("Chance that a kill drops a wingmen item, the blue circle (owner 2026-12-12: 3%). Wingmen items are no " +
                 "longer wave rewards.")]
        [Range(0, 1)] public float wingmenDropChance = 0.03f;
        [Tooltip("Units per second of an item pulled in by the Item magnet upgrade.")]
        [Min(0)] public float magnetSpeed = 16f;
        [Tooltip("A wave still drops its item if at most this share of it escaped, rounded down " +
                 "(0.25: waves of 1-3 must be destroyed completely, 4-7 may lose one, 8-11 two).")]
        [Range(0, 1)] public float waveEscapeShare = 0.25f;
        [Tooltip("Catch-up: while the ship's power is below this, a wave drops its item if any of it was destroyed, so " +
                 "a weak ship is never stuck without items (0: off).")]
        [Min(0)] public int catchUpBelowPower = 3;

        /// <summary>The share of kills that drop an item of <paramref name="kind"/> (0: it isn't a kill drop).</summary>
        public float DropChance(PickupKind kind) => kind switch
        {
            PickupKind.Power => powerDropChance,
            PickupKind.Wingmen => wingmenDropChance,
            _ => 0f
        };

        /// <summary>How many enemies of a wave of <paramref name="count"/> may escape without losing its item.</summary>
        public int EscapesAllowed(int count) => Mathf.FloorToInt(count * waveEscapeShare + 0.0001f);
    }
}
