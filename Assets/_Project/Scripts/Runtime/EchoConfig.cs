using UnityEngine;

namespace Game
{
    /// <summary>The Echo: it flies the ship's own path, a moment behind it.</summary>
    [CreateAssetMenu(menuName = "Game/Echo Config")]
    public class EchoConfig : ScriptableObject
    {
        [Tooltip("How far behind the ship it follows, in seconds of the ship's path.")]
        [Min(0.1f)] public float delay = 1.5f;
        [Tooltip("Its top speed along the path (it cuts corners when the ship flies faster).")]
        [Min(0)] public float speed = 7f;
        [Tooltip("It follows this long, then drops away down the screen.")]
        [Min(0)] public float followTime = 9f;
        [Min(0)] public float leaveSpeed = 6f;
        [Tooltip("The path is remembered every this many seconds.")]
        [Min(0.01f)] public float sampleGap = 0.05f;
        [Tooltip("Degrees a second it turns to face the way it flies.")]
        [Min(0)] public float faceRate = 360f;
    }
}
