using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Picks the sound for each level event; <see cref="SoundPlayer"/> plays it. Shots, the player's and the enemies', are silent (owner).</summary>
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

        float _nextHit, _nextExplosion, _nextBigExplosion, _nextDeath;
        int _lastPower = 1;
        readonly Dictionary<EnemyConfig, SoundBank.Sound> _deaths = new();
        readonly Dictionary<EnemyConfig, float> _nextOfType = new();

        void Awake()
        {
            foreach (SoundBank.Death death in bank.deaths)
                if (death.enemy != null && death.sound.clip != null) _deaths[death.enemy] = death.sound;
        }

        void OnEnable()
        {
            health.Damaged += OnPlayerHit;
            health.Died += OnPlayerDied;
            health.Blocked += OnBlocked;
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
            spawner.Hit -= OnEnemyHit;
            spawner.Killed -= OnEnemyKilled;
            director.Spawned -= OnSpawned;
            director.Completed -= OnCompleted;
            collector.Collected -= OnCollected;
            power.Changed -= OnPowerChanged;
            lance.Activated -= OnLance;
            gold.Settled -= OnGoldSettled;
        }

        void OnEnemyHit(Vector3 position) => Play(bank.enemyHit, ref _nextHit);

        void OnEnemyKilled(Vector3 position, Enemy enemy)
        {
            if (enemy.TryGetComponent(out BossBrain _)) Play(bank.bossExplosion);
            else if (enemy.Config != null && _deaths.TryGetValue(enemy.Config, out SoundBank.Sound death))
                PlayDeath(enemy, death);
            else if (bank.TryBlast(enemy.ExplosionScale, out SoundBank.Sound blast)) PlayDeath(enemy, blast);
            else if (enemy.ExplosionScale > bank.bigExplosionScale) Play(bank.bigExplosion, ref _nextBigExplosion);
            else Play(bank.enemyExplosion, ref _nextExplosion);
        }

        // The enemy's explosion, as loud as it is drawn big; each type is spaced on its own, all of them a little apart.
        void PlayDeath(Enemy enemy, SoundBank.Sound death)
        {
            float now = Time.time;
            if (now < _nextDeath) return;
            if (enemy.Config != null && _nextOfType.TryGetValue(enemy.Config, out float next) && now < next) return;
            _nextDeath = now + bank.deathGap;
            if (enemy.Config != null) _nextOfType[enemy.Config] = now + death.minInterval;
            death.volume *= bank.DeathVolume(enemy.ExplosionScale);
            Play(death);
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
