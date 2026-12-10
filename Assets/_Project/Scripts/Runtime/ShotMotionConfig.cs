using UnityEngine;

namespace Game
{
    /// <summary>How a special shot moves after it is fired: speeding up (a Hurler's shell) or weaving (a Serpent's stream).</summary>
    [CreateAssetMenu(menuName = "Game/Shot Motion Config")]
    public class ShotMotionConfig : ScriptableObject
    {
        [Header("Speeding up (AcceleratingShot)")]
        [Tooltip("Its speed grows by this share every second (compounding).")]
        [Min(0)] public float growth = 1.1f;
        [Tooltip("It stops speeding up at this many times its launch speed.")]
        [Min(1)] public float maxFactor = 3f;

        [Header("Weaving (WavyShot)")]
        [Tooltip("How far it swings to each side of its line, in units.")]
        [Min(0)] public float amplitude = 0.8f;
        [Tooltip("Swings a second.")]
        [Min(0)] public float frequency = 1.2f;

        [Header("Bending down (BendingShot)")]
        [Tooltip("How fast it falls ever faster, units a second each second: fired out sideways, it bends down.")]
        [Min(0)] public float gravity = 3f;
        [Tooltip("It falls no faster than this, units a second.")]
        [Min(0)] public float maxFall = 7f;
    }
}
