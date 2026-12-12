using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>Owner 2026-12-12: Easy difficulty (40% fewer enemies) and the phone settings.</summary>
    public class SettingsTests
    {
        bool _easy;
        float _music;

        [SetUp] public void Keep() { _easy = GameDifficulty.IsEasy; _music = GameSettings.Music; }
        [TearDown] public void Put() { GameDifficulty.IsEasy = _easy; GameSettings.Music = _music; }

        [Test]
        public void Easy_KeepsSixtyPercentOfEachWave()
        {
            var spawn = AssetDatabase.LoadAssetAtPath<SpawnConfig>("Assets/_Project/Data/LevelSpawns.asset");
            Assert.AreEqual(0.6f, spawn.easyEnemies, 1e-4f);
        }

        [Test]
        public void Difficulty_IsKept()
        {
            GameDifficulty.IsEasy = true;
            Assert.IsTrue(GameDifficulty.IsEasy);
            GameDifficulty.IsEasy = false;
            Assert.IsFalse(GameDifficulty.IsEasy);
        }

        [Test]
        public void Volumes_StepDownToOff_FrameCapsSaveBattery()
        {
            Assert.AreEqual(1f, GameSettings.VolumeSteps[0]);
            Assert.AreEqual(0f, GameSettings.VolumeSteps[^1]);
            CollectionAssert.Contains(GameSettings.FrameCaps, 30);
            GameSettings.Music = 0.5f;
            Assert.AreEqual(0.5f, GameSettings.Music, 1e-4f);
        }
    }
}
