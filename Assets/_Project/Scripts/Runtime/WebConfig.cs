using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Web Config")]
    public class WebConfig : ScriptableObject
    {
        public WebStrand strandPrefab;
        [Tooltip("Seconds a strand stays once its Weaver is gone (or has left the screen).")]
        [Min(0)] public float lingerTime = 5f;
        [Tooltip("Seconds it takes to fade away at the end.")]
        [Min(0.01f)] public float fadeTime = 1f;
        [Tooltip("Half the thickness that catches the ship (world units).")]
        [Min(0)] public float halfWidth = 0.35f;
        [Tooltip("The ship's speed while caught (1: full speed).")]
        [Range(0.1f, 1f)] public float slowFactor = 0.5f;
        [Tooltip("Seconds the ship stays slowed after it last touched a strand.")]
        [Min(0)] public float slowTime = 1f;
    }
}
