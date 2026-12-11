using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// The story films between sectors (owner, 2026-12-11): one chapter into each of Sectors 2 to 8, each with its
    /// fallen boss, the two worlds and its words, their own music, and played once, the first time a sector starts.
    /// </summary>
    public class InterludeDataTests
    {
        const int Sectors = 8;

        static T Load<T>(string name) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");

        int _savedSeen;

        [SetUp]
        public void SaveStory()
        {
            _savedSeen = PlayerPrefs.GetInt(StoryProgress.SeenKey, -1);
            PlayerPrefs.DeleteKey(StoryProgress.SeenKey);
        }

        [TearDown]
        public void RestoreStory()
        {
            if (_savedSeen < 0) PlayerPrefs.DeleteKey(StoryProgress.SeenKey);
            else PlayerPrefs.SetInt(StoryProgress.SeenKey, _savedSeen);
        }

        [Test]
        public void EachNewSector_HasAChapter_WithItsBossWorldsAndWords()
        {
            var config = Load<InterludeConfig>("Interlude");
            Assert.IsNotNull(config);
            int[] firsts = Enumerable.Range(1, Sectors - 1).Select(s => s * StoryProgress.LevelsPerSector).ToArray();
            CollectionAssert.AreEqual(firsts, config.chapters.Select(c => c.level).ToArray());
            foreach (InterludeConfig.Chapter chapter in config.chapters)
            {
                string at = $"chapter into level {chapter.level + 1}";
                Assert.IsNotNull(chapter.boss, at);
                Assert.IsNotNull(chapter.oldWorld, at);
                Assert.IsNotNull(chapter.newWorld, at);
                Assert.AreNotSame(chapter.oldWorld, chapter.newWorld, at);
                Assert.Greater(chapter.bossScale, 0f, at);
                Assert.Greater(chapter.oldWorldScale, 0f, at);
                Assert.Greater(chapter.newWorldScale, 0f, at);
                Assert.AreEqual(6, chapter.captions.Length, at);
                Assert.IsTrue(chapter.captions[0].heading, $"{at}: the boss's fall is a heading");
                StringAssert.StartsWith($"SECTOR {chapter.level / StoryProgress.LevelsPerSector + 1}:",
                    chapter.captions[4].text, at);
                for (int i = 1; i < chapter.captions.Length; i++)
                    Assert.Greater(chapter.captions[i].time, chapter.captions[i - 1].time, at);
                EndingConfig.Caption last = chapter.captions[^1];
                Assert.LessOrEqual(last.time + last.duration, config.endAt + config.endFade, $"{at}: words end with it");
            }
            // Each sector's world leads on to the next: the new world of one chapter is the old world of the next.
            for (int i = 1; i < config.chapters.Length; i++)
                Assert.AreSame(config.chapters[i - 1].newWorld, config.chapters[i].oldWorld, $"chapter {i + 1}");
        }

        [Test]
        public void TheFilms_HaveTheirOwnMusic_FromItsStart()
        {
            var music = Load<MusicCatalog>("Music");
            MusicCatalog.FilmTrack film = music.interlude;
            Assert.IsNotNull(film.track.clip);
            Assert.AreEqual("interlude_theme", film.track.clip.name);
            Assert.That(film.track.volume, Is.InRange(0.05f, 1f));
            Assert.AreEqual(0f, film.startAt, "opens on its fanfare");
            var config = Load<InterludeConfig>("Interlude");
            Assert.Greater(film.track.clip.length, config.endAt, "it lasts the whole film");
        }

        [Test]
        public void AFilm_PlaysOnce_TheFirstTimeANewSectorStarts()
        {
            Assert.IsFalse(StoryProgress.Pending(0), "the first level has none");
            Assert.IsFalse(StoryProgress.Pending(4), "not a new sector");
            Assert.IsTrue(StoryProgress.Pending(5));
            Assert.IsTrue(StoryProgress.Pending(35));
            StoryProgress.MarkSeen(10);
            Assert.IsTrue(StoryProgress.Pending(5), "each film is its own: seeing a later one hides no other");
            Assert.IsFalse(StoryProgress.Pending(10), "seen once");
            Assert.IsTrue(StoryProgress.Pending(15));
        }

        // Owner, 2026-12-12: BOSS TEST 1 from level select (index 40, after the last level) counted as a sector start
        // and marked every film seen, so finishing level 5 showed none.
        [Test]
        public void BossTests_FromLevelSelect_NeitherPlayNorHideAFilm()
        {
            int levels = Load<LevelCatalog>("Levels").Count;
            Assert.AreEqual(StoryProgress.Sectors * StoryProgress.LevelsPerSector, levels);
            for (int test = levels; test < levels + StoryProgress.Sectors; test++)
            {
                Assert.IsFalse(StoryProgress.Pending(test), $"boss test at {test}");
                StoryProgress.MarkSeen(test);
            }
            Assert.IsFalse(StoryProgress.Pending(LevelProgress.FirstBossTest + 2), "nor from the command line");
            for (int sector = 1; sector < StoryProgress.Sectors; sector++)
                Assert.IsTrue(StoryProgress.Pending(sector * StoryProgress.LevelsPerSector), $"sector {sector + 1}");
        }

        [Test]
        public void TheFilmScene_IsInTheBuild()
        {
            Assert.IsTrue(EditorBuildSettings.scenes.Any(s => s.enabled && s.path.EndsWith($"/{GameScenes.Interlude}.unity")));
        }
    }
}
