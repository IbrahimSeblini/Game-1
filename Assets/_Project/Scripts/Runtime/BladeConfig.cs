using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Blade Config")]
    public class BladeConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1f;
        [Tooltip("The blades glow this long before they are thrown.")]
        [Min(0)] public float warnTime = 0.7f;
        [Tooltip("Seconds for a blade to fly out to where the ship was and back.")]
        [Min(0.2f)] public float flightTime = 2.4f;
        [Tooltip("How wide each blade's loop swings out to the side, in units.")]
        [Min(0)] public float swing = 2.6f;
        [Tooltip("It throws at where the ship is, but never further than this.")]
        [Min(1)] public float maxReach = 13f;
        [Tooltip("Seconds between throws (divided by the level's fire rate).")]
        [Min(0)] public float pause = 2.4f;
        [Tooltip("Degrees a second the blades turn while flying.")]
        public float spin = 900f;
        [Tooltip("Hurting radius of a blade, in units.")]
        [Min(0.05f)] public float radius = 0.35f;
    }
}
