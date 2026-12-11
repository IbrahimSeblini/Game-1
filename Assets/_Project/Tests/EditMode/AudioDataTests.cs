using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// The game's sound (owner, 2026-12-11): three tracks per sector, one looping track per boss, the menus' and the
    /// ending's tracks, the picked sound effects, an explosion of its own for every enemy type, and no sound for shots.
    /// </summary>
    public class AudioDataTests
    {
        const int Sectors = 8, TracksPerSector = 3;

        static T Load<T>(string name) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/{name}.asset");

        static MusicCatalog Music => Load<MusicCatalog>("Music");

        static AudioImporter ImporterOf(AudioClip clip) =>
            (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));

        [Test]
        public void EverySector_HasThreeTracks_PlayedFromDisk()
        {
            MusicCatalog music = Music;
            Assert.IsNotNull(music);
            Assert.AreEqual(Sectors, music.sectors.Length);
            foreach (MusicCatalog.Sector sector in music.sectors)
            {
                Assert.AreEqual(TracksPerSector, sector.tracks.Length, sector.name);
                foreach (MusicCatalog.Track track in sector.tracks)
                {
                    Assert.IsNotNull(track.clip, sector.name);
                    Assert.That(track.volume, Is.InRange(0.05f, 1f), track.clip.name);
                    // Three minutes each: streamed, not held in memory.
                    Assert.AreEqual(AudioClipLoadType.Streaming, ImporterOf(track.clip).defaultSampleSettings.loadType,
                        track.clip.name);
                }
            }
            Assert.AreEqual(Sectors * TracksPerSector,
                music.sectors.SelectMany(s => s.tracks).Select(t => t.clip).Distinct().Count(), "every track differs");
        }

        [Test]
        public void EveryBoss_HasItsOwnTrack_WithAValidLoop()
        {
            MusicCatalog music = Music;
            string[] bosses = AssetDatabase.FindAssets("t:BossConfig", new[] { "Assets/_Project/Data" })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Assert.AreEqual(Sectors, bosses.Length);
            Assert.AreEqual(Sectors, music.bosses.Length);
            Assert.AreEqual(Sectors, music.bosses.Select(b => b.boss).Distinct().Count(), "one track per boss");
            Assert.AreEqual(Sectors, music.bosses.Select(b => b.track.clip).Distinct().Count(), "each boss its own");
            foreach (MusicCatalog.BossTrack boss in music.bosses)
            {
                Assert.IsNotNull(boss.boss);
                Assert.IsNotNull(boss.track.clip, boss.boss.name);
                Assert.That(boss.track.volume, Is.InRange(0.05f, 1f), boss.boss.name);
                Assert.IsTrue(boss.HasLoop, $"{boss.boss.name} loops");
                Assert.That(boss.loopEnd, Is.LessThanOrEqualTo(boss.track.clip.length + 0.01f), boss.boss.name);
                Assert.That(boss.loopEnd - boss.loopStart, Is.GreaterThan(20f), $"{boss.boss.name}: a long loop");
                // Held whole in memory (the loop jumps back exactly), but only loaded for the level that needs it.
                AudioImporterSampleSettings settings = ImporterOf(boss.track.clip).defaultSampleSettings;
                Assert.AreEqual(AudioClipLoadType.DecompressOnLoad, settings.loadType, boss.boss.name);
                Assert.IsFalse(settings.preloadAudioData, boss.boss.name);
            }
        }

        [Test]
        public void Levels_PlayTheirSectorsTracks_EachStartingOnADifferentOne()
        {
            MusicCatalog music = Music;
            var catalog = Load<LevelCatalog>("Levels");
            Assert.AreEqual(Sectors * music.levelsPerSector, catalog.Count);
            for (int i = 0; i < catalog.Count; i++)
            {
                LevelDefinition level = catalog.levels[i];
                Assert.AreEqual(i / music.levelsPerSector, music.SectorOf(catalog, level), level.name);
                Assert.AreEqual(i % music.levelsPerSector % TracksPerSector,
                    music.FirstTrack(catalog, level, TracksPerSector), level.name);
            }
            // The developer boss tests: the sector of their boss, in order.
            for (int t = 0; t < catalog.bossTests.Length; t++)
                Assert.AreEqual(t, music.SectorOf(catalog, catalog.bossTests[t]), catalog.bossTests[t].name);
        }

        [Test]
        public void BossTests_FightTheirSectorsBoss()
        {
            MusicCatalog music = Music;
            var catalog = Load<LevelCatalog>("Levels");
            for (int t = 0; t < catalog.bossTests.Length; t++)
            {
                BossConfig inTest = BossOf(catalog.bossTests[t]);
                BossConfig inLevel = BossOf(catalog.levels[(t + 1) * music.levelsPerSector - 1]);
                Assert.IsNotNull(inTest, catalog.bossTests[t].name);
                Assert.AreEqual(inLevel, inTest, catalog.bossTests[t].name);
                Assert.IsTrue(music.TryBoss(inTest, out _), inTest.name);
            }
        }

        static BossConfig BossOf(LevelDefinition level) =>
            level.waves.Select(w => w.enemy != null ? w.enemy.GetComponent<BossBrain>() : null)
                .FirstOrDefault(b => b != null)?.Config;

        [Test]
        public void TheSounds_AreTheOwnersPicks()
        {
            var bank = Load<SoundBank>("Sounds");
            Assert.AreEqual("enemy_hit", bank.enemyHit.clip.name);
            Assert.AreEqual("small_kill", bank.enemyExplosion.clip.name);
            Assert.AreEqual("big_kill", bank.bigExplosion.clip.name);
            Assert.AreEqual("boss_explosion", bank.bossExplosion.clip.name);
            Assert.AreEqual("boss_warning", bank.bossWarning.clip.name);
            Assert.AreEqual("gold", bank.gold.clip.name);
            Assert.AreEqual("powerup", bank.pickup.clip.name);
            Assert.AreEqual("lance", bank.starLance.clip.name);
            Assert.AreEqual("player_hit", bank.playerHit.clip.name);
            // The big moments dip the music; the frequent sounds vary in pitch and can't pile up.
            Assert.IsTrue(bank.bossExplosion.ducksMusic && bank.bossWarning.ducksMusic && bank.starLance.ducksMusic);
            foreach (SoundBank.Sound frequent in new[] { bank.enemyHit, bank.enemyExplosion })
            {
                Assert.That(frequent.pitchJitter, Is.GreaterThan(0f), frequent.clip.name);
                Assert.That(frequent.minInterval, Is.GreaterThan(0f), frequent.clip.name);
            }
        }

        [Test]
        public void Shots_HaveNoSound()
        {
            // Owner, 2026-12-11: "I don't want any sound when the player is shooting"; later "remove the enemy attack
            // sound completely".
            Assert.IsNull(typeof(SoundBank).GetField("playerShot"));
            Assert.IsNull(typeof(SoundBank).GetField("enemyShot"));
            Assert.IsNull(typeof(LevelAudio).GetField("weapon",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic));
            Assert.IsNull(typeof(LevelAudio).GetMethod("OnEnemyShot",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic));
        }

        [Test]
        public void EveryEnemyType_HasAnExplosionOfItsOwn()
        {
            // Owner, 2026-12-11: "make it just a explosion and a different one for every type".
            var bank = Load<SoundBank>("Sounds");
            var types = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs" })
                .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(p => p.TryGetComponent(out Enemy e) && e.Config != null && !p.TryGetComponent(out BossBrain _))
                .Select(p => p.GetComponent<Enemy>().Config)
                .Distinct().ToArray();
            Assert.That(types.Length, Is.GreaterThan(100));
            foreach (EnemyConfig type in types)
                Assert.IsTrue(bank.deaths.Any(d => d.enemy == type && d.sound.clip != null), type.name);
            Assert.AreEqual(bank.deaths.Length, bank.deaths.Select(d => d.sound.clip).Distinct().Count(), "all differ");
            Assert.AreEqual(bank.deaths.Length, bank.deaths.Select(d => d.enemy).Distinct().Count(), "one per type");
            // Bigger explosions are louder.
            Assert.That(bank.DeathVolume(2.6f), Is.GreaterThan(bank.DeathVolume(0.6f)));
            Assert.That(bank.deathGap, Is.GreaterThan(0f));
        }

        [Test]
        public void TheMenus_HaveALoopingTrack_AndTheEndingItsOwn()
        {
            MusicCatalog music = Music;
            Assert.IsNotNull(music.menu.track.clip);
            Assert.IsTrue(music.menu.HasLoop);
            Assert.That(music.menu.loopEnd, Is.LessThanOrEqualTo(music.menu.track.clip.length + 0.01f));
            Assert.That(music.menu.track.volume, Is.InRange(0.05f, 1f));
            Assert.IsNotNull(music.ending.track.clip);
            Assert.That(music.ending.startAt, Is.LessThan(music.ending.track.clip.length - 30f), "most of it is heard");
            Assert.That(music.ending.track.volume, Is.InRange(0.05f, 1f));
            var bank = Load<SoundBank>("Sounds");
            Assert.AreEqual("ui_click", bank.click.clip.name);
        }
    }
}
