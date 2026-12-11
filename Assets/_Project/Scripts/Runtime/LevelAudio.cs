using UnityEngine;

namespace Game
{
    /// <summary>Picks the sound for each level event; <see cref="SoundPlayer"/> plays it. The player's shots are silent (owner).</summary>
    public class LevelAudio : MonoBehaviour
    {
        [SerializeField] SoundBank bank;
        [SerializeField] SoundPlayer player;
        [SerializeField] LevelMusic music;
        [SerializeField] PlayerHealth health;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] LevelDirector director;
        [SerializeField] PickupCollector collector;
        [SerializeField] PowerLevel power;
        [SerializeField] StarLance lance;
        [SerializeField] LevelGold gold;

        float _nextEnemyShot, _nextHit, _nextExplosion, _nextBigExplosion;
        int _lastPower = 1;

        void OnEnable()
        {
            health.Damaged += OnPlayerHit;
            health.Died += OnPlayerDied;
            health.Blocked += OnBlocked;
            spawner.ShotFired += OnEnemyShot;
            spawner.Hit += OnEnemyHit;
            spawner.Killed += OnEnemyKilled;
            director.Spawned += OnSpawned;
            director.Completed += OnCompleted;
            collector.Collected += OnCollected;
            power.Changed += OnPowerChanged;
            lance.Activated += OnLance;
            gold.Settled += OnGoldSettled;
        }

        void OnDisable()
        {
            health.Damaged -= OnPlayerHit;
            health.Died -= OnPlayerDied;
            health.Blocked -= OnBlocked;
            spawner.ShotFired -= OnEnemyShot;
            spawner.Hit -= OnEnemyHit;
            spawner.Killed -= OnEnemyKilled;
            director.Spawned -= OnSpawned;
            director.Completed -= OnCompleted;
            collector.Collected -= OnCollected;
            power.Changed -= OnPowerChanged;
            lance.Activated -= OnLance;
            gold.Settled -= OnGoldSettled;
        }

        void OnEnemyShot() => Play(bank.enemyShot, ref _nextEnemyShot);
        void OnEnemyHit(Vector3 position) => Play(bank.enemyHit, ref _nextHit);

        void OnEnemyKilled(Vector3 position, Enemy enemy)
        {
            if (enemy.TryGetComponent(out BossBrain _)) Play(bank.bossExplosion);
            else if (enemy.ExplosionScale > bank.bigExplosionScale) Play(bank.bigExplosion, ref _nextBigExplosion);
            else Play(bank.enemyExplosion, ref _nextExplosion);
        }

        void OnSpawned(Enemy enemy, int wave)
        {
            if (enemy.TryGetComponent(out BossBrain _)) Play(bank.bossWarning);
        }

        void OnPlayerHit() => Play(bank.playerHit);
        void OnPlayerDied() => Play(bank.playerExplosion);
        void OnBlocked() => Play(bank.shieldBlock);
        void OnCompleted() => Play(bank.levelComplete);
        void OnCollected(PickupKind kind, bool used) => Play(bank.pickup);
        void OnLance() => Play(bank.starLance);

        void OnGoldSettled()
        {
            if (gold.WinBonus > 0) Play(bank.gold);
        }

        void OnPowerChanged(int level)
        {
            if (level < _lastPower) Play(bank.powerDown);
            _lastPower = level;
        }

        void Play(SoundBank.Sound sound, ref float next)
        {
            if (Time.time < next) return;
            next = Time.time + sound.minInterval;
            Play(sound);
        }

        void Play(SoundBank.Sound sound)
        {
            if (sound.clip == null) return;
            player.Play(sound);
            if (sound.ducksMusic && music != null) music.Duck();
        }
    }
}
