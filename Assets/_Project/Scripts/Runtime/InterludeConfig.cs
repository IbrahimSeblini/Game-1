using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The story films between sectors (owner, 2026-12-11), one chapter per sector won: the fallen boss blows up over
    /// its world, the hero sets off, the stars stream past, the next sector's world comes up and he flies down into it.
    /// Times are seconds from the start of the film; places are world units (the screen is 15 x 26.7, centred).
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Interlude Config")]
    public class InterludeConfig : ScriptableObject
    {
        [Serializable]
        public struct Chapter
        {
            [Tooltip("Index (from 0) of the level it leads into: the first level of the next sector.")]
            public int level;
            [Tooltip("The boss just beaten, as it is drawn in its fight.")]
            public Sprite boss;
            [Min(0)] public float bossScale;
            [Tooltip("The world of the sector just won.")]
            public Sprite oldWorld;
            [Min(0)] public float oldWorldScale;
            [Tooltip("The world of the next sector.")]
            public Sprite newWorld;
            [Min(0)] public float newWorldScale;
            public EndingConfig.Caption[] captions;
        }

        public Chapter[] chapters = Array.Empty<Chapter>();

        [Header("1. The boss falls")]
        [Tooltip("The film opens from black.")]
        [Min(0.01f)] public float fadeIn = 1.2f;
        [Min(0)] public float cruiseSpeed = 5f;
        public Vector2 bossPlace = new(0f, 3.4f);
        public Vector2 oldWorldPlace = new(0f, -6f);
        [Tooltip("The boss and its world drift slowly down (units a second).")]
        public float drift = 0.15f;
        [Tooltip("Small blasts burst over the boss from the start until it blows up, this many seconds apart.")]
        [Min(0.05f)] public float burnGap = 0.32f;
        public Vector2 burnScale = new(1.2f, 2.4f);
        [Tooltip("The boss darkens to this as it burns.")]
        public Color burnTint = new(0.55f, 0.4f, 0.4f, 1f);
        public float bossBlastAt = 3.4f;
        [Min(0.01f)] public float flashIn = 0.1f;
        [Min(0.01f)] public float flashOut = 1.1f;
        [Min(0)] public float blastScale = 6f;
        [Min(0)] public float blastShake = 0.6f;

        [Header("2. The hero sets off")]
        public float heroArriveAt = 5.6f;
        [Min(0.1f)] public float heroArriveTime = 2.2f;
        public Vector2 heroWatch = new(0f, 1.4f);
        public float warpAt = 11.2f;
        [Min(0.1f)] public float warpRamp = 1.4f;
        [Min(0)] public float warpSpeed = 60f;
        [Tooltip("The old world falls away below as the hero speeds off.")]
        [Min(0.1f)] public float oldWorldLeaveTime = 1.8f;
        public Vector2 heroWarp = new(0f, -6f);

        [Header("3. The next sector")]
        public float newWorldAt = 15.2f;
        [Min(0.1f)] public float newWorldArriveTime = 3f;
        public Vector2 newWorldPlace = new(0f, 4f);
        public float heroIntoAt = 21.6f;
        [Min(0.1f)] public float heroIntoTime = 2.6f;
        [Tooltip("Where on the new world he flies down to, from its centre.")]
        public Vector2 heroIntoOffset = new(0.5f, -0.4f);

        [Header("The end")]
        [Tooltip("Fades to black from here, then the next level starts.")]
        public float endAt = 25.4f;
        [Min(0.01f)] public float endFade = 1.2f;
        [Tooltip("A skip fades out this fast.")]
        [Min(0.01f)] public float skipFade = 0.5f;

        /// <summary>The chapter that leads into level <paramref name="level"/> (from 0), if there is one.</summary>
        public bool TryChapter(int level, out Chapter chapter)
        {
            foreach (Chapter candidate in chapters)
                if (candidate.level == level)
                {
                    chapter = candidate;
                    return true;
                }
            chapter = default;
            return false;
        }
    }
}
