using UnityEngine;

namespace Game
{
    /// <summary>The Grabber's claw on its cable: aim, shoot, and if it catches the ship, hold and reel it in.</summary>
    [CreateAssetMenu(menuName = "Game/Grab Config")]
    public class GrabConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 0.8f;
        [Tooltip("The aim line shows this long before the claw shoots.")]
        [Min(0.1f)] public float warnTime = 0.9f;
        [Tooltip("For this last part of the warning the aim no longer follows the ship.")]
        [Min(0)] public float lockTime = 0.35f;
        [Tooltip("How fast the aim turns to follow the ship, in degrees a second.")]
        [Min(1)] public float turnRate = 120f;
        [Tooltip("How far the claw reaches from its rest under the saucer.")]
        [Min(0.5f)] public float reach = 18f;
        [Min(0.1f)] public float shootSpeed = 22f;
        [Min(0.1f)] public float reelSpeed = 7f;
        [Tooltip("The ship is caught when it is this close to the claw.")]
        [Min(0.05f)] public float catchRadius = 0.6f;
        [Min(1)] public int damage = 1;
        [Tooltip("How long a caught ship is held and reeled in before it is let go.")]
        [Min(0)] public float holdTime = 0.7f;
        [Tooltip("Between grabs, divided by the level's fire rate.")]
        [Min(0)] public float pause = 1.6f;
        [Tooltip("Where the claw rests, below the centre.")]
        [Min(0)] public float rest = 0.55f;
    }
}
