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
