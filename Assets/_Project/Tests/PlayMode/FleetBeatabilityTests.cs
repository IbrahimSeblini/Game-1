using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// Is every Fleet ship playable (owner, 2026-12-11: "balance the upgrades such that each playstyle is playable")?
    /// The same human-limited bot as <see cref="BeatabilityTests"/> flies each ship through a few representative levels
    /// with the shared upgrades a player has by then plus a share of the ship's own tab, and fires the ship's special
    /// when a pilot would (see <see cref="Wanted"/>); how often goes in the report. Every run must be won with health to spare and power to show.
    /// Results: Logs/fleet_beatability.txt.
    /// </summary>
    public class FleetBeatabilityTests
    {
        const int MinHealthLeft = 2;
        const float MinAveragePower = 2f;
        const float StepsPerSecond = 60f;
        const float GiveUpAfter = 900f;
        const int LevelsPerSector = 5;
        const string ReportFile = "Logs/fleet_beatability.txt";
        const int Seed = 1;
        /// <summary>Sector 1's boss (no upgrades), Sector 4's and Sector 6's bosses, and the last level.</summary>
        static readonly int[] Levels = { 5, 20, 30, 40 };

        /// <summary>Levels of each of the ship's own upgrades bought by a sector: none in Sector 1, then more.</summary>
        static int OwnLevelBefore(int level)
        {
            int sector = (level - 1) / LevelsPerSector + 1;
            return sector <= 1 ? 0 : sector <= 3 ? 1 : sector <= 6 ? 2 : 3;
        }

        PlaneCatalog _planes;
        UpgradeCatalog _upgrades;
        SquadCatalog _squads;
        int _savedVSync, _savedFrameRate;
        float _savedVolume;
        SimulationMode2D _savedPhysics;

        [UnitySetUp]
        public IEnumerator Save()
        {
            _savedVSync = QualitySettings.vSyncCount;
            _savedFrameRate = Application.targetFrameRate;
            _savedVolume = AudioListener.volume;
            _savedPhysics = Physics2D.simulationMode;
            Profile.Clear();
            yield return SceneManager.LoadSceneAsync(GameScenes.Fleet);
            _planes = Object.FindAnyObjectByType<FleetScreen>().Catalog;
            yield return SceneManager.LoadSceneAsync(GameScenes.Hangar);
            _upgrades = Object.FindAnyObjectByType<HangarScreen>().Catalog;
            _squads = Object.FindAnyObjectByType<HangarScreen>().Squads.Catalog;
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
        }

        // One test per ship, so one ship can be run on its own (-Filter Bot_FliesHog).
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesLarva2000() => Campaign("larva2000");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesComet() => Campaign("comet");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesHog() => Campaign("hog");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesAnvil() => Campaign("anvil");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesHive() => Campaign("hive");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesPrism() => Campaign("prism");

        // The wingman squads (owner, 2026-12-11), each against the escort on larva2000: none may make a level easy.
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesLarvaWithGunships() => Campaign("larva2000", "gunships");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesLarvaWithShields() => Campaign("larva2000", "shields");
        [UnityTest, Timeout(3600000)] public IEnumerator Bot_FliesLarvaWithBombers() => Campaign("larva2000", "bombers");

        IEnumerator Campaign(string ship, string squad = "escort")
        {
            var problems = new List<string>();
            foreach (int level in Levels)
            {
                RunReport report = null;
                yield return Play(ship, squad, level, r => report = r);
                if (!report.Won) problems.Add($"Not won. {report}");
                else if (report.HealthLeft < MinHealthLeft) problems.Add($"Won with too little health. {report}");
                if (report.AveragePower < MinAveragePower) problems.Add($"Could not power up. {report}");
            }
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        void Equip(string ship, string squad, int level)
        {
            Profile.Clear();
            PlaneDefinition plane = _planes.planes.First(p => p.id == ship);
            Profile.AddGold(plane.price);
            if (!plane.IsFree) Assert.IsTrue(Profile.BuyPlane(plane));
            Assert.IsTrue(Profile.SelectPlane(plane));
            SquadDefinition wing = _squads.Find(squad);
            Assert.AreEqual(squad, wing.id);
            Profile.AddGold(wing.price);
            if (!wing.IsFree) Assert.IsTrue(Profile.BuySquad(wing));
            Assert.IsTrue(Profile.SelectSquad(wing));
            // The same shopping list for every ship, each upgrade only as far as that ship's tuning goes.
            (UpgradeStat stat, int level)[] list = BeatabilityTests.UpgradesBefore(level);
            foreach ((UpgradeStat stat, int bought) in list)
                Profile.SetLevel(ship, stat, Mathf.Min(bought, _upgrades.Find(stat).MaxLevelFor(ship)));
            // Another squad's own two upgrades, as far as the escort's two (guns, rapid) are on the list.
            if (squad != "escort")
            {
                UpgradeCatalog.Upgrade[] squadOwn = _upgrades.upgrades.Where(u => u.squad == squad).ToArray();
                UpgradeStat[] escort = { UpgradeStat.WingmanGuns, UpgradeStat.WingmanFireRate };
                for (int i = 0; i < squadOwn.Length && i < escort.Length; i++)
                {
                    int bought = list.Where(e => e.stat == escort[i]).Select(e => e.level).DefaultIfEmpty(0).Max();
                    Profile.SetLevel(ship, squadOwn[i].stat, Mathf.Min(bought, squadOwn[i].MaxLevelFor(ship)));
                }
            }
            int own = OwnLevelBefore(level);
            foreach (UpgradeCatalog.Upgrade u in _upgrades.upgrades)
                if (u.ship == ship || (ship == Profile.HeroShip && u.category == UpgradeCategory.DiscLaser))
                    Profile.SetLevel(ship, u.stat, Mathf.Min(own, u.MaxLevel));
        }

        /// <summary>
        /// When a pilot would use the special: the dash to escape; the slam with an enemy in its ring or when
        /// cornered (it wipes enemy shots); the others whenever there is something to shoot.
        /// </summary>
        static bool Wanted(ISpecialAbility special, Autopilot bot, EnemySpawner spawner)
        {
            switch (special)
            {
                case AfterburnerDash _:
                    return bot.Cornered;
                case ThunderSlam slam:
                    if (bot.Cornered) return true;
                    foreach (Enemy e in spawner.Alive)
                        if (Vector2.Distance(e.transform.position, slam.transform.position) < slam.Radius) return true;
                    return false;
                default:
                    return spawner.Alive.Count > 0;
            }
        }

        IEnumerator Play(string ship, string squad, int level, System.Action<RunReport> done)
        {
            Time.captureDeltaTime = 1f / StepsPerSecond;
            Physics2D.simulationMode = SimulationMode2D.Update;
            LevelProgress.Current = level - 1;
            Equip(ship, squad, level);
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            yield return null;

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            foreach (Camera cam in Camera.allCameras) cam.enabled = false;
            AudioListener.volume = 0f;

            var director = Object.FindAnyObjectByType<LevelDirector>();
            Object.FindAnyObjectByType<FinalVictory>().enabled = false;
            Random.InitState(1000 * Seed + level);
            director.Load(director.Level);
            var spawner = Object.FindAnyObjectByType<EnemySpawner>();
            var health = Object.FindAnyObjectByType<PlayerHealth>();
            var lance = Object.FindAnyObjectByType<StarLance>();
            ISpecialAbility special = Object.FindAnyObjectByType<PlaneLoadout>().Special;
            var bot = health.gameObject.AddComponent<Autopilot>();
            bot.Arm(spawner, Autopilot.Limits.Human, lance.Config.width);
            bot.GunReach = health.GetComponent<PlayerWeapon>().Range;
            var report = new RunReport(level, Seed, director, spawner, health);

            int specials = 0;
            while (!director.IsComplete && !health.IsDead && director.Elapsed < GiveUpAfter)
            {
                report.Sample();
                if (special != null && special.IsReady && Wanted(special, bot, spawner) && special.Activate()) specials++;
                yield return null;
            }
            report.Finish(bot.LancesFired);
            string line = $"{ship,-9} {squad,-8} specials {specials,3} | {report}";
            Debug.Log(line);
            File.AppendAllText(ReportFile, line + "\n");
            done(report);
        }
    }
}
