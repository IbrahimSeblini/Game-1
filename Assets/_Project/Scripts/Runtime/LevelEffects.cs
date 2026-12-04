using System.Collections;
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
        [SerializeField] PickupCollector collector;
        [SerializeField] Wingmen wingmen;
        [SerializeField] SpriteAnimation enemyExplosion;
        [SerializeField] SpriteAnimation playerExplosion;
        [SerializeField] SpriteAnimation hitSpark;
        [SerializeField] int prewarm = 24;
        [SerializeField] float hurtShake = 0.25f;
        [SerializeField] float bigKillShake = 0.18f;
        [Header("Boss defeat: a chain of blasts over its body, then one huge one")]
        [SerializeField] int bossBlasts = 12;
        [SerializeField] float bossBlastTime = 1.4f;
        [SerializeField] float bossBlastRadius = 2.4f;
        [SerializeField] float bossFinalScale = 2.6f;
        [SerializeField] float bossShake = 0.6f;

        void Start()
        {
            pools.For(enemyExplosion).Prewarm(prewarm);
            pools.For(hitSpark).Prewarm(prewarm * 2);
            pools.For(playerExplosion).Prewarm(2);
        }

        void OnEnable()
        {
            spawner.Killed += OnEnemyKilled;
            spawner.Hit += OnHit;
            player.Damaged += OnPlayerHurt;
            player.Died += OnPlayerDied;
            collector.Collected += OnCollected;
            wingmen.Changed += OnWingmenChanged;
        }

        void OnDisable()
        {
            spawner.Killed -= OnEnemyKilled;
            spawner.Hit -= OnHit;
            player.Damaged -= OnPlayerHurt;
            player.Died -= OnPlayerDied;
            collector.Collected -= OnCollected;
            wingmen.Changed -= OnWingmenChanged;
        }

        void OnEnemyKilled(Vector3 position, Enemy enemy)
        {
            Play(enemyExplosion, position, enemy.ExplosionScale);
            if (enemy.ExplosionScale > 1.5f) shake.Shake(bigKillShake);
            if (enemy.TryGetComponent(out BossBrain _)) StartCoroutine(BossBlasts(position));
        }

        IEnumerator BossBlasts(Vector3 centre)
        {
            float gap = bossBlastTime / bossBlasts;
            for (int i = 0; i < bossBlasts; i++)
            {
                Play(enemyExplosion, centre + (Vector3)(Random.insideUnitCircle * bossBlastRadius), Random.Range(1f, 2.2f));
                shake.Shake(bigKillShake);
                for (float t = 0f; t < gap; t += Time.deltaTime) yield return null;
            }
            Play(playerExplosion, centre, bossFinalScale);
            shake.Shake(bossShake);
        }

        void OnHit(Vector3 position) => Play(hitSpark, position, 1f);

        void OnPlayerHurt() => shake.Shake(hurtShake);

        void OnCollected(PickupKind kind, bool used) => Play(hitSpark, player.transform.position, 2f);

        // A burst where each wingman appears or leaves.
        void OnWingmenChanged(bool joined)
        {
            for (int i = 0; i < wingmen.Count; i++)
                Play(joined ? hitSpark : enemyExplosion, wingmen.PositionOf(i), joined ? 1.5f : 0.5f);
        }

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
