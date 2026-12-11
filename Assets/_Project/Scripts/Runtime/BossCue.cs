namespace Game
{
    /// <summary>A moment of a boss attack, for its sounds (<see cref="BossVoice"/>).</summary>
    public enum BossCue
    {
        /// <summary>The warning starts; the lead time says how long until it fires.</summary>
        Charge,
        /// <summary>It fires (the first shot, the beam switching on, the slam).</summary>
        Fire,
        /// <summary>It is over (or called off).</summary>
        End,
        /// <summary>The boss is gone: every sound of its attacks stops.</summary>
        Halt
    }
}
