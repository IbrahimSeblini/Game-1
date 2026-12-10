using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>The hero's animation: an engine loop when flying level, banked loops when turning, outline in step.</summary>
    public class HeroTests
    {
        HeroFrames _frames;
        PlayerMovement _movement;
        SpriteRenderer _body;
        SpriteRenderer _outline;

        [UnitySetUp]
        public IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync("Level");
            Object.FindAnyObjectByType<LevelDirector>().enabled = false;
            _frames = Object.FindAnyObjectByType<HeroFrames>();
            _movement = _frames.GetComponent<PlayerMovement>();
            _body = _frames.transform.Find("Visual").GetComponent<SpriteRenderer>();
            _outline = _body.transform.Find("Outline").GetComponent<SpriteRenderer>();
        }

        IEnumerator Fly(Vector2 direction, float seconds)
        {
            float end = Time.time + seconds;
            while (Time.time < end)
            {
                _movement.Held = false;
                _movement.Move(direction, Time.deltaTime);
                yield return null;
            }
        }

        void AssertOutlineMatches() =>
            Assert.AreEqual(_body.sprite.name + "_outline", _outline.sprite.name, "outline on another frame");

        [UnityTest]
        public IEnumerator FlyingLevel_PlaysTheEngineLoop()
        {
            var seen = new System.Collections.Generic.HashSet<Sprite>();
            float end = Time.time + 1f;
            while (Time.time < end)
            {
                yield return null;
                seen.Add(_body.sprite);
            }
            Assert.AreSame(_frames.Level, _frames.Showing);
            Assert.IsTrue(seen.All(s => _frames.Level.Contains(s)));
            Assert.GreaterOrEqual(seen.Count, 4, "the engine loop barely moved");
            yield return null;
            AssertOutlineMatches();
        }

        Enemy SpawnScout(Vector2 at)
        {
            var director = Object.FindAnyObjectByType<LevelDirector>();
            Enemy scout = director.Level.waves.First(w => w.enemy.name == "EnemyScout").enemy;
            return Object.FindAnyObjectByType<EnemySpawner>().Spawn(scout, at);
        }

        [UnityTest]
        public IEnumerator Crescents_LeaveBothDiscs()
        {
            var cutters = _frames.GetComponent<CrescentCutters>();
            bool fired = false;
            cutters.Fired += () => fired = true;
            float end = Time.time + cutters.Config.interval * 2f + 0.5f;
            while (!fired && Time.time < end) yield return null;
            Assert.IsTrue(fired, "no crescents");
            float x = _frames.transform.position.x;
            Bullet[] blades = Object.FindObjectsByType<Bullet>()
                .Where(b => b.gameObject.activeSelf && b.name.StartsWith("PlayerCrescent")).ToArray();
            Assert.IsTrue(blades.Any(b => b.transform.position.x > x + 0.5f), "none from the right disc");
            Assert.IsTrue(blades.Any(b => b.transform.position.x < x - 0.5f), "none from the left disc");
            Assert.IsTrue(blades.All(b => b.Velocity.y > 0f && b.Damage > 0f));
        }

        [UnityTest]
        public IEnumerator MainGunOff_SilencesCrescentsAndTailMissiles()
        {
            _frames.GetComponent<PlayerWeapon>().enabled = false;
            var cutters = _frames.GetComponent<CrescentCutters>();
            var tail = _frames.GetComponent<TailGuns>();
            bool fired = false;
            cutters.Fired += () => fired = true;
            tail.Fired += () => fired = true;
            yield return new WaitForSeconds(Mathf.Max(cutters.Config.interval, tail.Config.interval) * 2f);
            Assert.IsFalse(fired, "the extras fired with the main gun off");
        }

        [UnityTest]
        public IEnumerator DiscLaser_HurtsWhatItsBeamsTouch_ThenCoolsDown()
        {
            // Only the laser fires in this test.
            _frames.GetComponent<PlayerWeapon>().enabled = false;
            _frames.GetComponent<CrescentCutters>().enabled = false;
            _frames.GetComponent<TailGuns>().enabled = false;
            var laser = _frames.GetComponent<DiscLaser>();
            Vector3 ship = _frames.transform.position;
            Enemy inBeam = SpawnScout(new Vector2(ship.x + laser.Config.discOffset.x, ship.y + 6f));
            Enemy aside = SpawnScout(new Vector2(ship.x - 4.5f, ship.y + 6f));
            float before = inBeam.HitPoints, asideBefore = aside.HitPoints;
            yield return null;

            Assert.IsTrue(laser.IsReady);
            Assert.IsTrue(laser.Activate());
            Assert.IsFalse(laser.Activate(), "fired twice");
            yield return new WaitForSeconds(0.25f);
            Assert.IsTrue(!inBeam.gameObject.activeSelf || inBeam.HitPoints < before, "the beam did not hurt it");
            Assert.AreEqual(asideBefore, aside.HitPoints, "hurt an enemy outside the beams");

            yield return new WaitForSeconds(laser.Config.duration);
            Assert.IsFalse(laser.IsActive);
            Assert.IsFalse(laser.IsReady, "no cooldown");
            Assert.Greater(laser.CooldownShare, 0f);
            Assert.IsFalse(laser.Activate());
        }

        [UnityTest]
        public IEnumerator TailMissiles_ChaseTheNearestEnemy()
        {
            // The main gun stays on (it is the tail guns' switch); it fires straight up, far from the target.
            _frames.GetComponent<CrescentCutters>().enabled = false;
            var tail = _frames.GetComponent<TailGuns>();
            Vector3 ship = _frames.transform.position;
            Enemy target = SpawnScout(new Vector2(ship.x - 4f, ship.y + 7f));
            bool fired = false;
            tail.Fired += () => fired = true;
            float end = Time.time + tail.Config.interval * 2f + 0.5f;
            while (!fired && Time.time < end) yield return null;
            Assert.IsTrue(fired, "no missiles");
            SeekerMissile[] missiles = Object.FindObjectsByType<SeekerMissile>()
                .Where(m => m.gameObject.activeSelf).ToArray();
            Assert.GreaterOrEqual(missiles.Length, 2);
            Assert.IsTrue(missiles.All(m => m.Target == target), "a missile chases something else");

            // They turn towards it and hit it.
            float hp = target.HitPoints;
            end = Time.time + 3f;
            while (target.gameObject.activeSelf && target.HitPoints >= hp && Time.time < end) yield return null;
            Assert.IsTrue(!target.gameObject.activeSelf || target.HitPoints < hp, "the missiles missed");
        }

        [UnityTest]
        public IEnumerator Turning_BanksToThatSide_ThenLevelsOut()
        {
            _movement.transform.position = new Vector3(4f, _movement.transform.position.y, 0f);
            yield return Fly(Vector2.left, 0.5f);
            Assert.AreSame(_frames.FullLeft, _frames.Showing, "not banked left");
            Assert.Contains(_body.sprite, _frames.FullLeft);
            yield return null;
            AssertOutlineMatches();

            yield return Fly(Vector2.right, 0.6f);
            Assert.AreSame(_frames.FullRight, _frames.Showing, "not banked right");
            Assert.Contains(_body.sprite, _frames.FullRight);

            yield return new WaitForSeconds(0.8f);
            Assert.AreSame(_frames.Level, _frames.Showing, "did not level out");
        }
    }
}
