using UnityEngine;

namespace Game
{
    /// <summary>
    /// The ending film's music: it starts with the film, lined up so its big hit falls on the blast, and fades away
    /// while THE END is shown (also when the film is skipped).
    /// </summary>
    public class EndingMusic : MonoBehaviour
    {
        [SerializeField] MusicCatalog catalog;
        [SerializeField] EndingDirector director;
        [SerializeField] EndingConfig config;
        [SerializeField] AudioSource source;

        // Never start so close to the track's end that nothing is heard.
        const float EndMargin = 0.1f;

        float _fade;
        bool _started;

        /// <summary>The track has started.</summary>
        public bool Started => _started;

        MusicCatalog.FilmTrack Track => catalog.ending;

        void Update()
        {
            AudioClip clip = Track.track.clip;
            if (clip == null) return;
            if (!_started && director.Time >= Track.delay && !director.AtEnd)
            {
                source.clip = clip;
                source.loop = false;
                source.time = Mathf.Min(Track.startAt, clip.length - EndMargin);
                source.Play();
                _started = true;
            }
            if (!_started) return;
            float seconds = director.AtEnd ? config.endHold : Track.fadeIn;
            _fade = Mathf.MoveTowards(_fade, director.AtEnd ? 0f : 1f, Time.deltaTime / Mathf.Max(0.01f, seconds));
            source.volume = _fade * Track.track.volume;
        }
    }
}
