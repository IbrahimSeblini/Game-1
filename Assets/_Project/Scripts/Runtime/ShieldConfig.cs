using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Shield Config")]
    public class ShieldConfig : ScriptableObject
    {
        [Tooltip("Enemies whose centre is this close are shielded.")]
        [Min(0)] public float radius = 4f;
    }
}
