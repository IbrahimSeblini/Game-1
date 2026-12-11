using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// Is every level humanly beatable, and harder than the one before? A bot with human limits
    /// (<see cref="Autopilot"/>) plays a sector's levels in turn, boss included, starting each at power 1 like a real
    /// player. One test per sector, so that only the sector being worked on has to be run. Sector 1 is played without upgrades, later sectors with the few a player has bought by then. It must win each
    /// level with health to spare and be able to power up, and within a sector each level's run must keep more enemy
    /// bullets on screen than the level before. The game runs much faster than real time (60 fixed steps per game
    /// second, nothing drawn), so this is the same game logic a player sees. Results: Logs/beatability.txt.
    /// </summary>
    public class BeatabilityTests
    {
        /// <summary>The bot must finish with at least this much health: a human makes more mistakes than it.</summary>
        const int MinHealthLeft = 2;
        /// <summary>Average weapon power over the level: waves can be destroyed, so items drop.</summary>
        const float MinAveragePower = 2f;
        const float StepsPerSecond = 60f;
        const float GiveUpAfter = 900f;
        const string ReportFile = "Logs/beatability.txt";
        static readonly int[] Seeds = { 1, 2 };
        const int LevelsPerSector = 5;
        /// <summary>A modest hangar after one clear of Sector 1.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorTwoUpgrades =
        {
            (UpgradeStat.BeamDamage, 2), (UpgradeStat.FireRate, 2), (UpgradeStat.CriticalShots, 1),
            (UpgradeStat.Armour, 1), (UpgradeStat.ShockAbsorbers, 1)
        };
        /// <summary>A little more after Sector 2.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorThreeUpgrades =
        {
            (UpgradeStat.BeamDamage, 3), (UpgradeStat.FireRate, 3), (UpgradeStat.CriticalShots, 2),
            (UpgradeStat.Armour, 2), (UpgradeStat.ShockAbsorbers, 1)
        };
        /// <summary>And a little more after Sector 3.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorFourUpgrades =
        {
            (UpgradeStat.BeamDamage, 4), (UpgradeStat.FireRate, 3), (UpgradeStat.CriticalShots, 2),
            (UpgradeStat.Armour, 2), (UpgradeStat.ShockAbsorbers, 2)
        };
        /// <summary>And after Sector 4.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorFiveUpgrades =
        {
            (UpgradeStat.BeamDamage, 5), (UpgradeStat.FireRate, 4), (UpgradeStat.CriticalShots, 3),
            (UpgradeStat.Armour, 3), (UpgradeStat.ShockAbsorbers, 2)
        };

        /// <summary>And after Sector 5.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorSixUpgrades =
        {
            (UpgradeStat.BeamDamage, 5), (UpgradeStat.FireRate, 5), (UpgradeStat.CriticalShots, 4),
            (UpgradeStat.Armour, 3), (UpgradeStat.ShockAbsorbers, 3)
        };

        /// <summary>And after Sector 6: the main upgrades are full, so the first Overdrive and Power Guard.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorSevenUpgrades =
        {
            (UpgradeStat.BeamDamage, 5), (UpgradeStat.FireRate, 5), (UpgradeStat.CriticalShots, 4),
            (UpgradeStat.Armour, 3), (UpgradeStat.ShockAbsorbers, 3), (UpgradeStat.Overdrive, 1),
            (UpgradeStat.PowerGuard, 1)
        };

        /// <summary>And after Sector 7: Overdrive and Power Guard raised once more.</summary>
        static readonly (UpgradeStat stat, int level)[] SectorEightUpgrades =
        {
            (UpgradeStat.BeamDamage, 5), (UpgradeStat.FireRate, 5), (UpgradeStat.CriticalShots, 4),
            (UpgradeStat.Armour, 3), (UpgradeStat.ShockAbsorbers, 3), (UpgradeStat.Overdrive, 2),
            (UpgradeStat.PowerGuard, 2)
        };

        /// <summary>The shared upgrades a player has bought by the time they reach <paramref name="level"/>.</summary>
        internal static (UpgradeStat stat, int level)[] UpgradesBefore(int level) =>
            level <= LevelsPerSector ? System.Array.Empty<(UpgradeStat, int)>()
            : level > 7 * LevelsPerSector ? SectorEightUpgrades
            : level > 6 * LevelsPerSector ? SectorSevenUpgrades
            : level > 5 * LevelsPerSector ? SectorSixUpgrades
            : level > 4 * LevelsPerSector ? SectorFiveUpgrades
            : level > 3 * LevelsPerSector ? SectorFourUpgrades
            : level > 2 * LevelsPerSector ? SectorThreeUpgrades : SectorTwoUpgrades;

        int _savedUnlocked, _savedVSync, _savedFrameRate;
        float _savedVolume;
        SimulationMode2D _savedPhysics;
        int _levelCount;

        [SetUp]
        public void Save()
        {
            _savedUnlocked = PlayerPrefs.GetInt(LevelProgress.UnlockedKey, 1);
            _savedVSync = QualitySettings.vSyncCount;
            _savedFrameRate = Application.targetFrameRate;
            _savedVolume = AudioListener.volume;
            _savedPhysics = Physics2D.simulationMode;
        }

        [TearDown]
        public void Restore()
        {
            Time.captureDeltaTime = 0f;
            QualitySettings.vSyncCount = _savedVSync;
            Application.targetFrameRate = _savedFrameRate;
            AudioListener.volume = _savedVolume;
            Physics2D.simulationMode = _savedPhysics;
            LevelProgress.Current = 0;
            Profile.Clear();
            PlayerPrefs.SetInt(LevelProgress.UnlockedKey, _savedUnlocked);
        }

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector1_EachLevelHarderThanTheLast() => BeatsSector(1);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector2_EachLevelHarderThanTheLast() => BeatsSector(2);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector3_EachLevelHarderThanTheLast() => BeatsSector(3);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector4_EachLevelHarderThanTheLast() => BeatsSector(4);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector5_EachLevelHarderThanTheLast() => BeatsSector(5);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector6_EachLevelHarderThanTheLast() => BeatsSector(6);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector7_EachLevelHarderThanTheLast() => BeatsSector(7);

        [UnityTest, Timeout(3600000)]
        public IEnumerator Bot_BeatsSector8_EachLevelHarderThanTheLast() => BeatsSector(8);

        IEnumerator BeatsSector(int sector)
        {
            int first = (sector - 1) * LevelsPerSector + 1;
            int Last() => Mathf.Min(sector * LevelsPerSector, _levelCount);
            _levelCount = first; // the real count is known once the first level is loaded

            // Every level with each seed; pressure is compared on the average over the seeds, since one run's power
            // (and so how fast enemies die) depends on luck.
            var reports = new List<RunReport>();
            foreach (int seed in Seeds)
                for (int level = first; level <= Last(); level++)
                {
                    RunReport report = null;
                    yield return Play(level, seed, r => report = r);
                    reports.Add(report);
                }

            var problems = new List<string>();
            foreach (RunReport r in reports)
            {
                if (!r.Won) problems.Add($"Not won. {r}");
                else if (r.HealthLeft < MinHealthLeft) problems.Add($"Won with too little health. {r}");
                if (r.AveragePower < MinAveragePower) problems.Add($"Could not power up. {r}");
            }
            float Pressure(int level) => reports.Where(r => r.Level == level).Average(r => r.RunAverageBullets);
            for (int level = first + 1; level <= Last(); level++)
                if (Pressure(level) <= Pressure(level - 1))
                    problems.Add($"Level {level} is not harder than level {level - 1}: average enemy bullets on screen " +
                                 $"{Pressure(level):F1} vs {Pressure(level - 1):F1}.");
            File.AppendAllText(ReportFile, "Pressure (bullets on screen before any boss, average over seeds): " +
                string.Join(", ", Enumerable.Range(first, Last() - first + 1).Select(l => $"L{l} {Pressure(l):F1}")) + "\n");
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }
        IEnumerator Play(int level, int seed, System.Action<RunReport> done)
        {
            Time.captureDeltaTime = 1f / StepsPerSecond;
            // One physics step per frame, so collisions happen at the same moments in every run.
            Physics2D.simulationMode = SimulationMode2D.Update;
            LevelProgress.Current = level - 1;
            Profile.Clear();
            foreach ((UpgradeStat stat, int bought) in UpgradesBefore(level)) Profile.SetLevel(stat, bought);
            yield return SceneManager.LoadSceneAsync("Level");
            yield return null; // let every Start run

            // As fast as the computer allows, nothing drawn, no sound.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            foreach (Camera cam in Camera.allCameras) cam.enabled = false;
            AudioListener.volume = 0f;

            var director = Object.FindAnyObjectByType<LevelDirector>();
            _levelCount = director.Catalog.Count;
            // Winning the last level would leave for the ending film; the bot goes on to its next run instead.
            Object.FindAnyObjectByType<FinalVictory>().enabled = false;
            // Seeded and restarted from 0 once loaded: loading takes a varying number of frames.
            Random.InitState(1000 * seed + level);
            director.Load(director.Level);
            var spawner = Object.FindAnyObjectByType<EnemySpawner>();
            var health = Object.FindAnyObjectByType<PlayerHealth>();
            var lance = Object.FindAnyObjectByType<StarLance>();
            var bot = health.gameObject.AddComponent<Autopilot>();
            bot.Arm(spawner, Autopilot.Limits.Human, lance.Config.width);
            var report = new RunReport(level, seed, director, spawner, health);

            while (!director.IsComplete && !health.IsDead && director.Elapsed < GiveUpAfter)
            {
                report.Sample();
                yield return null;
            }
            report.Finish(bot.LancesFired);
            Debug.Log(report);
            File.AppendAllText(ReportFile, report + "\n");
            done(report);
        }
    }
    /// <summary>
    /// What happened in one bot run: result, damage, power, and for the run and the boss fight apart, how many
    /// bullets were on screen and how much room was left to dodge.
    /// </summary>
    sealed class RunReport
    {
        /// <summary>Bullet density and dodge room over one part of the level.</summary>
        sealed class Stretch
        {
            int _peakBullets, _samples;
            float _roomSum, _worstRoom = 1f, _worstAt, _bulletSum;

            public float AverageBullets => _samples > 0 ? _bulletSum / _samples : 0f;

            public void Add(float room, int bullets, float at)
            {
                _peakBullets = Mathf.Max(_peakBullets, bullets);
                _bulletSum += bullets;
                _roomSum += room;
                _samples++;
                if (room >= _worstRoom) return;
                _worstRoom = room;
                _worstAt = at;
            }

            public override string ToString() => _samples == 0
                ? "-"
                : string.Format(CultureInfo.InvariantCulture, "bullets avg {0:F1} peak {1}, room avg {2:P0} worst {3:P0} at {4:F0}s",
                    AverageBullets, _peakBullets, _roomSum / _samples, _worstRoom, _worstAt);
        }

        const float RoomEvery = 0.25f;

        readonly int _level, _seed;
        readonly LevelDirector _director;
        readonly EnemySpawner _spawner;
        readonly PlayerHealth _health;
        readonly DodgeRoom _room;
        readonly PowerLevel _power;
        readonly Stretch _run = new(), _bossFight = new();
        int _killed, _removed, _peakEnemies, _powerSamples, _lances;
        float _powerSum, _roomTimer, _bossStart = -1f, _bossEnd = -1f;

        public float AveragePower => _powerSamples > 0 ? _powerSum / _powerSamples : 0f;
        public int Level => _level;
        public bool Won => _director.IsComplete;
        public int HealthLeft => _health.Current;
        /// <summary>Enemy bullets on screen on average before the boss: how much pressure the level puts on.</summary>
        public float RunAverageBullets => _run.AverageBullets;

        public RunReport(int level, int seed, LevelDirector director, EnemySpawner spawner, PlayerHealth health)
        {
            _level = level;
            _seed = seed;
            _director = director;
            _spawner = spawner;
            _health = health;
            _power = Object.FindAnyObjectByType<PowerLevel>();
            _room = new DodgeRoom(health);
            spawner.Killed += (_, _) => _killed++;
            spawner.Removed += enemy =>
            {
                _removed++;
                if (enemy.TryGetComponent(out BossBrain _)) _bossEnd = director.Elapsed;
            };
        }

        bool InBossFight => _bossStart >= 0f && _bossEnd < 0f;

        public void Sample()
        {
            _peakEnemies = Mathf.Max(_peakEnemies, _spawner.Alive.Count);
            foreach (Enemy enemy in _spawner.Alive)
                if (_bossStart < 0f && enemy.TryGetComponent(out BossBrain boss) && boss.Engaged)
                    _bossStart = _director.Elapsed;
            _powerSum += _power.Current;
            _powerSamples++;

            _roomTimer -= Time.deltaTime;
            if (_roomTimer > 0f) return;
            _roomTimer = RoomEvery;
            float room = _room.Measure(_spawner, out int bullets);
            (InBossFight ? _bossFight : _run).Add(room, bullets, _director.Elapsed);
        }

        public void Finish(int lances) => _lances = lances;

        public override string ToString()
        {
            string result = _director.IsComplete ? "WON" : _health.IsDead ? "DIED" : "TIMED OUT";
            string boss = _bossStart < 0f ? "" : _bossEnd < 0f
                ? $" | BOSS not killed after {_director.Elapsed - _bossStart:F0}s, {_bossFight}"
                : $" | BOSS fight {_bossEnd - _bossStart:F0}s, {_bossFight}";
            return string.Format(CultureInfo.InvariantCulture,
                "Level {0} seed {1}: {2} at {3:F0}s, health {4}/{5}, power avg {6:F1}, killed {7}, escaped {8}, " +
                "peak enemies {9}, star lances {10} | RUN {11}{12}",
                _level, _seed, result, _director.Elapsed, _health.Current, _health.Max, AveragePower, _killed,
                _removed - _killed, _peakEnemies, _lances, _run, boss);
        }
    }
    /// <summary>
    /// Share of the lower play area where the ship could sit safely for the next moment: cells that no enemy
    /// bullet or enemy will touch in that time. 0% means there is nowhere left to dodge to.
    /// </summary>
    sealed class DodgeRoom
    {
        const float Cell = 0.4f, Horizon = 0.3f, Margin = 0.12f, Top = 2f;
        static readonly Vector2 WholeScreen = new(24f, 32f);

        readonly float _ownRadius;
        readonly Vector2 _half;
        readonly int _columns, _rows;
        readonly bool[] _blocked;
        readonly System.Collections.Generic.List<Collider2D> _found = new();
        readonly ContactFilter2D _filter;

        public DodgeRoom(PlayerHealth health)
        {
            PlayerConfig config = health.GetComponent<PlayerMovement>().Config;
            _ownRadius = config.hitRadius + Margin;
            _half = config.boundsHalfSize;
            _columns = Mathf.CeilToInt(2f * _half.x / Cell);
            _rows = Mathf.CeilToInt((Top + _half.y) / Cell);
            _blocked = new bool[_columns * _rows];
            _filter = new ContactFilter2D { useLayerMask = true, layerMask = LayerMask.GetMask("EnemyShot"), useTriggers = true };
        }

        public float Measure(EnemySpawner spawner, out int bullets)
        {
            System.Array.Clear(_blocked, 0, _blocked.Length);
            Physics2D.OverlapBox(Vector2.zero, WholeScreen, 0f, _filter, _found);
            bullets = 0;
            foreach (Collider2D c in _found)
            {
                if (!c.TryGetComponent(out Bullet b) || !c.TryGetComponent(out CircleCollider2D circle)) continue;
                bullets++;
                Vector2 from = b.transform.position;
                Block(from, from + b.Velocity * Horizon, circle.radius + _ownRadius);
            }
            foreach (Enemy enemy in spawner.Alive)
                if (enemy.TryGetComponent(out CircleCollider2D body))
                {
                    Vector2 at = (Vector2)enemy.transform.position + body.offset;
                    Block(at, at, body.radius + _ownRadius);
                }
            int free = 0;
            foreach (bool blocked in _blocked)
                if (!blocked) free++;
            return (float)free / _blocked.Length;
        }

        void Block(Vector2 a, Vector2 b, float radius)
        {
            float left = -_half.x, bottom = -_half.y;
            int c0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - radius - left) / Cell));
            int c1 = Mathf.Min(_columns - 1, Mathf.FloorToInt((Mathf.Max(a.x, b.x) + radius - left) / Cell));
            int r0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - radius - bottom) / Cell));
            int r1 = Mathf.Min(_rows - 1, Mathf.FloorToInt((Mathf.Max(a.y, b.y) + radius - bottom) / Cell));
            Vector2 ab = b - a;
            float length2 = Mathf.Max(ab.sqrMagnitude, 1e-6f);
            for (int r = r0; r <= r1; r++)
                for (int col = c0; col <= c1; col++)
                {
                    var p = new Vector2(left + (col + 0.5f) * Cell, bottom + (r + 0.5f) * Cell);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / length2);
                    if ((p - (a + ab * t)).sqrMagnitude <= radius * radius) _blocked[r * _columns + col] = true;
                }
        }
    }
}
