using UnityEngine;

namespace Game
{
    /// <summary>Where a boss and its ghost copies hang, and how the copies look (Queen Mireth).</summary>
    [CreateAssetMenu(menuName = "Game/Decoy Config")]
    public class DecoyConfig : ScriptableObject
    {
        [Tooltip("Across the top: the places it can hang (x). The copies take the others.")]
        public float[] spots = { -4f, 0f, 4f };
        [Tooltip("How long the mist takes to clear once it has come back.")]
        [Min(0)] public float mistLinger = 0.5f;
        [Tooltip("Colour of the copies (and their outline): a pale ghost; the real one keeps its own colours.")]
        public Color copyTint = new(0.75f, 1f, 0.85f);
        [Tooltip("How see-through the copies are, at most (they flicker below it).")]
        [Range(0f, 1f)] public float copyAlpha = 0.75f;
        [Range(0f, 1f)] public float flicker = 0.25f;
        [Min(0)] public float flickerSpeed = 6f;
    }
}
