using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class LevelDataTests
    {
        static LevelDefinition Level1() =>
            AssetDatabase.LoadAssetAtPath<LevelDefinition>("Assets/_Project/Data/Level01.asset");

        [Test]
        public void Level1_LastsAboutFiveMinutes() => Assert.That(Level1().Duration, Is.InRange(270f, 330f));

        [Test]
        public void Level1_WavesAreComplete()
        {
            foreach (LevelDefinition.Wave wave in Level1().waves)
            {
                Assert.IsNotNull(wave.enemy, $"wave at {wave.time}s has no enemy");
                Assert.GreaterOrEqual(wave.count, 1);
            }
        }

        [Test]
        public void Fan_IsCentredOnTheAim()
        {
            Vector2 left = EnemyShooter.FanDirection(Vector2.down, 0, 5, 60f);
            Vector2 middle = EnemyShooter.FanDirection(Vector2.down, 2, 5, 60f);
            Vector2 right = EnemyShooter.FanDirection(Vector2.down, 4, 5, 60f);
            Assert.That(Vector2.Distance(middle, Vector2.down), Is.LessThan(0.001f));
            Assert.That(left.x, Is.EqualTo(-right.x).Within(0.001f));
            Assert.That(Vector2.Angle(left, right), Is.EqualTo(60f).Within(0.01f));
        }
    }
}
