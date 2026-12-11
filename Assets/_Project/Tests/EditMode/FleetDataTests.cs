using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Game.Tests.EditMode
{
    /// <summary>The Fleet's catalog: the owner's planes, pilots and art, bought with gold.</summary>
    public class FleetDataTests
    {
        static PlaneCatalog Catalog =>
            AssetDatabase.LoadAssetAtPath<PlaneCatalog>("Assets/_Project/Data/Planes/PlaneCatalog.asset");

        [Test]
        public void Catalog_HasLarva2000First_ThenTheFivePlanes_WithTheOwnersPilots()
        {
            PlaneDefinition[] planes = Catalog.planes;
            Assert.AreEqual(6, planes.Length);
            Assert.AreEqual("larva2000", planes[0].id);
            Assert.IsTrue(planes[0].IsFree);
            var pilots = planes.Skip(1).ToDictionary(p => p.title, p => p.pilot);
            Assert.AreEqual("Ibrahim", pilots["Red Comet"]);
            Assert.AreEqual("Aryss", pilots["Hive"]);
            Assert.AreEqual("Bariaa", pilots["Ruby Prism"]);
            Assert.AreEqual("Abou el Wiss", pilots["Iron Anvil"]);
            Assert.AreEqual("Abou Hmed", pilots["Thunder Hog"]);
            CollectionAssert.AllItemsAreUnique(planes.Select(p => p.id));
        }

        [Test]
        public void EveryNewPlane_IsBoughtWithGold_AndHasItsOwnGunPicturesAndSpecial()
        {
            foreach (PlaneDefinition plane in Catalog.planes.Skip(1))
            {
                Assert.Greater(plane.price, 0, plane.title);
                Assert.IsNotNull(plane.gun, plane.title);
                Assert.IsNotNull(plane.gun.bulletPrefab, plane.title);
                Assert.IsNotNull(plane.specialIcon, plane.title);
                Assert.IsNotEmpty(plane.specialName, plane.title);
                Assert.IsNotEmpty(plane.specialLabel, plane.title);
                foreach (var loop in new[] { plane.level, plane.halfLeft, plane.fullLeft, plane.halfRight, plane.fullRight })
                    Assert.AreEqual(8, loop.Length, plane.title);
                Assert.AreEqual(40, plane.allFrames.Length, plane.title);
                Assert.AreEqual(plane.allFrames.Length, plane.outlines.Length, plane.title);
                Assert.IsTrue(plane.outlines.All(o => o != null), plane.title);
            }
            // Every gun is its own.
            CollectionAssert.AllItemsAreUnique(Catalog.planes.Skip(1).Select(p => p.gun));
        }

        [Test]
        public void ThePlanes_HandleDifferently()
        {
            PlaneDefinition P(string id) => Catalog.planes.First(p => p.id == id);
            Assert.Greater(P("comet").speedScale, 1f, "the fastest");
            Assert.Less(P("comet").hitboxScale, 1f, "the smallest hitbox");
            Assert.Less(P("comet").health, 0, "the least armour");
            Assert.Less(P("hog").speedScale, 1f);
            Assert.Greater(P("hog").health, P("anvil").health);
            Assert.Greater(P("hog").gun.range, 0f, "short reach");
            Assert.Greater(P("comet").gun.pierce, 0, "needles pierce");
        }
    }
}
