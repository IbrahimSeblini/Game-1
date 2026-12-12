using UnityEngine;

namespace Game
{
    /// <summary>A buzz on phones when the ship is hit (GameSettings.Vibration).</summary>
    public class PlayerVibration : MonoBehaviour
    {
        [SerializeField] PlayerHealth health;

        void OnEnable() => health.Damaged += GameSettings.Buzz;
        void OnDisable() => health.Damaged -= GameSettings.Buzz;
    }
}
