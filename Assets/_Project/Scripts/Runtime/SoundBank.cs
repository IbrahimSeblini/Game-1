using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// The game's sound effects (owner picks, 2026-12-11). Shots, the player's and the enemies', have no sound (owner);
    /// every enemy type has its own explosion. The music is in the <see cref="MusicCatalog"/>.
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

        [Serializable]
        public struct Death
        {
            public EnemyConfig enemy;
            [Tooltip("Its volume is a trim on the volume its size gives (Small Death, Huge Death).")]
            public Sound sound;
        }

        /// <summary>A plain explosion for enemies up to a size, in a few takes so repeats differ.</summary>
        [Serializable]
        public struct Blast
        {
            [Tooltip("Enemies drawn up to this size use it (small to big; bigger ones than all use the last).")]
            [Min(0)] public float upToScale;
            [Tooltip("How it plays (its clip is the first take); its volume is a trim on the size volume.")]
            public Sound sound;
            [Tooltip("One is picked at random each time.")]
            public AudioClip[] takes;
        }

        [Tooltip("The player's shot hits an enemy that survives.")]
        public Sound enemyHit;
        [Tooltip("Creatures, rocks, crystals, ghosts and bones: their own explosion (owner: spiders die as spiders).")]
        public Death[] deaths = Array.Empty<Death>();
        [Tooltip("Every other enemy (ships, saucers, machines): a plain arcade explosion its size.")]
        public Blast[] blasts = Array.Empty<Blast>();
        [Tooltip("How loud the smallest explosions are: x = the size they are drawn, y = volume.")]
        public Vector2 smallDeath = new(0.6f, 0.3f);
        [Tooltip("How loud the biggest explosions are: x = the size they are drawn, y = volume. Sizes between blend.")]
        public Vector2 hugeDeath = new(2.6f, 0.7f);
        [Tooltip("Shortest gap between any two explosion sounds, so a screen cleared at once does not roar.")]
        [Min(0)] public float deathGap = 0.035f;
        [Tooltip("An enemy type with no explosion of its own.")]
        public Sound enemyExplosion;
        [Tooltip("An enemy type with no explosion of its own, drawn bigger than Big Explosion Scale.")]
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
        [Tooltip("A menu button is pressed.")]
        public Sound click;

        /// <summary>The plain explosion for an enemy drawn at <paramref name="scale"/> (a random take).</summary>
        public bool TryBlast(float scale, out Sound sound)
        {
            sound = default;
            if (blasts.Length == 0) return false;
            Blast blast = blasts[blasts.Length - 1];
            foreach (Blast candidate in blasts)
                if (scale <= candidate.upToScale)
                {
                    blast = candidate;
                    break;
                }
            sound = blast.sound;
            if (blast.takes != null && blast.takes.Length > 0)
                sound.clip = blast.takes[UnityEngine.Random.Range(0, blast.takes.Length)];
            return sound.clip != null;
        }

        /// <summary>How loud an explosion drawn at <paramref name="scale"/> plays (before its own trim).</summary>
        public float DeathVolume(float scale) =>
            Mathf.Lerp(smallDeath.y, hugeDeath.y, Mathf.InverseLerp(smallDeath.x, hugeDeath.x, scale));
    }
}
