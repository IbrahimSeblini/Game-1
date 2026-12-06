using UnityEngine;

namespace Game
{
    /// <summary>An Ossuary: a carrier that launches small enemies while it holds.</summary>
    [CreateAssetMenu(menuName = "Game/Launcher Config")]
    public class LauncherConfig : ScriptableObject
    {
        public Enemy launched;
        [Min(0)] public float firstDelay = 1.6f;
        [Tooltip("Between launches, divided by the level's fire rate.")]
        [Min(0.1f)] public float interval = 2.4f;
        [Tooltip("The warning orb shows this long before each launch.")]
        [Min(0)] public float telegraphTime = 0.5f;
        [Min(1)] public int perLaunch = 2;
        [Tooltip("Launched this far apart, side by side.")]
        [Min(0)] public float spacing = 1.1f;
        [Tooltip("No more launches while this many of them are alive.")]
        [Min(1)] public int maxAlive = 8;
        [Tooltip("The launch bay, below the centre.")]
        public Vector2 bay = new(0f, -0.8f);
    }
}
