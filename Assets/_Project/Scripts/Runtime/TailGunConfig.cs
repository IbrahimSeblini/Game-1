using UnityEngine;
using UnityEngine.Serialization;

namespace Game
{
    /// <summary>The tail wing's seeker missiles: one from each wing tip, homing on the nearest enemy.</summary>
    [CreateAssetMenu(menuName = "Game/Tail Gun Config")]
    public class TailGunConfig : ScriptableObject
    {
        public Bullet missilePrefab;
        [Min(1)] public int prewarm = 16;
        [Tooltip("Seconds between pairs.")]
        [Min(0.05f)] public float interval = 1.2f;
        [Min(0)] public float damage = 2f;
        [Min(0)] public float speed = 11f;
        [Tooltip("Degrees per second a missile can turn towards its target.")]
        [Min(0)] public float turnRate = 240f;
        [Tooltip("Where the right wing tip's missile leaves, from the ship's centre; the left one is mirrored.")]
        [FormerlySerializedAs("podOffset")] public Vector2 tipOffset = new(0.88f, -1.2f);
        [Tooltip("Degrees outward from straight up at launch, so the pair splits before turning.")]
        [Range(0, 90)] public float launchAngle = 35f;
        [Tooltip("Only enemies at least this far above the ship's tail are chased (units; negative reaches behind).")]
        public float minAhead = -1f;
        [Tooltip("Half-size of the area (centred on the screen) in which enemies are chased.")]
        public Vector2 chaseArea = new(7.5f, 13.3f);
    }
}
