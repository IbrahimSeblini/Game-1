using UnityEngine;

namespace Game
{
    /// <summary>Explosions.</summary>
    public class LevelEffects : MonoBehaviour
    {
        [SerializeField] Pools pools;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] PlayerHealth player;
        [SerializeField] SpriteAnimation enemyExplosion;
        [SerializeField] SpriteAnimation playerExplosion;
        [SerializeField] int prewarm = 12;

        void Start()
        {
            pools.For(enemyExplosion).Prewarm(prewarm);
            pools.For(playerExplosion).Prewarm(1);
        }

        void OnEnable()
        {
            spawner.Killed += OnEnemyKilled;
            player.Died += OnPlayerDied;
        }

        void OnDisable()
        {
            spawner.Killed -= OnEnemyKilled;
            player.Died -= OnPlayerDied;
        }

        void OnEnemyKilled(Vector3 position, Enemy enemy) => Play(enemyExplosion, position, enemy.ExplosionScale);

        void OnPlayerDied() => Play(playerExplosion, player.transform.position, 1f);

        void Play(SpriteAnimation prefab, Vector3 position, float scale)
        {
            Pool<SpriteAnimation> pool = pools.For(prefab);
            SpriteAnimation effect = pool.Get(position);
            effect.transform.localScale = Vector3.one * scale;
            effect.Play(pool.ReleaseAction);
        }
    }
}
