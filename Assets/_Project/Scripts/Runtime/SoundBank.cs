using System;
using UnityEngine;

namespace Game
{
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
        }

        public Sound playerShot;
        public Sound enemyShot;
        public Sound enemyExplosion;
        public Sound playerExplosion;
        public Sound levelComplete;
        public Sound pickup;
        public Sound powerDown;
        public Sound starLance;
        [Tooltip("The Energy shield takes a hit.")]
        public Sound shieldBlock;
        public Sound music;
        [Tooltip("Replaces the music while a boss is in play.")]
        public Sound bossMusic;
    }
}
