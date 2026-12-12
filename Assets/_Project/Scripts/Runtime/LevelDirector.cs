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
            public bool FromMoon;
        }

        [Tooltip("The level played, chosen from the catalog by LevelProgress.Current when the scene starts.")]
        [SerializeField] LevelDefinition level;
        [SerializeField] LevelCatalog catalog;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] PlayerHealth player;
        [Tooltip("Raises the difficulty for an upgraded ship. Optional.")]
        [SerializeField] AdaptiveDifficulty adaptive;
        [Tooltip("Brings up the waves that start on the moon. Optional.")]
        [SerializeField] MoonLaunches moon;
        [Tooltip("Opens the planet's ports for launches, in levels that have ports. Optional.")]
        [SerializeField] PortOpenings ports;

        readonly List<Spawn> _timeline = new();
        bool _loaded;
        int _next;
        float _clearTimer, _quiet;
        // Extra enemies of a wave that all come at once follow it this far apart (seconds).
        const float ExtraGap = 0.6f;
        Action<Enemy, Vector2, int> _arrived;

        public LevelDefinition Level => level;
        public LevelCatalog Catalog => catalog;
        /// <summary>Position of the level in the catalog, from 0 (-1 for a level loaded by a test).</summary>
        public int Index => catalog != null ? catalog.IndexOf(level) : -1;
        public bool HasNextLevel => catalog != null && Index >= 0 && Index + 1 < catalog.Count;
        /// <summary>The last level (or the final boss's test): winning it plays the ending film.</summary>
        public bool IsFinale => catalog != null && catalog.Count > 0 &&
                                (Index == catalog.Count - 1 ||
                                 catalog.bossTests.Length > 0 && level == catalog.bossTests[^1]);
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
            if (moon != null) moon.Clear();
            if (ports != null) ports.Clear();
            spawner.Difficulty = adaptive != null ? adaptive.For(level) : level.difficulty;
            for (int w = 0; w < level.waves.Length; w++)
            {
                LevelDefinition.Wave wave = level.waves[w];
                // A long train needs more than the usual: enough for two of them on screen.
                spawner.Prewarm(wave.enemy, wave.count > level.prewarmPerEnemy ? wave.count * 2 : level.prewarmPerEnemy);
                // A launch leaves early, so that it joins the fight at the wave's time.
                float lead = wave.fromMoon && moon != null ? moon.Config.flightTime : 0f;
                // More enemies (owner): a share more of every wave but a boss's, following on, mirrored.
                bool boss = wave.enemy != null && wave.enemy.GetComponent<BossBrain>() != null;
                float share = level.extraEnemies >= 0f ? level.extraEnemies : spawner.Config.extraEnemies;
                int extra = boss ? 0 : Mathf.RoundToInt(wave.count * share);
                // Easy (owner 2026-12-12): only a share of the wave, thinned evenly so its shape stays.
                int total = wave.count + extra;
                int keep = boss || !GameDifficulty.IsEasy ? total
                    : Mathf.Max(1, Mathf.RoundToInt(total * spawner.Config.easyEnemies));
                bool Kept(int j) => (j + 1) * keep / total > j * keep / total;
                for (int i = 0; i < extra; i++)
                    if (Kept(wave.count + i))
                    _timeline.Add(new Spawn
                    {
                        Time = Mathf.Max(0f, wave.time - lead) + wave.interval * (wave.count + i) +
                               (wave.interval > 0f ? 0f : ExtraGap * (i + 1)),
                        Enemy = wave.enemy,
                        X = Mathf.Clamp(-(wave.x + wave.xStep * i), -1f, 1f),
                        Wave = w,
                        FromMoon = wave.fromMoon
                    });
                for (int i = 0; i < wave.count; i++)
                    if (Kept(i))
                    _timeline.Add(new Spawn
                    {
                        Time = Mathf.Max(0f, wave.time - lead) + wave.interval * i,
                        Enemy = wave.enemy,
                        X = Mathf.Clamp(wave.x + wave.xStep * i, -1f, 1f),
                        Wave = w,
                        FromMoon = wave.fromMoon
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

        /// <summary>From the moon, or from a port on the planet's ground when the level has ports.</summary>
        void LaunchFromBelow(Spawn spawn, float x)
        {
            if (level.ports == null)
                moon.Launch(spawn.Enemy, level.moonSite + Vector2.down * (level.moonDrift * Elapsed), x, spawn.Wave);
            else if (ports != null && ports.TryOpen(level, Elapsed, x, out SurfacePorts.Port port))
                moon.Launch(spawn.Enemy, port.Position, x, spawn.Wave, port.Drift, 0f);
            // No port on screen (the ports are spaced closer than a screen, so this should not happen): from the top.
            else Enter(spawn.Enemy, new Vector2(x, spawner.Config.spawnHeight), spawn.Wave);
        }

        public void Tick(float deltaTime)
        {
            if (IsComplete || player.IsDead) return;
            Elapsed += deltaTime;

            while (_next < _timeline.Count && _timeline[_next].Time <= Elapsed)
            {
                Spawn spawn = _timeline[_next++];
                float x = spawn.X * spawner.Config.spawnHalfWidth;
                if (spawn.FromMoon && moon != null) LaunchFromBelow(spawn, x);
                else Enter(spawn.Enemy, new Vector2(x, spawner.Config.spawnHeight), spawn.Wave);
            }
            if (moon != null) moon.Tick(deltaTime, _arrived ??= Enter);
            BringForward(deltaTime);

            if (_next < _timeline.Count || spawner.Alive.Count > 0 || moon != null && moon.Pending > 0) return;
            _clearTimer += deltaTime;
            if (_clearTimer < level.completeDelay) return;
            IsComplete = true;
            player.Invulnerable = true;
            Completed?.Invoke();
        }

        /// <summary>
        /// No downtime (owner): once the screen has been empty for maxQuiet seconds, every spawn still to come moves
        /// earlier so the next one comes now. The scenery keeps its own clock.
        /// </summary>
        void BringForward(float deltaTime)
        {
            bool quiet = spawner.Alive.Count == 0 && (moon == null || moon.Pending == 0) && _next < _timeline.Count;
            _quiet = quiet ? _quiet + deltaTime : 0f;
            if (_quiet < spawner.Config.maxQuiet) return;
            _quiet = 0f;
            float shift = _timeline[_next].Time - Elapsed;
            if (shift <= 0f) return;
            for (int i = _next; i < _timeline.Count; i++)
            {
                Spawn later = _timeline[i];
                later.Time -= shift;
                _timeline[i] = later;
            }
        }

        void Enter(Enemy prefab, Vector2 position, int wave)
        {
            float toughness = prefab.GetComponent<BossBrain>() == null ? level.enemyToughness : 1f;
            Enemy enemy = spawner.Spawn(prefab, position, toughness);
            Spawned?.Invoke(enemy, wave);
        }
    }
}
