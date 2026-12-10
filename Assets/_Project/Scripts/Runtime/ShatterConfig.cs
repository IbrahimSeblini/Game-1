using UnityEngine;

namespace Game
{
    /// <summary>
    /// How a picture breaks into pieces: a felled boss (its body, outline and every part on it) or the throne world in
    /// the ending. The pieces first hold together, shaking, while cracks glow between them, then burst apart.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Shatter Config")]
    public class ShatterConfig : ScriptableObject
    {
        [Header("Cutting")]
        [Tooltip("Pieces for each square unit of picture (on screen).")]
        [Min(0.01f)] public float piecesPerArea = 1.1f;
        [Min(1)] public int minPieces = 3;
        [Tooltip("Most pieces one picture breaks into.")]
        [Min(1)] public int maxPieces = 42;
        [Tooltip("Pictures smaller than this (pixels, either side) are not broken: the blasts hide them.")]
        [Min(1)] public int minPixels = 20;
        [Tooltip("Pictures whose name starts with one of these are effects, not hull: they are not broken.")]
        public string[] skipPrefixes = { "glow_", "warning_", "beam_", "mark_", "scorch_", "lightning_", "shield_" };

        [Header("Holding together")]
        [Tooltip("Seconds the pieces hold together while the blasts go off (LevelEffects' boss blast time).")]
        [Min(0)] public float holdTime = 1.4f;
        [Tooltip("How far each piece has drifted from its place by the end of the hold: the cracks open (units).")]
        [Min(0)] public float crackOpen = 0.12f;
        [Tooltip("Shaking at the end of the hold (units); it grows from none.")]
        [Min(0)] public float shake = 0.08f;

        [Header("Bursting apart")]
        [Min(0)] public float minSpeed = 2.5f;
        [Min(0)] public float maxSpeed = 8f;
        [Tooltip("Speed lost each second, as a share of the speed.")]
        [Min(0)] public float drag = 0.7f;
        [Tooltip("Fastest spin (degrees a second), either way.")]
        [Min(0)] public float maxSpin = 300f;
        [Tooltip("Seconds from the burst until the pieces are gone.")]
        [Min(0.1f)] public float flyTime = 2.6f;
        [Tooltip("Share of the flight after which the pieces fade out.")]
        [Range(0f, 1f)] public float fadeFrom = 0.55f;

        [Header("Fire")]
        [Tooltip("Glow behind the pieces: it shows through the cracks and burns on the pieces as they fly.")]
        public Color heatColor = new(1f, 0.55f, 0.18f, 0.75f);
        [Tooltip("Size of the glow behind a piece, times the piece's own size.")]
        [Min(0)] public float heatSize = 1.1f;
        [Tooltip("Seconds of flight the glow burns before it is out; 0: the whole flight.")]
        [Min(0)] public float heatTime = 0f;
        [Tooltip("The colour the pieces burn to as they fly (multiplied with their own).")]
        public Color burntColor = new(0.38f, 0.22f, 0.2f, 1f);
        [Tooltip("Share of the pieces that blow up again in flight.")]
        [Range(0f, 1f)] public float popShare = 0.3f;
        [Tooltip("Size of those small blasts, times the piece's size.")]
        [Min(0)] public float popScale = 1.3f;

        [Header("Pool")]
        [Tooltip("Pieces made ready when the scene starts (all pictures of one boss together).")]
        [Min(0)] public int prewarm = 260;
    }
}
