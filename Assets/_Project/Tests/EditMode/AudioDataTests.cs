using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode
{
    /// <summary>
    /// The game's sound (owner, 2026-12-11): three tracks per sector, one looping track per boss, the menus' and the
    /// ending's tracks, level 40's own build-up, the picked sound effects, an explosion for every enemy type (creatures
    /// their own, machines a plain arcade one their size), every boss attack's charge, fire and end, and no sound for
    /// shots.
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
        public void Creatures_ExplodeTheirOwnWay_AndMachines_WithAPlainArcadeBlastTheirSize()
        {
            // Owner, 2026-12-11: "the death of spiders is logical, but when its an ufo or a spaceship ... just an
            // explosion sound".
            var bank = Load<SoundBank>("Sounds");
            string[] own =
                { "EnemyWidowling", "EnemyMite", "EnemyRockBig", "EnemyCrystal", "EnemyWisp", "EnemyBoneLink" };
            string[] plain =
                { "EnemyScout", "EnemySaucerHead", "EnemyDrillSaucer", "EnemyLander", "EnemyCarrier", "EnemyZealot" };
            foreach (string name in own)
                Assert.IsTrue(bank.deaths.Any(d => d.enemy != null && d.enemy.name == name && d.sound.clip != null),
                    name);
            foreach (string name in plain)
                Assert.IsFalse(bank.deaths.Any(d => d.enemy != null && d.enemy.name == name), name);
            Assert.AreEqual(bank.deaths.Length, bank.deaths.Select(d => d.sound.clip).Distinct().Count(), "all differ");
            Assert.AreEqual(bank.deaths.Length, bank.deaths.Select(d => d.enemy).Distinct().Count(), "one per type");

            // Five sizes, small to big, each with a few takes; every enemy size finds one.
            Assert.AreEqual(5, bank.blasts.Length);
            for (int i = 0; i < bank.blasts.Length; i++)
            {
                Assert.That(bank.blasts[i].takes.Length, Is.GreaterThanOrEqualTo(3), $"size {i}");
                Assert.IsTrue(bank.blasts[i].takes.All(c => c != null), $"size {i}");
                if (i > 0) Assert.That(bank.blasts[i].upToScale, Is.GreaterThan(bank.blasts[i - 1].upToScale));
            }
            foreach (float scale in new[] { 0.6f, 1f, 1.4f, 1.9f, 2.6f })
                Assert.IsTrue(bank.TryBlast(scale, out SoundBank.Sound blast) && blast.clip != null, $"scale {scale}");
            Assert.IsTrue(bank.TryBlast(0.6f, out SoundBank.Sound tiny) && tiny.clip.name.StartsWith("blast_tiny"));
            Assert.IsTrue(bank.TryBlast(2.6f, out SoundBank.Sound huge) && huge.clip.name.StartsWith("blast_huge"));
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

        [Test]
        public void Level40_BuildsUpToTheFinalBoss_OnATrackOfItsOwn()
        {
            MusicCatalog music = Music;
            var catalog = Load<LevelCatalog>("Levels");
            Assert.IsNotNull(catalog);
            LevelDefinition level40 = catalog.levels[39];
            Assert.IsTrue(music.TryLevel(catalog, level40, out MusicCatalog.Track track));
            Assert.AreEqual("level40_final_approach", track.clip.name);
            Assert.That(track.volume, Is.InRange(0.05f, 1f));
            Assert.AreEqual(AudioClipLoadType.Streaming, ImporterOf(track.clip).defaultSampleSettings.loadType);
            // It lasts until the boss arrives.
            float bossAt = level40.waves.Where(w => w.enemy.TryGetComponent(out BossBrain _)).Min(w => w.time);
            Assert.That(track.clip.length, Is.GreaterThan(bossAt));
            Assert.IsFalse(music.TryLevel(catalog, catalog.levels[38], out _), "only level 40");
        }

        [Test]
        public void EveryBossAttack_ChargesFiresAndEnds_InItsBossesOwnSounds()
        {
            // Owner, 2026-12-11: "I want to hear it charging going out then ending it cleanly", cohesive per boss.
            string[] bosses = AssetDatabase.FindAssets("t:BossConfig", new[] { "Assets/_Project/Data" })
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            var sets = AssetDatabase.FindAssets("t:BossSounds", new[] { "Assets/_Project/Data" })
                .Select(g => AssetDatabase.LoadAssetAtPath<BossSounds>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            Assert.AreEqual(8, sets.Length);
            foreach (BossSounds set in sets)
            {
                Assert.IsNotNull(set.boss, set.name);
                foreach (BossConfig.Phase phase in set.boss.phases)
                foreach (BossConfig.Attack attack in phase.attacks)
                {
                    Assert.IsTrue(set.TryMove(attack.kind, out BossSounds.Move move), $"{set.name}: {attack.kind}");
                    Assert.IsNotNull(move.fire.clip, $"{set.name}: {attack.kind} fires");
                    if (attack.kind != BossAttackKind.Shuffle)
                        Assert.IsNotNull(move.charge.clip, $"{set.name}: {attack.kind} charges");
                    if (move.sustain) Assert.IsNotNull(move.end.clip, $"{set.name}: {attack.kind} ends cleanly");
                }
            }
            Assert.That(bosses.Length, Is.GreaterThanOrEqualTo(sets.Length));
            // King Vega's lance: charge, a beam that lasts, a clean end, and the music dips under it.
            BossSounds vega = sets.Single(s => s.boss.name == "BossEmperorAttacks");
            Assert.IsTrue(vega.TryMove(BossAttackKind.Lance, out BossSounds.Move lance));
            Assert.IsTrue(lance.sustain && lance.fire.ducksMusic);
            Assert.AreEqual("vega_lance_charge", lance.charge.clip.name);
            Assert.AreEqual("vega_lance_end", lance.end.clip.name);
            // One family per boss: no clip is shared between two bosses.
            var owners = sets.SelectMany(s => s.moves.SelectMany(m => new[] { m.charge.clip, m.fire.clip, m.end.clip })
                .Where(c => c != null).Distinct().Select(c => (clip: c, set: s)));
            Assert.IsFalse(owners.GroupBy(o => o.clip).Any(g => g.Count() > 1));
        }
    }
}
