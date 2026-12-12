using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// The click of a menu button. It plays from one sound source kept across scene changes, so a button that opens
    /// another screen is still heard. Copies of a button made while the game runs click too.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ClickSound : MonoBehaviour
    {
        [SerializeField] SoundBank.Sound click;

        static AudioSource _source;

        /// <summary>Clicks heard since the game started (for checks).</summary>
        public static int Played { get; private set; }

        void Awake() => GetComponent<Button>().onClick.AddListener(Play);

        void Play()
        {
            if (click.clip == null) return;
            if (_source == null)
            {
                var host = new GameObject("ClickSound");
                DontDestroyOnLoad(host);
                _source = host.AddComponent<AudioSource>();
                _source.playOnAwake = false;
                _source.ignoreListenerPause = true;
            }
            _source.pitch = 1f + Random.Range(-click.pitchJitter, click.pitchJitter);
            _source.PlayOneShot(click.clip, click.volume * GameSettings.Sounds);
            Played++;
        }
    }
}
