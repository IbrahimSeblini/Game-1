using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Beam Config")]
    public class BeamConfig : ScriptableObject
    {
        [Min(0)] public float firstDelay = 0.6f;
        [Tooltip("The column is marked this long before the beam fires.")]
        [Min(0)] public float warnTime = 0.9f;
        [Min(0)] public float fireTime = 0.7f;
        [Min(0)] public float pause = 1.4f;
    }
}
