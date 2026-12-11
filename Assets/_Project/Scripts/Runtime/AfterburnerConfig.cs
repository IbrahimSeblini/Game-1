using UnityEngine;

namespace Game
{
    /// <summary>The Red Comet's Afterburner dash.</summary>
    [CreateAssetMenu(menuName = "Game/Plane Specials/Afterburner")]
    public class AfterburnerConfig : ScriptableObject
    {
        [Tooltip("World units covered by one dash.")]
        [Min(0.1f)] public float distance = 5f;
        [Tooltip("Seconds the dash takes; the ship can't be hit meanwhile.")]
        [Min(0.02f)] public float duration = 0.2f;
        [Min(0f)] public float cooldown = 4f;
        [Tooltip("Damage to each enemy it passes through (the gun's damage upgrades apply).")]
        [Min(0f)] public float damage = 10f;
        [Tooltip("How close an enemy must be to the dashing ship to be struck.")]
        [Min(0.1f)] public float hitRadius = 0.9f;
        [Tooltip("Slower than this (units a second) and the dash goes straight up.")]
        [Min(0f)] public float minimumSpeed = 0.5f;
        [Tooltip("Seconds an afterimage takes to fade.")]
        [Min(0.05f)] public float afterimageLife = 0.3f;
        [Range(0f, 1f)] public float afterimageAlpha = 0.6f;
        [Tooltip("Seconds the guns fire faster after a dash, with the Slipstream upgrade.")]
        [Min(0f)] public float slipstreamTime = 2f;
    }
}
