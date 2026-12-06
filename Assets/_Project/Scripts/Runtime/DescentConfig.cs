using UnityEngine;

namespace Game
{
    /// <summary>How a boss moves when it drops on its thread (Queen Mireth). The drop's height is in the attack.</summary>
    [CreateAssetMenu(menuName = "Game/Descent Config")]
    public class DescentConfig : ScriptableObject
    {
        [Tooltip("Speed across the top of the screen to get over the ship.")]
        [Min(0)] public float crossSpeed = 9f;
        [Tooltip("It stops crossing after this long, over the ship or not.")]
        [Min(0)] public float maxCrossTime = 1.2f;
        [Tooltip("It never crosses further from the middle than this.")]
        [Min(0)] public float maxX = 4.5f;
        [Min(0)] public float dropSpeed = 14f;
        [Min(0)] public float climbSpeed = 8f;
    }
}
