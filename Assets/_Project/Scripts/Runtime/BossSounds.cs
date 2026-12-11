using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// One boss's attack sounds (owner, 2026-12-11): each attack charges, fires and ends cleanly, and a boss's attacks
    /// share one sound family. Played by <see cref="BossVoice"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Boss Sounds")]
    public class BossSounds : ScriptableObject
    {
        [Serializable]
        public struct Move
        {
            public BossAttackKind kind;
            [Tooltip("Rises during the warning, timed so its end lands as the attack fires.")]
            public SoundBank.Sound charge;
            public SoundBank.Sound fire;
            [Tooltip("The fire sound lasts until the attack ends (a beam), then fades out.")]
            public bool sustain;
            [Tooltip("Plays as the attack ends, if it fired.")]
            public SoundBank.Sound end;
        }

        public BossConfig boss;
        public Move[] moves = Array.Empty<Move>();
        [Tooltip("Seconds a charge takes to fade when the attack fires or is called off.")]
        [Min(0.01f)] public float cutFade = 0.06f;
        [Tooltip("Seconds a sustained sound takes to fade when the attack ends.")]
        [Min(0.01f)] public float endFade = 0.15f;

        public bool TryMove(BossAttackKind kind, out Move move)
        {
            foreach (Move candidate in moves)
                if (candidate.kind == kind)
                {
                    move = candidate;
                    return true;
                }
            move = default;
            return false;
        }
    }
}
