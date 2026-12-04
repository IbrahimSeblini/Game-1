using UnityEngine;

namespace Game
{
    /// <summary>Explosions, hit sparks and screen shake.</summary>
    public class LevelEffects : MonoBehaviour
    {
        [SerializeField] Pools pools;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] PlayerHealth player;
        [SerializeField] CameraShake shake;
        [SerializeField] SpriteAnimation enemyExplosion;
        [SerializeField] SpriteAnimation playerExplosion;
        [SerializeField] SpriteAnimation hitSpark;
        [SerializeField] int prewarm = 12;
        [SerializeField] float hurtShake = 0.25f;
        [SerializeField] float bigKillShake = 0.18f;

        void Start()
        {
            pools.For(enemyExplosion).Prewarm(prewarm);
            pools.For(hitSpark).Prewarm(prewarm * 2);
            pools.For(playerExplosion).Prewarm(1);
        }

        void OnEnable()
        {
            spawner.Killed += OnEnemyKilled;
            spawner.Hit += OnHit;
            player.Damaged += OnPlayerHurt;
            player.Died += OnPlayerDied;
        }

        void OnDisable()
        {
            spawner.Killed -= OnEnemyKilled;
            spawner.Hit -= OnHit;
            player.Damaged -= OnPlayerHurt;
            player.Died -= OnPlayerDied;
        }

        void OnEnemyKilled(Vector3 position, Enemy enemy)
        {
            Play(enemyExplosion, position, enemy.ExplosionScale);
            if (enemy.ExplosionScale > 1.5f) shake.Shake(bigKillShake);
        }

        void OnHit(Vector3 position) => Play(hitSpark, position, 1f);

        void OnPlayerHurt() => shake.Shake(hurtShake);

        void OnPlayerDied()
        {
            Play(playerExplosion, player.transform.position, 1f);
            shake.Shake(hurtShake * 1.5f);
        }

        void Play(SpriteAnimation prefab, Vector3 position, float scale)
        {
            Pool<SpriteAnimation> pool = pools.For(prefab);
            SpriteAnimation effect = pool.Get(position);
            effect.transform.localScale = Vector3.one * scale;
            effect.Play(pool.ReleaseAction);
        }
    }
}
