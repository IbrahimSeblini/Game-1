using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Game/Diver Config")]
    public class DiverConfig : ScriptableObject
    {
        [Tooltip("Height at which the diver stops to take aim.")]
        public float aimHeight;
        [Tooltip("Warning time. The dive direction is locked when it starts, so the player can move away.")]
        [Min(0)] public float warnTime;
        [Min(0)] public float diveSpeed;
    }
}
