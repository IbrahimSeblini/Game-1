using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Goda Clap Config")]
    public class GodaClapConfig : ScriptableObject
    {
        [Tooltip("The hands wait at the sides of the screen, this far from the middle.")]
        [Min(0)] public float sideX = 6.2f;
        [Min(0.1f)] public float gatherSpeed = 16f;
        [Tooltip("While the lane warns, the hands follow the ship's height this fast; they hold still for the lock time.")]
        [Min(0)] public float trackSpeed = 5f;
        [Min(0)] public float lockTime = 0.35f;
        [Tooltip("The lowest they come.")]
        public float lowest = -11f;
        [Min(0.1f)] public float slamSpeed = 16f;
        [Tooltip("A ship this close to a hand as they slam is hit.")]
        [Min(0)] public float hitRadius = 1f;
        [Min(1)] public int damage = 1;
        [Tooltip("Where they meet, a ring of shots bursts out.")]
        public Bullet bulletPrefab;
        [Min(0)] public int shots = 10;
        [Min(0)] public float shotSpeed = 4f;
        [Min(1)] public int shotDamage = 1;
        [Tooltip("They rest together this long before flying back.")]
        [Min(0)] public float rest = 0.3f;
        [Min(0.1f)] public float returnSpeed = 13f;
        [Tooltip("Longest wait for a free hand on each side.")]
        [Min(0)] public float waitForHands = 2f;
    }
}
