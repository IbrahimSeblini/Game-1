using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Comet Config")]
    public class CometConfig : ScriptableObject
    {
        [Tooltip("A burning patch is left every this many units of its dive.")]
        [Min(0.1f)] public float gap = 0.5f;
        [Tooltip("Seconds a patch burns, fading out at the end.")]
        [Min(0.1f)] public float life = 2.2f;
        [Tooltip("The size of a patch that hurts (for the autopilot's danger map).")]
        [Min(0.05f)] public float radius = 0.35f;
        [Tooltip("Patches are only left inside this half-size of the screen.")]
        public Vector2 onScreen = new(7.5f, 13.4f);
        [Tooltip("Patches made ready when the level starts, so none are made mid-level. One dive down the whole screen " +
                 "keeps about 2 * onScreen.y / gap of them burning; this covers the Comets that dive together.")]
        [Min(0)] public int prewarm = 220;
        public Ember ember;
    }
}
