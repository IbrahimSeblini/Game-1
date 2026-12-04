using System;
using UnityEngine;

namespace Game
{
    /// <summary>One level: its name, backdrop and the timeline of enemy waves.</summary>
    [CreateAssetMenu(menuName = "Game/Level Definition")]
    public class LevelDefinition : ScriptableObject
    {
        [Serializable]
        public struct Wave
        {
            [Tooltip("Seconds from level start.")]
            public float time;
            public Enemy enemy;
            [Min(1)] public int count;
            [Min(0)] public float interval;
            [Tooltip("Horizontal position of the first enemy, -1 (left) to 1 (right).")]
            [Range(-1, 1)] public float x;
            [Tooltip("Added to x for each following enemy.")]
            public float xStep;

            public float EndTime => time + interval * Mathf.Max(0, count - 1);
        }

        [Serializable]
        public struct Backdrop
        {
            public Sprite sprite;
            [Tooltip("Downward scroll speed in world units per second.")]
            public float speed;
            public Color tint;
        }

        public string title;
        public string subtitle;
        [Tooltip("Pause after the last enemy is gone before the level counts as won.")]
        [Min(0)] public float completeDelay = 2f;
        [Min(0)] public int prewarmPerEnemy = 8;
        public Wave[] waves = Array.Empty<Wave>();
        [Tooltip("Back to front.")]
        public Backdrop[] backdrops = Array.Empty<Backdrop>();

        /// <summary>Time of the last spawn.</summary>
        public float Duration
        {
            get
            {
                float end = 0f;
                foreach (Wave wave in waves) end = Mathf.Max(end, wave.EndTime);
                return end;
            }
        }
    }
}
