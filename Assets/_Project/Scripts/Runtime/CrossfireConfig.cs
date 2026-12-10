using UnityEngine;

namespace Game
{
    /// <summary>The Crossfire: two beams through it in an X that turn while they fire.</summary>
    [CreateAssetMenu(menuName = "Game/Crossfire Config")]
    public class CrossfireConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 1.4f;
        [Tooltip("The X shows faintly where it will light this long before it fires.")]
        [Min(0)] public float warnTime = 1f;
        [Min(0)] public float fireTime = 2.6f;
        [Tooltip("Between volleys, divided by the level's fire rate.")]
        [Min(0)] public float pause = 2.8f;
        [Tooltip("How far each of the four arms reaches from its middle.")]
        [Min(0)] public float length = 7f;
        [Min(0)] public float halfWidth = 0.24f;
        [Tooltip("How far the X turns while it fires, in degrees.")]
        public float turn = 70f;
        [Tooltip("The arm nearest the ship starts this many degrees behind it, so the sweep comes through the ship.")]
        public float lead = 22f;
    }
}
