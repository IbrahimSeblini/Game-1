using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Game.Tests.PlayMode
{
    /// <summary>Gold: kills pay at once and are kept when the ship is lost; a win pays its bonus in full once.</summary>
    public class GoldTests
    {
        LevelDirector _director;
        LevelGold _gold;
        PlayerHealth _player;

        static MemoryProfileStore Store => (MemoryProfileStore)Profile.Store;

        [SetUp]
        public void FreshProfile()
        {
            Profile.Clear();
            LevelProgress.Current = 0;
        }

        [TearDown]
        public void Restore()
        {
            Profile.Clear();
            LevelProgress.Current = 0;
            Time.timeScale = 1f;
        }

        IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            yield return null;
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _gold = Object.FindAnyObjectByType<LevelGold>();
            _player = Object.FindAnyObjectByType<PlayerHealth>();
        }

        static IEnumerator WaitUntil(Func<bool> done, float seconds)
        {
            float deadline = Time.time + seconds;
            while (!done() && Time.time < deadline) yield return null;
        }

        /// <summary>Plays out the level at once: every wave is skipped, so it is won after its closing pause.</summary>
        IEnumerator Win()
        {
            foreach (Enemy early in Object.FindAnyObjectByType<EnemySpawner>().Alive.ToArray()) early.Despawn();
            _director.SkipTo(_director.Level.Duration + 1f);
            yield return WaitUntil(() => _director.IsComplete, 6f);
            Assert.IsTrue(_director.IsComplete);
        }

        [Test]
        public void TheTestsUseAProfileInMemory() => Assert.IsInstanceOf<MemoryProfileStore>(Profile.Store);

        [UnityTest]
        public IEnumerator Kill_PaysGold_KeptWhenTheShipIsLost()
        {
            yield return LoadLevel();
            _director.enabled = false;
            Enemy prefab = _director.Level.waves.First(w => w.enemy.name == "EnemyScout").enemy;
            Enemy scout = Object.FindAnyObjectByType<EnemySpawner>().Spawn(prefab, new Vector2(0f, 5f));
            scout.TakeDamage(999f, scout.transform.position);

            int expected = Mathf.RoundToInt(prefab.Config.gold * _director.Level.goldScale);
            Assert.Greater(expected, 0);
            Assert.AreEqual(expected, _gold.FromKills);
            Assert.AreEqual(expected, Profile.Gold);
            var counter = GameObject.Find("GoldPlate").GetComponentInChildren<GoldLabel>().GetComponent<TMPro.TMP_Text>();
            Assert.AreEqual(GoldLabel.Format(expected), counter.text);

            _player.Kill();
            yield return new WaitForSeconds(1.2f); // the level restarts
            Assert.AreEqual(expected, Profile.Gold, "gold from kills is kept");
            Assert.AreEqual(expected, Store.Saved.gold, "and saved");
        }

        [UnityTest]
        public IEnumerator Win_PaysTheBonusInFullTheFirstTime_AndAShareOnReplays()
        {
            yield return LoadLevel();
            int bonus = _director.Level.winGold;
            yield return Win();
            Assert.IsTrue(_gold.FirstWin);
            Assert.AreEqual(bonus, _gold.WinBonus);
            Assert.IsTrue(Profile.HasWon(0));
            Assert.AreEqual(bonus, Store.Saved.gold, "saved at once");
            Assert.AreEqual($"+{GoldLabel.Format(bonus)} GOLD", GameObject.Find("GoldTotal").GetComponent<TMPro.TMP_Text>().text);

            yield return LoadLevel();
            yield return Win();
            Assert.IsFalse(_gold.FirstWin);
            var economy = Resources.FindObjectsOfTypeAll<EconomyConfig>().First();
            Assert.AreEqual(Mathf.RoundToInt(bonus * economy.replayWinShare), _gold.WinBonus);
        }

        [UnityTest]
        public IEnumerator Salvage_MultipliesTheGold()
        {
            yield return LoadLevel();
            _gold.Multiplier = 2f;
            int bonus = _director.Level.winGold;
            yield return Win();
            Assert.AreEqual(bonus * 2, _gold.WinBonus);
        }

        [UnityTest]
        public IEnumerator CompleteScreen_HangarButton_OpensTheHangar()
        {
            yield return LoadLevel();
            yield return Win();
            GameObject.Find("CompletePanel").transform.Find("Hangar").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(GameScenes.Hangar, SceneManager.GetActiveScene().name);
        }
    }
}
