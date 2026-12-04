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

        float _nextPlayerShot, _nextEnemyShot, _nextExplosion;

        void Start()
        {
            if (bank.music.clip == null) return;
            music.clip = bank.music.clip;
            music.volume = bank.music.volume;
            music.loop = true;
            music.Play();
        }

        void OnEnable()
        {
            weapon.Fired += OnPlayerShot;
            player.Died += OnPlayerDied;
            spawner.ShotFired += OnEnemyShot;
            spawner.Killed += OnEnemyKilled;
            director.Completed += OnCompleted;
        }

        void OnDisable()
        {
            weapon.Fired -= OnPlayerShot;
            player.Died -= OnPlayerDied;
            spawner.ShotFired -= OnEnemyShot;
            spawner.Killed -= OnEnemyKilled;
            director.Completed -= OnCompleted;
        }

        void OnPlayerShot() => Play(bank.playerShot, ref _nextPlayerShot);
        void OnEnemyShot() => Play(bank.enemyShot, ref _nextEnemyShot);
        void OnEnemyKilled(Vector3 position, Enemy enemy) => Play(bank.enemyExplosion, ref _nextExplosion);
        void OnPlayerDied() => Play(bank.playerExplosion);
        void OnCompleted() => Play(bank.levelComplete);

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
