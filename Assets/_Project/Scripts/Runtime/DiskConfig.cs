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
    /// A disk thrower (Slinger, Harrower): how often it throws, the spinning disk, and the pieces the disk bursts into,
    /// which fly off, each its own way.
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

        [Header("Pieces")]
        [Tooltip("The small bullet each piece of the burst is.")]
        public Bullet piecePrefab;
        [Min(1)] public int pieces = 4;
        [Tooltip("0: a + (up, down, left, right); 45: an X.")]
        public float turn = 45f;
        [Min(0.1f)] public float pieceSpeed = 5f;
        [Min(1)] public int pieceDamage = 1;
    }
}
