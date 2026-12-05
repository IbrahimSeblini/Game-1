using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Rock Config")]
    public class RockConfig : ScriptableObject
    {
        [Tooltip("Random sideways speed towards the middle of the screen, between these.")]
        public Vector2 drift = new(0.2f, 1f);
        [Tooltip("Turns at a random speed up to this, in degrees per second.")]
        [Min(0)] public float spin = 40f;

        [Header("From the side")]
        [Tooltip("Enters from the side its wave position points to, at a height between sideHeight, and crosses.")]
        public bool fromSide;
        public Vector2 sideHeight = new(2f, 10f);
        [Tooltip("Horizontal distance from the middle at which it enters (just off screen).")]
        [Min(0)] public float sideEntryX = 8.8f;
        [Tooltip("Random crossing speed between these.")]
        public Vector2 sideSpeed = new(1.6f, 2.6f);
    }
}
