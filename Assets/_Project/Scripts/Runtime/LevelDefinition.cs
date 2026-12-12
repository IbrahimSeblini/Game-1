using System;
using UnityEngine;

namespace Game
{
    /// <summary>One level: its name, scenery and the timeline of enemy waves.</summary>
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
            [Tooltip("Item dropped where the last enemy falls, only if the whole wave was destroyed. Optional.")]
            public Pickup reward;
            [Tooltip("Launched from below (the moon, or the planet's ports when the level has them): tiny at first, " +
                     "growing, then joining the fight near the top.")]
            public bool fromMoon;

            public float EndTime => time + interval * Mathf.Max(0, count - 1);
        }

        /// <summary>A background picture: either repeating forever, or a single landmark that passes by.</summary>
        [Serializable]
        public struct Layer
        {
            public Sprite sprite;
            public bool repeat;
            [Tooltip("World position at level start (landmarks), or horizontal offset (repeating).")]
            public Vector2 start;
            [Tooltip("Downward scroll speed in world units per second.")]
            public float speed;
            [Min(0.1f)] public float scale;
            public Color tint;
            public int sortingOrder;
            [Tooltip("Level seconds during which the layer is visible; it fades in and out over fadeTime.")]
            public float visibleFrom;
            public float visibleUntil;
            [Min(0)] public float fadeTime;
        }

        [Serializable]
        public struct CloudLayer
        {
            public Sprite[] sprites;
            [Min(0)] public int count;
            public float speed;
            [Range(0, 1)] public float alpha;
            public int sortingOrder;
            public Vector2 scaleRange;
            [Tooltip("Multiplies the art; darker for pieces further away.")]
            public Color tint;
            [Tooltip("Each piece turns at a random speed up to this, in degrees per second.")]
            [Min(0)] public float spin;
            [Tooltip("Low clouds cast a shadow on the ground.")]
            public bool shadow;
            public float visibleFrom;
            public float visibleUntil;
            [Min(0)] public float fadeTime;
        }

        /// <summary>How much tougher every enemy of the level is than its base values.</summary>
        [Serializable]
        public struct Difficulty
        {
            [Tooltip("Enemy hit points are multiplied by this.")]
            [Min(0.1f)] public float health;
            [Tooltip("Enemy bullet speed is multiplied by this.")]
            [Min(0.1f)] public float bulletSpeed;
            [Tooltip("Enemies shoot this many times as often.")]
            [Min(0.1f)] public float fireRate;

            public static Difficulty Normal => new() { health = 1f, bulletSpeed = 1f, fireRate = 1f };
        }

        public string title;
        public string subtitle;
        public Difficulty difficulty = Difficulty.Normal;
        [Tooltip("Where on the moon in the background the launches leave from, at the start of the level.")]
        public Vector2 moonSite;
        [Tooltip("The moon drifts down this fast, and the launch site with it.")]
        public float moonDrift;
        [Tooltip("Golden circles on the scrolling ground that launches rise from, instead of the moon site. Optional.")]
        public SurfacePortsConfig ports;
        [Tooltip("Ship strength the level is built for (1 = no upgrades; see ShipStrength). A stronger ship meets " +
                 "tougher enemies (BalanceConfig).")]
        [Min(1)] public float expectedOffence = 1f;
        [Min(1)] public float expectedDefence = 1f;
        [Tooltip("Pause after the last enemy is gone before the level counts as won.")]
        [Min(0)] public float completeDelay = 2f;
        [Min(0)] public int prewarmPerEnemy = 8;
        [Tooltip("Multiplies the gold of every enemy destroyed (later levels pay more). 0 = no gold.")]
        [Min(0)] public float goldScale = 1f;
        [Tooltip("Extra enemies in its non-boss waves, as a share of each wave; below 0: SpawnConfig.extraEnemies " +
                 "(owner 2026-12-12: Sector 1 has 1, double).")]
        public float extraEnemies = -1f;
        [Tooltip("Hit points of the level's enemies, not its boss, are multiplied by this on top of the difficulty " +
                 "(owner 2026-12-12: 2 in Sector 1, so the basic enemy takes two shots).")]
        [Min(0.1f)] public float enemyToughness = 1f;
        [Tooltip("Gold for winning the level the first time; replays pay a share of it (EconomyConfig).")]
        [Min(0)] public int winGold;
        public Wave[] waves = Array.Empty<Wave>();

        /// <summary>Enemies the waves bring in (not counting what bosses, carriers or splits add).</summary>
        public int EnemyCount
        {
            get
            {
                int count = 0;
                foreach (Wave wave in waves) count += wave.count;
                return count;
            }
        }

        [Header("Start (the developer boss test)")]
        [Tooltip("Seconds into the timeline the level starts at; earlier waves are skipped.")]
        [Min(0)] public float startTime;
        [Tooltip("Weapon power the player starts with.")]
        [Min(1)] public int startPower = 1;
        [Tooltip("The player starts with wingmen.")]
        public bool startWingmen;

        [Header("Scenery")]
        [Tooltip("Colour behind everything, over the level's length (0 = start, 1 = last wave).")]
        public Gradient sky = new();
        public Layer[] layers = Array.Empty<Layer>();
        public CloudLayer[] clouds = Array.Empty<CloudLayer>();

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

        /// <summary>0..1 visibility at a level time, fading at both ends.</summary>
        public static float Visibility(float time, float from, float until, float fade)
        {
            if (until <= from) return 1f;
            if (fade <= 0f) return time >= from && time <= until ? 1f : 0f;
            return Mathf.Clamp01(Mathf.Min((time - from) / fade + 1f, (until - time) / fade));
        }
    }
}
