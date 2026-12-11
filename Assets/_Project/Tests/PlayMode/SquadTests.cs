using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The wingman squads (owner, 2026-12-11): bought and chosen in the hangar's Wingmen tab; the Wingmen item calls in
    /// the chosen one. Gunships lob shells that burst, shield drones catch shots, bombers dive and explode.
    /// </summary>
    public class SquadTests
    {
        PlayerHealth _player;
        Wingmen _wingmen;
        EnemySpawner _spawner;
        LevelDirector _director;

        [SetUp]
        public void FreshProfile() => Profile.Clear();

        [TearDown]
        public void Restore() => Profile.Clear();

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        static T[] Flying<T>() where T : Component =>
            Object.FindObjectsByType<T>().Where(c => c.gameObject.activeInHierarchy).ToArray();

        /// <summary>
        /// Owns and chooses the squad (from the level's own data), with the squad upgrades given bought for the ship,
        /// then opens a quiet level.
        /// </summary>
        IEnumerator FlyWith(string squad, params (UpgradeStat stat, int level)[] bought)
        {
            Profile.Clear();
            foreach ((UpgradeStat stat, int level) in bought) Profile.SetLevel(stat, level);
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _wingmen = _player.GetComponent<Wingmen>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _director.enabled = false;
            _player.Invulnerable = true;
            _player.GetComponent<PlayerWeapon>().enabled = false;
            SquadDefinition definition = _wingmen.Squads.First(s => s.id == squad);
            Profile.AddGold(definition.price);
            if (!definition.IsFree) Assert.IsTrue(Profile.BuySquad(definition));
            Assert.IsTrue(Profile.SelectSquad(definition));
            yield return null;
        }

        Enemy Spawn(Vector2 at, bool toughest)
        {
            var waves = _director.Level.waves.Select(w => w.enemy).Where(e => e != null);
            Enemy prefab = toughest
                ? waves.OrderByDescending(e => e.Config.hitPoints).First()
                : waves.OrderBy(e => e.Config.hitPoints).First();
            Enemy enemy = _spawner.Spawn(prefab, at);
            // Held still where it was put, so the test knows where it is.
            foreach (MonoBehaviour part in enemy.GetComponents<MonoBehaviour>())
                if (part is not Enemy) part.enabled = false;
            return enemy;
        }

        [UnityTest]
        public IEnumerator TheItem_CallsInTheChosenSquad_AndOnlyIt()
        {
            yield return FlyWith("gunships");
            Assert.AreEqual("GUNSHIPS!", _wingmen.Callout);
            Assert.IsTrue(_wingmen.Summon());
            yield return null;
            Assert.AreEqual(2, Flying<GunshipWingman>().Length);
            Assert.AreEqual(0, Flying<Wingman>().Length, "the escort stays home");
            Assert.AreEqual(0, Flying<ShieldWingman>().Length + Flying<BomberWingman>().Length);
            GunshipWingman[] pair = Flying<GunshipWingman>();
            Assert.AreEqual(0, pair.Sum(g => g.Side), "one on each side");

            _player.Invulnerable = false;
            _player.TakeDamage(1);
            yield return null;
            Assert.IsFalse(_wingmen.Active, "a hit sends them away, as with the escort");
            Assert.AreEqual(0, Flying<GunshipWingman>().Length);
        }

        [UnityTest]
        public IEnumerator Gunship_Shell_BurstsOnImpact_HurtingTheEnemiesAround()
        {
            yield return FlyWith("gunships");
            _wingmen.Summon();
            yield return new WaitForSeconds(0.5f);
            GunshipWingman gunship = Flying<GunshipWingman>().First(g => g.Side < 0);
            Vector3 at = gunship.transform.position;
            Enemy struck = Spawn(new Vector2(at.x, at.y + 4f), true);
            Enemy beside = Spawn(new Vector2(at.x + 1.4f, at.y + 4f), true);
            float struckHp = struck.HitPoints, besideHp = beside.HitPoints;

            yield return WaitUntil(() => struck.HitPoints < struckHp && beside.HitPoints < besideHp, 5f);
            Assert.Less(struck.HitPoints, struckHp, "the shell hit");
            Assert.Less(beside.HitPoints, besideHp, "the burst reached the one beside it");
        }

        [UnityTest]
        public IEnumerator ShieldDrone_CatchesShots_Breaks_ThenComesBack()
        {
            yield return FlyWith("shields");
            _wingmen.Summon();
            yield return new WaitForSeconds(0.4f);
            ShieldWingman drone = Flying<ShieldWingman>().First(d => d.Side > 0);
            Assert.IsTrue(drone.ShieldUp);
            Assert.Greater(drone.CatchPoint.x, drone.transform.position.x, "the right drone guards the right");
            int capacity = drone.Capacity;
            Assert.AreEqual(drone.Config.hits, capacity);

            Bullet prefab = _director.Level.waves.Select(w => w.enemy.Config.bulletPrefab).First(b => b != null);
            Pool<Bullet> pool = Object.FindAnyObjectByType<Pools>().For(prefab);
            // Faster for the test: as if Quick recharge were bought far beyond its top level.
            _wingmen.SetBonus(UpgradeStat.ShieldRecharge, 0.5f);
            Bullet first = pool.Get(drone.CatchPoint);
            first.Launch(Vector2.zero, 1f, pool.ReleaseAction);
            yield return null;
            yield return null;
            Assert.IsFalse(first.gameObject.activeSelf, "the arc caught it");
            Assert.AreEqual(capacity - 1, drone.HitsLeft);

            for (int i = 1; i < capacity; i++)
            {
                Bullet shot = pool.Get(drone.CatchPoint);
                shot.Launch(Vector2.zero, 1f, pool.ReleaseAction);
                yield return null;
                yield return null;
            }
            Assert.IsFalse(drone.ShieldUp, "broken after its last shot");
            Assert.IsFalse(drone.Arc.enabled);
            Bullet through = pool.Get(drone.CatchPoint);
            through.Launch(Vector2.zero, 1f, pool.ReleaseAction);
            yield return null;
            yield return null;
            Assert.IsTrue(through.gameObject.activeSelf, "a broken arc stops nothing");
            through.Despawn();

            yield return WaitUntil(() => drone.ShieldUp, 2f);
            Assert.IsTrue(drone.ShieldUp);
            Assert.IsTrue(drone.Arc.enabled);
            Assert.AreEqual(capacity, drone.HitsLeft);
        }

        [UnityTest]
        public IEnumerator Bomber_DivesIntoTheToughestEnemy_Explodes_AndANewOneFliesIn()
        {
            yield return FlyWith("bombers");
            // Faster for the test: as if Quick turnaround were bought far beyond its top level.
            _wingmen.SetBonus(UpgradeStat.BomberTurnaround, 0.5f);
            _wingmen.Summon();
            BomberWingman bomber = Flying<BomberWingman>().First(b => b.Side < 0);
            Vector3 ship = _player.transform.position;
            Enemy weak = Spawn(new Vector2(ship.x - 2f, ship.y + 5f), false);
            Enemy tough = Spawn(new Vector2(ship.x + 3f, ship.y + 7f), true);
            float toughHp = tough.HitPoints, weakHp = weak.HitPoints;
            Vector3 blast = Vector3.zero;
            bomber.Exploded += at => blast = at;

            yield return WaitUntil(() => bomber.Now == BomberWingman.State.Dive, 3f);
            Assert.AreSame(tough, bomber.Target, "it picks the one with the most health");
            yield return WaitUntil(() => bomber.Now == BomberWingman.State.Away, 3f);
            Assert.AreEqual(BomberWingman.State.Away, bomber.Now);
            Assert.Less(Vector3.Distance(blast, tough.transform.position), 1f, "it exploded on its target");
            Assert.That(tough.Defeated || tough.HitPoints <= toughHp - bomber.Config.blastDamage + 0.01f, "full blast");
            Assert.AreEqual(weakHp, weak.HitPoints, "the weak one far off is untouched");
            Assert.IsFalse(bomber.GetComponentsInChildren<SpriteRenderer>().Any(r => r.gameObject.activeInHierarchy),
                "gone until the new one flies in");

            yield return WaitUntil(() => bomber.Now == BomberWingman.State.Escort, 2f);
            Assert.AreEqual(BomberWingman.State.Escort, bomber.Now);
            Assert.IsTrue(bomber.GetComponentsInChildren<SpriteRenderer>().Any(r => r.gameObject.activeInHierarchy));
        }

        static float ValueAt(UpgradeStat stat, int level) =>
            Resources.FindObjectsOfTypeAll<UpgradeCatalog>().First().Value(stat, level, Profile.FlownShip);

        [UnityTest]
        public IEnumerator ShieldUpgrades_HoldMoreShots_AndRechargeSooner()
        {
            yield return FlyWith("shields", (UpgradeStat.ShieldArcs, 2), (UpgradeStat.ShieldRecharge, 3));
            _wingmen.Summon();
            yield return null;
            foreach (ShieldWingman drone in Flying<ShieldWingman>())
            {
                Assert.AreEqual(drone.Config.hits + Mathf.RoundToInt(ValueAt(UpgradeStat.ShieldArcs, 2)), drone.Capacity);
                Assert.AreEqual(ValueAt(UpgradeStat.ShieldRecharge, 3), drone.RechargeTime);
                Assert.Less(drone.RechargeTime, drone.Config.rechargeTime);
            }
        }

        [UnityTest]
        public IEnumerator GunshipUpgrades_HitHarder_AndBurstWider()
        {
            yield return FlyWith("gunships", (UpgradeStat.GunshipShells, 1), (UpgradeStat.GunshipBurst, 3));
            _wingmen.Summon();
            yield return null;
            foreach (GunshipWingman gunship in Flying<GunshipWingman>())
            {
                Assert.AreEqual(1f + ValueAt(UpgradeStat.GunshipShells, 1), gunship.DamageScale, 0.001f);
                Assert.AreEqual(gunship.Config.blastRadius * (1f + ValueAt(UpgradeStat.GunshipBurst, 3)),
                    gunship.BurstRadius, 0.001f);
            }
        }

        [UnityTest]
        public IEnumerator BomberUpgrades_ExplodeHarder_AndReturnSooner()
        {
            yield return FlyWith("bombers", (UpgradeStat.BomberWarheads, 3), (UpgradeStat.BomberTurnaround, 1));
            _wingmen.Summon();
            yield return null;
            foreach (BomberWingman bomber in Flying<BomberWingman>())
            {
                Assert.AreEqual(bomber.Config.blastDamage * (1f + ValueAt(UpgradeStat.BomberWarheads, 3)),
                    bomber.BlastDamage, 0.001f);
                Assert.AreEqual(ValueAt(UpgradeStat.BomberTurnaround, 1), bomber.ReturnTime);
            }
        }

        [UnityTest]
        public IEnumerator OneSquadsUpgrades_DontReachAnother()
        {
            yield return FlyWith("shields", (UpgradeStat.WingmanGuns, 3), (UpgradeStat.GunshipShells, 3),
                (UpgradeStat.BomberTurnaround, 3));
            _wingmen.Summon();
            yield return null;
            foreach (ShieldWingman drone in Flying<ShieldWingman>())
            {
                Assert.AreEqual(drone.Config.hits, drone.Capacity);
                Assert.AreEqual(drone.Config.rechargeTime, drone.RechargeTime);
            }
        }

        // ---------------------------------------------------------------- the hangar

        static UpgradeCard[] Cards() => Object.FindObjectsByType<UpgradeCard>()
            .Where(c => c.gameObject.activeInHierarchy)
            .OrderByDescending(c => ((RectTransform)c.transform).anchoredPosition.y).ToArray();

        static UpgradeStat[] CardsShown() => Cards().Select(c => c.Upgrade.stat).ToArray();

        static UpgradeCard Card(UpgradeStat stat) => Cards().First(c => c.Upgrade.stat == stat);

        [UnityTest]
        public IEnumerator Hangar_WingmenTab_BuysAndChoosesASquad()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.Hangar);
            yield return null;
            var hangar = Object.FindAnyObjectByType<HangarScreen>();
            SquadPanel panel = hangar.Squads;
            Assert.IsFalse(panel.gameObject.activeInHierarchy, "only on the Wingmen tab");

            int wingTab = hangar.Tabs.ToList().FindIndex(t => t.category == UpgradeCategory.Wingmen);
            hangar.Select(wingTab);
            yield return null;
            Assert.IsTrue(panel.gameObject.activeInHierarchy);
            Assert.IsNull(GameObject.Find("Category"), "the panel takes the title's place");
            Assert.AreEqual("escort", panel.ShownSquad.id, "the chosen squad is shown first");
            Assert.IsFalse(panel.ActionButton.interactable, "already chosen");

            Assert.IsTrue(CardsShown().Contains(UpgradeStat.WingmanGuns), "the escort's own upgrades");

            panel.Step(1);
            Assert.AreEqual("gunships", panel.ShownSquad.id);
            Assert.IsFalse(panel.ActionButton.interactable, "no gold");
            UpgradeStat[] shown = CardsShown();
            Assert.AreEqual(UpgradeStat.GunshipShells, shown[0], "the squad's own upgrades come first");
            Assert.Contains(UpgradeStat.GunshipBurst, shown);
            Assert.Contains(UpgradeStat.WingmanArmour, shown, "and those every squad shares");
            Assert.IsFalse(shown.Contains(UpgradeStat.WingmanGuns), "not the escort's");
            const int spare = 5000;
            Profile.AddGold(panel.ShownSquad.price + spare);
            yield return null;
            Assert.IsFalse(Card(UpgradeStat.GunshipShells).BuyButton.interactable, "not before the squad is bought");
            Assert.IsTrue(Card(UpgradeStat.WingmanArmour).BuyButton.interactable);
            Assert.IsTrue(panel.ActionButton.interactable);
            panel.ActionButton.onClick.Invoke();
            Assert.IsTrue(Profile.OwnsSquad(panel.ShownSquad));
            Assert.AreEqual(spare, Profile.Gold);
            Assert.IsTrue(Card(UpgradeStat.GunshipShells).BuyButton.interactable, "open once it is bought");
            Assert.AreEqual("", Profile.SelectedSquad);
            panel.ActionButton.onClick.Invoke();
            Assert.AreEqual("gunships", Profile.SelectedSquad);
            Assert.IsFalse(panel.ActionButton.interactable);
            var saved = ((MemoryProfileStore)Profile.Store).Saved;
            Assert.Contains("gunships", saved.squads);
            Assert.AreEqual("gunships", saved.squad);

            panel.Step(-2);
            Assert.AreEqual("bombers", panel.ShownSquad.id, "the arrows wrap round");
            Assert.Contains(UpgradeStat.BomberWarheads, CardsShown());
            hangar.Select(0);
            Assert.IsFalse(panel.gameObject.activeInHierarchy);
        }
    }
}
