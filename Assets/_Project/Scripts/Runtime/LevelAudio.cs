using UnityEngine;

namespace Game
{
    /// <summary>Plays music and the sounds for level events.</summary>
    public class LevelAudio : MonoBehaviour
    {
        [SerializeField] SoundBank bank;
        [SerializeField] AudioSource effects;
        [SerializeField] AudioSource music;
        [SerializeField] PlayerWeapon weapon;
        [SerializeField] PlayerHealth player;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] LevelDirector director;
        [SerializeField] PickupCollector collector;
        [SerializeField] PowerLevel power;
        [SerializeField] StarLance lance;

        float _nextPlayerShot, _nextEnemyShot, _nextExplosion;

        void Start() => PlayMusic(bank.music);

        void PlayMusic(SoundBank.Sound sound)
        {
            if (sound.clip == null) return;
            music.clip = sound.clip;
            music.volume = sound.volume;
            music.loop = true;
            music.Play();
        }

        void OnSpawned(Enemy enemy, int wave)
        {
            if (enemy.TryGetComponent(out BossBrain _)) PlayMusic(bank.bossMusic);
        }

        void OnEnable()
        {
            weapon.Fired += OnPlayerShot;
            player.Died += OnPlayerDied;
            spawner.ShotFired += OnEnemyShot;
            spawner.Killed += OnEnemyKilled;
            director.Completed += OnCompleted;
            collector.Collected += OnCollected;
            power.Changed += OnPowerChanged;
            lance.Activated += OnLance;
            player.Blocked += OnBlocked;
            director.Spawned += OnSpawned;
        }

        void OnDisable()
        {
            weapon.Fired -= OnPlayerShot;
            player.Died -= OnPlayerDied;
            spawner.ShotFired -= OnEnemyShot;
            spawner.Killed -= OnEnemyKilled;
            director.Completed -= OnCompleted;
            collector.Collected -= OnCollected;
            power.Changed -= OnPowerChanged;
            lance.Activated -= OnLance;
            player.Blocked -= OnBlocked;
            director.Spawned -= OnSpawned;
        }

        void OnPlayerShot() => Play(bank.playerShot, ref _nextPlayerShot);
        void OnEnemyShot() => Play(bank.enemyShot, ref _nextEnemyShot);
        void OnEnemyKilled(Vector3 position, Enemy enemy) => Play(bank.enemyExplosion, ref _nextExplosion);
        void OnPlayerDied() => Play(bank.playerExplosion);
        void OnCompleted() => Play(bank.levelComplete);
        void OnCollected(PickupKind kind, bool used) => Play(bank.pickup);
        void OnLance() => Play(bank.starLance);
        void OnBlocked() => Play(bank.shieldBlock);

        int _lastPower = 1;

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
            if (sound.clip != null) effects.PlayOneShot(sound.clip, sound.volume);
        }
    }
}
