using UnityEngine;

namespace Game
{
    /// <summary>The fleets fleeing the throne world in the ending: which ships, how many and how they fly.</summary>
    [CreateAssetMenu(menuName = "Game/Fleet Config")]
    public class FleetConfig : ScriptableObject
    {
        [Tooltip("The ships' pictures (they face down, as when they attack: they are turned round to flee).")]
        public Sprite[] ships = System.Array.Empty<Sprite>();
        [Min(1)] public int count = 54;
        [Tooltip("They lift off across this half-width (world units).")]
        [Min(0)] public float halfWidth = 6.5f;
        [Tooltip("Lift-off height, and how far above it some start.")]
        public float launchY = -2f;
        [Min(0)] public float launchSpread = 2.5f;
        [Min(0)] public float minSpeed = 2.5f;
        [Min(0)] public float maxSpeed = 6f;
        [Tooltip("Speed gained each second: they run faster and faster.")]
        [Min(0)] public float acceleration = 3.5f;
        [Tooltip("Size when they lift off (far away below), growing to endScale as they climb towards the camera.")]
        [Min(0)] public float startScale = 0.25f;
        [Min(0)] public float endScale = 0.65f;
        [Min(0.01f)] public float growTime = 2.2f;
        [Tooltip("Most a ship leans off straight up (degrees).")]
        [Min(0)] public float maxLean = 14f;
        [Tooltip("Gone above this height.")]
        public float exitY = 15f;
    }
}
