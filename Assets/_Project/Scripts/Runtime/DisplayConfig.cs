using UnityEngine;

namespace Game
{
    /// <summary>How the portrait play area is drawn and fitted to any screen.</summary>
    [CreateAssetMenu(menuName = "Game/Display Config")]
    public class DisplayConfig : ScriptableObject
    {
        [Tooltip("Play area in art pixels (portrait).")]
        public int referenceWidth = 720;
        public int referenceHeight = 1280;
        [Tooltip("Art pixels per world unit, the same for every sprite.")]
        public int pixelsPerUnit = 48;
        [Tooltip("The game is drawn at a whole multiple of the reference size, then smoothly fitted to the screen.")]
        [Range(1, 4)] public int maxSupersample = 3;

        public float WorldHeight => referenceHeight / (float)pixelsPerUnit;
        public float WorldWidth => referenceWidth / (float)pixelsPerUnit;
    }
}
