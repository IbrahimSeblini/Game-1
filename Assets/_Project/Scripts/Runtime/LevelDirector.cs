using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>Plays the level timeline and reports when the level is won.</summary>
    public class LevelDirector : MonoBehaviour
    {
        struct Spawn
        {
            public float Time;
            public Enemy Enemy;
            public float X;
            public int Wave;
        }

        [Tooltip("The level played, chosen from the catalog by LevelProgress.Current when the scene starts.")]
        [SerializeField] LevelDefinition level;
        [SerializeField] LevelCatalog catalog;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] PlayerHealth player;
        [Tooltip("Raises the difficulty for an upgraded ship. Optional.")]
        [SerializeField] AdaptiveDifficulty adaptive;

        readonly List<Spawn> _timeline = new();
        bool _loaded;
        int _next;
        float _clearTimer;

        public LevelDefinition Level => level;
        public LevelCatalog Catalog => catalog;
        /// <summary>Position of the level in the catalog, from 0 (-1 for a level loaded by a test).</summary>
        public int Index => catalog != null ? catalog.IndexOf(level) : -1;
        public bool HasNextLevel => catalog != null && Index >= 0 && Index + 1 < catalog.Count;
        public float Elapsed { get; private set; }
        /// <summary>Seconds played since the level started (it may start part-way into its timeline).</summary>
        public float Played => Elapsed - level.startTime;
        public bool IsComplete { get; private set; }
        public float Progress => level.Duration > 0f ? Mathf.Clamp01(Elapsed / level.Duration) : 1f;

        public event Action Completed;
        /// <summary>A new level definition was loaded.</summary>
        public event Action Loaded;
        /// <summary>An enemy entered the level, with the index of its wave.</summary>
        public event Action<Enemy, int> Spawned;

        // Before any Start, so everything that reads the level (scenery, titles) sees the chosen one.
        void Awake()
        {
            if (catalog != null && catalog.Count > 0) level = catalog.At(LevelProgress.Current);
        }

        void Start()
        {
            // A test may already have loaded another level.
            if (!_loaded) Load(level);
        }

        public void Load(LevelDefinition definition)
        {
            _loaded = true;
            level = definition;
            Elapsed = 0f;
            IsComplete = false;
            _next = 0;
            _clearTimer = 0f;

            _timeline.Clear();
            spawner.Difficulty = adaptive != null ? adaptive.For(level) : level.difficulty;
            for (int w = 0; w < level.waves.Length; w++)
            {
                LevelDefinition.Wave wave = level.waves[w];
                // A long train needs more than the usual: enough for two of them on screen.
                spawner.Prewarm(wave.enemy, wave.count > level.prewarmPerEnemy ? wave.count * 2 : level.prewarmPerEnemy);
                for (int i = 0; i < wave.count; i++)
                    _timeline.Add(new Spawn
                    {
                        Time = wave.time + wave.interval * i,
                        Enemy = wave.enemy,
                        X = Mathf.Clamp(wave.x + wave.xStep * i, -1f, 1f),
                        Wave = w
                    });
            }
            _timeline.Sort((a, b) => a.Time.CompareTo(b.Time));
            if (level.startTime > 0f) SkipTo(level.startTime);
            Loaded?.Invoke();
        }

        /// <summary>Jumps ahead without spawning what was skipped.</summary>
        public void SkipTo(float time)
        {
            if (!_loaded) Load(level);
            Elapsed = time;
            while (_next < _timeline.Count && _timeline[_next].Time < time) _next++;
        }

        void Update() => Tick(Time.deltaTime);

        public void Tick(float deltaTime)
        {
            if (IsComplete || player.IsDead) return;
            Elapsed += deltaTime;

            while (_next < _timeline.Count && _timeline[_next].Time <= Elapsed)
            {
                Spawn spawn = _timeline[_next++];
                var position = new Vector2(spawn.X * spawner.Config.spawnHalfWidth, spawner.Config.spawnHeight);
                Enemy enemy = spawner.Spawn(spawn.Enemy, position);
                Spawned?.Invoke(enemy, spawn.Wave);
            }

            if (_next < _timeline.Count || spawner.Alive.Count > 0) return;
            _clearTimer += deltaTime;
            if (_clearTimer < level.completeDelay) return;
            IsComplete = true;
            player.Invulnerable = true;
            Completed?.Invoke();
        }
    }
}
