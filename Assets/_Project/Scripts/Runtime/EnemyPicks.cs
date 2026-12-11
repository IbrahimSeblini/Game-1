using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Choosing enemies to chase (the Hive's drones, the Prism's shards).</summary>
    public static class EnemyPicks
    {
        static readonly List<Enemy> Sorted = new();

        /// <summary>Enemies on screen within <paramref name="area"/> (half sizes), nearest to <paramref name="from"/> first.</summary>
        public static List<Enemy> OnScreen(IReadOnlyList<Enemy> alive, Vector3 from, Vector2 area)
        {
            Sorted.Clear();
            foreach (Enemy enemy in alive)
            {
                if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.Defeated) continue;
                Vector3 p = enemy.transform.position;
                if (Mathf.Abs(p.x) > area.x || Mathf.Abs(p.y) > area.y) continue;
                Sorted.Add(enemy);
            }
            Sorted.Sort((a, b) => (a.transform.position - from).sqrMagnitude
                .CompareTo((b.transform.position - from).sqrMagnitude));
            return Sorted;
        }

        /// <summary>
        /// A target for shot <paramref name="index"/> of a volley: a different enemy for each shot while there are
        /// enough, nearest first, then round again. Null when there are none.
        /// </summary>
        public static Enemy Spread(List<Enemy> sorted, int index) => sorted.Count == 0 ? null : sorted[index % sorted.Count];

        /// <summary>
        /// The enemy with the most health left within <paramref name="range"/> and on screen (inside
        /// <paramref name="area"/>, half sizes), or null.
        /// </summary>
        public static Enemy Toughest(IReadOnlyList<Enemy> alive, Vector3 from, float range, Vector2 area)
        {
            Enemy best = null;
            float range2 = range * range;
            foreach (Enemy enemy in alive)
            {
                if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.Defeated) continue;
                Vector3 p = enemy.transform.position;
                if (Mathf.Abs(p.x) > area.x || Mathf.Abs(p.y) > area.y) continue;
                if ((p - from).sqrMagnitude > range2) continue;
                if (best == null || enemy.HitPoints > best.HitPoints) best = enemy;
            }
            return best;
        }

        /// <summary>The nearest enemy within <paramref name="range"/> that is not in <paramref name="taken"/>, or null.</summary>
        public static Enemy NearestFree(IReadOnlyList<Enemy> alive, Vector3 from, float range, ICollection<Enemy> taken)
        {
            Enemy best = null;
            float bestDistance = range * range;
            foreach (Enemy enemy in alive)
            {
                if (enemy == null || !enemy.gameObject.activeInHierarchy || enemy.Defeated || taken.Contains(enemy)) continue;
                float d = (enemy.transform.position - from).sqrMagnitude;
                if (d > bestDistance) continue;
                bestDistance = d;
                best = enemy;
            }
            return best;
        }
    }
}
