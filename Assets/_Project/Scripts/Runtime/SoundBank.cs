using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The level's sound effects (owner picks, 2026-12-11). The player's own shots have no sound (owner). The music is
    /// in the <see cref="MusicCatalog"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Sound Bank")]
    public class SoundBank : ScriptableObject
    {
        [Serializable]
        public struct Sound
        {
            public AudioClip clip;
            [Range(0, 1)] public float volume;
            [Tooltip("Shortest gap between two plays, so rapid events do not pile up.")]
            [Min(0)] public float minInterval;
            [Tooltip("Each play is up to this much higher or lower (0.05 = 5%), so repeats don't sound identical.")]
            [Range(0, 0.5f)] public float pitchJitter;
            [Tooltip("The music dips while it plays.")]
            public bool ducksMusic;
        }

        public Sound enemyShot;
        [Tooltip("The player's shot hits an enemy that survives.")]
        public Sound enemyHit;
        public Sound enemyExplosion;
        [Tooltip("Enemies whose explosion is drawn bigger than Big Explosion Scale.")]
        public Sound bigExplosion;
        [Min(0)] public float bigExplosionScale = 1.5f;
        public Sound bossExplosion;
        [Tooltip("A boss arrives.")]
        public Sound bossWarning;
        [Tooltip("The player's ship takes damage.")]
        public Sound playerHit;
        public Sound playerExplosion;
        public Sound levelComplete;
        [Tooltip("Gold paid at once: the win bonus, and buying in the Hangar or Fleet.")]
        public Sound gold;
        public Sound pickup;
        public Sound powerDown;
        public Sound starLance;
        [Tooltip("The Energy shield takes a hit.")]
        public Sound shieldBlock;
    }
}
