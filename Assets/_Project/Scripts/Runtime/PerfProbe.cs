using System;
using System.Globalization;
using System.IO;
using Unity.Profiling;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Measures frame times in a build. Does nothing unless the game is started with
    /// "-perftest seconds -perfout file [-perffrom levelSeconds] [-perfuncapped] [-perfwarmup seconds] [-perfarsenal]".
    /// -perfarsenal starts at top power with wingmen (the most bullets on screen).
    /// </summary>
    public class PerfProbe : MonoBehaviour
    {
        [SerializeField] LevelDirector director;
        [SerializeField] PlayerHealth player;
        [SerializeField] PickupCollector collector;
        [SerializeField] float warmup = 3f;

        float[] _frames;
        int _count;
        float _duration;
        float _elapsed;
        string _output;
        ProfilerRecorder _allocations;
        long _allocatedBytes;
        float _worst, _worstAt;

        void Start()
        {
            string[] args = Environment.GetCommandLineArgs();
            _output = Value(args, "-perfout");
            if (_output == null || !float.TryParse(Value(args, "-perftest"), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out _duration))
            {
                enabled = false;
                return;
            }

            Application.runInBackground = true;
            player.Invulnerable = true;
            if (float.TryParse(Value(args, "-perffrom"), NumberStyles.Float, CultureInfo.InvariantCulture, out float from))
                director.SkipTo(from);
            if (Array.IndexOf(args, "-perfuncapped") >= 0)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            if (Array.IndexOf(args, "-perfarsenal") >= 0)
            {
                var power = player.GetComponent<PowerLevel>();
                while (!power.IsMax) collector.Collect(PickupKind.Power);
                collector.Collect(PickupKind.Wingmen);
            }
            if (float.TryParse(Value(args, "-perfwarmup"), NumberStyles.Float, CultureInfo.InvariantCulture, out float wait))
                warmup = wait;

            _frames = new float[200000];
            _allocations = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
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
            if (_elapsed < warmup + _duration) return;

            Write();
            enabled = false;
            Application.Quit();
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
                "p99_ms={5:F2}\nworst_ms={6:F2}\nworst_at_s={9:F2}\nmissed_refreshes={7}\ngc_bytes_per_frame={8}\n",
                Screen.width, Screen.height, _count, 1000.0 * _count / total, total / _count,
                _frames[(int)((_count - 1) * 0.99f)], _frames[_count - 1], slow,
                _allocations.Valid ? (_allocatedBytes / _count).ToString() : "unavailable", _worstAt, refresh));
        }

        void OnDestroy() => _allocations.Dispose();
    }
}
