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
    /// Owner 2026-12-12: the whole campaign played like a person would. A new save with no gold, larva2000 only; before
    /// every attempt the bot spends what it has earned in the shop (the guns and armour first, then the Star Lance and
    /// the Disc Laser, then the cheapest of the rest), flies with human reflexes, uses the Disc Laser when a crowd or a
    /// boss is in front, and retries a lost level like a player would. The real save is never touched.
    /// </summary>
    public class CampaignBotTests
    {
        const float StepsPerSecond = 60f;
        const float GiveUpAfter = 900f;
        const int MaxAttempts = 4;
        const string ReportFile = "Logs/campaign_bot.txt";

        // What a player buys first when it can: damage and fire rate, armour, then the two specials.
        static readonly UpgradeStat[] FirstChoices =
        {
            UpgradeStat.BeamDamage, UpgradeStat.FireRate, UpgradeStat.Armour, UpgradeStat.LanceUnlock,
            UpgradeStat.DiscLaserUnlock, UpgradeStat.CriticalShots, UpgradeStat.ShockAbsorbers
        };

        sealed class MemoryStore : IProfileStore
        {
            ProfileData _data;
            public ProfileData Load() => _data;
            public void Save(ProfileData data) => _data = data;
        }

        int _savedUnlocked, _savedVSync, _savedFrameRate;
        float _savedVolume;
        SimulationMode2D _savedPhysics;

        [SetUp]
        public void Save()
        {
            _savedUnlocked = PlayerPrefs.GetInt(LevelProgress.UnlockedKey, 1);
            _savedVSync = QualitySettings.vSyncCount;
            _savedFrameRate = Application.targetFrameRate;
            _savedVolume = AudioListener.volume;
            _savedPhysics = Physics2D.simulationMode;
            Profile.Store = new MemoryStore(); // a fresh save that lives only in memory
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
            Profile.Store = null; // back to the real save, untouched
            PlayerPrefs.SetInt(LevelProgress.UnlockedKey, _savedUnlocked);
        }

        [UnityTest, Timeout(4 * 3600000)]
        public IEnumerator Bot_PlaysWholeCampaign_BuyingUpgradesWithEarnedGold()
        {
            File.WriteAllText(ReportFile, $"Campaign bot {System.DateTime.Now:yyyy-MM-dd HH:mm}\n");
            UpgradeCatalog catalog = null;
            int levelCount = 1, totalAttempts = 0;
            var stuck = new List<int>();
            for (int level = 1; level <= levelCount; level++)
            {
                bool won = false;
                for (int attempt = 1; attempt <= MaxAttempts && !won; attempt++)
                {
                    totalAttempts++;
                    LevelProgress.Current = level - 1;
                    yield return SceneManager.LoadSceneAsync("Level");
                    yield return null;
                    var director = Object.FindAnyObjectByType<LevelDirector>();
                    levelCount = director.Catalog.Count;
                    catalog ??= Object.FindAnyObjectByType<ShipUpgrades>().Catalog;

                    // The shop, then the level again so the bought upgrades apply.
                    string bought = Shop(catalog);
                    if (bought.Length > 0)
                    {
                        yield return SceneManager.LoadSceneAsync("Level");
                        yield return null;
                        director = Object.FindAnyObjectByType<LevelDirector>();
                    }

                    int goldBefore = Profile.Gold;
                    string result = null;
                    yield return Play(director, level, attempt, r => { result = r; won = r.StartsWith("WON"); });
                    string line = string.Format(CultureInfo.InvariantCulture,
                        "Level {0} try {1}: {2} | gold +{3} -> {4} | bought: {5}", level, attempt, result,
                        Profile.Gold - goldBefore, Profile.Gold, bought.Length > 0 ? bought : "-");
                    Debug.Log(line);
                    File.AppendAllText(ReportFile, line + "\n");
                }
                if (!won) stuck.Add(level);
            }
            string owned = string.Join(", ", catalog.upgrades.Where(u => Profile.LevelOf(u.stat) > 0)
                .Select(u => $"{u.title} {Profile.LevelOf(u.stat)}"));
            File.AppendAllText(ReportFile, $"Done: {levelCount} levels in {totalAttempts} attempts; not beaten in " +
                $"{MaxAttempts} tries: {(stuck.Count == 0 ? "none" : string.Join(", ", stuck))}\n" +
                $"Gold left {Profile.Gold}; upgrades: {owned}\n");
            Assert.IsEmpty(stuck, $"Levels not beaten in {MaxAttempts} tries (see {ReportFile})");
        }

        /// <summary>Spends the gold like a player: the first choices while any is affordable, then the cheapest.</summary>
        static string Shop(UpgradeCatalog catalog)
        {
            var bought = new List<string>();
            UpgradeCatalog.Upgrade[] mine = catalog.upgrades
                .Where(u => u.IsFor(Profile.FlownShip) && string.IsNullOrEmpty(u.squad)).ToArray();
            while (true)
            {
                UpgradeCatalog.Upgrade pick = FirstChoices
                    .Select(stat => mine.FirstOrDefault(u => u.stat == stat))
                    .Where(u => u != null && UpgradeShop.CanBuy(u)).OrderBy(UpgradeShop.PriceOf).FirstOrDefault();
                // Save up for a first choice that is close; otherwise take the cheapest of the rest.
                bool firstChoicesLeft = FirstChoices.Any(stat => mine.Any(u => u.stat == stat && !UpgradeShop.IsMaxed(u)));
                if (pick == null && !firstChoicesLeft)
                    pick = mine.Where(UpgradeShop.CanBuy).OrderBy(UpgradeShop.PriceOf).FirstOrDefault();
                if (pick == null) break;
                UpgradeShop.Buy(pick);
                bought.Add($"{pick.title} {Profile.LevelOf(pick.stat)}");
            }
            return string.Join(", ", bought);
        }

        IEnumerator Play(LevelDirector director, int level, int attempt, System.Action<string> done)
        {
            Time.captureDeltaTime = 1f / StepsPerSecond;
            Physics2D.simulationMode = SimulationMode2D.Update;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            foreach (Camera cam in Camera.allCameras) cam.enabled = false;
            AudioListener.volume = 0f;

            Object.FindAnyObjectByType<FinalVictory>().enabled = false;
            Random.InitState(100 * level + attempt);
            director.Load(director.Level);
            var spawner = Object.FindAnyObjectByType<EnemySpawner>();
            var health = Object.FindAnyObjectByType<PlayerHealth>();
            var lance = Object.FindAnyObjectByType<StarLance>();
            var power = Object.FindAnyObjectByType<PowerLevel>();
            ISpecialAbility special = Object.FindAnyObjectByType<PlaneLoadout>()?.Special;
            var bot = health.gameObject.AddComponent<Autopilot>();
            bot.Arm(spawner, Autopilot.Limits.Human, lance.Config.width);

            float powerSum = 0f;
            int samples = 0, lasers = 0;
            while (!director.IsComplete && !health.IsDead && director.Elapsed < GiveUpAfter)
            {
                powerSum += power.Current;
                samples++;
                // A player fires the Disc Laser into a crowd or at a boss.
                if (special != null && special.IsReady && (spawner.Alive.Count >= 5 ||
                        spawner.Alive.Any(e => e.TryGetComponent(out BossBrain b) && b.Engaged)) && special.Activate())
                    lasers++;
                yield return null;
            }
            string outcome = director.IsComplete ? "WON" : health.IsDead ? "DIED" : "TIMED OUT";
            done(string.Format(CultureInfo.InvariantCulture,
                "{0} at {1:F0}s, health {2}/{3}, power avg {4:F1}, lances {5}, lasers {6}", outcome, director.Elapsed,
                health.Current, health.Max, samples > 0 ? powerSum / samples : 0f, bot.LancesFired, lasers));
        }
    }
}
