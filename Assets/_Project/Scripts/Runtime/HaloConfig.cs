using UnityEngine;

namespace Game
{
    /// <summary>The Halo: a ring of orbs appears round the ship, hangs, then closes in.</summary>
    [CreateAssetMenu(menuName = "Game/Halo Config")]
    public class HaloConfig : ScriptableObject
    {
        public Bullet orb;
        [Min(0)] public float firstDelay = 1.6f;
        [Tooltip("Its core glows this long before the ring appears.")]
        [Min(0)] public float warnTime = 0.6f;
        [Tooltip("The ring hangs still round the ship this long, then closes.")]
        [Min(0)] public float holdTime = 0.9f;
        [Tooltip("Between rings, divided by the level's fire rate.")]
        [Min(0)] public float pause = 3.6f;
        [Min(0.5f)] public float radius = 3.4f;
        [Tooltip("Places round the ring; the gap leaves some of them empty.")]
        [Min(3)] public int places = 16;
        [Tooltip("Empty places next to each other: the way out.")]
        [Min(1)] public int gap = 2;
        [Tooltip("How fast the orbs close in (times the level's bullet speed); they fly on through the middle and out.")]
        [Min(0)] public float closeSpeed = 3.2f;
        [Min(1)] public int damage = 1;
    }
}
