using UnityEngine;

namespace Game
{
    /// <summary>
    /// The fleets fleeing Planet Vega in the ending, seen from space (owner, 12e follow-up: clean, not a jumble): each
    /// launch site on the planet's face sends up one convoy of one kind of ship, in rows, that climbs out towards the
    /// camera along one straight line, small and hazy at first, growing as it nears.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Fleet Config")]
    public class FleetConfig : ScriptableObject
    {
        [Tooltip("The ships' pictures (they face down, as when they attack: they are turned to their heading).")]
        public Sprite[] ships = System.Array.Empty<Sprite>();

        [Header("Convoys")]
        [Tooltip("Launch sites on the planet's face, one convoy each.")]
        [Min(1)] public int sites = 7;
        [Min(1)] public int convoySize = 8;
        [Tooltip("Ships side by side in each row of a convoy.")]
        [Min(1)] public int abreast = 2;
        [Tooltip("Seconds between the rows of a convoy.")]
        [Min(0)] public float rowGap = 0.55f;
        [Tooltip("Gap between ships side by side, in units at full size (it opens as they near).")]
        [Min(0)] public float spacing = 1.3f;

        [Header("Launch sites")]
        [Tooltip("Sites lie on the upper face of the planet, at most this far round from straight up (degrees).")]
        [Range(0f, 90f)] public float maxSiteAngle = 68f;
        [Tooltip("How far out from the planet's middle towards its edge (0 to 1 of its radius).")]
        public Vector2 siteDepth = new(0.35f, 0.85f);
        [Tooltip("How much a convoy turns up the screen, away from the planet, on top of climbing straight out.")]
        [Min(0)] public float upBias = 0.9f;

        [Header("Flight")]
        [Min(0)] public float startSpeed = 0.35f;
        [Tooltip("Speed gained each second: they run faster and faster.")]
        [Min(0)] public float acceleration = 2.4f;
        [Tooltip("Size on lift-off (far away, on the planet) and once near; it grows as steadily as a ship coming at us.")]
        [Min(0.001f)] public float startScale = 0.06f;
        [Min(0.001f)] public float endScale = 0.7f;
        [Min(0.01f)] public float growTime = 3.4f;
        [Tooltip("Colour while far (through the planet's haze), going to full colour as they near.")]
        public Color farTint = new(0.55f, 0.58f, 0.85f, 1f);

        [Header("Engines")]
        [Tooltip("Engine light size (times the ship) while far, and near: a bright point while the ship is a speck.")]
        public Vector2 engineScale = new(5f, 1.4f);
        [Tooltip("The engines flare this much brighter as each ship lights them, fading over ignitionTime.")]
        [Min(0)] public float ignitionFlash = 1.6f;
        [Min(0.01f)] public float ignitionTime = 0.4f;
        [Tooltip("Engine trail size (times its picture, and the ship): long and narrow.")]
        public Vector2 trailScale = new(0.9f, 1.6f);
        [Tooltip("Trail brightness at full speed; it is fainter while slow.")]
        [Range(0f, 1f)] public float trailAlpha = 0.75f;
        [Min(0.01f)] public float trailFullSpeed = 6f;

        [Tooltip("Gone beyond this far across, or this high (or low).")]
        public Vector2 exit = new(9.5f, 15f);

        /// <summary>Ships in the whole exodus.</summary>
        public int Count => sites * convoySize;
    }
}
