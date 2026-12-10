using UnityEngine;

namespace Game
{
    /// <summary>
    /// The last ships of King Vega's Guard lifting off Planet Vega and fleeing once he falls (owner, 12e follow-up):
    /// seen from the sky above the ground, as in level 40.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Fleet Lift-Off Config")]
    public class FleetLiftOffConfig : ScriptableObject
    {
        [Tooltip("The ships' pictures (they face down, as when they attack: they are turned round to flee).")]
        public Sprite[] ships = System.Array.Empty<Sprite>();
        [Tooltip("Engine light behind each ship: a bright spark while it is far below.")]
        public Sprite glow;
        [Min(0)] public int count = 14;
        [Tooltip("Seconds after the boss falls before the first ship lifts off.")]
        [Min(0)] public float delay = 1f;
        [Tooltip("Seconds over which they all lift off.")]
        [Min(0)] public float launchTime = 3.2f;
        [Tooltip("Ports are chosen towards random places across this half-width.")]
        [Min(0)] public float halfWidth = 5.5f;
        [Tooltip("Where they rise from when the level has no ground ports.")]
        public float fallbackY = -2f;
        [Tooltip("Seconds climbing up from the ground (growing) before they turn away.")]
        [Min(0.1f)] public float riseTime = 1.7f;
        [Tooltip("Size on leaving the ground, and when they reach flying height (times the picture).")]
        [Min(0)] public float startScale = 0.15f;
        [Min(0)] public float flyScale = 1f;
        [Tooltip("Above 1: grows slowly at first, then faster as it nears.")]
        [Min(0.1f)] public float growth = 1.3f;
        [Tooltip("Speed gained each second once they head off.")]
        [Min(0)] public float acceleration = 9f;
        [Tooltip("Part of the climb (0 to 1) after which they start to move off up the screen.")]
        [Range(0f, 1f)] public float leaveFrom = 0.55f;
        [Tooltip("Most a ship leans off straight up (degrees).")]
        [Min(0)] public float maxLean = 12f;
        [Tooltip("Engine light size while far below, and once up.")]
        public Vector2 glowScale = new(5f, 1.6f);
        [Tooltip("Colour while far below (haze), going to full colour as they come up.")]
        public Color farTint = new(0.8f, 0.85f, 1f, 1f);
        [Tooltip("Gone above this height.")]
        public float exitY = 15f;
        public int sortingOrder = -40;
    }
}
