using UnityEngine;

namespace Game
{
    /// <summary>A long shot (the Emperor's needles) points the way it flies, from the moment it is fired.</summary>
    [RequireComponent(typeof(Bullet))]
    public class FacesFlight : MonoBehaviour
    {
        Bullet _bullet;
        int _serial = -1;

        void Awake() => _bullet = GetComponent<Bullet>();

        void LateUpdate()
        {
            // Once per launch (pooled shots are reused); a shot steered later turns itself.
            if (_bullet.Serial == _serial) return;
            _serial = _bullet.Serial;
            _bullet.Steer(_bullet.Velocity);
        }
    }
}
