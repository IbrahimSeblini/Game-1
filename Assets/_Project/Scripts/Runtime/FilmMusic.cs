using UnityEngine;

namespace Game
{
    /// <summary>
    /// A film's music: it starts with the film (the ending's lined up so its big hit falls on the blast), fades away
    /// with the film's last fade to black (also when it is skipped) and stops there.
    /// </summary>
    public class FilmMusic : MonoBehaviour
    {
        public enum Score { Ending, Interlude }

        [SerializeField] MusicCatalog catalog;
        [SerializeField] Score score;
        [SerializeField] Film film;
        [SerializeField] AudioSource source;

        // Never start so close to the track's end that nothing is heard.
        const float EndMargin = 0.1f;

        float _fade;
        bool _started;

        /// <summary>The track has started.</summary>
        public bool Started => _started;

        /// <summary>The track is playing now.</summary>
        public bool Playing => source.isPlaying;

        MusicCatalog.FilmTrack Track => score == Score.Interlude ? catalog.interlude : catalog.ending;

        void Update()
        {
            AudioClip clip = Track.track.clip;
            if (clip == null) return;
            if (!_started && film.Time >= Track.delay && !film.MusicOut)
            {
                source.clip = clip;
                source.loop = false;
                source.time = Mathf.Min(Track.startAt, clip.length - EndMargin);
                source.Play();
                _started = true;
            }
            if (!_started) return;
            float seconds = film.MusicOut ? film.MusicFadeOut : Track.fadeIn;
            _fade = Mathf.MoveTowards(_fade, film.MusicOut ? 0f : 1f, Time.deltaTime / Mathf.Max(0.01f, seconds));
            source.volume = _fade * Track.track.volume * GameSettings.Music;
            // Faded out: cut it, so nothing is left playing under the last card.
            if (film.MusicOut && _fade <= 0f && source.isPlaying) source.Stop();
        }
    }
}
