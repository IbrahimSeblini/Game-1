using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Repair Config")]
    public class RepairConfig : ScriptableObject
    {
        [Min(0)] public float range = 8f;
        [Tooltip("Share of the other ship's full health given back each second.")]
        [Range(0, 1)] public float healShare = 0.12f;
    }
}
