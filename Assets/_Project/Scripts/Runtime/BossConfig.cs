using System;
using UnityEngine;

namespace Game
{
    /// <summary>
    /// What an attack does. New kinds go at the end: the attacks in saved configs keep their numbers.
    /// Descend: the boss crosses over the ship, marks its column, drops down it on a thread, fires rings while it
    /// hangs low, then climbs back (needs a <see cref="BossDescent"/>). Shuffle: it vanishes in mist and comes back
    /// at another hanging spot among ghost copies of itself (needs <see cref="BossDecoys"/>). Web: strands of web
    /// fanned out towards the ship that slow it (needs <see cref="BossWebs"/>). Tractor: a cone under it shows for
    /// the telegraph time, then drags the ship up towards it for the duration (needs <see cref="BossTractor"/>).
    /// Grab, Pierce, Clap, HeadRockets: Al-Sahn Goda Goda's own (need <see cref="GodaGrab"/>, <see cref="GodaPierce"/>,
    /// <see cref="GodaClap"/>, <see cref="GodaHeads"/>); count: hands, or rushes; the telegraph is the warning time.
    /// Lash: Admiral Minos's tentacles (needs <see cref="MinosTentacles"/>): count per side, volleys 1 (the ship's side)
    /// or 2 (both sides), volley gap between one tentacle and the next, duration of the sweep.
    /// Thunder: lightning lanes around the ship (needs <see cref="MinosThunder"/>): count lanes a wave, volleys waves
    /// (each aimed anew), telegraph the warning, volley gap between waves.
    /// Whirl: his lowest tentacle on each side spins a full circle round its root (needs <see cref="MinosTentacles"/>):
    /// telegraph the warning, duration of the spin.
    /// The Emperor's own (each needs its component): Lance (<see cref="EmperorLance"/>): telegraph the marked column,
    /// duration of the fire; sweepTo not 0: it sweeps across instead of tracking the ship. FinGlaives
    /// (<see cref="EmperorFins"/>): telegraph the glow. Broadside (<see cref="EmperorBroadside"/>): muzzles on each
    /// side fire outwards, angle degrees below level, volleys and gap. Pendulum (<see cref="EmperorPendulum"/>): angle
    /// each way, telegraph the tilt with the bolt marked, duration of one swing, volleys swings. StormHalo
    /// (<see cref="EmperorHalo"/>): volleys rings, gap between them. Embers (<see cref="EmperorEmbers"/>): count shots a
    /// row, volleys rows, gap, speed. StasisNet (<see cref="EmperorStasis"/>): count shots a ring from each muzzle,
    /// volleys rings, then they hang and all turn on the ship. Grid (<see cref="EmperorGrid"/>): volleys bars, gap
    /// between them, speed down the screen.
    /// </summary>
    public enum BossAttackKind
    {
        AimedFan, Ring, Summon, Beam, Descend, Shuffle, Web, Tractor, Grab, Pierce, Clap, HeadRockets, Lash, Thunder,
        Whirl, Lance, FinGlaives, Broadside, Pendulum, StormHalo, Embers, StasisNet, Grid
    }

    /// <summary>A boss: how it enters and moves, and the attacks of each phase. Hit points are in its EnemyConfig.</summary>
    [CreateAssetMenu(menuName = "Game/Boss Config")]
    public class BossConfig : ScriptableObject
    {
        /// <summary>A part of the boss with its own health (a head) that can be destroyed on its own.</summary>
        [Serializable]
        public struct Part
        {
            public Enemy enemy;
            [Tooltip("Where it sits, from the boss centre (world units).")]
            public Vector2 offset;
        }

        [Serializable]
        public struct Attack
        {
            public BossAttackKind kind;
            [Tooltip("0: the boss itself. 1, 2...: that part does it, and the attack is skipped once the part is destroyed.")]
            [Min(0)] public int part;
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
            [Tooltip("Beam: how long it fires (the warning line shows for the telegraph time first).")]
            [Min(0)] public float duration;
            [Tooltip("The attacks after it start at once, while this one is still running (a beam under fire).")]
            public bool overlap;
            [Tooltip("Beam (by a part): the angle it starts at and the angle it sweeps to while firing, in degrees " +
                     "from straight down; positive turns it to the right. Equal: no sweep. The warning line travels " +
                     "the same path first.")]
            public float sweepFrom;
            public float sweepTo;
            [Tooltip("Descend: the height it drops to (world units).")]
            public float height;
            [Tooltip("Its ghost copies (BossDecoys) fire this attack too, from where they hang.")]
            public bool echo;
            [Tooltip("Optional: the shot this attack fires instead of the boss's own (long needles).")]
            public Bullet bullet;
        }

        [Serializable]
        public struct Phase
        {
            [Tooltip("The phase starts once health drops to this share (the first phase uses 1).")]
            [Range(0, 1)] public float fromHealth;
            [Tooltip("...and only once at most this many parts are left (bosses without parts ignore it).")]
            [Min(0)] public int maxPartsLeft;
            [Tooltip("Speed of the side-to-side movement in this phase, as a multiple of the base speed.")]
            [Min(0)] public float moveScale;
            [Tooltip("Shouted when the phase starts (empty: the machine is enraged).")]
            public string shout;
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

        [Tooltip("Parts with their own health (heads). While any is left, the boss's own weak point is armoured, " +
                 "unless the parts do not armour it.")]
        public Part[] parts = Array.Empty<Part>();
        [Tooltip("Off: the weak point can be hit while parts stand (they are guns to silence, not shields).")]
        public bool partsArmourCore = true;
        [Tooltip("Item dropped where a part is destroyed (a reward mid-fight, and a way back for a weak ship). Optional.")]
        public Pickup partReward;
        [Tooltip("Item dropped from the boss when a new phase starts: a way back for a weak ship when the boss has no " +
                 "parts to break. Optional.")]
        public Pickup phaseReward;

        [Header("Attacks")]
        public Bullet bulletPrefab;
        [Min(1)] public int bulletDamage = 1;
        [Min(0)] public int bulletPrewarm = 300;
        [Tooltip("How fast it attacks: the rests after attacks and the gaps between volleys are divided by this " +
                 "(1: as designed). Warning times stay the same.")]
        [Min(0.1f)] public float attackRate = 1f;
        [Tooltip("Pause, with a roar, when a new phase starts.")]
        [Min(0)] public float phaseChangePause;
        public Phase[] phases = Array.Empty<Phase>();

        [Header("Defeat: a chain of blasts over its body, then one huge one")]
        [Min(0)] public int blasts = 12;
        [Tooltip("Half size of the area around its centre the blasts fall in.")]
        public Vector2 blastArea = new(2.4f, 2.4f);
        [Min(0)] public float finalBlastScale = 2.6f;

        /// <summary>
        /// The phase for a share of health left and the parts still standing (phases are in order, from full health
        /// down).
        /// </summary>
        public int PhaseFor(float health01, int partsLeft = 0)
        {
            int phase = 0;
            for (int i = 1; i < phases.Length; i++)
                if (health01 <= phases[i].fromHealth && partsLeft <= phases[i].maxPartsLeft) phase = i;
            return phase;
        }
    }
}
