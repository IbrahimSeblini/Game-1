using UnityEngine;

namespace Game
{
    /// <summary>The Star Lance: a column of lightning from the horns, charged by kills.</summary>
    [CreateAssetMenu(menuName = "Game/Special Config")]
    public class SpecialConfig : ScriptableObject
    {
        [Min(0.1f)] public float duration = 1.6f;
        [Tooltip("Width of the lightning column, in world units.")]
        [Min(0.1f)] public float width = 2.6f;
        [Min(0.02f)] public float tickInterval = 0.1f;
        [Min(1)] public int damagePerTick = 3;
        [Tooltip("Where the column starts, above the ship's centre.")]
        public float noseOffset = 1.1f;
        [Min(0)] public float shake = 0.3f;
        [Tooltip("Kills that charge the Lance from empty, whatever the enemy (owner: 200). The Capacitor upgrade " +
                 "takes a share off.")]
        [Min(1)] public int killsToCharge = 200;
    }
}
