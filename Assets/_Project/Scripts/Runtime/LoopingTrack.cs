using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays a track's intro once, then the part between its loop points again and again with no seam: each pass is
    /// lined up ahead on the audio clock, on two voices taking turns. With no loop points the whole track loops.
    /// Call <see cref="Tick"/> every frame.
    /// </summary>
    public class LoopingTrack
    {
        // A moment's grace, so the first pass starts on the audio clock rather than part-way through a buffer.
        const double StartDelay = 0.05;

        readonly AudioSource[] _voices;
        AudioClip _clip;
        float _loopStart, _loopEnd;
        double _nextLoopStart;
        int _next;

        public LoopingTrack(AudioSource first, AudioSource second) => _voices = new[] { first, second };

        public bool Playing { get; private set; }
        public AudioClip Clip => Playing ? _clip : null;

        bool HasLoop => _loopEnd > _loopStart;

        public float Volume
        {
            set
            {
                foreach (AudioSource voice in _voices) voice.volume = value * GameSettings.Music;
            }
        }

        /// <summary>Starts <paramref name="clip"/> from the top; give loopEnd 0 for no loop points.</summary>
        public void Play(AudioClip clip, float loopStart, float loopEnd)
        {
            Stop();
            _clip = clip;
            _loopStart = loopStart;
            _loopEnd = loopEnd;
            double start = AudioSettings.dspTime + StartDelay;
            AudioSource first = _voices[0];
            first.clip = clip;
            first.timeSamples = 0;
            first.loop = !HasLoop;
            first.PlayScheduled(start);
            if (HasLoop)
            {
                _nextLoopStart = start + loopEnd;
                first.SetScheduledEndTime(_nextLoopStart);
                _next = 1;
            }
            Playing = true;
        }

        /// <summary>Lines up the next pass of the loop once it is less than <paramref name="ahead"/> seconds away.</summary>
        public void Tick(double ahead)
        {
            if (!Playing || !HasLoop || AudioSettings.dspTime + ahead < _nextLoopStart) return;
            double length = _loopEnd - _loopStart;
            AudioSource source = _voices[_next];
            source.Stop();
            source.clip = _clip;
            source.loop = false;
            source.timeSamples = Mathf.Clamp(Mathf.RoundToInt(_loopStart * _clip.frequency), 0, _clip.samples - 1);
            source.PlayScheduled(_nextLoopStart);
            source.SetScheduledEndTime(_nextLoopStart + length);
            _nextLoopStart += length;
            _next = 1 - _next;
        }

        public void Stop()
        {
            Playing = false;
            foreach (AudioSource voice in _voices) voice.Stop();
        }
    }
}
