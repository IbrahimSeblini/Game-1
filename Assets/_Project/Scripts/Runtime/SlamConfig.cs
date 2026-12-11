using UnityEngine;

namespace Game
{
    /// <summary>The Thunder Hog's Shockwave Slam.</summary>
    [CreateAssetMenu(menuName = "Game/Plane Specials/Slam")]
    public class SlamConfig : ScriptableObject
    {
        [Tooltip("World units: enemies and enemy shots this close are hit.")]
        [Min(0.5f)] public float radius = 5f;
        [Tooltip("Damage to each enemy in the ring (the gun's damage upgrades apply).")]
        [Min(0f)] public float damage = 12f;
        [Min(0f)] public float cooldown = 12f;
        [Tooltip("Seconds the ring takes to spread out; it wipes enemy shots as it goes.")]
        [Min(0.05f)] public float ringTime = 0.35f;
        [Min(0f)] public float shake = 0.25f;
    }
}
