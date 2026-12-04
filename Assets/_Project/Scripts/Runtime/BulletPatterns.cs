using UnityEngine;

namespace Game
{
    /// <summary>Directions for shots fired together.</summary>
    public static class BulletPatterns
    {
        /// <summary>Bullet <paramref name="index"/> of a fan centred on <paramref name="aim"/>.</summary>
        public static Vector2 Fan(Vector2 aim, int index, int count, float spreadAngle)
        {
            if (count <= 1) return aim;
            float angle = spreadAngle * ((float)index / (count - 1) - 0.5f);
            return Quaternion.Euler(0f, 0f, angle) * aim;
        }

        /// <summary>Bullet <paramref name="index"/> of an even ring; the first points straight down, turned by <paramref name="turn"/> degrees.</summary>
        public static Vector2 Ring(int index, int count, float turn)
        {
            float angle = (-90f + turn + 360f * index / Mathf.Max(1, count)) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
