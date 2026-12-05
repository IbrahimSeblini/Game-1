using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Charge Config")]
    public class ChargeConfig : ScriptableObject
    {
        [Tooltip("Height at which it stops and marks its path.")]
        public float stopHeight = 8f;
        [Tooltip("While coming down it slides sideways towards the player at this speed.")]
        [Min(0)] public float trackSpeed = 3f;
        [Min(0)] public float warnTime = 0.75f;
        [Min(0)] public float chargeSpeed = 17f;
    }
}
