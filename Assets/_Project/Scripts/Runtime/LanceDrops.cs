using UnityEngine;

namespace Game
{
    /// <summary>
    /// A share of kills (PickupConfig.lanceDropChance, owner 2026-12-12: 3%) drop a Star Lance charge where the enemy
    /// fell; none while the Lance hasn't been bought.
    /// </summary>
    public class LanceDrops : MonoBehaviour
    {
        [SerializeField] EnemySpawner spawner;
        [SerializeField] Pools pools;
        [SerializeField] PickupConfig config;
        [SerializeField] Pickup item;
        [SerializeField] StarLance lance;

        void OnEnable() => spawner.Killed += OnKilled;
        void OnDisable() => spawner.Killed -= OnKilled;

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (!lance.Owned || Random.value >= config.lanceDropChance) return;
            Pool<Pickup> pool = pools.For(item);
            pool.Get(position).Drop(pool.ReleaseAction);
        }
    }
}
