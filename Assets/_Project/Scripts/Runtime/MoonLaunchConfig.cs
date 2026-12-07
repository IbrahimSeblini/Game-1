using UnityEngine;

namespace Game
{
    /// <summary>Enemies launched from the moon below: how they rise and grow before they join the fight.</summary>
    [CreateAssetMenu(menuName = "Game/Moon Launch Config")]
    public class MoonLaunchConfig : ScriptableObject
    {
        [Tooltip("From leaving the moon to becoming an enemy.")]
        [Min(0.2f)] public float flightTime = 2.2f;
        [Tooltip("Size on leaving the moon, as a share of the full size.")]
        [Range(0.02f, 1f)] public float startScale = 0.18f;
        [Tooltip("1 grows steadily; more keeps it small for longer.")]
        [Min(0.1f)] public float growth = 1.2f;
        [Tooltip("Size of the glow compared with the ship: on leaving the moon, and on arriving.")]
        public Vector2 glowScale = new(4f, 1.2f);
        [Tooltip("Colour far below; it brightens to full as it comes up.")]
        public Color farTint = new(0.45f, 0.55f, 0.8f, 1f);
        [Tooltip("Height at which it arrives. At least as high as any hover height, so nothing jumps.")]
        public float arrivalHeight = 13.2f;
        [Min(0)] public float maxArrivalX = 5f;
        [Tooltip("How far the way up bows out to the side.")]
        public float arc = 1.6f;
        [Tooltip("Launches leave from spots this far around the launch site.")]
        [Min(0)] public float siteSpread = 1.4f;
        [Tooltip("The engine glow under a rising ship.")]
        public Sprite glow;
        [Tooltip("Drawn under everything that can hurt: it is still far below.")]
        public int sortingOrder = -40;
        [Min(0)] public int prewarm = 24;
    }
}
