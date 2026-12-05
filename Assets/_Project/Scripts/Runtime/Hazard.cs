using UnityEngine;

namespace Game
{
    /// <summary>Something that hurts the ship while it touches it (a beam).</summary>
    public class Hazard : MonoBehaviour
    {
        [SerializeField] int damage = 1;

        public int Damage => damage;
    }
}
