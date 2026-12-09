using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Crane Config")]
    public class CraneConfig : ScriptableObject
    {
        [Tooltip("The arm's angle (degrees from pointing straight at the middle of the screen) at each end of its swing.")]
        public float swingFrom = -50f;
        public float swingTo = 50f;
        [Tooltip("Seconds for one full swing there and back (divided by the level's fire rate).")]
        [Min(0.5f)] public float period = 6f;
        [Tooltip("How far the arm reaches from the crane, in units.")]
        [Min(0.5f)] public float length = 7.5f;
        [Tooltip("Half the arm's thickness, in units.")]
        [Min(0.05f)] public float halfWidth = 0.35f;
        [Tooltip("Seconds to unfold the girder once it holds at the edge, and to fold it before it leaves.")]
        [Min(0.05f)] public float extendTime = 0.6f;
        [Tooltip("Where the girder hangs from: the boom's tip, from the crane's middle (x towards the screen's middle).")]
        public Vector2 boomTip = new(0.7f, 0.75f);
    }
}
