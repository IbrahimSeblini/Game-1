using UnityEngine;

namespace Game
{
    /// <summary>Where a disk thrower sends its disk.</summary>
    public enum DiskAim
    {
        /// <summary>At the ship: the disk bursts where the ship was when it was thrown.</summary>
        AtShip,
        /// <summary>Straight down to the ship's height: a bombing run along the thrower's path.</summary>
        DownToShip
    }

    /// <summary>
    /// A disk thrower (Slinger, Sower): how often it throws, the spinning disk, and the bomblets the disk bursts into,
    /// which skid out, mark their spot, then blow up.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Disk Config")]
    public class DiskConfig : ScriptableObject
    {
        [Header("Throwing")]
        [Min(0)] public float firstDelay = 1.2f;
        [Tooltip("Between throws, divided by the level's fire rate.")]
        [Min(0.1f)] public float interval = 3f;
        [Tooltip("The warning orb shows this long before each throw.")]
        [Min(0)] public float telegraphTime = 0.5f;
        public DiskAim aim = DiskAim.AtShip;
        [Tooltip("Throws only this close to the middle of the screen (a crosser does not throw while coming in).")]
        [Min(0)] public float throwWithinX = 6.5f;

        [Header("Disk")]
        public Bullet diskPrefab;
        [Min(0.1f)] public float diskSpeed = 6f;
        [Min(1)] public int diskDamage = 1;
        [Tooltip("The disk always flies at least this far before it bursts.")]
        [Min(0)] public float minFlight = 3f;

        [Header("Bomblets")]
        public Bomblet bombletPrefab;
        [Min(1)] public int bomblets = 4;
        [Tooltip("0: a + (up, down, left, right); 45: an X.")]
        public float turn = 45f;
        [Tooltip("How far each bomblet skids from the burst.")]
        [Min(0)] public float skidDistance = 1.6f;
        [Min(0.01f)] public float skidTime = 0.35f;
        [Tooltip("After the skid, it blinks this long before it blows up.")]
        [Min(0)] public float fuseTime = 0.8f;
        [Min(1)] public float blinksPerSecond = 10f;
        [Min(0.1f)] public float blastRadius = 0.9f;
        [Tooltip("The blast hurts while it shows.")]
        [Min(0.01f)] public float blastTime = 0.2f;
    }
}
