using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    /// <summary>
    /// The music and sound in a level (owner, 2026-12-11): the sector's tracks; the boss's own track while it fights,
    /// dipped under its arrival; the sector's tracks again once it falls; and no sound for the player's shots.
    /// </summary>
    public class MusicTests
    {
        LevelMusic _music;
        LevelDirector _director;
        EnemySpawner _spawner;
        PlayerHealth _player;

        [SetUp]
        public void FreshProfile() => Profile.Clear();

        [TearDown]
        public void Restore() => Profile.Clear();

        static IEnumerator WaitUntil(System.Func<bool> done, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < deadline) yield return null;
        }

        IEnumerator Open(int index)
        {
            LevelProgress.Current = index;
            yield return SceneManager.LoadSceneAsync(GameScenes.Level);
            _music = Object.FindAnyObjectByType<LevelMusic>();
            _director = Object.FindAnyObjectByType<LevelDirector>();
            _spawner = Object.FindAnyObjectByType<EnemySpawner>();
            _player = Object.FindAnyObjectByType<PlayerHealth>();
            _player.Invulnerable = true;
        }

        MusicCatalog Catalog => (MusicCatalog)typeof(LevelMusic)
            .GetField("catalog", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            .GetValue(_music);

        [UnityTest]
        public IEnumerator ALevel_PlaysItsSectorsTrack()
        {
            // Level 7: Sector 2, second level of the sector, so it opens on the sector's second track.
            yield return Open(6);
            yield return WaitUntil(() => _music.SectorTrack != null, 5f);
            Assert.AreEqual(Catalog.sectors[1].tracks[1].clip, _music.SectorTrack);
            Assert.IsFalse(_music.BossMusic);
        }

        [UnityTest]
        public IEnumerator ABoss_BringsItsOwnTrack_AndTheSectorsComesBackWhenItFalls()
        {
            yield return Open(LevelProgress.FirstBossTest);
            yield return WaitUntil(() => _music.BossMusic, 40f);
            Assert.IsTrue(_music.BossMusic, "the boss arrived");
            Enemy boss = _spawner.Alive.First(e => e.GetComponent<BossBrain>() != null);
            Assert.IsTrue(Catalog.TryBoss(boss.GetComponent<BossBrain>().Config, out MusicCatalog.BossTrack track));
            Assert.AreEqual(track.track.clip, _music.BossTrack);
            Assert.Less(_music.DuckAmount, 1f, "the music dips under the boss's arrival");
            Assert.IsNull(_music.SectorTrack, "the sector's track gave way");

            // Its audio loads, and the track starts.
            AudioSource[] voices = _music.GetComponents<AudioSource>();
            yield return WaitUntil(() => voices.Any(v => v.clip == track.track.clip && v.isPlaying), 10f);
            Assert.IsTrue(voices.Any(v => v.clip == track.track.clip && v.isPlaying), "the boss track plays");

            boss.TakeDamage(boss.HitPoints, boss.transform.position);
            yield return WaitUntil(() => !_music.BossMusic, Catalog.bossFadeOut + 3f);
            Assert.IsFalse(_music.BossMusic, "the boss track faded out");
            Assert.IsNotNull(_music.SectorTrack, "the sector's music came back");
        }

        [UnityTest]
        public IEnumerator ThePlayersShots_MakeNoSound()
        {
            yield return Open(0);
            _director.enabled = false;
            var weapon = _player.GetComponent<PlayerWeapon>();
            int shots = 0;
            weapon.Fired += () => shots++;
            AudioSource[] effects = Object.FindAnyObjectByType<SoundPlayer>().GetComponents<AudioSource>();
            bool heard = false;
            float until = Time.time + 1.5f;
            while (Time.time < until)
            {
                heard |= effects.Any(v => v.isPlaying);
                yield return null;
            }
            Assert.Greater(shots, 3, "the guns fired");
            Assert.IsFalse(heard, "no sound played");
        }

        [UnityTest]
        public IEnumerator RepeatedSounds_VaryInPitch()
        {
            yield return Open(0);
            _director.enabled = false;
            var player = Object.FindAnyObjectByType<SoundPlayer>();
            AudioSource[] voices = player.GetComponents<AudioSource>();
            var bank = (SoundBank)typeof(LevelAudio)
                .GetField("bank", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .GetValue(Object.FindAnyObjectByType<LevelAudio>());
            SoundBank.Sound hit = bank.enemyHit;
            for (int i = 0; i < 8; i++) player.Play(hit);
            float[] pitches = voices.Where(v => v.isPlaying).Select(v => v.pitch).ToArray();
            Assert.AreEqual(8, pitches.Length, "each play on its own voice");
            Assert.IsTrue(pitches.All(p => Mathf.Abs(p - 1f) <= hit.pitchJitter + 1e-4f));
            Assert.Greater(pitches.Distinct().Count(), 1, "not all the same");
            yield return null;
        }
    }
}
