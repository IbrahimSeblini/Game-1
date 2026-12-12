using UnityEngine;

namespace Game
{
    /// <summary>
    /// A share of kills (PickupConfig.powerDropChance, owner 2026-12-12: 3%) drop a weapon power item where the enemy
    /// fell. Power items no longer come as wave rewards (WaveRewards skips them).
    /// </summary>
    public class PowerDrops : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;
        [SerializeField] Pools pools;
        [SerializeField] PickupConfig config;
        [SerializeField] Pickup item;

        void OnEnable() => spawner.Killed += OnKilled;
        void OnDisable() => spawner.Killed -= OnKilled;

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (Random.value >= config.powerDropChance) return;
            Pool<Pickup> pool = pools.For(item);
            pool.Get(position).Drop(pool.ReleaseAction);
        }
    }
}
