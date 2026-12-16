using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The ending film (owner, 12e): King Vega's fleets leaving Planet Vega, seen from space, the planet blowing up, the
    /// long flight home to Earth, then the hero leaving again to rebuild his burned homeworld, Planet Fleed.
    /// Times are seconds from the start of the film; places are world units (the screen is 15 x 26.7, centred).
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Ending Config")]
    public class EndingConfig : ScriptableObject
    {
        [Serializable]
        public struct Caption
        {
            public float time;
            [Min(0.1f)] public float duration;
            [TextArea] public string text;
            [Tooltip("Big gold letters instead of the plain line.")]
            public bool heading;
        }

        public Caption[] captions = Array.Empty<Caption>();

        [Header("1. The fleets flee Planet Vega")]
        [Tooltip("The film opens on the white of the final blast, fading out.")]
        [Min(0)] public float fadeIn = 1.4f;
        [Tooltip("The planet sinks slowly away below (units a second).")]
        public float planetDrift = 0.18f;
        [Min(0)] public float cruiseSpeed = 5f;
        public float heroArriveAt = 1.6f;
        [Min(0.1f)] public float heroArriveTime = 2.4f;
        public Vector2 heroWatch = new(0f, 3.6f);
        [Tooltip("The convoys set off one after another from here, over fleetTime.")]
        public float fleetFrom = 0.6f;
        [Min(0.1f)] public float fleetTime = 9f;

        [Header("2. Planet Vega blows up")]
        public float rumbleAt = 10.2f;
        [Tooltip("Seconds over which the glowing cracks spread across the planet (the shaking grows with them).")]
        [Min(0.1f)] public float crackTime = 3.6f;
        [Tooltip("The planet dims and reddens to this as it burns from within.")]
        public Color crackDarken = new(0.62f, 0.48f, 0.5f, 1f);
        [Min(0)] public float rumbleShake = 0.18f;
        public float heroEscapeAt = 12.6f;
        [Min(0.1f)] public float heroEscapeTime = 1.3f;
        public float blastAt = 14.2f;
        [Min(0.01f)] public float flashIn = 0.12f;
        [Min(0.01f)] public float flashOut = 1.6f;
        [Min(0)] public float blastShake = 0.9f;
        [Tooltip("The explosion over the planet's centre, times its picture.")]
        [Min(0)] public float blastScale = 9f;
        [Min(0.1f)] public float ringTime = 1.8f;
        [Tooltip("Width the shock ring grows to (units).")]
        [Min(0)] public float ringSize = 46f;

        [Header("3. Home")]
        public float homeAt = 17.6f;
        [Min(0.01f)] public float cutTime = 0.8f;
        [Tooltip("Stars racing past on the long flight home.")]
        [Min(0)] public float warpSpeed = 70f;
        [Tooltip("The worlds of the earlier sectors flash past, one after another.")]
        [Min(0)] public float landmarkSpeed = 26f;
        [Min(0)] public float landmarkGap = 0.9f;
        public float earthAt = 23.5f;
        [Min(0.1f)] public float earthArriveTime = 2.6f;
        public Vector2 earthPlace = new(0f, 4f);
        [Tooltip("The hero flies down into Earth (shrinking away into it).")]
        public float heroLandsAt = 25.5f;
        [Min(0.1f)] public float heroLandTime = 3f;

        [Header("4. Planet Fleed")]
        public float heroLeavesAt = 31.5f;
        [Min(0.1f)] public float heroLeaveTime = 2.4f;
        public float fleedAt = 35f;
        [Min(0.1f)] public float fleedArriveTime = 3f;
        public Vector2 fleedPlace = new(0f, 4.5f);
        public float heroToFleedAt = 37f;
        [Min(0.1f)] public float heroToFleedTime = 3.6f;
        [Tooltip("Green comes back to the burned world.")]
        public float rebirthAt = 40f;
        [Min(0.1f)] public float rebirthTime = 3.5f;
        [Tooltip("The light flares halfway through the rebirth, then settles to this brightness so the green shows.")]
        [Range(0f, 1f)] public float rebirthGlowRest = 0.3f;

        [Header("The end")]
        public float endAt = 46f;
        [Tooltip("Back to the title screen this long after THE END shows (or at a key press).")]
        [Min(0)] public float endHold = 40f;
        [Tooltip("Owner 2026-12-16: after the music cuts, the screen stays black this long before the calm ending " +
                 "music starts and the closing words come up.")]
        [Min(0)] public float darkHold = 5f;
        [Range(0, 1)] public float endMusicVolume = 0.8f;
        [Min(0)] public float endMusicFadeIn = 2f;
    }
}
