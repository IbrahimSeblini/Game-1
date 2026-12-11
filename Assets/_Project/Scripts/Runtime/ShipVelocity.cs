using UnityEngine;

namespace Game
{
    /// <summary>How fast and which way the ship moved last frame (the Comet dashes that way; the Anvil charges faster still).</summary>
    public class ShipVelocity : MonoBehaviour
    {
        Vector3 _last;

        public Vector2 Velocity { get; private set; }

        void OnEnable()
        {
            _last = transform.position;
            Velocity = Vector2.zero;
        }

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            Velocity = (transform.position - _last) / Time.deltaTime;
            _last = transform.position;
        }
    }
}
