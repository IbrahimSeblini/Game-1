using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    /// <summary>
    /// The menus' music (title, Hangar, Fleet): one track that carries on unbroken from one menu screen to the next and
    /// fades away when a level or the ending starts. Every menu scene has one: the first keeps playing across scene
    /// changes, and the copies in the menu scenes opened after it step aside.
    /// </summary>
    public class MenuMusic : MonoBehaviour
    {
        [SerializeField] MusicCatalog catalog;
        [Tooltip("Two voices, taking turns at the loop's join.")]
        [SerializeField] AudioSource[] voices = new AudioSource[2];

        static MenuMusic _current;

        LoopingTrack _track;
        bool _active, _claimed, _leaving;
        float _fade;

        /// <summary>The menu music playing (or loading) now, or null.</summary>
        public static MenuMusic Current => _current;
        /// <summary>Its track has started.</summary>
        public bool Started => _track != null && _track.Playing;
        /// <summary>How far it has faded in (0 to 1).</summary>
        public float Fade => _fade;

        MusicCatalog.MenuTrack Menu => catalog.menu;

        void Awake()
        {
            // A menu opened from another menu: the music already playing carries on.
            if (_current != null)
            {
                _current._claimed = true;
                enabled = false;
                Destroy(gameObject);
                return;
            }
            _current = this;
            _active = _claimed = true;
            DontDestroyOnLoad(gameObject);
            _track = new LoopingTrack(voices[0], voices[1]);
            if (Menu.track.clip != null) Menu.track.clip.LoadAudioData();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDestroy()
        {
            if (!_active) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _track.Stop();
            if (_current == this) _current = null;
            // Only freed if no new menu has started loading the same track meanwhile.
            if (_current == null && Menu.track.clip != null) Menu.track.clip.UnloadAudioData();
        }

        // A scene without menu music (a level, the ending): fade away. A menu scene's own copy claims it first.
        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!_claimed) Leave();
            _claimed = false;
        }

        void Leave()
        {
            _leaving = true;
            // The next menu opened starts the music afresh.
            if (_current == this) _current = null;
        }

        void Update()
        {
            AudioClip clip = Menu.track.clip;
            if (clip == null) return;
            if (!_track.Playing && !_leaving && clip.loadState == AudioDataLoadState.Loaded)
                _track.Play(clip, Menu.loopStart, Menu.HasLoop ? Menu.loopEnd : 0f);
            _track.Tick(catalog.scheduleAhead);

            float seconds = _leaving ? catalog.menuFadeOut : catalog.menuFadeIn;
            if (_track.Playing) _fade = Mathf.MoveTowards(_fade, _leaving ? 0f : 1f, Time.unscaledDeltaTime / seconds);
            _track.Volume = _fade * Menu.track.volume;
            if (_leaving && (_fade <= 0f || !_track.Playing)) Destroy(gameObject);
        }
    }
}
