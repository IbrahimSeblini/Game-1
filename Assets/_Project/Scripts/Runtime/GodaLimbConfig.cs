using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Goda Limb Config")]
    public class GodaLimbConfig : ScriptableObject
    {
        [Tooltip("Knocked out, it drops back to his body this fast.")]
        [Min(0.1f)] public float limpSpeed = 7f;
        [Tooltip("Degrees per second it tumbles on the way back.")]
        public float limpSpin = 400f;
        public Color limpTint = new(0.45f, 0.45f, 0.55f, 1f);
        [Tooltip("Seconds it stays shrunken by his body before it regrows.")]
        [Min(0)] public float stunTime = 3.5f;
        [Min(0.05f)] public float regrowTime = 0.6f;
        [Range(0.1f, 1f)] public float stunnedScale = 0.55f;
        [Tooltip("The idle sway of a hand at rest, in units, and how fast.")]
        [Min(0)] public float idleSway = 0.14f;
        [Min(0)] public float idleSpeed = 1.6f;
        [Tooltip("How fast it turns back to its resting pose on the way home, in degrees per second.")]
        [Min(0)] public float turnHome = 360f;
        [Tooltip("Seconds a launch takes to reach full speed, and the share of it it starts with.")]
        [Min(0)] public float launchTime = 0.14f;
        [Range(0f, 1f)] public float launchStart = 0.3f;
        [Tooltip("Reeling home, it slows to this many units per second per unit still to go...")]
        [Min(0.1f)] public float settleRate = 6f;
        [Tooltip("...but never below this speed.")]
        [Min(0.1f)] public float settleSpeed = 2.5f;
        [Tooltip("Flying home free (the drill), the last share of the way it spends turning to its resting pose.")]
        [Range(0f, 1f)] public float dockShare = 0.2f;
    }
}
