using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays the level's music: the sector's tracks one after another, each fading into the next; when a boss arrives,
    /// its own track (the intro once, then the loop for as long as the fight lasts); after the boss falls, the sector's
    /// tracks again. Big sounds can dip it for a moment (<see cref="Duck"/>). Runs on real time, so it carries on
    /// through the pause menu.
    /// </summary>
    public class LevelMusic : MonoBehaviour
    {
        [SerializeField] MusicCatalog catalog;
        [SerializeField] LevelDirector director;
        [SerializeField] EnemySpawner spawner;
        [Tooltip("Two for the sector tracks (one fades in as the other fades out), two for the boss loop.")]
        [SerializeField] AudioSource[] voices = new AudioSource[4];

        // The three channels: the two sector voices, and the boss (both its voices share one fade).
        const int SectorA = 0, SectorB = 1, Boss = 2, BossLoopA = 2, BossLoopB = 3, Channels = 3;
        readonly float[] _fade = new float[Channels];
        readonly float[] _fadeTarget = new float[Channels];
        readonly float[] _fadeSpeed = new float[Channels];
        readonly float[] _volume = new float[Channels];

        MusicCatalog.Track[] _playlist;
        int _track, _sectorVoice = SectorA;
        bool _sectorPlaying, _sectorHeard;

        MusicCatalog.BossTrack _boss;
        bool _bossPending, _bossPlaying;
        int _bossesAlive, _loopVoice;
        double _nextLoopStart;
        float _duck = 1f;

        /// <summary>The boss's track is playing (or waiting for its audio to load).</summary>
        public bool BossMusic => _bossPending || _bossPlaying;
        /// <summary>The sector track playing now, or null.</summary>
        public AudioClip SectorTrack => _sectorPlaying ? voices[_sectorVoice].clip : null;
        /// <summary>The boss track lined up or playing, or null.</summary>
        public AudioClip BossTrack => BossMusic ? _boss.track.clip : null;
        /// <summary>How far the music is dipped now (1 = not at all).</summary>
        public float DuckAmount => _duck;

        void Start()
        {
            LevelDefinition level = director.Level;
            int sector = catalog.SectorOf(director.Catalog, level);
            _playlist = catalog.TracksFor(sector);
            if (_playlist.Length > 0)
            {
                _track = catalog.FirstTrack(director.Catalog, level, _playlist.Length);
                StartSectorTrack(catalog.startFade);
            }
            PreloadBosses(level);
        }

        void OnEnable()
        {
            director.Spawned += OnSpawned;
            spawner.Killed += OnKilled;
        }

        void OnDisable()
        {
            director.Spawned -= OnSpawned;
            spawner.Killed -= OnKilled;
        }

        /// <summary>Dips the music to the catalog's duck level; it comes back up on its own.</summary>
        public void Duck() => _duck = Mathf.Min(_duck, catalog.duckLevel);

        // The level's boss tracks are loaded ahead, so the music starts the moment the boss arrives.
        void PreloadBosses(LevelDefinition level)
        {
            if (level == null) return;
            foreach (LevelDefinition.Wave wave in level.waves)
                if (wave.enemy != null && wave.enemy.TryGetComponent(out BossBrain brain) &&
                    catalog.TryBoss(brain.Config, out MusicCatalog.BossTrack track))
                    track.track.clip.LoadAudioData();
        }

        void OnSpawned(Enemy enemy, int wave)
        {
            if (!enemy.TryGetComponent(out BossBrain brain)) return;
            _bossesAlive++;
            if (BossMusic || !catalog.TryBoss(brain.Config, out _boss)) return;
            _boss.track.clip.LoadAudioData();
            _bossPending = true;
            FadeSector(0f, catalog.bossFadeIn);
        }

        void OnKilled(Vector3 position, Enemy enemy)
        {
            if (!enemy.TryGetComponent(out BossBrain _)) return;
            _bossesAlive = Mathf.Max(0, _bossesAlive - 1);
            if (_bossesAlive > 0 || !BossMusic) return;
            _bossPending = false;
            FadeTo(Boss, 0f, catalog.bossFadeOut);
            // The sector's music comes back under the victory.
            if (_playlist.Length > 0)
            {
                _track = (_track + 1) % _playlist.Length;
                StartSectorTrack(catalog.bossFadeOut);
            }
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (_bossPending && _boss.track.clip.loadState == AudioDataLoadState.Loaded) StartBossTrack();
            if (_bossPlaying && _boss.HasLoop) QueueBossLoop();
            if (_sectorPlaying && !BossMusic) NextSectorTrackWhenEnding();

            _duck = Mathf.MoveTowards(_duck, 1f, dt * (1f - catalog.duckLevel) / catalog.duckRecover);
            for (int c = 0; c < Channels; c++)
                _fade[c] = Mathf.MoveTowards(_fade[c], _fadeTarget[c], _fadeSpeed[c] * dt);
            Apply(SectorA, SectorA);
            Apply(SectorB, SectorB);
            Apply(BossLoopA, Boss);
            Apply(BossLoopB, Boss);
            if (_bossPlaying && !_bossPending && _fadeTarget[Boss] <= 0f && _fade[Boss] <= 0f) StopBoss();
        }

        void Apply(int voice, int channel)
        {
            AudioSource source = voices[voice];
            source.volume = _fade[channel] * _volume[channel] * _duck;
            if (channel != Boss && _fade[channel] <= 0f && _fadeTarget[channel] <= 0f && source.isPlaying)
                source.Stop();
        }

        void StartSectorTrack(float fadeIn)
        {
            int previous = _sectorVoice;
            _sectorVoice = _sectorPlaying ? 1 - _sectorVoice : _sectorVoice;
            if (_sectorPlaying) FadeTo(previous, 0f, fadeIn);
            MusicCatalog.Track track = _playlist[_track];
            AudioSource source = voices[_sectorVoice];
            source.Stop();
            source.clip = track.clip;
            source.loop = false;
            source.Play();
            _sectorHeard = false;
            _volume[_sectorVoice] = track.volume;
            _fade[_sectorVoice] = 0f;
            FadeTo(_sectorVoice, 1f, fadeIn);
            _sectorPlaying = true;
        }

        // Near the end of a track the next one fades in over it.
        void NextSectorTrackWhenEnding()
        {
            AudioSource source = voices[_sectorVoice];
            if (source.clip == null) return;
            // Only once it has been heard: a track still loading is not a track that has ended.
            if (source.isPlaying) _sectorHeard = true;
            bool ending = _sectorHeard &&
                          (!source.isPlaying || source.time >= source.clip.length - catalog.crossfade);
            if (!ending) return;
            _track = (_track + 1) % _playlist.Length;
            StartSectorTrack(catalog.crossfade);
        }

        void FadeSector(float target, float seconds)
        {
            FadeTo(SectorA, target, seconds);
            FadeTo(SectorB, target, seconds);
            if (target <= 0f) _sectorPlaying = false;
        }

        void FadeTo(int channel, float target, float seconds)
        {
            _fadeTarget[channel] = target;
            _fadeSpeed[channel] = seconds > 0f ? 1f / seconds : float.MaxValue;
        }

        // The intro plays to the loop's end, then the loop is lined up again and again on alternating voices.
        void StartBossTrack()
        {
            _bossPending = false;
            _bossPlaying = true;
            AudioClip clip = _boss.track.clip;
            double start = AudioSettings.dspTime + 0.05;
            AudioSource first = voices[BossLoopA];
            first.Stop();
            first.clip = clip;
            first.timeSamples = 0;
            first.loop = !_boss.HasLoop;
            first.PlayScheduled(start);
            if (_boss.HasLoop)
            {
                _nextLoopStart = start + _boss.loopEnd;
                first.SetScheduledEndTime(_nextLoopStart);
                _loopVoice = BossLoopB;
            }
            _volume[Boss] = _boss.track.volume;
            _fade[Boss] = 1f;
            FadeTo(Boss, 1f, 0f);
        }

        void QueueBossLoop()
        {
            if (AudioSettings.dspTime + catalog.scheduleAhead < _nextLoopStart) return;
            AudioClip clip = _boss.track.clip;
            double length = _boss.loopEnd - _boss.loopStart;
            AudioSource source = voices[_loopVoice];
            source.Stop();
            source.clip = clip;
            source.loop = false;
            source.timeSamples = Mathf.Clamp(Mathf.RoundToInt(_boss.loopStart * clip.frequency), 0, clip.samples - 1);
            source.PlayScheduled(_nextLoopStart);
            source.SetScheduledEndTime(_nextLoopStart + length);
            _nextLoopStart += length;
            _loopVoice = _loopVoice == BossLoopA ? BossLoopB : BossLoopA;
        }

        void StopBoss()
        {
            _bossPlaying = false;
            voices[BossLoopA].Stop();
            voices[BossLoopB].Stop();
        }
    }
}
