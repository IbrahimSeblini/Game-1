using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The game's music (owner, 2026-12-11): three tracks per sector, played in turn through its levels, one track
    /// for each boss that loops for as long as the fight lasts, the menus' track and the ending film's.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Music Catalog")]
    public class MusicCatalog : ScriptableObject
    {
        [Serializable]
        public struct Track
        {
            public AudioClip clip;
            [Tooltip("Evens out how loud the tracks were made.")]
            [Range(0, 1)] public float volume;
        }

        [Serializable]
        public struct Sector
        {
            public string name;
            public Track[] tracks;
        }

        [Serializable]
        public struct BossTrack
        {
            public BossConfig boss;
            public Track track;
            [Tooltip("Seconds: the part from here to Loop End repeats after the intro. Loop End 0: the whole track loops.")]
            [Min(0)] public float loopStart;
            [Min(0)] public float loopEnd;

            public bool HasLoop => loopEnd > loopStart;
        }

        [Serializable]
        public struct LevelTrack
        {
            [Tooltip("The level's number, from 1.")]
            [Min(1)] public int level;
            public Track track;
        }

        [Serializable]
        public struct MenuTrack
        {
            public Track track;
            [Tooltip("Seconds: the part from here to Loop End repeats after the intro. Loop End 0: the whole track loops.")]
            [Min(0)] public float loopStart;
            [Min(0)] public float loopEnd;

            public bool HasLoop => loopEnd > loopStart;
        }

        [Serializable]
        public struct FilmTrack
        {
            public Track track;
            [Tooltip("Seconds into the film before the music starts.")]
            [Min(0)] public float delay;
            [Tooltip("Seconds into the track it starts from.")]
            [Min(0)] public float startAt;
            [Tooltip("Seconds it takes to fade in.")]
            [Min(0.01f)] public float fadeIn;
        }

        [Tooltip("In sector order.")]
        public Sector[] sectors = Array.Empty<Sector>();
        public BossTrack[] bosses = Array.Empty<BossTrack>();
        [Tooltip("A level's own track, played from its start; the sector's tracks follow if it ends first (owner: " +
                 "level 40 builds up to the final boss).")]
        public LevelTrack[] levels = Array.Empty<LevelTrack>();

        [Min(1)] public int levelsPerSector = 5;
        [Tooltip("Seconds one sector track takes to fade into the next as it ends.")]
        [Min(0)] public float crossfade = 4f;
        [Tooltip("Seconds the music fades in at the start of a level.")]
        [Min(0)] public float startFade = 1.5f;
        [Tooltip("Seconds the sector music takes to fade out when a boss arrives.")]
        [Min(0)] public float bossFadeIn = 1.2f;
        [Tooltip("Seconds the boss music takes to fade out once the boss falls.")]
        [Min(0)] public float bossFadeOut = 3f;
        [Tooltip("Music volume while a big sound plays over it (Lance, boss arrival, boss explosion).")]
        [Range(0, 1)] public float duckLevel = 0.5f;
        [Tooltip("Seconds the music takes to come back up after a dip.")]
        [Min(0.01f)] public float duckRecover = 1.5f;
        [Tooltip("Seconds ahead each part of a looping track is lined up, so the joins are exact.")]
        [Min(0.05f)] public float scheduleAhead = 1f;

        [Tooltip("The title, Hangar and Fleet: one track that carries on from one menu screen to the next.")]
        public MenuTrack menu;
        [Tooltip("Seconds the menu music fades in.")]
        [Min(0.01f)] public float menuFadeIn = 2.5f;
        [Tooltip("Seconds it fades away when a level or the ending starts.")]
        [Min(0.01f)] public float menuFadeOut = 1f;
        [Tooltip("The ending film's music. It fades away while THE END is shown.")]
        public FilmTrack ending;
        [Tooltip("The story films between sectors. It fades away as the film leaves for the next level.")]
        public FilmTrack interlude;

        /// <summary>The sector <paramref name="level"/> belongs to, from 0 (boss tests: the sector of their boss).</summary>
        public int SectorOf(LevelCatalog catalog, LevelDefinition level)
        {
            if (catalog == null || level == null) return 0;
            int index = catalog.IndexOf(level);
            if (index >= 0) return Mathf.Clamp(index / levelsPerSector, 0, Mathf.Max(0, sectors.Length - 1));
            int test = Array.IndexOf(catalog.bossTests, level);
            return Mathf.Clamp(test, 0, Mathf.Max(0, sectors.Length - 1));
        }

        /// <summary>Which of the sector's tracks a level starts with, so its levels don't all open the same way.</summary>
        public int FirstTrack(LevelCatalog catalog, LevelDefinition level, int trackCount)
        {
            if (trackCount <= 0 || catalog == null) return 0;
            int index = catalog.IndexOf(level);
            int inSector = index >= 0 ? index % levelsPerSector : levelsPerSector - 1;
            return inSector % trackCount;
        }

        public Track[] TracksFor(int sector) =>
            sector >= 0 && sector < sectors.Length && sectors[sector].tracks != null
                ? sectors[sector].tracks
                : Array.Empty<Track>();

        /// <summary>The level's own track, if it has one (boss tests have none).</summary>
        public bool TryLevel(LevelCatalog catalog, LevelDefinition level, out Track track)
        {
            int number = catalog != null && level != null ? catalog.IndexOf(level) + 1 : 0;
            foreach (LevelTrack candidate in levels)
                if (number > 0 && candidate.level == number && candidate.track.clip != null)
                {
                    track = candidate.track;
                    return true;
                }
            track = default;
            return false;
        }

        public bool TryBoss(BossConfig boss, out BossTrack track)
        {
            foreach (BossTrack candidate in bosses)
                if (candidate.boss == boss && candidate.track.clip != null)
                {
                    track = candidate;
                    return true;
                }
            track = default;
            return false;
        }
    }
}
