using System;
using System.Globalization;
using System.IO;
using Unity.Profiling;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Measures frame times in a build. Does nothing unless the game is started with
    /// "-perftest seconds -perfout file [-perffrom levelSeconds] [-perfuncapped] [-perfwarmup seconds] [-perfarsenal]
    /// [-perfkillboss seconds]". -perfarsenal starts at top power with wingmen (the most bullets on screen);
    /// -perfkillboss fells the boss that many seconds into the measurement, to measure it breaking apart.
    /// In the ending film (no level: the fields are left empty) it measures the film.
    /// </summary>
    public class PerfProbe : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] PlayerHealth player;
        [SerializeField] PickupCollector collector;
        [SerializeField] EnemySpawner spawner;
        [SerializeField] float warmup = 3f;

        float[] _frames;
        int _count;
        float _duration;
        float _elapsed;
        string _output;
        ProfilerRecorder _allocations;
        /// <summary>Where a slow frame's time went (those the player build offers; the others are left out).</summary>
        static readonly (ProfilerCategory category, string marker, string label)[] Parts =
        {
            (ProfilerCategory.Internal, "Main Thread", "main"),
            (ProfilerCategory.Render, "Render Thread", "render"),
            (ProfilerCategory.Internal, "Gfx.WaitForPresentOnGfxThread", "wait_gpu"),
            (ProfilerCategory.Scripts, "BehaviourUpdate", "scripts"),
            (ProfilerCategory.Physics, "Physics2D.Simulate", "physics"),
            (ProfilerCategory.Render, "PostLateUpdate.FinishFrameRendering", "draw")
        };
        ProfilerRecorder[] _parts;
        long _allocatedBytes;
        float _worst, _worstAt;
        float _killAt = -1f;
        bool _felling;

        /// <summary>A frame-time run plays a fresh ship and must not change the player's saved game.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void LeaveTheSavedGameAlone()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-perftest") >= 0)
                Profile.Store = new TransientProfileStore();
        }

        void Awake()
        {
            string[] args = Environment.GetCommandLineArgs();
            _output = Value(args, "-perfout");
            if (_output == null || !float.TryParse(Value(args, "-perftest"), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out _duration))
            {
                enabled = false;
                return;
            }
            // Before the first focus message: a window that starts without focus would otherwise pause the game.
            Application.runInBackground = true;
        }

        void Start()
        {
            string[] args = Environment.GetCommandLineArgs();
            if (player != null) player.Invulnerable = true;
            if (director != null &&
                float.TryParse(Value(args, "-perffrom"), NumberStyles.Float, CultureInfo.InvariantCulture, out float from))
                director.SkipTo(from);
            if (float.TryParse(Value(args, "-perfkillboss"), NumberStyles.Float, CultureInfo.InvariantCulture, out float kill))
                _killAt = kill;
            if (Array.IndexOf(args, "-perfuncapped") >= 0)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            if (player != null && Array.IndexOf(args, "-perfarsenal") >= 0)
            {
                var power = player.GetComponent<PowerLevel>();
                while (!power.IsMax) collector.Collect(PickupKind.Power);
                collector.Collect(PickupKind.Wingmen);
            }
            if (float.TryParse(Value(args, "-perfwarmup"), NumberStyles.Float, CultureInfo.InvariantCulture, out float wait))
                warmup = wait;

            _frames = new float[200000];
            _allocations = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            _parts = new ProfilerRecorder[Parts.Length];
            for (int i = 0; i < Parts.Length; i++) _parts[i] = ProfilerRecorder.StartNew(Parts[i].category, Parts[i].marker);
        }

        static string Value(string[] args, string name)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < warmup) return;
            float ms = Time.unscaledDeltaTime * 1000f;
            if (ms > _worst)
            {
                _worst = ms;
                _worstAt = _elapsed - warmup;
            }
            if (_count < _frames.Length) _frames[_count++] = ms;
            if (_allocations.Valid) _allocatedBytes += _allocations.LastValue;
            NoteSpike(ms);
            FellTheBoss();
            if (_elapsed < warmup + _duration) return;

            Write();
            enabled = false;
            Application.Quit();
        }

        /// <summary>From -perfkillboss on, the boss is hit hard each frame until it falls (its phases may hold it up).</summary>
        void FellTheBoss()
        {
            if (spawner == null || _killAt < 0f || _elapsed - warmup < _killAt) return;
            foreach (Enemy enemy in spawner.Alive)
            {
                if (!enemy.TryGetComponent(out BossBrain _)) continue;
                _felling = true;
                enemy.TakeDamage(enemy.MaxHitPoints, enemy.transform.position);
                return; // the list changes when it falls
            }
            // None left: felled (or none came).
            if (_felling) _killAt = -1f;
        }

        // Slow frames, with what changed over the last two frames: objects the pools had to create, garbage collections.
        readonly System.Text.StringBuilder _spikes = new();
        int _spikeCount, _lastCreated, _prevCreated, _lastGc, _prevGc, _createdAtStart = -1;

        void NoteSpike(float ms)
        {
            int created = PoolStats.Instantiated, gc = GC.CollectionCount(0);
            if (_createdAtStart < 0)
            {
                _prevCreated = _lastCreated = _createdAtStart = created;
                _prevGc = _lastGc = gc;
            }
            if (ms > 20f && _spikeCount < 20)
            {
                _spikeCount++;
                _spikes.AppendFormat(CultureInfo.InvariantCulture,
                    "spike: at={0:F2}s level_time={1:F1}s ms={2:F1} pool_new={3} gc={4} alive={5}\n",
                    _elapsed - warmup, director != null ? director.Elapsed : _elapsed, ms, created - _prevCreated,
                    gc - _prevGc, spawner != null ? spawner.Alive.Count : 0);
                _spikes.Length--; // the line break: the frame's parts follow
                for (int i = 0; i < _parts.Length; i++)
                    if (_parts[i].Valid)
                        _spikes.AppendFormat(CultureInfo.InvariantCulture, " {0}={1:F1}", Parts[i].label,
                            _parts[i].LastValue / 1e6);
                _spikes.Append('\n');
            }
            _prevCreated = _lastCreated;
            _lastCreated = created;
            _prevGc = _lastGc;
            _lastGc = gc;
        }

        void Write()
        {
            Array.Sort(_frames, 0, _count);
            double total = 0;
            int slow = 0;
            double refresh = Screen.currentResolution.refreshRateRatio.value;
            // A frame that takes over one and a half refreshes has missed one.
            float budget = (float)(1500.0 / refresh);
            for (int i = 0; i < _count; i++)
            {
                total += _frames[i];
                if (_frames[i] > budget) slow++;
            }

            File.WriteAllText(_output, string.Format(CultureInfo.InvariantCulture,
                "resolution={0}x{1}\nrefresh_hz={10:F1}\nframes={2}\naverage_fps={3:F1}\naverage_ms={4:F2}\n" +
                "p99_ms={5:F2}\nworst_ms={6:F2}\nworst_at_s={9:F2}\nmissed_refreshes={7}\ngc_bytes_per_frame={8}\n" +
                "level={11}\nlevel_time_s={12:F1}\nenemies_alive={13}\nboss_health={14}\n",
                Screen.width, Screen.height, _count, 1000.0 * _count / total, total / _count,
                _frames[(int)((_count - 1) * 0.99f)], _frames[_count - 1], slow,
                _allocations.Valid ? (_allocatedBytes / _count).ToString() : "unavailable", _worstAt, refresh,
                director != null ? director.Level.title : "ending film", director != null ? director.Elapsed : _elapsed,
                spawner != null ? spawner.Alive.Count : 0, BossHealth()) +
                $"pool_new_during_test={PoolStats.Instantiated - _createdAtStart}\n" + _spikes);
        }

        string BossHealth()
        {
            if (spawner == null) return "none";
            foreach (Enemy enemy in spawner.Alive)
                if (enemy.TryGetComponent(out BossBrain boss)) return boss.Health01.ToString("F2", CultureInfo.InvariantCulture);
            return "none";
        }

        void OnDestroy()
        {
            _allocations.Dispose();
            if (_parts == null) return;
            foreach (ProfilerRecorder part in _parts) part.Dispose();
        }
    }
}
