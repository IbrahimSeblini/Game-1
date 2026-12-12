using UnityEngine;

namespace Game
{
    /// <summary>
    /// A share of kills drop an item of one kind where the enemy fell (PickupConfig.DropChance, owner 2026-12-12:
    /// power and wingmen items at 3% each). Those items no longer come as wave rewards (WaveRewards skips them).
    /// </summary>
    public class ItemDrops : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;
        [SerializeField] Pools pools;
        [SerializeField] PickupConfig config;
        [SerializeField] Pickup item;

        void OnEnable() => spawner.Killed += OnKilled;
        void OnDisable() => spawner.Killed -= OnKilled;

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (Random.value >= config.DropChance(item.Kind)) return;
            Pool<Pickup> pool = pools.For(item);
            pool.Get(position).Drop(pool.ReleaseAction);
        }
    }
}
