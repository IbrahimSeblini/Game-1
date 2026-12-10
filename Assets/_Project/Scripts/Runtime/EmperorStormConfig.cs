using UnityEngine;

namespace Game
{
    /// <summary>The Emperor's curtains: exhaust embers raining from the top, and lightning bars sweeping down the screen.</summary>
    [CreateAssetMenu(menuName = "Game/Emperor Storm Config")]
    public class EmperorStormConfig : ScriptableObject
    {
        [Header("Both")]
        [Tooltip("Half the width the curtains cover (world units).")]
        [Min(0)] public float fieldHalfWidth = 7.5f;
        [Tooltip("Where they start: just above the top of the screen (world y).")]
        public float topY = 14f;
        [Tooltip("Half the width of the gap in each row or bar.")]
        [Min(0)] public float gapHalfWidth = 1.3f;
        [Tooltip("Keeps the gap's middle this far inside the field's edges.")]
        [Min(0)] public float gapMargin = 1.5f;

        [Header("Exhaust embers")]
        [Tooltip("The gap moves at most this far from one row to the next, so it can be followed.")]
        [Min(0)] public float emberGapDrift = 1.6f;
        [Min(1)] public int emberDamage = 1;

        [Header("Electro grid")]
        [Tooltip("Half the height of a lightning bar (its hurting band).")]
        [Min(0)] public float barHalfHeight = 0.28f;
        [Tooltip("Each bar's gap is at least this far from the last one's: the ship has to move.")]
        [Min(0)] public float barGapShift = 3.5f;
        [Tooltip("Where a bar is gone: below the bottom of the screen (world y).")]
        public float bottomY = -14.5f;
        [Tooltip("Alpha of a bar while it is only marked at the top.")]
        [Range(0, 1)] public float warnAlpha = 0.3f;
    }
}
