using UnityEngine;

namespace Game
{
    /// <summary>A curse orb: follows the ship, turning only so fast, so that it can be led and dodged.</summary>
    [CreateAssetMenu(menuName = "Game/Homing Config")]
    public class HomingConfig : ScriptableObject
    {
        [Min(0.1f)] public float speed = 3.2f;
        [Tooltip("How fast it can turn towards the ship, in degrees a second.")]
        [Min(1)] public float turnRate = 70f;
    }
}
