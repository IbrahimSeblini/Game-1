using UnityEngine;

namespace Game
{
    /// <summary>
    /// The golden circles on a scrolling ground picture that enemies rise from (Sector 8: the Emperor's planet), and
    /// how a circle looks as it opens for a launch.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Surface Ports Config")]
    public class SurfacePortsConfig : ScriptableObject
    {
        [Tooltip("The repeating ground layer the ports are painted on (the level's layer with this sprite).")]
        public Sprite surface;
        [Tooltip("Each port: x, y in pixels from the picture's top left, and its radius in pixels.")]
        public Vector3[] ports = System.Array.Empty<Vector3>();
        [Tooltip("Only ports this far from the screen's middle are used, so the launch is seen.")]
        [Min(0)] public float maxX = 6.3f;
        [Tooltip("Only ports at least this far inside the top and bottom of the screen are used.")]
        [Min(0)] public float edgeMargin = 1.5f;
        [Tooltip("Ports below this height count as further away (by the distance below it), so launches do not come " +
                 "from under the ship when they can help it.")]
        public float preferAbove = -3f;
        [Tooltip("Ports above this height count as further away (by the distance above it), so a launch has a long " +
                 "enough way up to be seen growing.")]
        public float preferBelow = 7f;
        [Tooltip("How much a unit outside that band counts against a port, compared with a unit across.")]
        [Min(0)] public float bandWeight = 3f;

        [Header("Opening")]
        [Tooltip("The circle opening: charging, a flare and a ring of light, fading. Played once per launch.")]
        public Sprite[] opening = System.Array.Empty<Sprite>();
        [Min(0.01f)] public float frameTime = 0.07f;
        [Tooltip("The opening's size compared with the port's diameter (the ring of light spreads past the rim).")]
        [Min(0.1f)] public float openingScale = 2.4f;
        [Tooltip("A launch from a port that is already opening (within this many units) does not open it again.")]
        [Min(0)] public float sharedWithin = 0.6f;
        [Tooltip("Above the ground, under the clouds that drift over it.")]
        public int sortingOrder = -104;
        [Min(0)] public int prewarm = 8;
    }
}
