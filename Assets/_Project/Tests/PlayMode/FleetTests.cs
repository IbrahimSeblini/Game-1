using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The Fleet (owner, 2026-12-11): planes are bought with gold and chosen on the Fleet screen; in a level the chosen
    /// plane flies with its own pictures, gun, handling and special, and nothing of the others.
    /// </summary>
    public class FleetTests
    {
        PlaneCatalog _catalog;

        [UnitySetUp]
        public IEnumerator FreshProfile()
        {
            Profile.Clear();
            // The catalog comes with the Fleet screen.
            yield return OpenFleet();
            _catalog = Object.FindAnyObjectByType<FleetScreen>().Catalog;
        }

        [TearDown]
        public void Restore() => Profile.Clear();

        PlaneDefinition Plane(string id) => Catalog.planes.First(p => p.id == id);

        PlaneCatalog Catalog => _catalog;

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        // ---------------------------------------------------------------- the Fleet screen

        IEnumerator OpenFleet()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Fleet);
            yield return null;
        }

        [UnityTest]
        public IEnumerator FleetScreen_BuysWithGold_ThenFliesThePlane()
        {
            yield return OpenFleet();
            var fleet = Object.FindAnyObjectByType<FleetScreen>();
            PlaneDefinition comet = Plane("comet");
            Assert.AreEqual("larva2000", fleet.ShownPlane.id, "the flown plane is shown first");
            Assert.IsFalse(fleet.ActionButton.interactable, "larva2000 is already flown");

            fleet.Show(Catalog.IndexOf(comet));
            Assert.AreEqual("Pilot: Ibrahim", GameObject.Find("Pilot").GetComponent<TMPro.TMP_Text>().text);
            Assert.IsFalse(fleet.ActionButton.interactable, "no gold: it can't be bought");

            Profile.AddGold(comet.price + 5);
            yield return null;
            Assert.IsTrue(fleet.ActionButton.interactable);
            fleet.ActionButton.onClick.Invoke();
            Assert.IsTrue(Profile.OwnsPlane(comet));
            Assert.AreEqual(5, Profile.Gold);
            Assert.AreEqual("", Profile.SelectedPlane, "buying doesn't choose it yet");

            fleet.ActionButton.onClick.Invoke();
            Assert.AreEqual("comet", Profile.SelectedPlane);
            Assert.IsFalse(fleet.ActionButton.interactable);
            var saved = ((MemoryProfileStore)Profile.Store).Saved;
            Assert.Contains("comet", saved.planes);
            Assert.AreEqual("comet", saved.plane);
        }

        [UnityTest]
        public IEnumerator Planes_CantBeChosenBeforeTheyAreBought()
        {
            yield return null;
            PlaneDefinition hive = Plane("hive");
            Assert.IsFalse(Profile.SelectPlane(hive));
            Profile.AddGold(hive.price - 1);
            Assert.IsFalse(Profile.BuyPlane(hive), "one gold short");
            Assert.AreEqual(hive.price - 1, Profile.Gold);
        }

        // ---------------------------------------------------------------- in a level

        IEnumerator Fly(string id)
        {
            PlaneDefinition plane = Plane(id);
            Profile.AddGold(plane.price);
            if (!plane.IsFree) Assert.IsTrue(Profile.BuyPlane(plane));
            Assert.IsTrue(Profile.SelectPlane(plane));
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            Object.FindAnyObjectByType<LevelDirector>().enabled = false;
            yield return null;
        }

        static GameObject Ship => Object.FindAnyObjectByType<PlayerHealth>().gameObject;

        static T Part<T>() where T : Component => Ship.GetComponent<T>();

        Enemy SpawnToughest(Vector2 at)
        {
            var director = Object.FindAnyObjectByType<LevelDirector>();
            Enemy tough = director.Level.waves.Select(w => w.enemy).OrderByDescending(e => e.Config.hitPoints).First();
            return Object.FindAnyObjectByType<EnemySpawner>().Spawn(tough, at);
        }

        [UnityTest]
        public IEnumerator EveryPlane_FliesItsOwnPicturesGunHandlingAndSpecial(
            [Values("larva2000", "comet", "hog", "prism", "anvil", "hive")] string id)
        {
            yield return Fly(id);
            PlaneDefinition plane = Plane(id);
            var loadout = Part<PlaneLoadout>();
            Assert.AreSame(plane, loadout.Plane);

            var body = Ship.transform.Find("Visual").GetComponent<SpriteRenderer>();
            if (plane.allFrames.Length > 0) CollectionAssert.Contains(plane.allFrames, body.sprite, "its own pictures");
            Assert.AreSame(plane.gun != null ? plane.gun : Part<PlayerWeapon>().Config, Part<PlayerWeapon>().Config);
            Assert.AreEqual(5 + plane.health, Part<PlayerHealth>().Max, "its armour");
            Assert.AreEqual(plane.speedScale, Part<PlayerMovement>().SpeedScale, 0.001f, "its speed");

            // Only its own parts work.
            bool hero = id == "larva2000";
            Assert.AreEqual(hero, Part<CrescentCutters>().enabled);
            Assert.AreEqual(hero, Part<TailGuns>().enabled);
            Assert.AreEqual(hero, Part<DiscLaser>().enabled);
            Assert.AreEqual(id == "comet", Part<AfterburnerDash>().enabled);
            Assert.AreEqual(id == "hog", Part<ThunderSlam>().enabled);
            Assert.AreEqual(id == "anvil", Part<ChargeCannon>().enabled);
            Assert.AreEqual(id == "hive", Part<DroneBay>().enabled);
            Assert.AreEqual(id == "prism", Part<CrystalOrbit>().enabled);
            Assert.AreEqual(hero, Ship.transform.Find("Visual/EngineGlow").gameObject.activeSelf);

            // Its special is on the button, by name and icon.
            Assert.IsNotNull(loadout.Special);
            Assert.IsTrue(((MonoBehaviour)loadout.Special).enabled);
            var button = GameObject.Find("DiscLaserButton");
            Assert.AreEqual(plane.specialLabel, button.transform.Find("Name").GetComponent<TMPro.TMP_Text>().text);
            Assert.AreSame(plane.specialIcon, button.transform.Find("Icon").GetComponent<UnityEngine.UI.Image>().sprite);
        }

        /// <summary>Sets every upgrade of ship <paramref name="id"/>'s own tab to its top level.</summary>
        static void MaxOwnTab(string id, UpgradeCatalog upgrades)
        {
            foreach (UpgradeCatalog.Upgrade u in upgrades.upgrades)
                if (u.ship == id) Profile.SetLevel(id, u.stat, u.MaxLevel);
        }

        [UnityTest]
        public IEnumerator SharedUpgrades_FollowEachShipsTuning_InTheLevel()
        {
            // Bought past the Comet's single armour level (an old save could say so): it still gets only +1.
            Profile.SetLevel("comet", UpgradeStat.Armour, 3);
            Profile.SetLevel("hog", UpgradeStat.Armour, 5);
            yield return Fly("comet");
            Assert.AreEqual(5 - 1 + 1, Part<PlayerHealth>().Max, "the Comet's armour stops at +1");
            yield return Fly("hog");
            Assert.AreEqual(5 + 2 + 5, Part<PlayerHealth>().Max, "the Hog's goes to +5");
        }

        [UnityTest]
        public IEnumerator EachShipsOwnUpgrades_ReachItsParts_AndNoOtherShip()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Hangar);
            UpgradeCatalog upgrades = Object.FindAnyObjectByType<HangarScreen>().Catalog;
            foreach (PlaneDefinition p in Catalog.planes) MaxOwnTab(p.id, upgrades);
            // A shared upgrade bought for the Hog only.
            Profile.SetLevel("hog", UpgradeStat.Armour, 3);

            yield return Fly("comet");
            Assert.AreEqual(5f + 3f, Part<AfterburnerDash>().Distance, 0.001f, "Long dash");
            Assert.AreEqual(2, Part<PlayerWeapon>().ExtraPierce, "Needle pierce");
            Assert.AreEqual(4, Part<PlayerHealth>().Max, "the Hog's armour is not the Comet's");

            yield return Fly("hog");
            Assert.AreEqual(5f + 2.5f, Part<ThunderSlam>().Radius, 0.001f, "Wide slam");
            Assert.AreEqual(5 + 2 + 3, Part<PlayerHealth>().Max, "its own armour");

            yield return Fly("anvil");
            Assert.IsTrue(Part<ChargeCannon>().Twin, "Twin barrel");

            yield return Fly("hive");
            Assert.AreEqual(2 + 2, Part<DroneBay>().Count, "Bigger hive at power 1");

            yield return Fly("prism");
            yield return null;
            Assert.AreEqual(3 + 2, Part<CrystalOrbit>().Count, "More crystals");
            Assert.AreEqual(5, Part<CrystalOrbit>().Crystals.Count(c => c.gameObject.activeSelf));
            Assert.AreEqual(8 - 4, Part<PrismBurst>().Minimum, "Quick focus");

            yield return Fly("larva2000");
            Assert.AreEqual(90f, Part<DiscLaser>().Cooldown, 0.001f, "Quick cooling");
            Assert.AreEqual(0, Part<PlayerWeapon>().ExtraPierce, "nothing of the Comet's");
        }

        [UnityTest]
        public IEnumerator RedComet_Dash_CrossesAhead_Untouchable_BurningWhatItPasses()
        {
            yield return Fly("comet");
            var dash = Part<AfterburnerDash>();
            var health = Part<PlayerHealth>();
            Vector3 start = Ship.transform.position;
            Enemy enemy = SpawnToughest(start + Vector3.up * 2.5f);
            float hp = enemy.HitPoints;
            yield return null;

            Assert.IsTrue(dash.Activate());
            Assert.IsTrue(health.Phased);
            Assert.IsFalse(health.CanBeHurt);
            yield return WaitUntil(() => !dash.IsActive, 1f);
            Assert.IsFalse(health.Phased);
            Assert.Greater(Ship.transform.position.y - start.y, dash.Config.distance * 0.8f, "dashed up (still ship)");
            Assert.IsTrue(enemy.Defeated || enemy.HitPoints < hp, "the enemy on the way was burnt");
            Assert.IsFalse(dash.Activate(), "cooling down");
        }

        [UnityTest]
        public IEnumerator ThunderHog_Slam_HitsNearbyEnemies_AndWipesTheirShots()
        {
            yield return Fly("hog");
            var slam = Part<ThunderSlam>();
            Vector3 at = Ship.transform.position;
            Enemy near = SpawnToughest(at + new Vector3(2f, 2f));
            float hp = near.HitPoints;
            Bullet prefab = Object.FindAnyObjectByType<LevelDirector>().Level.waves
                .Select(w => w.enemy.Config.bulletPrefab).First(b => b != null);
            Pool<Bullet> pool = Object.FindAnyObjectByType<Pools>().For(prefab);
            Bullet shot = pool.Get(at + new Vector3(-2f, 1.5f));
            shot.Launch(Vector2.zero, 1f, pool.ReleaseAction);
            yield return null;

            Assert.IsTrue(slam.Activate());
            yield return WaitUntil(() => !slam.IsActive, 1f);
            Assert.IsTrue(near.Defeated || near.HitPoints <= hp - slam.Config.damage + 0.01f, "the slam hit it");
            Assert.IsFalse(shot.gameObject.activeSelf, "the enemy shot was wiped out");
        }

        [UnityTest]
        public IEnumerator IronAnvil_Cannon_ChargesItself_AndTheSlugGoesThroughALine()
        {
            yield return Fly("anvil");
            var cannon = Part<ChargeCannon>();
            Vector3 at = Ship.transform.position;
            Enemy first = SpawnToughest(at + Vector3.up * 3f);
            Enemy second = SpawnToughest(at + Vector3.up * 6f);
            float hp1 = first.HitPoints, hp2 = second.HitPoints;
            int slugs = 0;
            cannon.Fired += () => slugs++;

            // Held still it charges twice as fast: a slug within the charge time.
            yield return WaitUntil(() => slugs > 0, cannon.Config.chargeTime);
            Assert.AreEqual(1, slugs);
            float slug = cannon.SlugDamage * 0.9f;
            yield return WaitUntil(() => hp2 - second.HitPoints >= slug || second.Defeated, 1.5f);
            Assert.IsTrue(hp1 - first.HitPoints >= slug || first.Defeated, "the slug hit the first");
            Assert.IsTrue(hp2 - second.HitPoints >= slug || second.Defeated, "and went on through the second");

            var surge = Part<CannonSurge>();
            Assert.IsTrue(surge.Activate());
            slugs = 0;
            yield return new WaitForSeconds(1f);
            Assert.GreaterOrEqual(slugs, 3, "Overcharge fires slug after slug");
        }

        [UnityTest]
        public IEnumerator Hive_DronesGrowWithPower_StrikeEnemies_AndTheSwarmFlies()
        {
            yield return Fly("hive");
            var bay = Part<DroneBay>();
            Assert.AreEqual(2, bay.Count);
            var power = Part<PowerLevel>();
            while (power.Current < 5 && power.Raise()) { }
            yield return null;
            Assert.AreEqual(4, bay.Count);

            SpawnToughest(Ship.transform.position + Vector3.up * 4f);
            yield return WaitUntil(() => bay.Strikes > 0, 2f);
            Assert.Greater(bay.Strikes, 0, "a drone flew out and struck");

            int before = Object.FindObjectsByType<SeekerMissile>().Count(m => m.gameObject.activeInHierarchy);
            Assert.IsTrue(Part<DroneSwarm>().Activate());
            int after = Object.FindObjectsByType<SeekerMissile>().Count(m => m.gameObject.activeInHierarchy);
            Assert.AreEqual(bay.Config.swarmCount, after - before);
        }

        [UnityTest]
        public IEnumerator RubyPrism_CrystalsCatchShots_AndTheBurstSendsThemBack()
        {
            yield return Fly("prism");
            var orbit = Part<CrystalOrbit>();
            var burst = Part<PrismBurst>();
            Assert.IsFalse(burst.IsReady, "nothing stored yet");
            Assert.AreEqual(1f, burst.CooldownShare, 0.001f, "the button is empty");

            Bullet prefab = Object.FindAnyObjectByType<LevelDirector>().Level.waves
                .Select(w => w.enemy.Config.bulletPrefab).First(b => b != null);
            Pool<Bullet> pool = Object.FindAnyObjectByType<Pools>().For(prefab);
            int needed = orbit.Config.burstMinimum;
            for (int i = 0; i < needed; i++)
            {
                Bullet shot = pool.Get(orbit.Crystals[i % orbit.Count].position);
                shot.Launch(Vector2.zero, 1f, pool.ReleaseAction);
                int stored = orbit.Stored;
                yield return WaitUntil(() => orbit.Stored > stored, 0.5f);
            }
            Assert.AreEqual(needed, orbit.Stored);
            Assert.IsTrue(burst.IsReady);

            int before = Object.FindObjectsByType<SeekerMissile>().Count(m => m.gameObject.activeInHierarchy);
            Assert.IsTrue(burst.Activate());
            int after = Object.FindObjectsByType<SeekerMissile>().Count(m => m.gameObject.activeInHierarchy);
            Assert.AreEqual(needed, after - before);
            Assert.AreEqual(0, orbit.Stored);
        }

        [UnityTest]
        public IEnumerator APiercingShot_StrikesAnEnemyOnce_HoweverManyCollidersItHas()
        {
            yield return Fly("comet");
            var weapon = Part<PlayerWeapon>();
            weapon.enabled = false;
            // Needles already on their way would hit it too.
            foreach (Bullet shot in Object.FindObjectsByType<Bullet>())
                if (!shot.Hostile) shot.gameObject.SetActive(false);
            Enemy enemy = SpawnToughest(new Vector2(0f, 4f));
            // Like the Emperor or Admiral Minos: more colliders up the same body.
            for (int i = 1; i <= 3; i++)
            {
                var part = enemy.gameObject.AddComponent<CircleCollider2D>();
                part.isTrigger = true;
                part.radius = 0.3f;
                part.offset = new Vector2(0f, 0.8f * i);
            }
            yield return null;
            Assert.IsFalse(enemy.IsShielded);
            float before = enemy.HitPoints;
            Bullet needle = Object.Instantiate(weapon.Config.bulletPrefab, enemy.transform.position + Vector3.down * 2f,
                Quaternion.identity);
            needle.Launch(Vector2.up * 30f, 1f, b => b.gameObject.SetActive(false));
            needle.Reach(5, 0f);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(before - 1f, enemy.HitPoints, 0.001f, "one strike, not one per collider");
            Object.Destroy(needle.gameObject);
        }

        [UnityTest]
        public IEnumerator ThePilotsGun_PiercesAndFades_AsItsPlaneSays()
        {
            yield return Fly("hog");
            WeaponConfig gun = Part<PlayerWeapon>().Config;
            Assert.Greater(gun.range, 0f);
            float muzzle = Ship.transform.position.y + gun.muzzleOffset;
            yield return new WaitForSeconds(1.5f);
            float highest = Object.FindObjectsByType<Bullet>().Where(b => !b.Hostile && b.gameObject.activeInHierarchy)
                .Select(b => b.transform.position.y).DefaultIfEmpty(muzzle).Max();
            Assert.Less(highest - muzzle, gun.range + 1f, "the pellets fade after their reach");
        }
    }
}
