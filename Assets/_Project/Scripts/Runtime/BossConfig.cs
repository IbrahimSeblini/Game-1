using System;
using UnityEngine;

namespace Game
{
    public enum BossAttackKind { AimedFan, Ring, Summon }

    /// <summary>A boss: how it enters and moves, and the attacks of each phase. Hit points are in its EnemyConfig.</summary>
    [CreateAssetMenu(menuName = "Game/Boss Config")]
    public class BossConfig : ScriptableObject
    {
        [Serializable]
        public struct Attack
        {
            public BossAttackKind kind;
            [Tooltip("Bullets per volley, or enemies summoned.")]
            [Min(1)] public int count;
            [Tooltip("Fan: angle between the outermost bullets. Ring: turn added after each volley (a spiral).")]
            public float angle;
            [Min(0)] public float bulletSpeed;
            [Min(1)] public int volleys;
            [Min(0)] public float volleyGap;
            [Tooltip("Where the shots come from, relative to the boss centre. Several = one volley from each.")]
            public Vector2[] muzzles;
            [Tooltip("Warning glow before the attack.")]
            [Min(0)] public float telegraph;
            [Tooltip("Rest after the attack, before the next one.")]
            [Min(0)] public float pauseAfter;
            [Tooltip("Summon: the enemy that is launched.")]
            public Enemy summon;
        }

        [Serializable]
        public struct Phase
        {
            [Tooltip("The phase starts once health drops to this share (the first phase uses 1).")]
            [Range(0, 1)] public float fromHealth;
            [Tooltip("Speed of the side-to-side movement in this phase, as a multiple of the base speed.")]
            [Min(0)] public float moveScale;
            public Attack[] attacks;
        }

        public string pilotName;
        public string machineName;

        [Header("Movement")]
        [Tooltip("World height the boss starts at: above the top of the screen, so it is out of sight.")]
        public float entryHeight = 17.5f;
        [Tooltip("Height at which the boss stops after flying in.")]
        public float hoverHeight;
        [Min(0)] public float entrySpeed;
        [Min(0)] public float swayAmplitude;
        [Min(0)] public float swayFrequency;

        [Header("Attacks")]
        public Bullet bulletPrefab;
        [Min(1)] public int bulletDamage = 1;
        [Min(0)] public int bulletPrewarm = 300;
        [Tooltip("Pause, with a roar, when a new phase starts.")]
        [Min(0)] public float phaseChangePause;
        public Phase[] phases = Array.Empty<Phase>();

        [Header("Defeat: a chain of blasts over its body, then one huge one")]
        [Min(0)] public int blasts = 12;
        [Tooltip("Half size of the area around its centre the blasts fall in.")]
        public Vector2 blastArea = new(2.4f, 2.4f);
        [Min(0)] public float finalBlastScale = 2.6f;

        /// <summary>The phase for a share of health left (phases are in order, from full health down).</summary>
        public int PhaseFor(float health01)
        {
            int phase = 0;
            for (int i = 1; i < phases.Length; i++)
                if (health01 <= phases[i].fromHealth) phase = i;
            return phase;
        }
    }
}
