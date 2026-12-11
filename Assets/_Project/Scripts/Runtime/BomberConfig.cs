using UnityEngine;

namespace Game
{
    /// <summary>The bomber squad: each dives into the toughest enemy near it and explodes; a new one flies back in.</summary>
    [CreateAssetMenu(menuName = "Game/Wingmen/Bomber")]
    public class BomberConfig : ScriptableObject
    {
        public Vector2[] offsets = { new(-1.7f, -0.9f), new(1.7f, -0.9f) };
        [Min(0.1f)] public float followSharpness = 8f;
        [Tooltip("Seconds after joining before the first dive.")]
        [Min(0f)] public float firstDelay = 1f;
        [Tooltip("Seconds the right bomber waits after the left, so they don't dive together.")]
        [Min(0f)] public float stagger = 1.5f;
        [Tooltip("It only dives at enemies this close.")]
        [Min(1f)] public float reach = 12f;
        [Tooltip("Half the screen it looks in, so it never dives at an enemy out of sight.")]
        public Vector2 targetArea = new(8.4f, 9.5f);
        [Min(1f)] public float diveSpeed = 16f;
        [Tooltip("Degrees a second it can turn while diving.")]
        [Min(1f)] public float turnRate = 540f;
        [Tooltip("Closer than this it heads straight in, so it never circles its target.")]
        [Min(0f)] public float lockOnDistance = 2.5f;
        [Tooltip("It explodes this close to its target.")]
        [Min(0.05f)] public float hitDistance = 0.45f;
        [Tooltip("A dive that lasts longer than this ends in an explosion where it is.")]
        [Min(0.1f)] public float maxDiveTime = 1.6f;
        [Tooltip("To every enemy in the explosion (more with the Wingman guns upgrade).")]
        [Min(0f)] public float blastDamage = 24f;
        [Min(0.1f)] public float blastRadius = 1.8f;
        [Tooltip("Size of the explosion picture.")]
        [Min(0.1f)] public float effectScale = 1.4f;
        [Tooltip("Seconds before a new bomber flies in (less with the Rapid wingmen upgrade).")]
        [Min(0.1f)] public float returnTime = 6f;
        [Tooltip("Seconds after flying back in before it can dive again.")]
        [Min(0f)] public float readyDelay = 1f;
        [Tooltip("The new bomber flies in from this far below its place.")]
        [Min(0f)] public float returnDrop = 3f;
    }
}
