using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Mirage Config")]
    public class MirageConfig : ScriptableObject
    {
        [Tooltip("Distance between the Mirage and its copies, side by side.")]
        [Min(0)] public float spacing = 2.4f;
        [Tooltip("How see-through the copies are, at most (they flicker below it).")]
        [Range(0f, 1f)] public float copyAlpha = 0.75f;
        [Tooltip("How much the copies flicker.")]
        [Range(0f, 1f)] public float flicker = 0.25f;
        [Min(0)] public float flickerSpeed = 7f;
    }
}
