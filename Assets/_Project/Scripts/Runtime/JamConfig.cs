using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Jam Config")]
    public class JamConfig : ScriptableObject
    {
        [Tooltip("Inside this circle the ship's guns and its wingmen's stop.")]
        [Min(0)] public float radius = 4f;
    }
}
