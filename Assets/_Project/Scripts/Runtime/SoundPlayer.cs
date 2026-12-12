using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays sound effects on a fixed set of voices (pooled), each play a little higher or lower than the last so
    /// repeated sounds don't tire the ear. When every voice is busy, the one that started first gives way.
    /// </summary>
    public class SoundPlayer : MonoBehaviour
    {
        [SerializeField] AudioSource[] voices = System.Array.Empty<AudioSource>();

        float[] _started;

        void Awake() => _started = new float[voices.Length];

        public void Play(SoundBank.Sound sound)
        {
            if (sound.clip == null || voices.Length == 0) return;
            AudioSource voice = voices[FreeVoice()];
            voice.Stop();
            voice.clip = sound.clip;
            voice.volume = sound.volume * GameSettings.Sounds;
            voice.pitch = 1f + Random.Range(-sound.pitchJitter, sound.pitchJitter);
            voice.Play();
        }

        int FreeVoice()
        {
            int oldest = 0;
            for (int i = 0; i < voices.Length; i++)
            {
                if (!voices[i].isPlaying) return Claim(i);
                if (_started[i] < _started[oldest]) oldest = i;
            }
            return Claim(oldest);
        }

        int Claim(int index)
        {
            _started[index] = Time.unscaledTime;
            return index;
        }
    }
}
