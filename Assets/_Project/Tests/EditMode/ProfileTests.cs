using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The saved profile and the hangar's buying rules.</summary>
    public class ProfileTests
    {
        sealed class MemoryStore : IProfileStore
        {
            public ProfileData Load() => null;
            public void Save(ProfileData data) { }
        }

        string _folder;

        static UpgradeCatalog Catalog =>
            AssetDatabase.LoadAssetAtPath<UpgradeCatalog>("Assets/_Project/Data/Upgrades.asset");

        [SetUp]
        public void UseMemory()
        {
            Profile.Store = new MemoryStore();
            _folder = Path.Combine(Path.GetTempPath(), "saqrion-profile-test-" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void Restore()
        {
            Profile.Store = null;
            if (Directory.Exists(_folder)) Directory.Delete(_folder, true);
        }

        sealed class OldSave : IProfileStore
        {
            public ProfileData Load() => JsonUtility.FromJson<ProfileData>(
                "{\"version\":1,\"gold\":50,\"upgrades\":[{\"stat\":\"Armour\",\"level\":2}],\"levelsWon\":[]}");
            public void Save(ProfileData data) { }
        }

        [Test]
        public void UpgradesSavedBeforeTheFleet_BelongToLarva2000()
        {
            Profile.Store = new OldSave();
            Assert.AreEqual(2, Profile.LevelOf(Profile.HeroShip, UpgradeStat.Armour));
            Assert.AreEqual(0, Profile.LevelOf("hog", UpgradeStat.Armour));
            Assert.AreEqual(2, Profile.LevelOf(UpgradeStat.Armour), "larva2000 is flown");
        }

        [Test]
        public void AShipsOwnUpgrade_CantBeBoughtForAnother()
        {
            UpgradeCatalog.Upgrade dash = Catalog.Find(UpgradeStat.DashCooldown);
            Assert.AreEqual("comet", dash.ship);
            Profile.AddGold(100000);
            Assert.IsFalse(UpgradeShop.Buy(dash), "larva2000 is flown");
            Assert.AreEqual(100000, Profile.Gold);
            Assert.IsTrue(UpgradeShop.Buy(Catalog.Find(UpgradeStat.LaserPower)), "its own one");
        }

        [Test]
        public void ASharedUpgrade_FollowsTheFlownShipsTuning()
        {
            // The fragile Red Comet gets a single armour level, the standard ship three.
            UpgradeCatalog.Upgrade armour = Catalog.Find(UpgradeStat.Armour);
            var comet = ScriptableObject.CreateInstance<PlaneDefinition>();
            comet.id = "comet";
            comet.price = 0;
            Assert.IsTrue(Profile.SelectPlane(comet));
            Profile.AddGold(1000000);
            Assert.AreEqual(armour.CostsFor("comet")[0], UpgradeShop.PriceOf(armour));
            for (int i = 0; i < armour.MaxLevelFor("comet"); i++) Assert.IsTrue(UpgradeShop.Buy(armour));
            Assert.IsTrue(UpgradeShop.IsMaxed(armour));
            Assert.Less(armour.MaxLevelFor("comet"), armour.MaxLevel);
            Object.DestroyImmediate(comet);
        }

        [Test]
        public void Buy_SpendsGoldAndRaisesTheLevel()
        {
            UpgradeCatalog.Upgrade damage = Catalog.Find(UpgradeStat.BeamDamage);
            Profile.AddGold(damage.costs[0] + 5);
            Assert.IsTrue(UpgradeShop.Buy(damage));
            Assert.AreEqual(1, Profile.LevelOf(UpgradeStat.BeamDamage));
            Assert.AreEqual(5, Profile.Gold);
            Assert.AreEqual(damage.costs[1], UpgradeShop.PriceOf(damage));
        }

        [Test]
        public void Buy_FailsWithoutEnoughGold_AndChangesNothing()
        {
            UpgradeCatalog.Upgrade damage = Catalog.Find(UpgradeStat.BeamDamage);
            Profile.AddGold(damage.costs[0] - 1);
            Assert.IsFalse(UpgradeShop.Buy(damage));
            Assert.AreEqual(0, Profile.LevelOf(UpgradeStat.BeamDamage));
            Assert.AreEqual(damage.costs[0] - 1, Profile.Gold);
        }

        [Test]
        public void Buy_StopsAtTheTopLevel()
        {
            UpgradeCatalog.Upgrade escort = Catalog.Find(UpgradeStat.Escort);
            Profile.AddGold(1000000);
            for (int i = 0; i < escort.MaxLevel; i++) Assert.IsTrue(UpgradeShop.Buy(escort));
            int gold = Profile.Gold;
            Assert.IsTrue(UpgradeShop.IsMaxed(escort));
            Assert.IsFalse(UpgradeShop.Buy(escort));
            Assert.AreEqual(gold, Profile.Gold);
        }

        [Test]
        public void FileStore_KeepsEverything_AndFallsBackToTheBackup()
        {
            var store = new FileProfileStore(Path.Combine(_folder, "profile.json"));
            Assert.IsNull(store.Load(), "no file yet");

            var first = new ProfileData { gold = 100 };
            first.upgrades.Add(new UpgradeLevel { stat = nameof(UpgradeStat.Armour), level = 2 });
            first.levelsWon.Add(0);
            store.Save(first);
            ProfileData loaded = store.Load();
            Assert.AreEqual(100, loaded.gold);
            Assert.AreEqual(2, loaded.upgrades[0].level);
            Assert.AreEqual(0, loaded.levelsWon[0]);

            store.Save(new ProfileData { gold = 250 });
            Assert.AreEqual(250, store.Load().gold);

            // A damaged file (it logs a warning): the backup, the save before, is used.
            File.WriteAllText(store.FilePath, "{ not json");
            Assert.AreEqual(100, store.Load().gold);
        }

        [Test]
        public void Profile_RemembersWins()
        {
            Assert.IsFalse(Profile.HasWon(2));
            Profile.MarkWon(2);
            Profile.MarkWon(2);
            Assert.IsTrue(Profile.HasWon(2));
        }
    }
}
