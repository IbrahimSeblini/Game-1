using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Revenant Config")]
    public class RevenantConfig : ScriptableObject
    {
        [Tooltip("Seconds the ghost takes to fade in. It cannot be hit and does not hurt until it is fully there.")]
        [Min(0.01f)] public float fadeTime = 0.6f;
        [Tooltip("How see-through the ghost stays once it is there (1: solid).")]
        [Range(0.1f, 1f)] public float ghostAlpha = 0.8f;
    }
}
