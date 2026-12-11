using System;
using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Weapon Config")]
    public class WeaponConfig : ScriptableObject
    {
        /// <summary>Where one bullet leaves the ship, and its angle from straight ahead (degrees, positive = right).</summary>
        [Serializable]
        public struct Barrel
        {
            public Vector2 offset;
            public float angle;
        }

        /// <summary>The bullets fired together at one power level.</summary>
        [Serializable]
        public struct Stage
        {
            public Barrel[] barrels;
        }

        [Min(0.01f)] public float shotsPerSecond;
        [Min(0)] public float bulletSpeed;
        [Min(1)] public int damage;
        public float muzzleOffset;
        public Bullet bulletPrefab;
        [Tooltip("Enemies each bullet goes through before it stops (0 = stops at the first).")]
        [Min(0)] public int pierce;
        [Tooltip("Distance a bullet flies before it fades (0 = to the edge of the screen).")]
        [Min(0)] public float range;
        [Min(0)] public int prewarm;
        [Tooltip("One entry per power level, weakest first.")]
        public Stage[] stages;
        [Tooltip("Power levels open without the Overdrive upgrade; the stages after them need it.")]
        [Min(1)] public int standardLevels = 5;
        [Tooltip("Damage of a critical shot (Critical shots upgrade), as a multiple of a normal one.")]
        [Min(1)] public float criticalMultiplier = 2f;

        /// <summary>The most power levels there are, with every Overdrive level bought.</summary>
        public int MaxLevel => Mathf.Max(1, stages?.Length ?? 0);

        /// <summary>Bullet direction for a barrel: straight up turned by its angle.</summary>
        public static Vector2 Direction(float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
        }
    }
}
