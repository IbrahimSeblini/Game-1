using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests.PlayMode
{
    /// <summary>Level order and unlocking, difficulty, the raider, the orb mine and Captain Grax.</summary>
    public class SectorTests
    {
        PlayerHealth _player;
        EnemySpawner _spawner;
        LevelDirector _director;
        int _savedUnlocked;

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            _savedUnlocked = PlayerPrefs.GetInt(LevelProgress.UnlockedKey, 1);
            PlayerPrefs.DeleteKey(LevelProgress.UnlockedKey);
            LevelProgress.Current = 0;
            yield return Load();
        }

        [TearDown]
        public void RestoreProgress()
        {
            LevelProgress.Current = 0;
            PlayerPrefs.SetInt(LevelProgress.UnlockedKey, _savedUnlocked);
        }

        IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("Level");
            Find();
        }

        void Find()
        {
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
        }

        Enemy Prefab(string name) =>
            _director.Catalog.levels.SelectMany(l => l.waves).First(w => w.enemy.name == name).enemy;

        /// <summary>Plays a made-up level of single waves, with the player safe and not shooting.</summary>
        void PlayTestLevel(LevelDefinition.Difficulty difficulty, params (float time, string enemy)[] waves)
        {
            _player.Invulnerable = true;
            _player.GetComponent<PlayerWeapon>().enabled = false;
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.title = "TEST";
            level.difficulty = difficulty;
            level.completeDelay = 0.5f;
            level.waves = waves.Select(w => new LevelDefinition.Wave { time = w.time, enemy = Prefab(w.enemy), count = 1 })
                .ToArray();
            _director.Load(level);
        }

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        static int HostileBullets() => Object.FindObjectsByType<Bullet>().Count(b => b.Hostile && b.gameObject.activeInHierarchy);

        [UnityTest]
        public IEnumerator Director_PlaysTheLevelChosenByProgress()
        {
            Assert.AreSame(_director.Catalog.levels[0], _director.Level);
            LevelProgress.Current = 2;
            yield return Load();
            Assert.AreSame(_director.Catalog.levels[2], _director.Level);
            Assert.AreEqual(2, _director.Index);
            yield return null; // titles are filled in on the first frame
            Assert.AreEqual("LEVEL 3", GameObject.Find("Title").GetComponent<TMPro.TMP_Text>().text);
        }

        [UnityTest]
        public IEnumerator WinningALevel_OpensTheNext_AndNextLevelPlaysIt()
        {
            Assert.AreEqual(1, LevelProgress.Unlocked);
            _player.Invulnerable = true;
            _director.SkipTo(100000f);
            yield return WaitUntil(() => _director.IsComplete, 5f);
            Assert.IsTrue(_director.IsComplete);
            Assert.AreEqual(2, LevelProgress.Unlocked);

            var next = GameObject.Find("Next level").GetComponent<Button>();
            Assert.AreEqual("LEVEL 1 COMPLETE", GameObject.Find("CompletePanel/Heading").GetComponent<TMPro.TMP_Text>().text);
            next.onClick.Invoke();
            yield return null;
            yield return null;
            Find();
            Assert.AreSame(_director.Catalog.levels[1], _director.Level);
        }

        [UnityTest]
        public IEnumerator StartingALaterLevel_OpensItAndTheOnesBefore()
        {
            Assert.AreEqual(1, LevelProgress.Unlocked);
            LevelProgress.Current = 4;
            yield return Load();
            yield return null; // the unlocker runs on the first frame
            Assert.AreEqual(5, LevelProgress.Unlocked);
        }

        [UnityTest]
        public IEnumerator LevelPicker_OnlyOffersOpenedLevels()
        {
            bool allOpen = _director.Catalog.allLevelsOpen;
            _director.Catalog.allLevelsOpen = false;
            try
            {
                LevelProgress.Unlock(3);
                Object.FindAnyObjectByType<PauseMenu>().SetPaused(true);
                yield return null; // the picker makes its buttons on its first frame
                int levels = _director.Catalog.levels.Length;
                Assert.AreEqual(Enumerable.Range(0, levels).Select(i => i < 3).ToArray(), PickerButtons(levels));
            }
            finally
            {
                _director.Catalog.allLevelsOpen = allOpen; // the catalog is a project asset: put it back
                Object.FindAnyObjectByType<PauseMenu>().SetPaused(false);
            }
        }

        [UnityTest]
        public IEnumerator LevelPicker_OffersEveryLevel_WhenTheCatalogOpensThemAll()
        {
            Assert.IsTrue(_director.Catalog.allLevelsOpen, "owner asked for every level in the pause menu");
            Assert.AreEqual(1, LevelProgress.Unlocked);
            Object.FindAnyObjectByType<PauseMenu>().SetPaused(true);
            yield return null;
            // Every level built so far, then the developer boss tests, one per boss.
            int levels = _director.Catalog.levels.Length;
            Assert.AreEqual(39, levels, "seven sectors and the first four levels of Sector 8");
            Assert.AreEqual(Enumerable.Repeat(true, levels + 7).ToArray(), PickerButtons(levels + 7));
            Button[] buttons = GameObject.Find("Levels").GetComponentsInChildren<Button>();
            CollectionAssert.AreEqual(new[] { "BossTest1", "BossTest2", "BossTest3", "BossTest4", "BossTest5", "BossTest6",
                    "BossTest7" },
                buttons.Skip(levels).Select(b => b.name).ToArray());
            Sprite plain = buttons.Last().image.sprite;
            Assert.AreEqual(new[] { "Level1" }, buttons.Where(b => b.image.sprite != plain).Select(b => b.name).ToArray(),
                "only the level being played is marked");
            Object.FindAnyObjectByType<PauseMenu>().SetPaused(false);
        }

        /// <summary>Which level buttons of the open pause menu can be pressed.</summary>
        static bool[] PickerButtons(int expected)
        {
            Button[] buttons = GameObject.Find("Levels").GetComponentsInChildren<Button>();
            Assert.AreEqual(expected, buttons.Length);
            return buttons.Select(b => b.interactable).ToArray();
        }

        [UnityTest]
        public IEnumerator BossTest_StartsJustBeforeTheBoss_PoweredUp_AndOpensNoLevel()
        {
            LevelProgress.Current = LevelProgress.BossTest;
            yield return Load();
            yield return null; // loadout and unlocker run on the first frame
            LevelDefinition test = _director.Catalog.bossTests.Last();
            Assert.AreSame(test, _director.Level);
            Assert.GreaterOrEqual(_director.Elapsed, test.startTime);
            Assert.IsTrue(_player.GetComponent<PowerLevel>().IsMax);
            Assert.IsTrue(_player.GetComponent<Wingmen>().Active);
            Assert.AreEqual(1, LevelProgress.Unlocked, "the boss test opens no level");
            Assert.IsFalse(_director.HasNextLevel);

            _player.Invulnerable = true;
            float bossTime = test.waves.Where(w => w.enemy.GetComponent<BossBrain>() != null).Min(w => w.time);
            yield return WaitUntil(() => _spawner.Alive.Any(e => e.GetComponent<BossBrain>() != null),
                bossTime - test.startTime + 2f);
            Assert.IsTrue(_spawner.Alive.Any(e => e.GetComponent<BossBrain>() != null), "the latest boss arrives");
            // The waves before the start time were skipped: it arrives alone (with its own heads).
            Assert.IsTrue(_spawner.Alive.All(e => e.GetComponent<BossBrain>() != null || e.GetComponent<BossPart>() != null));
        }

        [UnityTest]
        public IEnumerator Difficulty_MakesEnemiesTougher()
        {
            PlayTestLevel(new LevelDefinition.Difficulty { health = 2f, bulletSpeed = 1f, fireRate = 1f }, (0.05f, "EnemyScout"));
            yield return WaitUntil(() => _spawner.Alive.Count > 0, 2f);
            Enemy scout = _spawner.Alive[0];
            Assert.AreEqual(scout.Config.hitPoints * 2, scout.MaxHitPoints);
        }

        [UnityTest]
        public IEnumerator Raider_StopsAndFiresBursts_ThenLeaves()
        {
            int shots = 0;
            float first = 0f, third = 0f;
            _spawner.ShotFired += () =>
            {
                shots++;
                if (shots == 1) first = Time.time;
                if (shots == 3) third = Time.time;
            };
            PlayTestLevel(LevelDefinition.Difficulty.Normal, (0.05f, "EnemyRaider"));
            yield return WaitUntil(() => _spawner.Alive.Count > 0, 2f);
            var raider = _spawner.Alive[0].GetComponent<HoverMovement>();

            yield return WaitUntil(() => raider.IsHolding, 4f);
            Assert.IsTrue(raider.IsHolding, "stops on screen");
            yield return WaitUntil(() => shots >= 3, 4f);
            Assert.GreaterOrEqual(shots, 3);
            Assert.Less(third - first, 0.6f, "three quick shots in a burst");
            yield return WaitUntil(() => raider.IsLeaving, 8f);
            Assert.IsTrue(raider.IsLeaving, "leaves after a while");
        }

        [UnityTest]
        public IEnumerator Orb_FiresARingAllAround()
        {
            int ring = 0;
            Enemy orb = null;
            _spawner.ShotFired += () => ring = Object.FindObjectsByType<Bullet>()
                .Count(b => b.Hostile && Vector2.Distance(b.transform.position, orb.transform.position) < 0.3f);
            PlayTestLevel(LevelDefinition.Difficulty.Normal, (0.05f, "EnemyOrb"));
            yield return WaitUntil(() => _spawner.Alive.Count > 0, 2f);
            orb = _spawner.Alive[0];
            yield return WaitUntil(() => ring > 0, 4f);
            Assert.AreEqual(orb.Config.bulletCount, ring);
        }

        IEnumerator BringInTheBoss()
        {
            PlayTestLevel(LevelDefinition.Difficulty.Normal, (0.05f, "BossGraxHorn"));
            yield return WaitUntil(() => _spawner.Alive.Count > 0, 2f);
        }

        [UnityTest]
        public IEnumerator Boss_FliesIn_ShowsItsHealth_AndRagesWhenHurt()
        {
            yield return BringInTheBoss();
            Enemy boss = _spawner.Alive[0];
            var brain = boss.GetComponent<BossBrain>();
            var bar = Object.FindAnyObjectByType<BossHealthBar>();
            Assert.IsTrue(bar.IsShown);
            StringAssert.Contains("CAPTAIN GRAX", GameObject.Find("BossBar/Name").GetComponent<TMPro.TMP_Text>().text);

            yield return WaitUntil(() => brain.Engaged, 8f);
            Assert.IsTrue(brain.Engaged, "flies in and stops");
            Assert.AreEqual(brain.Config.hoverHeight, boss.transform.position.y, 0.05f);
            yield return WaitUntil(() => HostileBullets() > 0, 4f);
            Assert.Greater(HostileBullets(), 0, "attacks");

            int changed = -1;
            brain.PhaseChanged += phase => changed = phase;
            boss.TakeDamage(Mathf.CeilToInt(boss.MaxHitPoints * 0.4f), boss.transform.position);
            yield return WaitUntil(() => changed >= 0, 6f);
            Assert.AreEqual(1, changed);
            Assert.AreEqual(1, brain.Phase);
        }

        [UnityTest]
        public IEnumerator BossDefeat_ClearsTheScreen_AndWinsTheLevel()
        {
            yield return BringInTheBoss();
            Enemy boss = _spawner.Alive[0];
            yield return WaitUntil(() => boss.GetComponent<BossBrain>().Engaged, 8f);
            Enemy minion = _spawner.Spawn(Prefab("EnemyScout"), new Vector2(4f, 6f));
            yield return WaitUntil(() => HostileBullets() > 0, 4f);

            boss.TakeDamage(boss.MaxHitPoints, boss.transform.position);
            yield return null;
            Assert.IsFalse(boss.gameObject.activeSelf);
            Assert.IsFalse(minion.gameObject.activeSelf, "the boss's escort is destroyed with it");
            Assert.AreEqual(0, HostileBullets(), "its bullets vanish");
            Assert.IsFalse(Object.FindAnyObjectByType<BossHealthBar>().IsShown);
            yield return WaitUntil(() => _director.IsComplete, 3f);
            Assert.IsTrue(_director.IsComplete);
        }
    }
}
