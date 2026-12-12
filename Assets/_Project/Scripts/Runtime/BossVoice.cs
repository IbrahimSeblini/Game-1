using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// Plays the bosses' attack sounds (<see cref="BossSounds"/>) at the moments their brains call out
    /// (<see cref="BossCue"/>). A charge is timed so its end lands as the attack fires. A sustained attack (a beam)
    /// keeps its sound until it ends, then fades out and its end sound plays. When the boss goes, every sound of its
    /// attacks fades out at once.
    /// </summary>
    public class BossVoice : MonoBehaviour
    {
        [SerializeField] BossSounds[] bosses = Array.Empty<BossSounds>();
        [SerializeField] LevelDirector director;
        [SerializeField] SoundPlayer player;
        [SerializeField] LevelMusic music;
        [Tooltip("For the charges and the sustained sounds: one each per attack under way.")]
        [SerializeField] AudioSource[] voices = Array.Empty<AudioSource>();

        enum Role { Free, Charge, Sustain }

        struct Line
        {
            public BossSounds set;
            public BossAttackKind kind;
            public Role role;
            // Volume lost per second while it fades out; 0: not fading.
            public float fade;
        }

        Line[] _lines;
        readonly Dictionary<BossBrain, Action<BossAttackKind, BossCue, float>> _heard = new();
        readonly Dictionary<(BossSounds, BossAttackKind), float> _nextFire = new();
        readonly HashSet<(BossSounds, BossAttackKind)> _fired = new();

        /// <summary>Attack sounds fired since the level started (charges not counted).</summary>
        public int Fires { get; private set; }

        /// <summary>A charge or sustained sound with this clip is playing now.</summary>
        public bool Sounding(AudioClip clip)
        {
            for (int i = 0; i < voices.Length; i++)
                if (_lines[i].role != Role.Free && voices[i].clip == clip && voices[i].isPlaying) return true;
            return false;
        }

        void Awake() => _lines = new Line[voices.Length];

        void OnEnable() => director.Spawned += OnSpawned;

        void OnDisable()
        {
            director.Spawned -= OnSpawned;
            foreach (KeyValuePair<BossBrain, Action<BossAttackKind, BossCue, float>> heard in _heard)
                if (heard.Key != null) heard.Key.Cued -= heard.Value;
            _heard.Clear();
        }

        void OnSpawned(Enemy enemy, int wave)
        {
            if (!enemy.TryGetComponent(out BossBrain brain) || _heard.ContainsKey(brain)) return;
            BossSounds set = SetFor(brain.Config);
            if (set == null) return;
            Action<BossAttackKind, BossCue, float> cued = (kind, cue, lead) => OnCue(set, kind, cue, lead);
            brain.Cued += cued;
            _heard.Add(brain, cued);
        }

        BossSounds SetFor(BossConfig config)
        {
            foreach (BossSounds set in bosses)
                if (set != null && set.boss == config) return set;
            return null;
        }

        void OnCue(BossSounds set, BossAttackKind kind, BossCue cue, float lead)
        {
            switch (cue)
            {
                case BossCue.Charge: Charge(set, kind, lead); break;
                case BossCue.Fire: Fire(set, kind); break;
                case BossCue.End: End(set, kind); break;
                case BossCue.Halt: Halt(set); break;
            }
        }

        void Charge(BossSounds set, BossAttackKind kind, float lead)
        {
            if (!set.TryMove(kind, out BossSounds.Move move) || move.charge.clip == null) return;
            FadeOut(set, kind, Role.Charge, set.cutFade);
            AudioClip clip = move.charge.clip;
            // Too short a warning to hear any of it.
            if (lead <= set.cutFade) return;
            int v = FreeVoice();
            if (v < 0) return;
            AudioSource voice = Ready(v, clip, move.charge.volume, false);
            if (lead >= clip.length) voice.PlayDelayed(lead - clip.length);
            else
            {
                voice.Play();
                voice.time = clip.length - lead;
            }
            _lines[v] = new Line { set = set, kind = kind, role = Role.Charge };
        }

        void Fire(BossSounds set, BossAttackKind kind)
        {
            if (!set.TryMove(kind, out BossSounds.Move move)) return;
            FadeOut(set, kind, Role.Charge, set.cutFade);
            var key = (set, kind);
            _fired.Add(key);
            if (move.fire.clip == null) return;
            if (move.sustain)
            {
                if (Has(set, kind, Role.Sustain)) return;
                int v = FreeVoice();
                if (v < 0) return;
                Ready(v, move.fire.clip, move.fire.volume, true).Play();
                _lines[v] = new Line { set = set, kind = kind, role = Role.Sustain };
            }
            else
            {
                if (_nextFire.TryGetValue(key, out float next) && Time.time < next) return;
                _nextFire[key] = Time.time + move.fire.minInterval;
                player.Play(move.fire);
            }
            Fires++;
            if (move.fire.ducksMusic && music != null) music.Duck();
        }

        void End(BossSounds set, BossAttackKind kind)
        {
            FadeOut(set, kind, Role.Charge, set.cutFade);
            FadeOut(set, kind, Role.Sustain, set.endFade);
            if (_fired.Remove((set, kind)) && set.TryMove(kind, out BossSounds.Move move)) player.Play(move.end);
        }

        void Halt(BossSounds set)
        {
            for (int i = 0; i < _lines.Length; i++)
                if (_lines[i].role != Role.Free && _lines[i].set == set) StartFade(i, set.cutFade);
            _fired.RemoveWhere(key => key.Item1 == set);
        }

        AudioSource Ready(int v, AudioClip clip, float volume, bool loop)
        {
            AudioSource voice = voices[v];
            voice.Stop();
            voice.clip = clip;
            voice.volume = volume * GameSettings.Sounds;
            voice.loop = loop;
            voice.pitch = 1f;
            return voice;
        }

        bool Has(BossSounds set, BossAttackKind kind, Role role)
        {
            foreach (Line line in _lines)
                if (line.role == role && line.set == set && line.kind == kind && line.fade <= 0f) return true;
            return false;
        }

        void FadeOut(BossSounds set, BossAttackKind kind, Role role, float seconds)
        {
            for (int i = 0; i < _lines.Length; i++)
                if (_lines[i].role == role && _lines[i].set == set && _lines[i].kind == kind) StartFade(i, seconds);
        }

        void StartFade(int i, float seconds)
        {
            if (_lines[i].fade > 0f) return;
            _lines[i].fade = Mathf.Max(voices[i].volume, 0.0001f) / seconds;
        }

        int FreeVoice()
        {
            for (int i = 0; i < _lines.Length; i++)
                if (_lines[i].role == Role.Free) return i;
            return -1;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            // Paused: the voices are held, not over.
            if (dt <= 0f) return;
            for (int i = 0; i < _lines.Length; i++)
            {
                if (_lines[i].role == Role.Free) continue;
                AudioSource voice = voices[i];
                if (_lines[i].fade > 0f) voice.volume -= _lines[i].fade * dt;
                if (voice.volume > 0f && voice.isPlaying) continue;
                voice.Stop();
                _lines[i] = default;
            }
        }
    }
}
