using UnityEngine;

namespace Game
{
    /// <summary>The side discs' Crescent Cutters: half-moon blades fired from both discs all the time.</summary>
    [CreateAssetMenu(menuName = "Game/Crescent Config")]
    public class CrescentConfig : ScriptableObject
    {
        public Bullet bulletPrefab;
        [Min(1)] public int prewarm = 24;
        [Tooltip("Seconds between pairs.")]
        [Min(0.05f)] public float interval = 0.8f;
        [Min(0)] public float damage = 3f;
        [Min(0)] public float speed = 16f;
        [Tooltip("Where the right disc's blade leaves, from the ship's centre; the left one is mirrored.")]
        public Vector2 discOffset = new(1.15f, 0.25f);
        [Tooltip("Degrees each blade leans outward from straight up.")]
        [Range(0, 45)] public float outwardAngle = 6f;
    }
}
