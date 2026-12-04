using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Hover Config")]
    public class HoverConfig : ScriptableObject
    {
        [Tooltip("The enemy stops at a random height between these two.")]
        public Vector2 stopHeight;
        [Tooltip("Distance over which it brakes before stopping.")]
        [Min(0.1f)] public float brakeDistance = 2f;
        [Min(0)] public float strafeAmplitude;
        [Min(0)] public float strafeFrequency;
        [Tooltip("Furthest the strafe centre may be from the middle of the screen.")]
        [Min(0)] public float maxCentreX;
        [Tooltip("Seconds it stays before leaving.")]
        [Min(0)] public float stayTime;
        [Tooltip("It leaves sideways towards the nearer edge, sinking a little.")]
        [Min(0)] public float leaveSpeed;
        [Range(0, 1)] public float leaveSink = 0.3f;
    }
}
