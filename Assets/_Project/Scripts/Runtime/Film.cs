using UnityEngine;

namespace Game
{
    /// <summary>
    /// A short film between the levels (the ending, the sector interludes): its clock, how it is skipped and when its
    /// music fades. <see cref="FilmSkip"/> and <see cref="FilmMusic"/> work with any of them.
    /// </summary>
    public abstract class Film : MonoBehaviour
    {
        /// <summary>Seconds since the film started.</summary>
        public abstract float Time { get; }

        /// <summary>The film is over or leaving: its music fades out.</summary>
        public abstract bool AtEnd { get; }

        /// <summary>Seconds the music takes to fade out once <see cref="AtEnd"/>.</summary>
        public abstract float MusicFadeOut { get; }

        /// <summary>A key was pressed: move the film on.</summary>
        public abstract void Skip();
    }
}
