using UnityEngine;

namespace Game
{
    /// <summary>The Driller: takes a post, marks a line to the ship, rams down it and flies back, a few times.</summary>
    [CreateAssetMenu(menuName = "Game/Ram Config")]
    public class RamConfig : ScriptableObject
    {
        [Tooltip("Heights (lowest, highest) of its post.")]
        public Vector2 stopHeight = new(6.5f, 9.5f);
        [Min(0)] public float maxCentreX = 5f;
        [Min(0.1f)] public float brakeDistance = 3f;
        [Min(0)] public float firstDelay = 0.5f;
        [Tooltip("The line shows this long before it rams.")]
        [Min(0.1f)] public float warnTime = 0.85f;
        [Tooltip("For this last part of the warning the aim no longer follows the ship.")]
        [Min(0)] public float lockTime = 0.3f;
        [Tooltip("How fast it turns to follow the ship, in degrees a second.")]
        [Min(1)] public float turnRate = 150f;
        [Min(0.1f)] public float ramSpeed = 19f;
        [Tooltip("The longest ram; it also stops at the edges of the play area.")]
        [Min(0.5f)] public float ramDistance = 20f;
        [Tooltip("Where a ram stops: the edges of the play area.")]
        public Vector2 bounds = new(7.5f, 13f);
        [Min(0.1f)] public float returnSpeed = 9f;
        [Tooltip("Between rams, divided by the level's fire rate.")]
        [Min(0)] public float pause = 0.9f;
        [Min(1)] public int rams = 3;
        [Min(0.1f)] public float leaveSpeed = 6f;
    }
}
