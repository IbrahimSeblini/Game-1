using UnityEngine;

namespace Game
{
    /// <summary>The Disc Laser: two beams straight up from the side discs, a special with a cooldown.</summary>
    [CreateAssetMenu(menuName = "Game/Disc Laser Config")]
    public class DiscLaserConfig : ScriptableObject
    {
        [Tooltip("Seconds the beams fire.")]
        [Min(0.1f)] public float duration = 3f;
        [Tooltip("Seconds after the beams stop before it can fire again.")]
        [Min(0)] public float cooldown = 120f;
        [Min(0.02f)] public float tickInterval = 0.1f;
        [Tooltip("Damage per tick to every enemy a beam touches.")]
        [Min(0)] public float damagePerTick = 1.5f;
        [Tooltip("Width of each beam's hit area (units).")]
        [Min(0.05f)] public float width = 0.6f;
        [Tooltip("Where the right beam starts, from the ship's centre; the left one is mirrored.")]
        public Vector2 discOffset = new(1.15f, 0.25f);
        [Tooltip("Camera shake when it fires.")]
        [Min(0)] public float shake = 0.12f;
    }
}
