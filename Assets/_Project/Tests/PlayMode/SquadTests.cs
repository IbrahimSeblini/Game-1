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

        /// <summary>Owns and chooses the squad (from the level's own data), then opens a quiet level.</summary>
        IEnumerator FlyWith(string squad)
        {
            Profile.Clear();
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

            // Faster for the test: the Rapid wingmen upgrade brings it back sooner.
            drone.FireRateScale = drone.Config.rechargeTime / 0.5f;
            yield return WaitUntil(() => drone.ShieldUp, 2f);
            Assert.IsTrue(drone.ShieldUp);
            Assert.IsTrue(drone.Arc.enabled);
            Assert.AreEqual(capacity, drone.HitsLeft);
        }

        [UnityTest]
        public IEnumerator Bomber_DivesIntoTheToughestEnemy_Explodes_AndANewOneFliesIn()
        {
            yield return FlyWith("bombers");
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

            bomber.FireRateScale = bomber.Config.returnTime / 0.5f;
            yield return WaitUntil(() => bomber.Now == BomberWingman.State.Escort, 2f);
            Assert.AreEqual(BomberWingman.State.Escort, bomber.Now);
            Assert.IsTrue(bomber.GetComponentsInChildren<SpriteRenderer>().Any(r => r.gameObject.activeInHierarchy));
        }

        [UnityTest]
        public IEnumerator WingmenUpgrades_ApplyToEverySquad()
        {
            yield return FlyWith("shields");
            _wingmen.DamageScale = 1.5f;
            _wingmen.FireRateScale = 2f;
            _wingmen.Summon();
            yield return null;
            foreach (ShieldWingman drone in Flying<ShieldWingman>())
            {
                Assert.AreEqual(2f, drone.FireRateScale);
                Assert.AreEqual(Mathf.RoundToInt(drone.Config.hits * 1.5f), drone.Capacity, "Wingman guns: more shots held");
            }
        }

        // ---------------------------------------------------------------- the hangar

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

            panel.Step(1);
            Assert.AreEqual("gunships", panel.ShownSquad.id);
            Assert.IsFalse(panel.ActionButton.interactable, "no gold");
            Profile.AddGold(panel.ShownSquad.price + 7);
            yield return null;
            Assert.IsTrue(panel.ActionButton.interactable);
            panel.ActionButton.onClick.Invoke();
            Assert.IsTrue(Profile.OwnsSquad(panel.ShownSquad));
            Assert.AreEqual(7, Profile.Gold);
            Assert.AreEqual("", Profile.SelectedSquad);
            panel.ActionButton.onClick.Invoke();
            Assert.AreEqual("gunships", Profile.SelectedSquad);
            Assert.IsFalse(panel.ActionButton.interactable);
            var saved = ((MemoryProfileStore)Profile.Store).Saved;
            Assert.Contains("gunships", saved.squads);
            Assert.AreEqual("gunships", saved.squad);

            panel.Step(-2);
            Assert.AreEqual("bombers", panel.ShownSquad.id, "the arrows wrap round");
            hangar.Select(0);
            Assert.IsFalse(panel.gameObject.activeInHierarchy);
        }
    }
}
