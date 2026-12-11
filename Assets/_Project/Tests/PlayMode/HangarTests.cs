using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The hangar: tabs show their upgrades, cards buy them with gold from the profile.</summary>
    public class HangarTests
    {
        HangarScreen _hangar;

        [SetUp]
        public void FreshProfile() => Profile.Clear();

        [TearDown]
        public void Restore() => Profile.Clear();

        IEnumerator Open()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Hangar);
            yield return null;
            _hangar = Object.FindAnyObjectByType<HangarScreen>();
        }

        static UpgradeCard[] Cards() =>
            Object.FindObjectsByType<UpgradeCard>().Where(c => c.gameObject.activeInHierarchy).ToArray();

        [UnityTest]
        public IEnumerator EveryTab_ShowsItsUpgrades()
        {
            yield return Open();
            UpgradeCatalog catalog = Resources.FindObjectsOfTypeAll<UpgradeCatalog>().First();
            for (int tab = 0; tab < _hangar.Tabs.Count; tab++)
            {
                _hangar.Select(tab);
                UpgradeCard[] cards = Cards();
                UpgradeCategory category = _hangar.Tabs[tab].category;
                Assert.AreEqual(catalog.upgrades.Count(u => u.category == category && u.IsFor(Profile.FlownShip) &&
                    (category != UpgradeCategory.Wingmen || u.IsForSquad("escort"))), cards.Length);
                Assert.Greater(cards.Length, 0);
                Assert.IsTrue(cards.All(c => c.Upgrade.category == category));
                // The cards fit between the tagline and the Play button without touching (top to bottom).
                cards = cards.OrderByDescending(c => ((RectTransform)c.transform).anchoredPosition.y).ToArray();
                for (int i = 1; i < cards.Length; i++)
                {
                    var above = (RectTransform)cards[i - 1].transform;
                    var below = (RectTransform)cards[i].transform;
                    Assert.Greater(above.anchoredPosition.y - below.anchoredPosition.y, below.sizeDelta.y,
                        $"tab {tab}: cards {i} and {i + 1} overlap");
                }
            }
        }

        [UnityTest]
        public IEnumerator EachShip_BuysItsOwnLevels_AndShowsItsOwnTab()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Fleet);
            PlaneCatalog planes = Object.FindAnyObjectByType<FleetScreen>().Catalog;
            yield return Open();
            PlaneDefinition comet = planes.planes.First(p => p.id == "comet");
            Assert.IsFalse(_hangar.NextShipButton.gameObject.activeSelf, "one ship owned: nothing to switch to");
            Assert.AreEqual(UpgradeCategory.DiscLaser, _hangar.Tabs.Last().category, "larva2000's own tab");

            Profile.AddGold(comet.price + 1000);
            Profile.BuyPlane(comet);
            yield return Open();
            _hangar.Select(0);
            UpgradeCard damage = Cards().First(c => c.Upgrade.stat == UpgradeStat.BeamDamage);
            damage.BuyButton.onClick.Invoke();
            Assert.AreEqual(1, Profile.LevelOf(Profile.HeroShip, UpgradeStat.BeamDamage));

            Assert.IsTrue(_hangar.NextShipButton.gameObject.activeSelf);
            _hangar.NextShipButton.onClick.Invoke();
            Assert.AreEqual("comet", Profile.FlownShip, "the hangar's arrows switch the ship flown");
            Assert.AreEqual(0, Profile.LevelOf(UpgradeStat.BeamDamage), "the Comet has its own levels");
            Assert.AreEqual(UpgradeCategory.RedComet, _hangar.Tabs.Last().category, "and its own tab");
            _hangar.Select(_hangar.Tabs.Count - 1);
            Assert.IsTrue(Cards().All(c => c.Upgrade.ship == "comet"));
            Assert.AreEqual("RED COMET", GameObject.Find("ShipName").GetComponent<TMPro.TMP_Text>().text);
        }

        [UnityTest]
        public IEnumerator BuyButton_SpendsGoldAndRaisesTheUpgrade()
        {
            Profile.AddGold(1000);
            yield return Open();
            UpgradeCard card = Cards().First(c => c.Upgrade.stat == UpgradeStat.BeamDamage);
            int price = card.Upgrade.costs[0];
            Assert.IsTrue(card.BuyButton.interactable);

            card.BuyButton.onClick.Invoke();
            Assert.AreEqual(1, Profile.LevelOf(UpgradeStat.BeamDamage));
            Assert.AreEqual(1000 - price, Profile.Gold);
            Assert.AreEqual(GoldLabel.Format(card.Upgrade.costs[1]), card.BuyButton.GetComponentInChildren<TMPro.TMP_Text>().text);
            var purse = GameObject.Find("Purse").GetComponentInChildren<GoldLabel>().GetComponent<TMPro.TMP_Text>();
            Assert.AreEqual(GoldLabel.Format(1000 - price), purse.text);
        }

        [UnityTest]
        public IEnumerator WithoutGold_NothingCanBeBought()
        {
            yield return Open();
            Assert.IsTrue(Cards().All(c => !c.BuyButton.interactable));
        }

        [UnityTest]
        public IEnumerator DeveloperGold_AddsGoldOnEveryPress_AndSaves()
        {
            yield return Open();
            var economy = Resources.FindObjectsOfTypeAll<EconomyConfig>().First();
            var button = GameObject.Find("Developer gold").GetComponent<UnityEngine.UI.Button>();
            button.onClick.Invoke();
            button.onClick.Invoke();
            Assert.AreEqual(2 * economy.developerGold, Profile.Gold);
            Assert.AreEqual(2 * economy.developerGold, ((MemoryProfileStore)Profile.Store).Saved.gold);
            Assert.IsTrue(Cards().First(c => c.Upgrade.stat == UpgradeStat.BeamDamage).BuyButton.interactable,
                "the cards see the new gold");
        }

        [UnityTest]
        public IEnumerator MainMenu_ReturnsToTheTitle()
        {
            yield return Open();
            GameObject.Find("Main menu").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(GameScenes.Title, SceneManager.GetActiveScene().name);
        }
    }
}
