using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>The wingman squads' data (owner, 2026-12-11), and buying and choosing them.</summary>
    public class SquadDataTests
    {
        sealed class MemoryStore : IProfileStore
        {
            public ProfileData Load() => null;
            public void Save(ProfileData data) { }
        }

        static T Load<T>(string name) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/Wingmen/{name}.asset");

        static SquadCatalog Catalog => Load<SquadCatalog>("SquadCatalog");

        [SetUp]
        public void UseMemory()
        {
            Profile.Store = new MemoryStore();
            Profile.Clear();
        }

        [TearDown]
        public void Restore()
        {
            Profile.Clear();
            Profile.Store = null;
        }

        [Test]
        public void TheCatalog_HasTheFreeEscortFirst_ThenThreeSquadsToBuy()
        {
            SquadCatalog catalog = Catalog;
            Assert.IsNotNull(catalog);
            Assert.AreEqual(new[] { "escort", "gunships", "shields", "bombers" }, catalog.squads.Select(s => s.id).ToArray());
            Assert.IsTrue(catalog.Default.IsFree);
            Assert.IsTrue(catalog.squads.Skip(1).All(s => s.price > 0), "the others cost gold");
            Assert.That(catalog.squads.Skip(1).Select(s => s.price), Is.Ordered, "dearer the further along");
            foreach (SquadDefinition squad in catalog.squads)
            {
                Assert.IsNotNull(squad.picture, squad.id);
                Assert.IsNotEmpty(squad.title, squad.id);
                Assert.IsNotEmpty(squad.description, squad.id);
                Assert.IsNotEmpty(squad.callout, squad.id);
            }
            Assert.AreSame(catalog.Default, catalog.Find("nothing"), "an unknown id falls back to the escort");
        }

        [Test]
        public void SquadSettings_AreWiredAndSane()
        {
            var gunship = Load<GunshipConfig>("Gunship");
            Assert.IsNotNull(gunship.shellPrefab);
            Assert.AreEqual(2, gunship.offsets.Length);
            // The gunships trade rate for weight: their pair is close to the escort's damage on one enemy.
            var escort = AssetDatabase.LoadAssetAtPath<WingmanConfig>("Assets/_Project/Data/Wingmen.asset");
            float escortDps = escort.offsets.Length * escort.shotsPerSecond * escort.damage;
            float gunshipDps = gunship.offsets.Length * gunship.shellsPerSecond * (gunship.damage + gunship.blastDamage);
            Assert.That(gunshipDps, Is.InRange(escortDps * 0.8f, escortDps * 1.5f));

            var shield = Load<ShieldDroneConfig>("ShieldDrone");
            Assert.AreEqual(2, shield.offsets.Length);
            Assert.Greater(shield.hits, 0);
            Assert.Greater(shield.rechargeTime, 0f);

            var bomber = Load<BomberConfig>("Bomber");
            Assert.AreEqual(2, bomber.offsets.Length);
            Assert.Greater(bomber.returnTime, 0f);
            Assert.Greater(bomber.blastDamage, 0f);
        }

        [Test]
        public void Squads_AreBoughtWithGold_ThenChosen()
        {
            SquadDefinition escort = Catalog.Default, gunships = Catalog.Find("gunships");
            Assert.IsTrue(Profile.OwnsSquad(escort));
            Assert.IsFalse(Profile.OwnsSquad(gunships));
            Assert.IsFalse(Profile.SelectSquad(gunships), "not owned");
            Profile.AddGold(gunships.price - 1);
            Assert.IsFalse(Profile.BuySquad(gunships), "one gold short");
            Profile.AddGold(1);
            Assert.IsTrue(Profile.BuySquad(gunships));
            Assert.AreEqual(0, Profile.Gold);
            Assert.AreEqual("", Profile.SelectedSquad, "buying doesn't choose it yet");
            Assert.IsFalse(Profile.BuySquad(gunships), "owned already");
            Assert.IsTrue(Profile.SelectSquad(gunships));
            Assert.AreEqual("gunships", Profile.SelectedSquad);
            Assert.IsTrue(Profile.SelectSquad(escort), "the escort can be chosen again");
        }

        [Test]
        public void AnOldSave_WithoutSquads_FliesTheEscort()
        {
            var old = JsonUtility.FromJson<ProfileData>("{\"version\":1,\"gold\":50,\"levelsWon\":[]}");
            Assert.IsNotNull(old.squads);
            Assert.AreEqual("", old.squad);
            Assert.AreSame(Catalog.Default, Catalog.Find(old.squad));
        }
    }
}
