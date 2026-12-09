using UnityEngine;

namespace Game
{
    /// <summary>Admiral Minos's tentacles: how they sway at rest and how far and fast they lash.</summary>
    [CreateAssetMenu(menuName = "Game/Minos Tentacle Config")]
    public class MinosTentacleConfig : ScriptableObject
    {
        [Header("At rest")]
        [Tooltip("How far each tentacle sways about its root, in degrees.")]
        [Min(0)] public float swayAngle = 9f;
        [Tooltip("How fast they sway (radians per second).")]
        [Min(0)] public float swaySpeed = 1.6f;

        [Header("The lash")]
        [Tooltip("How far a lashing tentacle reaches from its root (world units).")]
        [Min(0)] public float reach = 13f;
        [Tooltip("Its thickness (world units); it hurts across most of it.")]
        [Min(0)] public float width = 0.6f;
        [Tooltip("Where the sweep starts, in degrees from straight down, outwards from his side (90: level, out).")]
        public float outAngle = 95f;
        [Tooltip("Where it ends, in degrees from straight down; negative: in under his body.")]
        public float inAngle = -15f;
        [Min(0)] public float extendTime = 0.15f;
        [Min(0)] public float retractTime = 0.35f;
        [Tooltip("A warned tentacle blinks red this often (seconds).")]
        [Min(0.02f)] public float flickerPeriod = 0.16f;
        [Tooltip("Tint of a tentacle about to lash.")]
        public Color warnTint = new(1f, 0.35f, 0.35f, 1f);

        [Header("The whirl")]
        [Tooltip("How far a whirling tentacle reaches from its root (world units): the circle it sweeps.")]
        [Min(0)] public float whirlReach = 9f;
        [Tooltip("Full turns it makes round its root.")]
        [Min(0)] public float whirlTurns = 1f;
        [Tooltip("Where the spin starts, in degrees from straight down, outwards from his side; it turns downwards first.")]
        public float whirlStart = 90f;
    }
}
