using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The ending film (owner, 12e): King Vega's wreck and his fleets fleeing the throne world, the world blowing up,
    /// the long flight home to Earth, then the hero leaving again to rebuild his burned homeworld, Najmara.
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

        [Header("1. The fall")]
        [Tooltip("The film opens on the white of the final blast, fading out.")]
        [Min(0)] public float fadeIn = 1.4f;
        [Tooltip("The throne world sinks away below (units a second).")]
        public float throneDrift = 0.22f;
        [Min(0)] public float cruiseSpeed = 5f;
        public float heroArriveAt = 1.6f;
        [Min(0.1f)] public float heroArriveTime = 2.4f;
        public Vector2 heroWatch = new(0f, 1.5f);
        public float fleetFrom = 1.2f;
        [Min(0.1f)] public float fleetTime = 8.5f;

        [Header("2. The throne world blows up")]
        public float rumbleAt = 9.8f;
        [Tooltip("Seconds over which the cracks spread across the world.")]
        [Min(0.1f)] public float crackTime = 2.2f;
        [Min(0)] public float rumbleShake = 0.18f;
        public float heroEscapeAt = 12.4f;
        [Min(0.1f)] public float heroEscapeTime = 1.3f;
        public float blastAt = 14.2f;
        [Min(0.01f)] public float flashIn = 0.12f;
        [Min(0.01f)] public float flashOut = 1.6f;
        [Min(0)] public float blastShake = 0.9f;
        [Tooltip("The explosion over the world's centre, times its picture.")]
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

        [Header("4. Najmara")]
        public float heroLeavesAt = 31.5f;
        [Min(0.1f)] public float heroLeaveTime = 2.4f;
        public float najmaraAt = 35f;
        [Min(0.1f)] public float najmaraArriveTime = 3f;
        public Vector2 najmaraPlace = new(0f, 4.5f);
        public float heroToNajmaraAt = 37f;
        [Min(0.1f)] public float heroToNajmaraTime = 3.6f;
        [Tooltip("Green comes back to the burned world.")]
        public float rebirthAt = 40f;
        [Min(0.1f)] public float rebirthTime = 3.5f;
        [Tooltip("The light flares halfway through the rebirth, then settles to this brightness so the green shows.")]
        [Range(0f, 1f)] public float rebirthGlowRest = 0.3f;

        [Header("The end")]
        public float endAt = 46f;
        [Tooltip("Back to the title screen this long after THE END shows (or at a key press).")]
        [Min(0)] public float endHold = 8f;
    }
}
